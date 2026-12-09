using Godot;
using Global;

[GlobalClass]


// Draw cards at the start of every turn based on TownCentreLevel.
// Level is defined by the number of housing.
// For each to check WordGridManager, BuildingList for each building that has IBuilding, then check whick IBuilding is housing.
// Where does the game draw cards? use that to draw cards.

public partial class TownCentreBuilding : Building
{

	public static TownCentreBuilding instance;
	[Export]
	public int level2Requirement = 5;
	[Export]
	public int level3Requirement = 15;
	public static int amountOfHousing;

	public int level = 1;

    public override void _Ready()
    {
		instance = this;
		OnBuild();
    }

	public override void _Process(double delta)
	{
		amountOfHousing = 0;
		
		foreach (Building building in WorldManager.buildingList)
		{
			if (building is HousingBuilding)
			{
				amountOfHousing += 1;
			}

			if (amountOfHousing >= level2Requirement)
			{
				level = 2;
			}

			if (amountOfHousing >= level3Requirement)
			{
				level = 3;
			}
		}
	}

    public override void Destruct()
    {
		// End Game
		Hud.instance.Hide();
		Hide();
		GameEndScreen.instance.DisplayLoseMessage();
		
		// After that queue
	
    }

	public override void OnTurnStart()
	{
		//add cards to player
		ResourceManager.Add(ResourceManager.ResourceType.Wood, 5 * level);
		ResourceManager.Add(ResourceManager.ResourceType.Stone, 5 * level);
		ResourceManager.Add(ResourceManager.ResourceType.Magic, 3 * level);
		ResourceManager.Add(ResourceManager.ResourceType.Food, 3 * level);
	}

	public static Node2D GetInstance()
	{
		return instance;
	}
}