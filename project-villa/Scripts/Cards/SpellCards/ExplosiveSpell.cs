using Godot;
using System;
using ProjectVilla.Cards;
using Global;

[GlobalClass]
public partial class ExplosiveSpell : Card
{
    [Export] int explosionRadius;
    public override bool TryPlay(Node2D owner, CardPlayController game, Vector2 playPos)
    {
        // Play animation 

        // Destroy object at position 
        Vector2I nearestCell = WorldManager.GetNearestCell(playPos);

        if(WorldManager.GetCellContentsType(playPos) == typeof(Building))
        {
            Building building = WorldManager.buildingDict[nearestCell];

            WorldManager.buildingDict[nearestCell] = null;

            building.Destruct();
            return true;
        } 
        else if(WorldManager.GetCellContentsType(playPos) == typeof(Troop))
        {
            Troop troop = WorldManager.troopDict[nearestCell];

            WorldManager.troopDict[nearestCell] = null;

            troop.Destruct();
            return true;
        } else
        {
             return false;
        }
    }
} 
