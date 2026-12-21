namespace Lyt.Avalonia.Mvvm.Notifying;

using Lyt.Framework.Interfaces.Notifying;

public sealed class NullNotifyer : INotify
{
    public Guid Notify(
        string title, 
        string message,
        int dismissDelay = 2500,
        InformationLevel level = InformationLevel.Info, 
        bool localizationRequired = true) 
        => Guid.NewGuid();

    public void Dismiss(Guid messageId) { }
}
