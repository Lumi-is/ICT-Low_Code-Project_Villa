using Godot;
using System;
using System.Threading;

public partial class Harvestable : Node2D, IClickable
{
	[Export] Sprite2D graphics;
	string type;

	float woodLoot;
	float stoneLoot;
	float magicLoot;
	float foodLoot;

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

	public void OnClickEvent()
	{
		
	}
}
