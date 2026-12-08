using Godot;

namespace ProjectVilla.Cards;

[GlobalClass]
public partial class Card : Resource
{
	[Export] public string Id = "";
	[Export] public string DisplayName = "New Card";
	[Export(PropertyHint.MultilineText)] public string Description = "";
	[Export] public string Category = "Action";
	[Export] public Color AccentColor = new Color("#e0b85a");
	[Export] public int WoodCost = 0;
	[Export] public int StoneCost = 0;
	[Export] public int MagicCost = 0;
	[Export] public int FoodCost = 0;
	[Export] public int ShopPrice = 10;

	public virtual Texture2D GetArtwork()
	{
		return null;
	}

	public virtual bool CanBeDrawnByCardEffects()
	{
		return true;
	}

	protected static Texture2D TextureFromScene(string scenePath)
	{
		if (string.IsNullOrEmpty(scenePath))
		{
			return null;
		}

		PackedScene scene = ResourceLoader.Load<PackedScene>(scenePath);
		if (scene == null)
		{
			return null;
		}

		Node instance = scene.Instantiate();
		Texture2D texture = FindTexture(instance);
		instance.Free();
		return texture;
	}

	private static Texture2D FindTexture(Node node)
	{
		Variant value = node.Get("texture");
		if (value.VariantType == Variant.Type.Object)
		{
			Texture2D texture = value.As<Texture2D>();
			if (texture != null)
			{
				return texture;
			}
		}

		foreach (Node child in node.GetChildren())
		{
			Texture2D texture = FindTexture(child);
			if (texture != null)
			{
				return texture;
			}
		}

		return null;
	}

	public virtual bool TryPlay(Node2D owner, CardPlayController game, Vector2 playPos)
	{
		return true;
	}

	public virtual bool CanPlay(Node2D owner, CardPlayController game, Vector2 playPos)
	{
		return true;
	}
}
