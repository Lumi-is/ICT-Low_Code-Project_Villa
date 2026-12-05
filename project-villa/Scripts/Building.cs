using Godot;
using Global;

public partial class Building : Placeable
{
	public override void _Ready()
	{
		OnBuild();
	}
	public virtual void OnBuild()
	{
		var nearestCell = WorldManager.GetNearestCell(GlobalPosition);
		WorldManager.buildingList.Add(this);
		WorldManager.placeableDict[nearestCell] = this;

		// Debug
		WorldManager.placeableDict.TryGetValue(nearestCell, out Placeable node);
		GD.Print(node.Name + " was built to position "+nearestCell);
	}


	public override void OnDestroy()
	{
		WorldManager.buildingList.Remove(this);
		WorldManager.placeableDict[WorldManager.GetNearestCell(GlobalPosition)] = null;
	}

	public virtual void OnTurnStart()
	{
		
	}
}
