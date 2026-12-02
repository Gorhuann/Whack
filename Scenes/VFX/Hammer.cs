using Godot;
using System;
using Whack.Managers;

namespace Whack.Scenes.VFX;

public partial class Hammer : Node2D
{
	[Export] public float AnimBaseAngle = 0f;
	[Export] public float AnimHitAngle = -90f;
	[Export] public float AnimSpeed = 0.05f;
	[Export] public float AnimRecoverSpeed = 0.15f;
	
	[Export] public Sprite2D HammerSprite;
	
	private Tween _tween;
	
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Hidden;
		Rotation = AnimBaseAngle;
		HammerSprite.Offset = new Vector2(-HammerSprite.Texture.GetSize().X / 2, -HammerSprite.Texture.GetSize().Y);
	}

	public override void _Process(double delta)
	{
		if (NavigationManager.instance.IsPopupOpened) return;
		GlobalPosition = GetGlobalMousePosition();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Input.IsActionPressed("mouse_left"))
		{
			Hit();
		}
	}

	private void Hit()
	{
		_tween?.Kill();

		_tween = CreateTween();
		_tween.TweenProperty(HammerSprite, "rotation_degrees", AnimHitAngle, AnimSpeed).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
		_tween.TweenProperty(HammerSprite, "rotation_degrees", AnimBaseAngle, AnimRecoverSpeed).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
	}
}
