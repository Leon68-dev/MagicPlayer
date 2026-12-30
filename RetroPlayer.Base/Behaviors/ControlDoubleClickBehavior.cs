using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace RetroPlayer.Base.Behaviors;

/// <summary>
/// Attached behavior executing an ICommand when a Control raises MouseDoubleClick with the left button.
/// </summary>
public static class ControlDoubleClickBehavior
{
    public static readonly DependencyProperty CommandProperty = DependencyProperty.RegisterAttached(
        "Command",
        typeof(ICommand),
        typeof(ControlDoubleClickBehavior),
        new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.RegisterAttached(
        "CommandParameter",
        typeof(object),
        typeof(ControlDoubleClickBehavior),
        new PropertyMetadata(null));

    /// <summary>
    /// Gets the command executed on double-click.
    /// </summary>
    public static ICommand? GetCommand(DependencyObject obj) => (ICommand?)obj.GetValue(CommandProperty);

    /// <summary>
    /// Sets the command executed on double-click.
    /// </summary>
    public static void SetCommand(DependencyObject obj, ICommand? value) => obj.SetValue(CommandProperty, value);

    /// <summary>
    /// Gets the optional parameter passed to the double-click command.
    /// </summary>
    public static object? GetCommandParameter(DependencyObject obj) => obj.GetValue(CommandParameterProperty);

    /// <summary>
    /// Sets the optional parameter passed to the double-click command.
    /// </summary>
    public static void SetCommandParameter(DependencyObject obj, object? value) => obj.SetValue(CommandParameterProperty, value);

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Control control)
        {
            return;
        }

        control.MouseDoubleClick -= OnControlMouseDoubleClick;
        if (e.NewValue is ICommand)
        {
            control.MouseDoubleClick += OnControlMouseDoubleClick;
        }
    }

    private static void OnControlMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || sender is not Control control)
        {
            return;
        }

        if (control is ItemsControl itemsControl && e.OriginalSource is DependencyObject source && itemsControl.ContainerFromElement(source) is null)
        {
            return;
        }

        ICommand? command = GetCommand(control);
        object? parameter = GetCommandParameter(control);
        if (command is not null && command.CanExecute(parameter))
        {
            command.Execute(parameter);
            e.Handled = true;
        }
    }
}