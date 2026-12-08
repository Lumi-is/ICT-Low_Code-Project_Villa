using Godot;
using Global;
using System;

[GlobalClass]

public partial class FarmBuilding : Building
{
	[Export] int foodAmount = 50;

	public override void OnTurnStart()
	{
		ResourceManager.Add(ResourceManager.ResourceType.Food, foodAmount);
		Hud.instance?.UpdateResourcesUI();
	}

    public Sprite2D GetGraphics()
    {
        return null;
    }
}