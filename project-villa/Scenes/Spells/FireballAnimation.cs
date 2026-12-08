using Godot;
using System;

public partial class FireballAnimation : Node2D
{
	[Export] AnimatedSprite2D animation;

    public override void _Ready()
    {
        animation.Play();
    }

    public void OnAnimationFinish()
	{
		QueueFree();
	}

}
