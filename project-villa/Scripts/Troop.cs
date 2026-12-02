using System;
using Godot;
using Global;

public partial class Troop : Node2D, IClickable, IDraggable
{
	[Export] public bool isPlayerControlled = true;
	[Export] public string troopType;
	[Export] public Sprite2D graphics;

	public bool[][] viableLocations = new bool[5][];
	private Vector2? dragStartLocation = null;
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
	}

	public void Drag(Vector2 mousePos)
	{
		if(!isPlayerControlled) return;

		if(dragStartLocation == null)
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
		if(!isPlayerControlled) return;

		if(CheckForCell(GetGlobalMousePosition(), (Vector2)dragStartLocation) && !hasMoved)
		{
			// Make cards for creating troops, make troops add themselves to grid 
			var startPos = (Vector2)dragStartLocation;
			var nearestCellToStart = WorldManager.GetNearestCell(startPos);
			var releasePos = GetGlobalMousePosition();
			var nearestCellToRelease = WorldManager.GetNearestCell(releasePos);

			WorldManager.troopDict[nearestCellToStart] = null;
			WorldManager.troopDict[nearestCellToRelease] = this;
			Tile currentTile = WorldManager.GetTileAtWorldPosition(releasePos);
			Reparent(currentTile);
			GlobalPosition = currentTile.GlobalPosition; 

			hasMoved = true;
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
		}
		
		dragStartLocation = null;
	}

	private bool CheckForCell(Vector2 releasePos, Vector2 startPos)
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
			if(!troop.isPlayerControlled)
			{
				Hud.instance.ShowMessage("Enemy troop was destroyed.");
				troop.Destruct(); 
				return true;
			} else
			{
				return false;
			}
			
		} else if (WorldManager.GetCellContentsType(releasePos) == typeof(Harvestable))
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
}

