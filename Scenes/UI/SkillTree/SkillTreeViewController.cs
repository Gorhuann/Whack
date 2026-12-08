using Godot;

namespace Whack.Scenes.UI.SkillTree;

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
        Background.GuiInput += HandleBackgroundClicked;
    }

    private void HandleBackgroundClicked(InputEvent @event)
    {
        if (@event.IsActionPressed("mouse_left") && !_StartedMovement)
        {
            _StartedMovement = true;
            _startMousePosition = GetGlobalMousePosition();
        }
        
        if (@event.IsActionReleased("mouse_left"))
        {
            _StartedMovement = false;
        }
        
        if (_StartedMovement)
            Camera.GlobalPosition += _startMousePosition - GetGlobalMousePosition();
    }

    private void HandleZoomChanged(double value)
    {
        Camera.Zoom = new Vector2((float)value, (float)value);
    }
}