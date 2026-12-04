using Godot;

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

    private Skill _previousSkill;

    [Export] public PackedScene SkillLineScene { get; set; }

    private Line2D _line;

    [Export]
    public Skill PreviousSkill
    {
        get => _previousSkill;
        set
        {
            if (value == null)
            {
                if (_previousSkill != null)
                {
                    _previousSkill.ItemRectChanged -= RefreshLinePoints;
                    _previousSkill.TreeExiting -= HandlePreviousSkillRemoved;
                    _previousSkill = null;
                    RemoveLine();
                }

                return;
            }

            _previousSkill = value;
            _previousSkill.ItemRectChanged += RefreshLinePoints;
            _previousSkill.TreeExiting += HandlePreviousSkillRemoved;
            CreateLine();
        }
    }

    private void HandlePreviousSkillRemoved() => PreviousSkill = null;

    private bool _unlocked;

    public Skill()
    {
        TextureNormal = Icon;
    }

    public override void _Ready()
    {
        base._Ready();
        ItemRectChanged += RefreshLinePoints;
        RefreshLinePoints();
    }

    private void RefreshLinePoints()
    {
        if (_line == null) return;
        if (_line.Points.Length > 1)
            _line.RemovePoint(1);
        _line.AddPoint(new Vector2(PreviousSkill.GlobalPosition.X - GlobalPosition.X, PreviousSkill.Position.Y - GlobalPosition.Y));
    }

    private void CreateLine()
    {
        if (GetChildCount() > 0 && Engine.IsEditorHint())
            RemoveChild(GetChild(0));

        _line = SkillLineScene.Instantiate<Line2D>();
        _line.Position = Size / 2;
        _line.AddPoint(new Vector2(0, 0));
        RefreshLinePoints();
        AddChild(_line);
    }

    private void RemoveLine()
    {
        if (_line == null) return;
        _line.QueueFree();
        _line = null;
    }

    public override void _ExitTree()
    {
        if (_previousSkill != null)
            _previousSkill.ItemRectChanged -= RefreshLinePoints;

        RemoveLine();
        base._ExitTree();
    }
}