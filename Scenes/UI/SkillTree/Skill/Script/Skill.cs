using System;
using Godot;
using Godot.Collections;
using Whack.Managers;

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
    
    public event Action OnUnlocked;
    
    private Skill _previousSkill;

    private int _level;
    
    private bool _unlocked;

    public Skill()
    {
        TextureNormal = Icon;
    }

    public override void _Ready()
    {
        base._Ready();
        _level = 0;
        ItemRectChanged += RefreshLinePoints;

        if (GetParent() is Skill skill)
        {
            _previousSkill = skill;
            _previousSkill.OnUnlocked += HandlePreviousSkillUnlocked;
            _previousSkill.ItemRectChanged += RefreshLinePoints;
            CreateLine();
            if(!Engine.IsEditorHint())
                SetVisible(false);
        }

        LockedColor.SetVisible(!_unlocked);

        MouseEntered += HandleHover;
        MouseExited += HandleExited;
        Pressed += HandlePressed;
    }
    
    private void HandlePressed()
    {
        if (Engine.IsEditorHint()) return;
        
        GD.Print($"Skill unlocked : {Name}");
        
        if(!_unlocked) _unlocked = true;
        LockedColor.SetVisible(true);
        OnUnlocked?.Invoke();

        foreach (var categoryAmount in Actions[_level].CategoryAmount)
            StatManager.Instance.ChangeStat(Actions[_level].Verb, categoryAmount.Key, categoryAmount.Value);
        
        _level++;
    }

    private void HandlePreviousSkillUnlocked() => SetVisible(true);
    
    private void HandleHover() => LockedColor.SetVisible(false);

    private void HandleExited() => LockedColor.SetVisible(!_unlocked);

    private void RefreshLinePoints()
    {
        if (_previousSkill == null) return;
        if (_line.Points.Length > 1)
            _line.RemovePoint(1);
        _line.AddPoint(new Vector2(_previousSkill.GlobalPosition.X - GlobalPosition.X, _previousSkill.GlobalPosition.Y - GlobalPosition.Y));
    }

    private void CreateLine()
    {
        _line.AddPoint(new Vector2(0, 0));
        RefreshLinePoints();
    }

    private void RemoveLine() => _line.RemovePoint(1);
}