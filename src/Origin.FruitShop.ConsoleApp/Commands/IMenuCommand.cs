namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>One menu option (the Command pattern). Register an implementation and it appears in the menu.</summary>
public interface IMenuCommand
{
    /// <summary>Gets what the user types to choose this option.</summary>
    string Key { get; }

    /// <summary>Gets the text shown in the menu.</summary>
    string Description { get; }

    /// <summary>Runs the option.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task ExecuteAsync(CancellationToken cancellationToken = default);
}
