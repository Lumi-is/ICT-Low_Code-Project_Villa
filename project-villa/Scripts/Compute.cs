using System.Collections.Generic;
using System.Runtime.InteropServices;
using Global;
using Godot;

namespace System.Calculations
{
	public static class Compute
	{
		public static float Distance(Vector2 first, Vector2 second)
		{
			Vector2 third = second - first;
			return (float)Math.Sqrt(Math.Pow(third.X,2) + Math.Pow(third.Y,2));
		}

		public static Vector2I GetDirectionVector2I(Vector2 startPos, Vector2 endPos)
		{
			return new Vector2I(Math.Sign(endPos.X - startPos.X),Math.Sign(endPos.Y - startPos.Y));
		}

		public static List<Troop> SortList(Vector2 pos, List<Troop> troopList)
		{
			for (int i = 0; i < troopList.Count - 1;)
			{
				var current = troopList[i];
				var next = troopList[i + 1];

				if (Distance(next.GlobalPosition, pos) > Distance(current.GlobalPosition, pos))
				{
					(troopList[i + 1], troopList[i]) = (troopList[i], troopList[i + 1]);
				}
				else
				{
					i++;
				}
			}

			return troopList;
		}

		public static List<Building> SortList(Vector2 pos, List<Building> buildingList)
		{
			for (int i = 0; i < buildingList.Count - 1;)
			{
				var current = buildingList[i];
				var next = buildingList[i + 1];

				if (Distance(next.GlobalPosition, pos) > Distance(current.GlobalPosition, pos))
				{
					(buildingList[i + 1], buildingList[i]) = (buildingList[i], buildingList[i + 1]);
				}
				else
				{
					i++;
				}
			}

			return buildingList;
		}

		public static List<Harvestable> SortList(Vector2 pos, List<Harvestable> harvestableList)
		{
			for (int i = 0; i < harvestableList.Count - 1;)
			{
				var current = harvestableList[i];
				var next = harvestableList[i + 1];

				if (Distance(next.GlobalPosition, pos) > Distance(current.GlobalPosition, pos))
				{
					(harvestableList[i + 1], harvestableList[i]) = (harvestableList[i], harvestableList[i + 1]);
				}
				else
				{
					i++;
				}
			}

			return harvestableList;
		}
	}
}

