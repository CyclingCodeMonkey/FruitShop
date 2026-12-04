namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Lets a command ask the menu to stop without the menu knowing which command that was.</summary>
internal sealed class MenuSession
{
    public bool IsExitRequested { get; private set; }

    public void RequestExit() => IsExitRequested = true;
}
