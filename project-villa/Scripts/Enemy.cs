using System;
using System.Calculations;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;
using Global;
using Godot;
using ProjectVilla.Cards;

public partial class Enemy : Node2D
{
	// When called from turnManager, needs to go through all AI actions and then pass onto next enemy.
	/*
	Enemy AI has three states:

	1. Turn Start: Enemy gets resources and cards the same as a real player would.

	2. Playing card(s): Enemy plays a random card from available card pool. Goes through list of possible cards (the ones the enemy has enough resources to play) and picks a randomized one.

	3. Moving troop(s): Enemy moves troops according to a priority system:

	Priority A: Player: If troops see player troops or buildings, try to destroy them (If troops are close enough)

	Priority B: Resources: If enemy can see harvestables, it tries to get to them and harvest them

	Priority C: Random: Random movement


	Further troop movement calculation planning:

	1. Get nearest objective

	2. Get the direction the objective is in (positive or negative x and y?)

	3. Save movement possibilities which align with the given direction to a list

	4. Sort the list depending on distance to the objective

	5. Go through list and move to first possible position

	If priority is random, set a random objective

	After completing every task, enemy marks their turn as done
	*/

	[Export] public int woodAmount;
	[Export] public int stoneAmount;
	[Export] public int magicAmount;
	[Export] public int foodAmount;
	List<Card> hand = new();
	[Export] public int townCentreLevel = 1;
	[Export] public int turnCardPlayAmount = 1;

	[Export] public Godot.Collections.Array<Card> cardPool = new();

	// List of different enemy actions which the AI goes through during each turn
	public string[] enemyActions = 
	{
		"startTurn","playCards","moveTroops"
	};

	// Which of the aforementioned actions is currently playing
	string currentAction;

	// Whether or not all actions are done
	public bool isInPlay;

	[Export] public Vector2I troopSearchRange; 
	[Export] public Vector2I townCentreSearchRange; 
	[Export] public Vector2I buildingSearchRange; 
	[Export] public Vector2I harvestableSearchRange;

    public override void _Ready()
    {
        TurnManager.enemyList.Add(this);
    }

	public void ResetAction()
	{
		currentAction = enemyActions[0];
	}

	// Does current action
	public void DoCurrentAction()
	{
		Random r = new();
		switch (currentAction)
		{
			// 1. Turn Start: Enemy gets resources and cards the same as a real player would.
			case "startTurn":
				isInPlay = true;
			
				for(int i = 0; i < townCentreLevel; i++)
				{
					GD.Print("Cards added to enemy hand.");
					hand.Add(cardPool[r.Next(0,cardPool.Count)]);
				}

				IncrementCurrentAction();

				Compute.TryStartTimedSingletonAction(DoCurrentAction, 2);
				
				break;

			// 2. Playing card(s): Enemy plays a random card from available card pool. Goes through list of  
			// possible cards (the ones the enemy has enough resources to play) and picks a randomized one.
			case "playCards":

				Vector2 playPos = Vector2.Zero;
				var failedAmount = 0;

				for(int i = 0; i < turnCardPlayAmount;)
				{
					//GD.Print(hand.Count); // 1
					// Calculate randomized play pos
					playPos = GlobalPosition + new Vector2(r.Next(-1, 2) * WorldManager.tileSize, r.Next(-1, 2) * WorldManager.tileSize);
					Card cardToPlay = hand[r.Next(0, hand.Count)];
					//GD.Print(r.Next(0, hand.Count)); // 0
					//GD.Print(cardToPlay.DisplayName);

					if(cardToPlay == null)
					{
						GD.Print("No cards in enemy hand. Skipping turn.");
						return;
					}

					if(cardToPlay.TryPlay(this, CardPlayController.instance, playPos))
					{
						GD.Print("Enemy played card.");
						hand.Remove(cardToPlay);
						i++;
					}  else if(failedAmount > 100)
					{
						i++;
					} else
					{
						failedAmount++;
					}
				}

				IncrementCurrentAction();

				Compute.TryStartTimedSingletonAction(DoCurrentAction, 2);

				break;
			case "moveTroops":

				// Do only once
				for(int i = 0; i < WorldManager.troopList.Count; i++)
				{
					Troop troop = WorldManager.troopList[i];

					if(troop.hasMoved) break;

					if(troop.owner == this)
					{
						var objective = troop.GetObjective(this); // Works
						var direction = Compute.GetDirectionVector2I(troop.GlobalPosition, objective.GlobalPosition); // Works
						
						// Set move start position at the beginning of the movement
						if(troop.moveStartPos == Vector2.Zero)
						{
							troop.moveStartPos = troop.GlobalPosition;
						}

						// Should work??
						if(troop.CheckForCell(objective.GlobalPosition, troop.GlobalPosition))
						{
							Compute.TimeAction(troop.TryMoveTo, i + 1, objective.GlobalPosition, troop.GlobalPosition);
							Compute.TimeAction(MarkAsDone, 1);
						}
						

						/*
						// Does not work
						if(Compute.TryStartTimedSingletonAction(null, i + 1))
						{
							// If troop can move precisely to the objective, return
							if(troop.TryMoveTo(objective.GlobalPosition, troop.GlobalPosition, "instant")) 
							{
								TurnManager.instance.enemiesComplete++;
								isInPlay = false;
								break;
							}
						}*/

						// If troop can't move precisely to the objective, move the troop towards it

						/*
						// Does not work
						foreach(Vector2I v in troop.viableIndexes)
						{
							if(!troop.hasMoved)
							{
								if(Math.Sign(v.X) == direction.X && Math.Sign(v.X) == direction.X)
								{
									// Executes this 8 times. Why?
									//GD.Print("Matched direction of the objective with the viable locations. Attempting move...");
									if(troop.TryMoveTo(troop.GlobalPosition + new Vector2(v.X, v.Y) * WorldManager.tileSize, troop.GlobalPosition, "instant"))
									{
										TurnManager.instance.enemiesComplete++;
										isInPlay = false;
										break;
									}
								}
							}
						}
						*/			
					}
				}

				break;
		}
	}

	public void MarkAsDone()
	{
		GD.Print("Marked as done.");
		TurnManager.instance.enemiesComplete++;
		isInPlay = false;
	}

	// Tests for Array.FindIndex
	private bool IsCurrentAction(string s)
	{
		if(s == currentAction) return true;

		return false;
	}

	// Increments current action; takes new one from enemyActions array, if none left marks all actions as done
	public void IncrementCurrentAction()
	{
		var nextActionIndex = Array.FindIndex(enemyActions, IsCurrentAction) + 1;

		if(nextActionIndex < enemyActions.Length)
		{
			currentAction = enemyActions[nextActionIndex];
		} else
		{
			currentAction = "";
		}
	}

	private bool isTimer;

	// Summary:
	// Boolean method which attempts to start a timer. Returns true if timer could be started, and false is it couldn't. 
	// Only one timer can exist at a time.
}
