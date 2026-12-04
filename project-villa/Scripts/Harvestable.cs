using Global;
using Godot;

[GlobalClass]
public partial class Harvestable : Placeable, IClickable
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
		WorldManager.placeableDict[WorldManager.GetNearestCell(GlobalPosition)] = this;
	}

	public override void OnDestroy()
	{
		ResourceManager.Add(type, amount);
		base.OnDestroy();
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
