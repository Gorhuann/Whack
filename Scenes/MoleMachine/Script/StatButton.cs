using Godot;
using Whack.Managers;

namespace Whack.Scenes.MoleMachine.Script;


public partial class StatButton : Button
{   
    [Export] public PackedScene StateScene { get; set; }

    public override void _Pressed()
    {
        base._Pressed();
        NavigationManager.instance.OpenPopup(StateScene);
    }
}