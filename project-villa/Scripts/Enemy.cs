using System;
using System.Calculations;
using System.Collections.Generic;
using System.Diagnostics;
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
	[Export] public int baseResourcesGivenPerTurn = 5;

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
				MainCamera.instance.SetTarget(GlobalPosition);
			
				for(int i = 0; i < townCentreLevel; i++)
				{
					hand.Add(cardPool[r.Next(0,cardPool.Count)]);
				}

				foreach(Troop t in WorldManager.troopList)
				{
					t.hasMoved = false;
				}

				IncrementCurrentAction();

				if(Compute.TryStartTimedSingletonAction(DoCurrentAction, 2))
				{
					stoneAmount += baseResourcesGivenPerTurn * townCentreLevel;
					woodAmount += baseResourcesGivenPerTurn * townCentreLevel;
					magicAmount += baseResourcesGivenPerTurn * townCentreLevel;
					foodAmount += baseResourcesGivenPerTurn * townCentreLevel;
				}
			
				
				break;

			// 2. Playing card(s): Enemy plays a random card from available card pool. Goes through list of  
			// possible cards (the ones the enemy has enough resources to play) and picks a randomized one.
			case "playCards":

				Vector2 playPos = Vector2.Zero;
				var failedAmount = 0;

				List<Vector2> positions = [GlobalPosition];

				foreach(Building building in WorldManager.buildingList)
				{
					if(building.owner == this)
					{
						positions.Add(building.GlobalPosition);
					}
				}

				foreach(Troop troop in WorldManager.troopList)
				{
					if(troop.owner == this)
					{
						positions.Add(troop.GlobalPosition);
					}
				}

				for(int i = 0; i < turnCardPlayAmount;)
				{
					var randomizedStartPos = positions[r.Next(0,positions.Count)];
					playPos = randomizedStartPos + new Vector2(r.Next(-1, 2) * WorldManager.tileSize, r.Next(-1, 2) * WorldManager.tileSize);

					Card cardToPlay = hand[r.Next(0, hand.Count)];

					if(cardToPlay == null)
					{
						return;
					}

					if(EnoughResources(cardToPlay))
					{
						if(cardToPlay.TryPlay(this, CardPlayController.instance, playPos))
						{
							stoneAmount -= cardToPlay.StoneCost;
							woodAmount -= cardToPlay.WoodCost;
							magicAmount -= cardToPlay.MagicCost;
							foodAmount -= cardToPlay.FoodCost;

							GD.Print("enemy stone : " + stoneAmount);
							GD.Print("enemy wood : " + woodAmount);
							GD.Print("enemy magic : " + magicAmount);
							GD.Print("enemy food : " + foodAmount);

							Compute.TimeAction(MainCamera.instance.SetTarget, i, playPos);
							hand.Remove(cardToPlay);
							i++;
						}  else if(failedAmount > 100)
						{
							i++;
						} else
						{
							failedAmount++;
						}
					} else
					{
						i++;
					}
				}

				Compute.TimeAction(IncrementCurrentAction, turnCardPlayAmount + 0.5f);

				Compute.TryStartTimedSingletonAction(DoCurrentAction, 2);

				break;
			case "moveTroops":
				var enemyTroopCount = 0;
				for(int i = 0; i < WorldManager.troopList.Count; i++)
				{
					enemyTroopCount++;
					Troop troop = WorldManager.troopList[i];
					troop.moveStartPos = troop.GlobalPosition;

					if(troop.owner == this && !troop.hasMoved)
					{
						var objective = troop.GetObjective(this); 
						GD.Print("Objective set to "+objective.Name);
						var direction = Compute.GetDirectionVector2I(troop.GlobalPosition, objective.GlobalPosition); 
						GD.Print("Direction to objective is "+direction);
						
						if(troop.CheckForCell(objective.GlobalPosition, troop.GlobalPosition))
						{
							if(troop.TryMoveTo(objective.GlobalPosition, troop.GlobalPosition)) troop.hasMoved = true;						
						}

						var viablePositions = troop.CalculateViablePositions();
						GD.Print("Viable index count: "+viablePositions.Count);

						
						foreach(Vector2 v in viablePositions)
						{
							if(!troop.hasMoved)
							{
								var viablePosDirection = Compute.GetDirectionVector2I(troop.GlobalPosition, v); 
								
								if((direction == viablePosDirection) || (direction.X == viablePosDirection.X && viablePosDirection.Y == 0) || (direction.Y == viablePosDirection.Y && viablePosDirection.Y == 0))
								{
									if(troop.CheckForCell(v, troop.GlobalPosition))
									{
										troop.moveQueue.Add(v);
										
										Compute.TimeAction(MainCamera.instance.SetTarget, i, troop.GlobalPosition);

										Compute.TimeAction(troop.TryMoveTo, i + 1, troop.moveQueue[0], troop.GlobalPosition);									
									}
														
								}
							}
							
						}
						
					}
				}

				Compute.TimeAction(MarkAsDone, enemyTroopCount + 2);
				break;
		}
	}

	public bool EnoughResources(Card card)
	{
		if(stoneAmount >= card.StoneCost && woodAmount >= card.WoodCost && magicAmount >= card.MagicCost && foodAmount >= card.FoodCost)
		{
			return true;
		} else
		{
			return false;
		}
		
	}

	public void MarkAsDone()
	{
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
