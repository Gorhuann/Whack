using Godot;
using Godot.Collections;
using Whack.Scenes.UI.Stat.Script;

namespace Whack.Scenes.UI.SkillTree.Skill;

[GlobalClass]
public partial class SkillAction : Resource
{
    [Export]
    public SkillVerb Verb;
    
    [Export]
    public Dictionary<StatCategory, float> CategoryAmount;
}