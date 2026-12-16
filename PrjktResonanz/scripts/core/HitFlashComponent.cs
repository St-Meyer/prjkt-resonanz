using System;
using Godot;

[GlobalClass]
public partial class HitFlashComponent : Node
{
    [Export] public AnimatedSprite2D Target;
    [Export] public HealthComponent HealthComponent;
    private Tween _flashTween;
    public override void _Ready(){
        HealthComponent.Damaged += OnDamaged;
	}
    private void OnDamaged()
    {
        Target.Modulate = new Color(3,3,3);
	    _flashTween?.Kill();
	    _flashTween = CreateTween();
	    _flashTween.TweenProperty(Target, "modulate", Colors.White, 0.1);
    }
}