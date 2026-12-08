using Godot;
using System;
using System.Xml;
using System.Calculations;

public partial class MainCamera : Camera2D
{
	
	public static MainCamera instance;
	[Export]
	public float speed = 10.0f;
	[Export]
	public float lerpSpeed = 1f;

	Vector2 mousePos = Vector2.Zero; 
	Vector2 lastMousePos = Vector2.Zero;

	private Vector2 target;

	[Export] public Vector2 maxDistance;

	public void SetTarget(Vector2 v)
	{
		target = v;
	}

    public override void _Ready()
    {
        instance = this;
    }


	public override void _Process(double delta)
	{
		var signX = Math.Sign(GlobalPosition.X);
		var signY = Math.Sign(GlobalPosition.Y);
		if(Math.Abs(GlobalPosition.X) > maxDistance.X) GlobalPosition = GlobalPosition.Lerp(new Vector2(maxDistance.X * signX, GlobalPosition.Y) , (float)delta * 5);
		if(Math.Abs(GlobalPosition.Y) > maxDistance.Y) GlobalPosition = GlobalPosition.Lerp(new Vector2(GlobalPosition.X, maxDistance.Y * signY) , (float)delta * 5);

		if(target != Vector2.Zero)
		{
			GlobalPosition = GlobalPosition.Lerp(target, (float)delta * lerpSpeed);
		}
		lastMousePos = mousePos;
		mousePos = GetGlobalMousePosition();
		var velocity = Vector2.Zero;

		if (Input.IsActionPressed("Mouse3"))
		{
			var deltamouse = mousePos-lastMousePos;
			deltamouse *= -1;
			velocity += deltamouse;

		
		}
		else
		{
			if (Input.IsActionPressed("Right"))
			{
				velocity.X = speed;
			}

			if (Input.IsActionPressed("Left"))
			{
				velocity.X = -speed;
			}

			if (Input.IsActionPressed("Down"))
			{
				velocity.Y = speed;
			}
			if (Input.IsActionPressed("Up"))
			{
				velocity.Y = -speed;
			}
		}


		

		Position += velocity;



		if (Input.IsActionJustPressed("MouseScrollUp"))
		{
			Zoom = new Vector2(Math.Clamp(Zoom.X + 0.1f,0.5f,2.5f),Math.Clamp(Zoom.Y + 0.1f,0.5f,2.5f));
		}

		if (Input.IsActionJustPressed("MouseScrollDown"))
		{
			Zoom = new Vector2(Math.Clamp(Zoom.X - 0.1f,0.5f,2.5f),Math.Clamp(Zoom.Y - 0.1f,0.5f,2.5f));
		}
	}
}

