using Godot;

[GlobalClass]

public partial class Factory : Building
{
	[Export] int stoneAmount = 5;
    [Export] int woodAmount = 5;
    [Export] int magicAmount = 5;
    [Export] int foodAmount = 5;

	public override void OnTurnStart()
	{
        // Shouldn't ever be owned by player.
        if(owner is TownCentreBuilding)
        {
            Destruct();
            return;
        }

        Enemy enemy = (Enemy)owner;
		enemy.stoneAmount += stoneAmount;
        enemy.woodAmount += woodAmount;
        enemy.magicAmount += magicAmount;
        enemy.foodAmount += foodAmount;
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

    public Sprite2D GetGraphics()
    {
        return null;
    }
}