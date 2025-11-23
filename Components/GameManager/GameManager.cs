using Godot;
using System;

public partial class GameManager : Node
{
	// 0: Player, 1: CPU
	public int[] score = { 0, 0 };
	public const int PADDLE_SPEED = 500;

	[Export]
	public Timer TimerNode;

	[Export]
	public Area2D ScoreLeft;

	[Export]
	public Area2D ScoreRight;

	[Export]
	public Ball BallNode;

	[Export]
	public Label PlayerScore;

	[Export]
	public Label CpuScore;


	public override void _Ready()
	{
		TimerNode.Timeout += OnBallTimerTimeout;
		ScoreLeft.BodyEntered += OnScoreLeftBodyEntered;
		ScoreRight.BodyEntered += OnScoreRightBodyEntered;
	}

    public void OnBallTimerTimeout()
	{
		BallNode.NewBall();
	}

	public void OnScoreLeftBodyEntered(Node2D node)
	{
		score[1]++;

		CpuScore.Text = score[1].ToString();
		TimerNode.Start();
	}

    public void OnScoreRightBodyEntered(Node2D node)
    {
		score[0]++;
		PlayerScore.Text = score[0].ToString();
		TimerNode.Start();
    }
}
