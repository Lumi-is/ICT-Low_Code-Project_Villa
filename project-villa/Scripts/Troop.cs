using System;
using Godot;
using Global;
using System.Collections.Generic;
using System.Calculations;

public partial class Troop : Node2D, IClickable, IDraggable
{
	[Export] public Node2D owner;
	[Export] public string troopType;
	[Export] public Sprite2D graphics;

	public bool[][] viableLocations = new bool[5][];
	public Vector2 dragStartLocation = Vector2.Zero;
	const bool startPos = false;

	public bool hasMoved;


	public void OnSpawn()
	{
		var nearestCell = WorldManager.GetNearestCell(GlobalPosition);
		WorldManager.troopList.Add(this);
		WorldManager.troopDict[nearestCell] = this;

		// Debug
		GD.Print(WorldManager.troopDict[nearestCell].Name + " was spawned to position "+nearestCell);
	}

	private void OnDestroy()
	{
		WorldManager.troopList.Remove(this);
		WorldManager.troopDict[WorldManager.GetNearestCell(GlobalPosition)] = null;
	}

	public void OnClickEvent()
	{
		
	}

	public Sprite2D GetGraphics()
	{
		return graphics;
	}

	public void Highlight()
	{
		
	}

	public void Reset()
	{
		
	}
	public override void _Ready()
	{	
		OnSpawn();

		if (troopType == "rook")
		{
			// Moves like a rook from chess
			bool[] row0 = {false, false, true, false, false};
			bool[] row1 = {false, false, true, false, false};
			bool[] row2 = {true, true, startPos, true, true};
			bool[] row3 = {false, false, true, false, false};
			bool[] row4 = {false, false, true, false, false};
			viableLocations[0] = row0;
			viableLocations[1] = row1;
			viableLocations[2] = row2;
			viableLocations[3] = row3;
			viableLocations[4] = row4;
		} else if(troopType == "bishop")
		{
			// Moves like a bishop from chess
			bool[] row0 = {true, false, false, false, true};
			bool[] row1 = {false, true, false, true, false};
			bool[] row2 = {false, false, startPos, false, false};
			bool[] row3 = {false, true, false, true, false};
			bool[] row4 = {true, false, false, false, true};
			viableLocations[0] = row0;
			viableLocations[1] = row1;
			viableLocations[2] = row2;
			viableLocations[3] = row3;
			viableLocations[4] = row4;
		}

		CalculateViablePositions();
	}

	public List<Vector2I> viableIndexes = new();

	public void CalculateViablePositions()
	{
		for(int y = 0; y < viableLocations.Length; y++)
		{
			for(int x = 0; x < viableLocations[y].Length; x++)
			{
				if(viableLocations[y][x])
				{
					viableIndexes.Add(new Vector2I(x, y));
				}
			} 
		}
	}

	public void Drag(Vector2 mousePos)
	{
		if(owner != TownCentreBuilding.instance) return;

		if(dragStartLocation == Vector2.Zero)
		{
			dragStartLocation = GlobalPosition;
		}
		GlobalPosition = mousePos;
	}

	public void Destruct()
	{
		OnDestroy();
		GD.Print(Name + " is about to get destroyed.");
		QueueFree();
		GD.Print("Poof!");
	}

	// Should be able to move only X amount of tiles. How to do?
	public void Release()
	{
		if(owner != TownCentreBuilding.instance) return;

		TryMoveTo(GetGlobalMousePosition(), (Vector2)dragStartLocation, "instant");
		
		dragStartLocation = Vector2.Zero;
	}

	public Node2D GetObjective(Enemy enemy)
	{
		Node2D objective = new();
		Random r = new();

		List<Troop> playerTroopList = new();
		foreach(Troop t in WorldManager.troopList)
		{
			if(t.owner == TownCentreBuilding.instance)
			{
				playerTroopList.Add(t);
			}
		}

		List<Building> playerBuildingList = new();
		foreach(Building b in WorldManager.buildingList)
		{
			if(b.owner == TownCentreBuilding.instance)
			{
				playerBuildingList.Add(b);
			}
		}

		var nearestTroop = Compute.SortList(GlobalPosition, WorldManager.troopList)[0];
		var nearestBuilding = Compute.SortList(GlobalPosition, WorldManager.buildingList)[0];
		var nearestHarvestable = Compute.SortList(GlobalPosition, WorldManager.buildingList)[0];

		if(WorldManager.GetNearestCell(TownCentreBuilding.instance.GlobalPosition) - WorldManager.GetNearestCell(GlobalPosition) < enemy.townCentreSearchRange) objective = TownCentreBuilding.instance;
		else if(WorldManager.GetNearestCell(nearestTroop.Position)-WorldManager.GetNearestCell(GlobalPosition) < enemy.troopSearchRange) objective = nearestTroop;
		else if(WorldManager.GetNearestCell(nearestBuilding.Position)-WorldManager.GetNearestCell(GlobalPosition) < enemy.buildingSearchRange) objective = nearestBuilding;
		else if(WorldManager.GetNearestCell(nearestBuilding.Position)-WorldManager.GetNearestCell(GlobalPosition) < enemy.harvestableSearchRange) objective = nearestHarvestable;
		else objective.GlobalPosition = GlobalPosition + new Vector2(WorldManager.tileSize * r.Next(-1, 2)*3, WorldManager.tileSize * r.Next(-1, 2)*3);

		return objective;
	}

	// Movement types: "instant", "lerp"
	public bool TryMoveTo(Vector2 releasePos, Vector2 startPos, string MovementType)
	{
		if(CheckForCell(releasePos, startPos) && !hasMoved)
		{
			// Make cards for creating troops, make troops add themselves to grid 
			var nearestCellToStart = WorldManager.GetNearestCell(startPos);
			var nearestCellToRelease = WorldManager.GetNearestCell(releasePos);

			WorldManager.troopDict[nearestCellToStart] = null;
			WorldManager.troopDict[nearestCellToRelease] = this;
			Tile currentTile = WorldManager.GetTileAtWorldPosition(releasePos);
			Reparent(currentTile);

			if(MovementType == "instant")
			{
				GlobalPosition = currentTile.GlobalPosition; 
				MarkMovementAsDone();
			} 

			if(MovementType == "lerp")
			{
				GlobalPosition = GlobalPosition.Lerp(releasePos, 0.5f);
				if(currentTile.Position == GlobalPosition) MarkMovementAsDone();
			}

			
			return true;
		} else 
		{
			if(hasMoved)
			{
				Hud.instance.ShowMessage("You have already moved this troop on this turn!");
			} else
			{
				Hud.instance.ShowMessage("Unable to move this troop to that position.");
			}
			GlobalPosition = (Vector2)dragStartLocation;
			return false;
		}
	}

	public bool CheckForCell(Vector2 releasePos, Vector2 startPos)
	{
		var nearestCellToRelease = WorldManager.GetNearestCell(releasePos);
		var nearestCellToStart = WorldManager.GetNearestCell(startPos);
		var cellOffset = nearestCellToRelease-nearestCellToStart;

		// Check for whether or not player is trying to move the troop too far away from original position
		if(2 + cellOffset[0] >= viableLocations.Length || 2 + cellOffset[1] >= viableLocations.Length || 2 - cellOffset[0] < 0 || 2 - cellOffset[1] < 0) return false;

		Type cellContents = WorldManager.GetCellContentsType(releasePos);

		if(viableLocations[2 + cellOffset[1]][2 + cellOffset[0]] && cellContents == null)
		{
			return true;
		} else if(WorldManager.GetCellContentsType(releasePos) == typeof(Troop))
		{ 
			WorldManager.troopDict.TryGetValue(nearestCellToRelease, out Troop troop);
			if(troop.owner != owner)
			{
				//Hud.instance.ShowMessage("Enemy troop was destroyed.");
				troop.Destruct(); 
				return true;
			} else
			{
				return false;
			}
			
		} else if (WorldManager.GetCellContentsType(releasePos) == typeof(Building))
		{
			WorldManager.buildingDict.TryGetValue(nearestCellToRelease, out Building structure);
			if(structure.owner != owner)
			{
				//Hud.instance.ShowMessage("Enemy building was destroyed.");
				structure.Destruct(); 
				return true;
			} else
			{
				//Hud.instance.ShowMessage("Unable to destroy own building.");
				return false;
			}
		}
		else if (WorldManager.GetCellContentsType(releasePos) == typeof(Harvestable))
		{
			WorldManager.harvestableDict.TryGetValue(nearestCellToRelease, out Harvestable harvestable);
			
			harvestable.Destruct(); 
			Hud.instance.ShowMessage("Resources harvested.");
			
			return true;
		} 
		else 
		{
			return false;
		}
	}

	public void MarkMovementAsDone()
	{
		dragStartLocation = Vector2.Zero;
		hasMoved = true;
	}
}

