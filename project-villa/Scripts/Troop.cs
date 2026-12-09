using System;
using Godot;
using Global;
using System.Collections.Generic;
using System.Calculations;
using System.Net.Http.Headers;

public partial class Troop : Placeable, IClickable, IDraggable
{
	[Export] public string troopType;
	[Export] public Sprite2D graphics;
	[Export] public bool canFly;

	public bool[][] viableLocations = new bool[5][];
	public Vector2 moveStartPos = Vector2.Zero;
	const bool startPos = false;

	public bool hasMoved;
	public List<Vector2> moveQueue = new();

	private Vector2I faceDirection = new();
	private Vector2 fullFaceDirection = new();

	private Dictionary<Vector2I, Texture2D> faceDict = new();
	[Export] public bool canTurn;

	[Export] public Texture2D[] textures;

	public void OnSpawn()
	{
		var nearestCell = WorldManager.GetNearestCell(GlobalPosition);
		WorldManager.troopList.Add(this);
		WorldManager.placeableDict[nearestCell] = this;

		// Debug
		//GD.Print(WorldManager.placeableDict[nearestCell].Name + " was spawned to position "+nearestCell);
	}

    public override void Destruct()
    {
		WorldManager.troopList.Remove(this);
        OnDestroy();
		QueueFree();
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
		if(OptionsMenu.tutorialsOnOff && tutorialText != "")
		{
			Hud.instance.tutorialLabel.Text = tutorialText;
			Hud.instance.tutorialPanel.Show();
		}
	}

	public void Reset()
	{
		Hud.instance.tutorialLabel.Text = "";
		Hud.instance.tutorialPanel.Hide();
	}
	public override void _Ready()
	{	
		OnSpawn();

		if (troopType == "rook")
		{
			if(canTurn)
			{
				faceDict.Add(new(1,0),textures[0]);
				faceDict.Add(new(0,1),textures[1]);
				faceDict.Add(new(-1,0),textures[2]);
				faceDict.Add(new(0,-1),textures[3]);
			}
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
			if(canTurn)
			{
				faceDict.Add(new(1,-1),textures[0]);
				faceDict.Add(new(1,1),textures[1]);
				faceDict.Add(new(-1,1),textures[2]);
				faceDict.Add(new(-1,-1),textures[3]);
			}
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

		CalculateViableIndexes();
	}

	public List<Vector2I> viableIndexes = new();

	public void CalculateViableIndexes()
	{
		for(int y = 0; y < viableLocations.Length; y++)
		{
			for(int x = 0; x < viableLocations[y].Length; x++)
			{
				if(viableLocations[y][x])
				{
					viableIndexes.Add(new Vector2I(2-x, 2-y));
				}
			} 
		}
	}

	public List<Vector2> CalculateViablePositions()
	{
		List<Vector2> list = new();
		foreach(Vector2I v in viableIndexes)
		{
			list.Add(GlobalPosition + new Vector2(v.X * WorldManager.tileSize, v.Y * WorldManager.tileSize));
		}
		return list;
	}


	public void Drag(Vector2 mousePos)
	{
		if(owner != TownCentreBuilding.instance) return;

		if(moveStartPos == Vector2.Zero)
		{
			moveStartPos = GlobalPosition;
		}

		if(canTurn)
		{
			if(troopType == "bishop")
			{
				faceDirection = new Vector2I(Math.Sign(GlobalPosition.X - moveStartPos.X), Math.Sign(GlobalPosition.Y - moveStartPos.Y));
				faceDict.TryGetValue(faceDirection, out Texture2D texture);
				graphics.Texture = texture;
			} else if(troopType == "rook")
			{
				fullFaceDirection = GlobalPosition - moveStartPos;

				if(Math.Abs(fullFaceDirection.X) > Math.Abs(fullFaceDirection.Y))
				{
					if(Math.Sign(fullFaceDirection.X) == 1)
					{
						faceDict.TryGetValue(new(1,0), out Texture2D texture);
						graphics.Texture = texture;
					} else if(Math.Sign(fullFaceDirection.X) == -1)
					{
						faceDict.TryGetValue(new(-1,0), out Texture2D texture);
						graphics.Texture = texture;
					}
				} else
				{
					if(Math.Sign(fullFaceDirection.Y) == 1)
					{
						faceDict.TryGetValue(new(0,1), out Texture2D texture);
						graphics.Texture = texture;
					} else if(Math.Sign(fullFaceDirection.Y) == -1)
					{
						faceDict.TryGetValue(new(0,-1), out Texture2D texture);
						graphics.Texture = texture;
					}
				}
				
			}
			
		}


		GlobalPosition = mousePos;
	}

	// Should be able to move only X amount of tiles. How to do?
	public void Release()
	{
		if(owner != TownCentreBuilding.instance) return;

		TryMoveTo(GetGlobalMousePosition(), moveStartPos);
		
		moveStartPos = Vector2.Zero;
	}

	public Placeable GetObjective(Enemy owner)
	{
		Placeable objective = new();
		Random r = new();

		List<Troop> playerTroopList = [];
		foreach(Troop t in WorldManager.troopList)
		{
			if(t.owner == TownCentreBuilding.instance)
			{
				playerTroopList.Add(t);
			}
		}

		List<Building> playerBuildingList = [];
		foreach(Building b in WorldManager.buildingList)
		{
			if(b.owner == TownCentreBuilding.instance)
			{
				playerBuildingList.Add(b);
			}
		}

		TownCentreBuilding townCentreBuilding = TownCentreBuilding.instance;

		Troop nearestTroop = null;
		if(playerTroopList.Count > 0)
		{
			nearestTroop = Compute.SortList(GlobalPosition, playerTroopList)[0];
		}
	
		Building nearestBuilding = null;
		if(playerBuildingList.Count > 0)
		{
			nearestBuilding = Compute.SortList(GlobalPosition, playerBuildingList)[0];
		}

		Harvestable nearestHarvestable = null;
		if(WorldManager.harvestableList.Count > 0)
		{
			nearestHarvestable = Compute.SortList(GlobalPosition, WorldManager.harvestableList)[0];
		}

		// Check each possible objective with priority ranging
		// Highest: player town centre
		// High: player troops
		// Medium: player buildings
		// Low: harvestables
		if(WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(townCentreBuilding.GlobalPosition), WorldManager.GetNearestCell(GlobalPosition)).X < owner.townCentreSearchRange.X && WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(townCentreBuilding.GlobalPosition), WorldManager.GetNearestCell(GlobalPosition)).Y < owner.townCentreSearchRange.Y)
		{
			return TownCentreBuilding.instance;
		} 

		if(nearestTroop != null)
		{
			if(WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestTroop.Position),WorldManager.GetNearestCell(GlobalPosition)).X < owner.troopSearchRange.X && WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestTroop.Position),WorldManager.GetNearestCell(GlobalPosition)).Y < owner.troopSearchRange.Y && nearestTroop.owner != owner) 
			{
				return nearestTroop;
			}
		}

		if(nearestBuilding != null)
		{
			if(WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestBuilding.Position),WorldManager.GetNearestCell(GlobalPosition)).X < owner.buildingSearchRange.X && WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestBuilding.Position),WorldManager.GetNearestCell(GlobalPosition)).Y < owner.buildingSearchRange.Y && nearestBuilding.owner != owner)
			{
				return nearestBuilding;
			} 
		}

		if(nearestHarvestable != null && troopType != "bishop")
		{
			if(WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestHarvestable.Position),WorldManager.GetNearestCell(GlobalPosition)).X < owner.harvestableSearchRange.X && WorldManager.GetDistanceAsCellAmount(WorldManager.GetNearestCell(nearestHarvestable.Position),WorldManager.GetNearestCell(GlobalPosition)).Y < owner.harvestableSearchRange.Y) 
			{
				return nearestHarvestable;
			}
		}

		//Else		
		objective.GlobalPosition = GlobalPosition + new Vector2(WorldManager.tileSize * r.Next(-1, 2)*3, WorldManager.tileSize * r.Next(1, 3)*3);
		return objective;
	}

	// Movement types: "instant"
	public bool TryMoveTo(Vector2 releasePos, Vector2 startPos)
	{
		if(CheckForCell(releasePos, startPos) && !hasMoved)
		{
			Tile currentTile = WorldManager.GetTileAtWorldPosition(releasePos);
			//GD.Print(currentTile.Name);

			// Make cards for creating troops, make troops add themselves to grid 
			var nearestCellToStart = WorldManager.GetNearestCell(startPos);
			var nearestCellToRelease = WorldManager.GetNearestCell(releasePos);

			// Destroy existing placeable from release position
			WorldManager.placeableDict.TryGetValue(nearestCellToRelease, out Placeable node);
			if(node != null)
			{
				WorldManager.placeableDict[nearestCellToRelease].Destruct();
			} 

			// Replace the destroyed placeable with this one
			WorldManager.placeableDict[nearestCellToRelease] = this;

			// Set the original position where this placeable was to be null instead
			WorldManager.placeableDict[nearestCellToStart] = null;
			
			// Reparent this placeable to the new tile where it resides in
			
			Reparent(currentTile);

			
			GlobalPosition = currentTile.GlobalPosition; 
			MarkMovementAsDone();
						
			return true;

		} else 
		{
			if(hasMoved && owner == TownCentreBuilding.instance)
			{
				GlobalPosition = moveStartPos;
				Hud.instance.ShowMessage("You have already moved this troop on this turn!");
			} else if(owner == TownCentreBuilding.instance)
			{
				GlobalPosition = moveStartPos;
				Hud.instance.ShowMessage("Unable to move this troop to that position.");
			}
			
			return false;
		}
	}

	public bool CheckForCell(Vector2 releasePos, Vector2 startPos)
	{
		Tile currentTile = WorldManager.GetTileAtWorldPosition(releasePos);
		//GD.Print(currentTile.Name);

		if(!currentTile.walkable && !canFly) return false;
		
		var nearestCellToRelease = WorldManager.GetNearestCell(releasePos);
		var nearestCellToStart = WorldManager.GetNearestCell(startPos);
		var cellOffset = nearestCellToRelease-nearestCellToStart;
		Type cellContents = WorldManager.GetCellContentsType(releasePos);

		foreach(Vector2I v in viableIndexes)
		{
			if(cellOffset == v)
			{
				if(cellContents == null)
				{
					return true;
				} else if(WorldManager.placeableDict.TryGetValue(nearestCellToRelease, out Placeable node))
				{ 
					if(node.owner != owner)
					{
						return true;
					}
				} 
			}
		}
		return false;	
	}

	public void MarkMovementAsDone()
	{
		moveQueue.Clear();
		moveStartPos = Vector2.Zero;
		hasMoved = true;
	}
}

