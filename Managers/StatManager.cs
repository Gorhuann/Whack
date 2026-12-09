using System;
using System.Linq;
using Godot;
using Whack.Scenes.UI.SkillTree.Skill;
using Whack.Scenes.UI.Stat.Script;

namespace Whack.Managers;

public partial class StatManager : Node
{
    public static StatManager Instance;

    public StatResource Stat { get; private set; }

    public override void _Ready()
    {
        base._Ready();
        Instance = this;
    }

    public void SetupStatResource(StatResource newStatResource)
    {
        Stat = newStatResource;
    }

    public void IncreaseMoney()
    {
        Stat.Amount[StatCategory.Money] = (float)Math.Round(Stat.Amount[StatCategory.Money]
                                                                    + Stat.Amount[StatCategory.BaseMultiplier]
                                                                    * Stat.Amount[StatCategory.HammerMultiplier]
                                                                    * Stat.Amount[StatCategory.MoleMultiplier], 2);
    }

    public void ChangeStat(SkillVerb verb, StatCategory category, float amount)
    {
        switch (verb)
        {
            case SkillVerb.Increase:
                Stat.Amount[category] += amount;
                break;
            case SkillVerb.Decrease:
                Stat.Amount[category] -= amount;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(verb), verb, null);
        }
    }

    public void SaveToFile()
    {
        using var file = FileAccess.Open("user://save_game.dat", FileAccess.ModeFlags.Write);
        file.StoreVar(Stat, true);
    }

    public void LoadFromFile()
    {
        using var file = FileAccess.Open("user://save_game.dat", FileAccess.ModeFlags.Read);
        var newStatResource = (StatResource)file.GetVar(true);
        
        foreach (var key in Stat.Amount.Keys.ToList())
            Stat.Amount[key] = newStatResource.Amount[key];
    }
}