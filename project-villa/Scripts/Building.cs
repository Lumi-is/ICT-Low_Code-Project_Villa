using Godot;
using Global;

public partial class Building : Placeable, IClickable
{
	[Export] public Sprite2D graphics;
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

    Sprite2D IClickable.GetGraphics()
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
		//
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
