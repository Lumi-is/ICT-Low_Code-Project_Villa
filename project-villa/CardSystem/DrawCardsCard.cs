using Godot;

namespace ProjectVilla.Cards;

[GlobalClass]
public partial class DrawCardsCard : Card
{
	[Export] public int Count = 2;

	public override bool CanBeDrawnByCardEffects()
	{
		return false;
	}

	public override bool TryPlay(Node2D owner, CardPlayController game, Vector2 playPos)
	{
		if (Count <= 0 || game == null)
		{
			return false;
		}

		return game.Hud?.GiveCards(Count, true) > 0;
	}
}
