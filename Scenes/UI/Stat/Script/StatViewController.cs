using Godot;
using Whack.Managers;

namespace Whack.Scenes.UI.Stat.Script;

public partial class StatViewController : Node
{
    [Export] private Label Money { get; set; }
    [Export] private Label MoleKilled { get; set; }
    [Export] private Label BestCombo { get; set; }
    [Export] private Label LastCombo { get; set; }
    [Export] private Label BaseMultiplier { get; set; }
    [Export] private Label HammerMultiplier { get; set; }
    [Export] private Label MoleMultiplier { get; set; }

    private StatManager StatManager => StatManager.Instance;
    
    public override void _Ready()
    {
        base._Ready();
        
        Money.SetText(StatManager.StatResource.Amount[StatCategory.Money].ToString());
        MoleKilled.SetText(StatManager.StatResource.Amount[StatCategory.MoleKilled].ToString());
        BestCombo.SetText(StatManager.StatResource.Amount[StatCategory.BestCombo].ToString());
        LastCombo.SetText(StatManager.StatResource.Amount[StatCategory.LastCombo].ToString());
        BaseMultiplier.SetText(StatManager.StatResource.Amount[StatCategory.BaseMultiplier].ToString());
        HammerMultiplier.SetText(StatManager.StatResource.Amount[StatCategory.HammerMultiplier].ToString());
        MoleMultiplier.SetText(StatManager.StatResource.Amount[StatCategory.MoleMultiplier].ToString());
    }
}