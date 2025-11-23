using Godot;
using System;

public partial class Ball : CharacterBody2D
{
	Vector2 WindowSize;
	public Vector2 direction;

	public int StartSpeed = 500;
	public int Acceleration = 50;
	int speed = 0;

	const float MAX_Y_VECTOR = .6f;

    [Export]
    public Paddler Player;

    [Export]
    public Paddler Cpu;

    public override void _Ready()
    {
		WindowSize = GetViewportRect().Size;
    }

	public void NewBall()
	{
		Position = Position with
		{
			Y = WindowSize.X / 2,
			X = (float)GD.RandRange(200, WindowSize.Y - 200),
		};

		speed = StartSpeed;
		direction = RandomDirection();
	}

    public Vector2 RandomDirection()
    {
        var newDirection = Vector2.Zero;

        int[] values = { 1, -1 };

        newDirection = newDirection with
        {
            X = values[GD.RandRange(0, values.Length - 1)],
            Y = GD.RandRange(-1, 1),
        };

        return newDirection.Normalized();
    }

    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(direction * speed * (float)delta);
        if (collision == null) return;

        var collider = collision.GetCollider();

        if (collider == Player || collider == Cpu)
        {
            speed += Acceleration;
            direction = NewDirection((Paddler)collider);
        }
        else
        {
            direction = direction.Bounce(collision.GetNormal());
        }
    }

    public Vector2 NewDirection(Paddler collider)
    {
        var ballY = Position.Y;
        var padY = collider.GetPosition().Y;

        var distance = ballY - padY;

        var vector = Vector2.Zero with
        {
            X = direction.X > 0 ? -1 : 1,
            Y = distance / (collider.PaddleHeight / 2) * MAX_Y_VECTOR,
        };

        return vector.Normalized();
    }
}
