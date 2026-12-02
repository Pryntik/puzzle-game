using Godot;
using Godot.Collections;

public partial class Regions: Control
{
	[Signal]
	public delegate void RegionClickEventHandler(Sprite2D region);
	public readonly Dictionary<Sprite2D, string> names = [];
	public readonly Dictionary<Sprite2D, string> foundNames = [];
	public readonly Dictionary<Sprite2D, string> notFoundNames = [];
	private Dictionary<Sprite2D, Image> _images = [];
	private Dictionary<Sprite2D, Vector2> _initialScales = [];
	private Array<Node> _childrens = [];
	private Sprite2D _currentHoveredSprite = null;
	private float _colorIntensity = 1.3f;
	private float _growScale = 1.08f;

	public override void _Ready()
	{
		_childrens = GetChildren();
		foreach (Node child in _childrens)
		{
			if (child is Sprite2D sprite &&
				sprite.Texture != null &&
				GetRegionName(sprite) != "Black White")
			{
				_images[sprite] = sprite.Texture.GetImage();
				_initialScales[sprite] = sprite.Scale;
				names[sprite] = GetRegionName(sprite);
				notFoundNames[sprite] = names[sprite];
			}
		}
	}

	public override void _Process(double delta)
	{
		Sprite2D spriteHovered = GetHoveredSprite();

		if (spriteHovered != _currentHoveredSprite)
		{
			if (_currentHoveredSprite != null)
			{
				_currentHoveredSprite.Modulate = Colors.White;
				_currentHoveredSprite.Scale = _initialScales[_currentHoveredSprite];
			}

			if (spriteHovered != null)
			{
				spriteHovered.Modulate = GetHighlightColor(spriteHovered);
				spriteHovered.Scale = _initialScales[spriteHovered] * _growScale;
			}

			_currentHoveredSprite = spriteHovered;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseBtn 
			&& mouseBtn.ButtonIndex == MouseButton.Left 
			&& mouseBtn.Pressed
			&& _currentHoveredSprite != null)
		{
			EmitSignal(SignalName.RegionClick, _currentHoveredSprite);
			OnRegionClicked(_currentHoveredSprite);
		}
	}

	public void OnRegionClicked(Sprite2D clickedRegion)
	{
		if (ScoreBar.isGameOver) return;
		RegionLabel regionLabel = GetNode<RegionLabel>("../region_label");
		Coin coin = GetNode<Coin>("../../score_bar/container/coin_value");
		Heart heart = GetNode<Heart>("../../score_bar/container/heart_value");

		if (notFoundNames.ContainsKey(clickedRegion))
		{
			if (regionLabel.randomName == names[clickedRegion])
			{
				GD.Print("✅ Bonne réponse\n---");
				coin.Change(Coin.value + 1);
				regionLabel.randomSprite.Visible = false;
				foundNames[clickedRegion] = names[clickedRegion];
				notFoundNames.Remove(clickedRegion);
			}
			else
			{
				GD.Print("❌ Mauvaise réponse\nVous avez choisi : " + names[clickedRegion] + "\n---");
				heart.Change(Mathf.Max(Heart.value - 1, 0));
			}
			regionLabel.Change();			
		}
	}

	public bool IsMouseOverSprite(Sprite2D sprite, Image image)
	{
		Vector2 mousePosition = sprite.ToLocal(GetGlobalMousePosition());
		Vector2 texturePosition = mousePosition;
		Vector2 textureSize = sprite.Texture.GetSize();

		if (sprite.Centered)
		{
			texturePosition += textureSize / 2;
		}

		Rect2 bounds = new Rect2(Vector2.Zero, textureSize);
		if (!bounds.HasPoint(texturePosition))
		{
			return false;
		}

		Color pixel = image.GetPixelv((Vector2I)texturePosition);
		return pixel.A > 0.1f;
	}

	public bool IsOver()
	{
		return notFoundNames.Count <= 0;
	}

	public Sprite2D GetHoveredSprite()
	{
		for (int i = _childrens.Count - 1; i >= 0; i--)
		{
			if (_childrens[i] is Sprite2D sprite &&
				_images.TryGetValue(sprite, out Image image) &&
				names[sprite] != "Black White" &&
				IsMouseOverSprite(sprite, image))
			{
				return sprite;
			}
		}
		return null;
	}

	public Color GetHighlightColor(Sprite2D spriteHovered)
	{
		Color centerColor = _images[spriteHovered].GetPixelv((Vector2I)(spriteHovered.Texture.GetSize() / 2));

		centerColor.ToHsv(
			out float hue,
			out float saturation,
			out float value
		);

		value = Mathf.Clamp(value * _colorIntensity, 0.0f, 1.0f);

		return Color.FromHsv(hue, saturation, value, centerColor.A);
	}

	public string GetRegionName(Sprite2D spriteHovered)
	{
		return spriteHovered.Name.ToString().Split("-")[1].Replace("_", " ").Capitalize();
	}
}