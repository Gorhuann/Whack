using Godot;
using Whack.Managers;

namespace Whack.Scenes.UI.Stat.Script;

public partial class CloseButton : Button
{
    public override void _Pressed()
    {
        base._Pressed();
        NavigationManager.instance.NavigateToPrevious();
    }
}