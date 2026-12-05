using Godot;
using Godot.Collections;

namespace Whack.Scenes.UI.Stat.Script;

[GlobalClass]
public partial class StatResource : Resource
{
    [Export] public Dictionary<StatCategory, float> Amount; 

    public StatResource() : this(new Dictionary<StatCategory, float>()) {}

    public StatResource(Dictionary<StatCategory, float> statAmount)
    {
        Amount = statAmount;
    }
}