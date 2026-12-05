using Godot;
using Whack.Managers;

namespace Whack.Scenes.MoleMachine.Script;


public partial class NavigateButton : Button
{   
    [Export] private bool IsPopup {get; set;}
    [Export] public PackedScene SceneToGo { get; set; }

    public override void _Pressed()
    {
        base._Pressed();
        if (IsPopup)
            NavigationManager.instance.OpenPopup(SceneToGo);
        else
            NavigationManager.instance.GoToScene(SceneToGo);
    }
}