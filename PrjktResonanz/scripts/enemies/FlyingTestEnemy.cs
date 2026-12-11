using Godot;
using System;

public partial class FlyingTestEnemy : CharacterBody2D, IDamageable
{
	private Area2D _attackHitbox;
	private Area2D _detectionArea;
	//TODO: private AnimatedSprite2D _animatedSprite2D;
	private Sprite2D _sprite2D;
	private AttackComponent _attackComponent;
	private HealthComponent _healthComponent;
	private DetectionComponent _detectionComponent;
	private EnemyDataComponent _enemyData;
	private PackedScene _damageNumberScene;
	private Player _player;
	private Node2D _currentTarget;
	private bool _isChasing;
	private bool _isInAttackRange;
	private Vector2 _dir;
	private Godot.Timer _wanderTimer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite2D = GetNode<Sprite2D>("Sprite2D");
		// TODO: _animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_attackHitbox = GetNode<Area2D>("AttackHitbox");
		_attackComponent = GetNode<AttackComponent>("AttackComponent");
		_healthComponent = GetNode<HealthComponent>("HealthComponent");
		_detectionComponent = GetNode<DetectionComponent>("DetectionComponent");
		_enemyData = GetNode<EnemyDataComponent>("EnemyDataComponent");
		_wanderTimer = GetNode<Godot.Timer>("Timer");

		_damageNumberScene =GD.Load<PackedScene>("res://PrjktResonanz/scenes/ui/damage_number.tscn");

		//TODO: _animatedSprite2D.AnimationFinished += OnAnimationFinished;
		_attackHitbox.BodyEntered += OnAttackHitboxBodyEntered;
		_attackHitbox.BodyExited += OnAttackHitboxBodyExited;
		_attackComponent.AttackExecuted += OnAttackExecuted;
		_healthComponent.Died += OnDied;
		_detectionComponent.TargetDetected += OnDetectionAreaEntered;
		_detectionComponent.TargetLost += OnDetectionAreaExited;
		_wanderTimer.Timeout += OnTimerTimeout;

		//TODO: _animatedSprite2D.Play("idle");
		_attackHitbox.Monitoring = true;
	}
	public void TakeDamage(int damage, bool crit)
	{
		_healthComponent.TakeDamage(damage, crit);
		var damageNumber = _damageNumberScene.Instantiate<DamageNumber>();
		GetTree().CurrentScene.AddChild(damageNumber);
		damageNumber.GlobalPosition = GlobalPosition;
		damageNumber.Setup(damage, crit);
	}

	public void OnDetectionAreaEntered(Node2D body)
	{
		if (body is Player)
		{
			_currentTarget = body;
			_isChasing = true;
		}
	}

	public void OnDetectionAreaExited()
	{
		_currentTarget = null;
		_isChasing = false;
	}

	public void OnAttackHitboxBodyEntered(Node2D body) 
	{
		if (body is Player player)
		{
			_player = player;
			_isChasing = false;
			_isInAttackRange = true;
		}
	}

	public void OnAttackHitboxBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_player = null;
			_isChasing = true;
			_isInAttackRange = false;
		}
	}

	public void OnAttackExecuted(int damage, bool crit)
	{
		if (_player != null && !_healthComponent.IsDead)
		{
			_player.TakeDamage(damage, crit);
		}
	}

	public void OnDied()
	{
		//TODO: _animatedSprite2D.Play("death");
		QueueFree();
	}

	public void OnAnimationFinished()
	{
		QueueFree();
	}

	public void OnTimerTimeout()
	{
		var times = new[] {1.0, 1.5, 2.0};
		var directs = new[] {Vector2.Down, Vector2.Up, Vector2.Left, Vector2.Right};
		double time = times[GD.RandRange(0, times.Length -1)];
		_wanderTimer.WaitTime = time;
		if (!_isChasing && !_isInAttackRange)
		{
			_dir = directs[GD.RandRange(0, directs.Length - 1)];
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (_isChasing && _currentTarget != null)
		{
			_dir = (_currentTarget.GlobalPosition - this.GlobalPosition).Normalized();
			velocity.X = _dir.X * _enemyData.Speed;
			velocity.Y = _dir.Y * _enemyData.Speed;
			
			// Looking right
			if (_dir.X < 0)
			{
				_sprite2D.FlipH = false;
				_attackHitbox.Position = new Vector2(-Mathf.Abs(
				_attackHitbox.Position.X), _attackHitbox.Position.Y);
			}
			// Looking left
			else
			{
				_sprite2D.FlipH = true;
				_attackHitbox.Position = new Vector2(Mathf.Abs(
				_attackHitbox.Position.X), _attackHitbox.Position.Y);
			}
		}
		else
		{
			velocity.X = _dir.X * _enemyData.Speed;
			velocity.Y = _dir.Y * _enemyData.Speed;
		}

		if (_isInAttackRange)
		{
			_attackComponent.Attack();
		}
		Velocity = velocity;
		MoveAndSlide();
	}
}
