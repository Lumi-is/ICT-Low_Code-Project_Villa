using Godot;
using Global;
using System;

[GlobalClass]

public partial class MagicBuilding : Building
{
	[Export] int magicAmount = 50;

	public override void OnTurnStart()
	{
		ResourceManager.Add(ResourceManager.ResourceType.Magic, magicAmount);
		Hud.instance?.UpdateResourcesUI();
	}

    public Sprite2D GetGraphics()
    {
        return null;
    }
}