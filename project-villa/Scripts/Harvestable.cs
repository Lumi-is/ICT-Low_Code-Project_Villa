using Global;
using Godot;

[GlobalClass]
public partial class Harvestable : Node2D, IClickable
{
	[Export] Sprite2D graphics;
	[Export] public ResourceManager.ResourceType type;
	[Export] public int amount;

	float woodLoot;
	float stoneLoot;
	float magicLoot;
	float foodLoot;

    public override void _Ready()
    {
        OnSpawn();
    }
	
	private void OnSpawn()
	{
		WorldManager.harvestableList.Add(this);
		WorldManager.harvestableDict[WorldManager.GetNearestCell(GlobalPosition)] = this;
	}

	public void Destruct()
	{
		OnDestroy();
		QueueFree();
	}

	private void OnDestroy()
	{
		WorldManager.harvestableDict.Remove(WorldManager.GetNearestCell(GlobalPosition));
		ResourceManager.Add(type, amount);
	}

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
