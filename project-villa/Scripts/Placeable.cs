using Global;
using Godot;
using System;

public partial class Placeable : Node2D
{
	[Export] public Node2D owner;

	[Export] public string tutorialText;

	public virtual void Destruct()
	{
		OnDestroy();
		QueueFree();
	}

	public virtual void OnDestroy()
	{
		WorldManager.placeableDict[WorldManager.GetNearestCell(GlobalPosition)] = null;
	}
}
