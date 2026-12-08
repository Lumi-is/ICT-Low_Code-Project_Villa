using System;
using System.Calculations;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Godot;

namespace Global
{
	static class WorldManager
	{
		public static float maxPlaceableDistance = 576;
		public static float tileSize = 128;

		public static Tile highlightedTile; 
		// Change these to be dictionaries or lists later
		//public static Building[,] buildingGrid = new Building[512,512];
		//public static Troop[,] troopGrid = new Troop[512,512];

		public static List<Building> buildingList = [];
		public static List<Troop> troopList = [];
		public static List<Harvestable> harvestableList = [];

		public static Dictionary<Vector2I, Placeable> placeableDict = new();

		public static Dictionary<Vector2I, Tile> tileDict = new();
		//public static Dictionary<Vector2I, Troop> troopDict = new();
		//public static Dictionary<Vector2I, Building> buildingDict = new();
		//public static Dictionary<Vector2I, Harvestable> harvestableDict = new();

		public static Vector2I GetNearestCell(Vector2 position)
		{
            var cellPos = CalculateSnapPos(position);

			Vector2I nearestCell = new Vector2I((int)((cellPos.X - tileSize/2) / tileSize), (int)((cellPos.Y - tileSize/2) / tileSize)); 

			return nearestCell;
		}

		public static Vector2I GetDistanceAsCellAmount(Vector2I cellA, Vector2I CellB)
		{
			Vector2I distance;

			distance.X = Math.Abs(cellA.X-CellB.X);
			distance.Y = Math.Abs(cellA.Y - CellB.Y);

			return distance;
		}

		public static Vector2 CalculateSnapPos(Vector2 position)
		{
			var xPosition = position.X;
			var yPosition = position.Y;
	
            Vector2 cellPos = new();

			var xSign = Math.Sign(xPosition);
			var ySign = Math.Sign(yPosition);

			// X
			// Calculating how far the object is from the nearest cell
            float xOffset = xPosition % tileSize;

			// Calculating how many jumps from origo the nearest cell is
            float xJumpCount = (xPosition - xOffset) / tileSize;

			// Calculating what the desired position of the object should be when adjusted to the grid
            cellPos.X = xJumpCount * tileSize + (xSign * (tileSize/2));


			// Y
			// Calculating how far the object is from the nearest cell
            float yOffset = yPosition % tileSize;

			// Calculating how many jumps from origo the nearest cell is
            float yJumpCount = (yPosition - yOffset) / tileSize;

			// Calculating what the desired position of the object should be when adjusted to the grid
            cellPos.Y = yJumpCount * tileSize + (ySign * (tileSize/2));

			return cellPos;
		}

		public static void Reset()
		{
			highlightedTile = null;
			tileDict.Clear();
			placeableDict.Clear();
		}

		public static void Register(Node2D obj)
		{
			Vector2I index = GetNearestCell(obj.GlobalPosition);

			if(obj is Tile)
			{
				tileDict[index] = (Tile)obj;
			} else if(obj is Harvestable)
			{
				placeableDict[index] = (Harvestable)obj;
			}
		}

		public static Tile GetTileAtWorldPosition(Vector2 worldPosition)
		{
			Vector2I index = GetNearestCell(worldPosition);
			tileDict.TryGetValue(index, out Tile tile);
			return tile;
		}

		public static bool IsTileFree(Tile tile)
		{
			if (tile == null || !tile.walkable || !tile.ground)
			{
				return false;
			}

			Vector2I index = GetNearestCell(tile.GlobalPosition);
			placeableDict.TryGetValue(index, out Placeable node);
			return node == null;
		}

		public static void MoveOwner(Node2D someSnappable, Vector2 snapPos)
		{
			Node2D snappable;
			// Iterate upon this later
			if(someSnappable.GetOwner<Node2D>() != null)
			{
				snappable = someSnappable.GetOwner<Node2D>();
			} else
			{
				snappable = someSnappable;
			}
			
			snappable.Position	= snapPos;
		}


		public static bool InstantiateObject(Node2D owner, Vector2 pos, string path, Tile targetTile)
		{
			var processedTroopList = new List<Troop>();
			var processedBuildingList = new List<Building>();

			
			foreach (Troop troop in troopList)
			{
				if(troop.owner == owner)
				{
					GD.Print("Owner: "+owner.Name + (troop.owner == owner));
					GD.Print("Building list owner: "+troop.owner.Name);
					processedTroopList.Add(troop);
				}
				
			}

			foreach (Building building in buildingList)
			{
				if(building.owner.Name == owner.Name)
				{
					GD.Print("Owner: "+owner.Name + (building.owner == owner));
					GD.Print("Building list owner: "+building.owner.Name);
					processedBuildingList.Add(building);
				} 
			}
			
			GD.Print("Processed building list count: " + processedBuildingList.Count);
			
			// If object would be too far from an existing troop, it can't be instantiated
			var t = GetNearestTroopOrNull(targetTile.GlobalPosition, processedTroopList);
			var b = GetNearestBuildingOrNull(targetTile.GlobalPosition, processedBuildingList);

			
			if(t == null && b == null)
			{
				return false;
			} 
			else if(t == null && b != null)
			{
				if(Compute.Distance(targetTile.GlobalPosition, b.GlobalPosition) > maxPlaceableDistance) return false;
			} 
			else if(t != null && b == null)
			{
				if(Compute.Distance(targetTile.GlobalPosition, t.GlobalPosition) > maxPlaceableDistance) return false;
			} 
			else if(Compute.Distance(targetTile.GlobalPosition, t.GlobalPosition) > maxPlaceableDistance && Compute.Distance(targetTile.GlobalPosition, b.GlobalPosition) > maxPlaceableDistance)
			{
				return false;
			} 

			if (targetTile == null)	return false;
			

			PackedScene scene = ResourceLoader.Load<PackedScene>(path);

			if (scene == null)
			{
				return false;
			}

			Node2D instantiable = (Node2D)scene.Instantiate();

			if(TryPlace(instantiable, targetTile.GlobalPosition))
			{
				targetTile.AddChild(instantiable);
				
				instantiable.GlobalPosition = targetTile.GlobalPosition;

				if(instantiable is Building)
				{
					Building building = (Building)instantiable;
					building.owner = owner;
				} else if(instantiable is Troop)
				{
					Troop troop = (Troop)instantiable;
					troop.owner = owner;
				}
				return true;
			} else
			{
				return false;
			}
		}

		public static bool TryPlace(Node2D placeable, Vector2 pos)
		{
			Vector2I gridIndex = GetNearestCell(pos);
			placeableDict.TryGetValue(gridIndex, out Placeable node);	

			if(node == null && placeable is Building)
			{
				placeableDict[gridIndex] = (Building)placeable;
				return true;
			} else if (node == null && placeable is Troop)
			{
				placeableDict[gridIndex] = (Troop)placeable;			
				return true;
			}
			else
			{
				return false;
			}
		}

		public static Node2D GetCellContents(Vector2 pos)
		{
			var nearestCell = GetNearestCell(pos);

			placeableDict.TryGetValue(nearestCell, out Placeable n);

			return n;
		}

		public static Type GetCellContentsType(Vector2 pos)
		{
			var nearestCell = GetNearestCell(pos);

			placeableDict.TryGetValue(nearestCell, out Placeable n);

			if(n is Building)
			{
				return typeof(Building);
			} 
			else if(n is Troop)
			{
				return typeof(Troop);
			} 
			else if(n is Harvestable)
			{
				return typeof(Harvestable);
			} 
			else
			{
				return null;
			}
		}

		public static Troop GetNearestTroopOrNull(Vector2 pos, List<Troop> nodes)
		{
			if(nodes.Count == 1) return nodes[0];

			for (int i = 0; i < nodes.Count - 1;)
			{
				Troop current = nodes[i];
				Troop next = nodes[i + 1];

				if (Compute.Distance(pos, next.GlobalPosition) < Compute.Distance(pos, current.GlobalPosition))
				{
					(nodes[i + 1], nodes[i]) = (nodes[i], nodes[i + 1]);
				}
				else
				{
					i++;
				}
			}

			if(nodes.Count > 0)
			{
				return nodes[0];
			} else
			{
				return null;
			}
		}

		
		public static Building GetNearestBuildingOrNull(Vector2 pos, List<Building> nodes)
		{
			if(nodes.Count == 1) return nodes[0];

			for (int i = 0; i < nodes.Count - 1;)
			{
				Building current = nodes[i];
				Building next = nodes[i + 1];

				if (Compute.Distance(pos, next.GlobalPosition) < Compute.Distance(pos, current.GlobalPosition))
				{
					(nodes[i + 1], nodes[i]) = (nodes[i], nodes[i + 1]);
				}
				else
				{
					i++;
				}
			}

			if(nodes.Count > 0)
			{
				return nodes[0];
			} else
			{
				return null;
			}
		}

		/*
		private static Vector2I GetGridIndex(Vector2 worldPosition)
		{
			Vector2 cell = new(GetNearestCell(worldPosition)[0],GetNearestCell(worldPosition)[1]);
			return new Vector2I(Mathf.RoundToInt(cell.X) + 256, Mathf.RoundToInt(cell.Y) + 256);
		}*/

		/*
		private static bool IsValidIndex(Vector2I index)
		{
			return index.X >= 0 && index.X < buildingGrid.GetLength(0)
				&& index.Y >= 0 && index.Y < buildingGrid.GetLength(1);
		}*/
	}
}