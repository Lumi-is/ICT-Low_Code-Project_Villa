using Godot;
using System;
using ProjectVilla.Cards;
using Global;

[GlobalClass]
public partial class EfficiencySpell : Card
{
    public override bool TryPlay(CardPlayController game, Vector2 playPos)
    {
        if(WorldManager.GetCellContentsType(playPos) == typeof(Building))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}
