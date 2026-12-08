using Godot;
using Global;
using System;

[GlobalClass]

public partial class MineBuilding : Building
{
	[Export] int stoneAmount = 50;
	
	

	public override void OnTurnStart()
	{
		ResourceManager.Add(ResourceManager.ResourceType.Stone, stoneAmount);
	}

    public Sprite2D GetGraphics()
    {
        return null;
    }
}