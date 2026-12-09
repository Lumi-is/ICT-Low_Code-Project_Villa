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
		WorldManager.harvestableList.Remove(this);
		ResourceManager.Add(type, amount);
		base.OnDestroy();
	}

	public Sprite2D GetGraphics()
	{
		return graphics;
	}

	public void Highlight()
	{
		if(OptionsMenu.tutorialsOnOff && tutorialText != "")
		{
			Hud.instance.tutorialLabel.Text = tutorialText;
			Hud.instance.tutorialPanel.Show();
		}
	}

	public void Reset()
	{
		Hud.instance.tutorialLabel.Text = "";
		Hud.instance.tutorialPanel.Hide();
	}

	public void OnClickEvent()
	{
		
	}
}
