using Godot;

public partial class OptionsMenu : CanvasLayer
{
	public static bool tutorialsOnOff = true;
	[Signal]
	public delegate void ClosedEventHandler();

	[Export] private HSlider _sfxSlider;
	[Export] private OptionButton _windowModeOption;
	[Export] private OptionButton _resolutionOption;
	[Export] private Button _creditsButton;
	[Export] private Button _backButton;
	[Export] private OptionButton tutorialsOption;

	private static readonly Vector2I[] _resolutions =
	{
		new Vector2I(1280, 720),
		new Vector2I(1600, 900),
		new Vector2I(1920, 1080),
		new Vector2I(2560, 1440)
	};

	[Export(PropertyHint.File, "*.tscn")]
	public string CreditsScenePath = "res://Scenes/credits_menu.tscn";

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		_sfxSlider ??= GetNode<HSlider>("%SfxSlider");
		_windowModeOption ??= GetNode<OptionButton>("%WindowModeOption");
		_resolutionOption ??= GetNode<OptionButton>("%ResolutionOption");
		_creditsButton ??= GetNode<Button>("%CreditsButton");
		_backButton ??= GetNode<Button>("%BackButton");

		_windowModeOption.Clear();
		_windowModeOption.AddItem("Windowed");
		_windowModeOption.AddItem("Fullscreen");
		_windowModeOption.Selected = 1;

		_resolutionOption.Clear();
		_resolutionOption.AddItem("1280 x 720");
		_resolutionOption.AddItem("1600 x 900");
		_resolutionOption.AddItem("1920 x 1080");
		_resolutionOption.AddItem("2560 x 1440");
		_resolutionOption.Selected = 2;

		tutorialsOption.Clear();
		tutorialsOption.AddItem("On");
		tutorialsOption.AddItem("Off");

		_sfxSlider.ValueChanged += OnSfxVolumeChanged;
		_windowModeOption.ItemSelected += OnWindowModeSelected;
		_resolutionOption.ItemSelected += OnResolutionSelected;
		tutorialsOption.ItemSelected += OnTutorialOptionSelected;
		_creditsButton.Pressed += OnCreditsPressed;
		_backButton.Pressed += OnBackPressed;

		int bus = AudioServer.GetBusIndex("Sound effects");
		if (bus >= 0)
		{
			_sfxSlider.Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(bus));
		}
	}

	private void OnSfxVolumeChanged(double value)
	{
		int bus = AudioServer.GetBusIndex("Sound effects");
		if (bus < 0)
		{
			return;
		}

		float db = value > 0.0 ? Mathf.LinearToDb((float)value) : -60f;
		AudioServer.SetBusVolumeDb(bus, db);
	}

	private void OnWindowModeSelected(long index)
	{
		if (index == 0)
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
			ApplySelectedResolution();
		}
		else if (index == 1)
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
			ApplySelectedResolution();
		}
	}

	private void OnResolutionSelected(long index)
	{
		if (index < 0 || index >= _resolutions.Length)
		{
			return;
		}

		ApplyWindowSize(_resolutions[index]);
	}

	private void OnTutorialOptionSelected(long index)
	{
		if(index < 0 || index >= 2)
		{
			return;
		}

		if(index == 0)
		{
			tutorialsOnOff = true;
		} else
		{
			tutorialsOnOff = false;
		}
	}

	private void ApplySelectedResolution()
	{
		int index = _resolutionOption.Selected;
		if (index >= 0 && index < _resolutions.Length)
		{
			ApplyWindowSize(_resolutions[index]);
		}
	}

	private void ApplyWindowSize(Vector2I size)
	{
		GetTree().Root.Size = size;
		DisplayServer.WindowSetSize(size, 0);
	}

	private void OnCreditsPressed()
	{
		PackedScene scene = GD.Load<PackedScene>(CreditsScenePath);
		if (scene == null)
		{
			return;
		}

		CreditsMenu credits = scene.Instantiate<CreditsMenu>();
		credits.Closed += OnCreditsClosed;

		Hide();
		AddSibling(credits);
	}

	private void OnCreditsClosed()
	{
		Show();
	}

	private void OnBackPressed()
	{
		EmitSignal(SignalName.Closed);
		QueueFree();
	}
}