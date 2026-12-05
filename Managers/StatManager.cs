using System;
using Godot;
using Whack.Scenes.UI.SkillTree.Skill;
using Whack.Scenes.UI.Stat.Script;

namespace Whack.Managers;

public partial class StatManager : Node
{
    public static StatManager Instance;

    public StatResource StatResource { get; private set; }

    public override void _Ready()
    {
        base._Ready();
        Instance = this;
    }

    public void SetupStatResource(StatResource newStatResource)
    {
        StatResource = newStatResource;
    }

    public void IncreaseMoney()
    {
        StatResource.Amount[StatCategory.Money] = (float)Math.Round(StatResource.Amount[StatCategory.Money]
                                                                    + StatResource.Amount[StatCategory.BaseMultiplier]
                                                                    * StatResource.Amount[StatCategory.HammerMultiplier]
                                                                    * StatResource.Amount[StatCategory.MoleMultiplier], 2);
    }

    public void ChangeStat(SkillVerb verb, StatCategory category, float amount)
    {
        switch (verb)
        {
            case SkillVerb.Increase:
                StatResource.Amount[category] += amount;
                break;
            case SkillVerb.Decrease:
                StatResource.Amount[category] -= amount;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(verb), verb, null);
        }
    }
}