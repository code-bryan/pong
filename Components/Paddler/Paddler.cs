using Godot;
using System;

public partial class Paddler : StaticBody2D
{
	public float WinHeight;
	public float PaddleHeight;

	[Export] public ColorRect Rect;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		WinHeight = GetViewportRect().Size.Y;
		PaddleHeight = Rect.Size.Y;
	}

	public float NormalizePosition()
	{
		var min = PaddleHeight / 2;
		var max = WinHeight - PaddleHeight / 2;

		return Mathf.Clamp(Position.Y, min, max);
	}
}
