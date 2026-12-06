using System.Collections.Generic;
using System.Dynamic;
using System.Runtime.InteropServices;
using Global;
using Godot;
using ProjectVilla.Cards;

namespace System.Calculations
{
	public static class Compute
	{
		private static bool isTimer;
		public static float Distance(Vector2 first, Vector2 second)
		{
			Vector2 third = second - first;
			return (float)Math.Sqrt(Math.Pow(third.X,2) + Math.Pow(third.Y,2));
		}

		public static Vector2I GetDirectionVector2I(Vector2 startPos, Vector2 endPos)
		{
			float xPos = 0;
			float yPos = 0;
			if(Math.Abs(endPos.X - startPos.X) > 1)
			{
				xPos = endPos.X - startPos.X;
			} 
			if(Math.Abs(endPos.Y - startPos.Y) > 1)
			{
				yPos = endPos.Y - startPos.Y;
			}
			return new Vector2I(Math.Sign(xPos),Math.Sign(yPos));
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

		public static bool TryStartTimedSingletonAction(Action act, float delay)
		{
			if (isTimer)
			{
				return false;
			}

			isTimer = true;

			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
				isTimer = false;
				if(act != null) act.Invoke();
			};

			return true;
		}

		public static void TimeAction(Action act, float delay)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
                act.Invoke();
            };
		}

		public static void TimeAction(Func<Card, bool> act, float delay, Card card)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
                act.Invoke(card);
            };
		}


		public static void TimeAction(Action<Vector2> act, float delay, Vector2 a)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
                act.Invoke(a);
            };
		}
		public static bool lastTimedActionSuccess = false;

		public static void TimeAction(Func<Vector2, Vector2, bool> act, float delay, Vector2 a, Vector2 b)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
                act.Invoke(a, b);
            };
		}

		public static void TimeAction(Func<Node2D, CardPlayController, Vector2, bool> act, float delay, Node2D a, CardPlayController b, Vector2 c)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(delay);
			timer.Timeout += () =>
			{
                act.Invoke(a, b, c);
            };
		}

		public static void WaitUntilAction(Action act, Func<bool> check, float checkInterval)
		{
			SceneTreeTimer timer = Interactor.Instance.GetTree().CreateTimer(checkInterval);
			timer.Timeout += () =>
			{
				if(check()) act.Invoke();
				else
				{
					WaitUntilAction(act, check, checkInterval);
				}
            };
		}
	}
}



