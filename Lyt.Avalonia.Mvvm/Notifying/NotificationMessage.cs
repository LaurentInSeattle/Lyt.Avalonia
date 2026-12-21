namespace Lyt.Avalonia.Mvvm.Notifying;

public sealed record class NotificationMessage(
    Guid MessageId,
    string Title,
    string Message,
    int DismissDelay = 3500,
    InformationLevel Level = InformationLevel.Info,
    bool LocalizationRequired = true);

public sealed record class DismissNotificationMessage(Guid MessageId);
