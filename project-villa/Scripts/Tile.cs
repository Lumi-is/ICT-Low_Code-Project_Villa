using Godot;
using Global;

[GlobalClass]
public partial class Tile : Node2D, IClickable
{
	[Export] public Sprite2D graphics;
	[Export] public string tileType = "field";
	[Export] public bool walkable = true;
	[Export] public bool ground = true;
	
	private bool isHighlighted;

    public override void _Ready()
    {
        WorldManager.Register(this);
    }


	public Sprite2D GetGraphics()
	{
		return graphics;
	}
	public void Highlight()
	{
		// Replace this later with an animation + add sound
		graphics.Modulate = new Color("#ededed");
		WorldManager.highlightedTile = this;
	}
	public void OnClickEvent()
	{
		// Open GUI Options for the selected tile
		graphics.Modulate = new Color("#ffffff");
	}
	public void Reset()
	{
		// Replace this later with an animation + add sound
		graphics.Modulate = new Color("#ffffff");
		graphics.Scale = new Vector2(1.0f,1.0f);
	}
}
