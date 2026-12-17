using Godot;
using System;

public partial class Camera2d : Camera2D
{
	[Export] float Decay = 30f;
	private float _shakeStrength;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}
	public void CameraShake(float strength)
	{
		_shakeStrength = strength;
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_shakeStrength > 0)
		{
			Offset = new Vector2(
				(float)GD.RandRange(-_shakeStrength, _shakeStrength),
				(float)GD.RandRange(-_shakeStrength, _shakeStrength));
			_shakeStrength = Mathf.MoveToward(_shakeStrength, 0, Decay * (float)delta);
		}
		else
		{
			Offset = Vector2.Zero;
		}
	}
}
