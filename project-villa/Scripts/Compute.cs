using System.Collections.Generic;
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
	}
}

