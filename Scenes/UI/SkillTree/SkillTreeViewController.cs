using Godot;
using System;

public partial class SkillTreeViewController : Node2D
{
    [Export] public Camera2D Camera { get; set; }
    [Export] public ColorRect Background { get; set; }
    
    [Export] public Slider ZoomSlider { get; set; }

    private bool _StartedMovement;
    private Vector2 _startMousePosition;

    public override void _Ready()
    {
        base._Ready();
        ZoomSlider.ValueChanged += HandleZoomChanged;
    }

    private void HandleZoomChanged(double value)
    {
        Camera.Zoom = new Vector2((float)value, (float)value);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        
        if (Input.IsActionJustPressed("mouse_left") && !_StartedMovement)
        {
            _StartedMovement = true;
            _startMousePosition = GetGlobalMousePosition();
        }
        
        else if (_StartedMovement)
        {
            Camera.GlobalPosition += _startMousePosition - GetGlobalMousePosition();
        }

        if (Input.IsActionJustReleased("mouse_left"))
        {
            _StartedMovement = false;
        }
    }
}
