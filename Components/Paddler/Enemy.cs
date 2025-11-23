using Godot;
using System;

public partial class Enemy : Paddler
{
	[Export]
	public Ball Ball;

	float Distance;
	float MoveBy;


	public override void _Process(double delta)
	{
		Distance = Position.Y - Ball.Position.Y;

		var normalizeDistance = Mathf.Abs(Distance);

		if (normalizeDistance > GameManager.PADDLE_SPEED * delta)
		{
			MoveBy = GameManager.PADDLE_SPEED * (float)delta * (Distance / normalizeDistance);
		}
		else
		{
			MoveBy = Distance;
		}

		Position = Position with { Y = Position.Y - MoveBy };
		Position = Position with { Y = NormalizePosition() };
	}
}
