using Godot;
using Global;

public partial class Building : Node2D
{
	public Node2D owner;
	public override void _Ready()
	{
		OnBuild();
	}
	public virtual void OnBuild()
	{
		var nearestCell = WorldManager.GetNearestCell(GlobalPosition);
		WorldManager.buildingList.Add(this);
		WorldManager.buildingDict[nearestCell] = this;

		// Debug
		WorldManager.buildingDict.TryGetValue(nearestCell, out Building building);
		GD.Print(building.Name + " was built to position "+nearestCell);
	}

	public virtual void Destruct()
	{
		OnDestroy();
		QueueFree();
	}

	public virtual void OnDestroy()
	{
		WorldManager.buildingList.Remove(this);
		WorldManager.buildingDict[WorldManager.GetNearestCell(GlobalPosition)] = null;
	}

	public virtual void OnTurnStart()
	{
		
	}
}
