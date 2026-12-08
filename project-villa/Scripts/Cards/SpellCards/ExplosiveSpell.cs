using Godot;
using System;
using ProjectVilla.Cards;
using Global;

[GlobalClass]
public partial class ExplosiveSpell : Card
{
    string animationScenePath = "res://Scenes/Spells/FireballAnimation.tscn";
    public override bool TryPlay(Node2D owner, CardPlayController game, Vector2 playPos)
    {
        // Play animation 

        // Destroy object at position 
        Vector2I nearestCell = WorldManager.GetNearestCell(playPos);

        if(WorldManager.GetCellContentsType(playPos) == typeof(Building))
        {
            Node node = WorldManager.placeableDict[nearestCell];
            Building building = (Building)node;

            if(building is TownCentreBuilding || building is EnemyTownCentre) return false;

            WorldManager.placeableDict[nearestCell] = null;

            var snapPos = WorldManager.CalculateSnapPos(playPos);
            Tile targetTile = WorldManager.GetTileAtWorldPosition(snapPos);
            PackedScene scene = ResourceLoader.Load<PackedScene>(animationScenePath);
            Node2D instantiable = (Node2D)scene.Instantiate();
            targetTile.AddChild(instantiable);
            instantiable.GlobalPosition = targetTile.GlobalPosition;
            

            building.Destruct();
            return true;
        } 
        else if(WorldManager.GetCellContentsType(playPos) == typeof(Troop))
        {
            Node node = WorldManager.placeableDict[nearestCell];
            Troop troop = (Troop)node;

            WorldManager.placeableDict[nearestCell] = null;

            var snapPos = WorldManager.CalculateSnapPos(playPos);
            Tile targetTile = WorldManager.GetTileAtWorldPosition(snapPos);
            PackedScene scene = ResourceLoader.Load<PackedScene>(animationScenePath);
            Node2D instantiable = (Node2D)scene.Instantiate();
            targetTile.AddChild(instantiable);
            instantiable.GlobalPosition = targetTile.GlobalPosition;

            troop.Destruct();
            return true;
        } else
        {
             return false;
        }
    }
} 
