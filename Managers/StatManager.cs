using System;
using Godot;
using Godot.Collections;
using Whack.Scenes.UI.Stat.Script;

namespace Whack.Managers;

public partial class StatManager : Node
{
    public static StatManager Instance;

    public StatResource StatResource { get; private set; }

    private Dictionary<StatCategory, float> amount => StatResource.Amount;
    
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
        amount[StatCategory.Money] = (float)Math.Round(amount[StatCategory.Money] + amount[StatCategory.BaseMultiplier] * amount[StatCategory.HammerMultiplier] * amount[StatCategory.MoleMultiplier], 2);
    }

    public void IncreaseMoleKilled() => amount[StatCategory.MoleKilled]++;
}