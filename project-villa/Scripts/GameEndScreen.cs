using Godot;
using System;

public partial class GameEndScreen : CanvasLayer
{
	public static GameEndScreen instance;
	public static bool gameOver;
	[Export] string MainMenuScenePath;
	[Export] Label label;
	public override void _Ready()
	{
		instance = this;
		ProcessMode = ProcessModeEnum.Always;
		Hide();
	}

	public void DisplayLoseMessage()
	{
		label.Text = "Game Lost! Try Again?";
		Hud.instance.Hide();
		Show();
		gameOver = true;
		GetTree().Paused = true;
	}
	public void DisplayWinMessage()
	{
		label.Text = "Game Won! Congratulations.";
		Hud.instance.Hide();
		Show();
		gameOver = true;
		GetTree().Paused = true;
	}

	public void OnQuitButtonPressed()
	{
		GetTree().Paused = false;

		if (string.IsNullOrEmpty(MainMenuScenePath))
		{
			MainMenuScenePath = "res://Scenes/MainMenu.tscn";
		}

		GetTree().ChangeSceneToFile(MainMenuScenePath);
	}
}
