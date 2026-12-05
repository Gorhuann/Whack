using Godot;
using Godot.Collections;

namespace Whack.Scenes.UI.SkillTree.Skill.Script;

[Tool]
public partial class Skill : TextureButton
{
    [Export]
    public Texture2D Icon
    {
        get => TextureNormal;
        set => TextureNormal = value;
    }

    [Export] private ColorRect LockedColor { get; set; }

    [Export] private Line2D _line;
    
    [Export] private Array<SkillAction> Actions { get; set; }
    
    private Skill _previousSkill;

    private bool _unlocked;

    public Skill()
    {
        TextureNormal = Icon;
    }

    public override void _Ready()
    {
        base._Ready();
        ItemRectChanged += RefreshLinePoints;

        if (GetParent() is Skill skill)
        {
            _previousSkill = skill;
            _previousSkill.ItemRectChanged += RefreshLinePoints;
            CreateLine();
        }

        LockedColor.SetVisible(!_unlocked);

        MouseEntered += HandleHover;
        MouseExited += HandleExited;
    }

    private void HandleHover() => LockedColor.SetVisible(false);

    private void HandleExited() => LockedColor.SetVisible(!_unlocked);

    private void RefreshLinePoints()
    {
        if (_previousSkill == null) return;
        if (_line.Points.Length > 1)
            _line.RemovePoint(1);
        _line.AddPoint(new Vector2(_previousSkill.GlobalPosition.X - GlobalPosition.X, _previousSkill.Position.Y - GlobalPosition.Y));
    }

    private void CreateLine()
    {
        _line.AddPoint(new Vector2(0, 0));
        RefreshLinePoints();
    }

    private void RemoveLine() => _line.RemovePoint(1);
}