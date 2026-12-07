using Godot;
using System;

public partial class EnemyTownCentre : Building
{

	[Export] Enemy enemy;

    public override void Destruct()
    {
		  Hud.instance.Hide();
		  OnDestroy();
          GameEndScreen.instance.DisplayWinMessage();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
		TurnManager.enemyList.Remove(enemy);
		enemy.QueueFree();
    }


}
