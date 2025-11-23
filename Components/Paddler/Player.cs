using Godot;
using System;

public partial class Player : Paddler
{
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("ui_up"))
		{
			Position += Vector2.Up * GameManager.PADDLE_SPEED * (float)delta;
		}

		if (Input.IsActionPressed("ui_down"))
		{
			Position += Vector2.Down * GameManager.PADDLE_SPEED * (float)delta;
		}

        // Limiting the position y to the outbound space of the screen
        Position = Position with { Y = NormalizePosition() };
	}
}
