using Godot;
using Global;
using System;

public partial class Building : Node2D
{
	public virtual void OnBuild()
	{
		var nearestCell = WorldManager.GetNearestCell(GlobalPosition);
		WorldManager.buildingList.Add(this);
		WorldManager.buildingDict[nearestCell] = this;

		// Debug
		WorldManager.buildingDict.TryGetValue(nearestCell, out Building building);
		GD.Print(building.Name + " was built to position "+nearestCell);
	}

	public void Destruct()
	{
		OnDestroy();
		QueueFree();
	}

	public virtual void OnDestroy()
	{
		WorldManager.buildingList.Remove(this);
	}

	public virtual void OnTurnStart()
	{
		
	}
}
