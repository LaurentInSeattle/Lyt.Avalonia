namespace Lyt.Avalonia.Mvvm.Notifying;

using Lyt.Framework.Interfaces.Notifying;

public sealed class Notifyer : INotify
{
    private readonly ILogger logger;
    private readonly bool breakOnError;

    public Notifyer(ILogger logger, bool breakOnError = true)
    {
        this.logger = logger;
        this.breakOnError = breakOnError;
    }

    public Guid Notify(
        string title,
        string message,
        int dismissDelay = 2500,
        InformationLevel level = InformationLevel.Info,
        bool localizationRequired = true)
    {
        if (Debugger.IsAttached && this.breakOnError && (level == InformationLevel.Error))
        {
            Debugger.Break();
        }

        string logMessage = "  -> Notify :  " + title + " - " + message;
        Debug.WriteLine(logMessage);
        switch (level)
        {
            default:
            case InformationLevel.Success:
            case InformationLevel.Info:
                this.logger.Info(logMessage);
                break;

            case InformationLevel.Warning:
                this.logger.Warning(logMessage);
                break;

            case InformationLevel.Error:
                this.logger.Error(logMessage);
                break;
        }

        var messageId = Guid.NewGuid();
        NotificationMessage notificationMessage =
            new(messageId, title, message, dismissDelay, level, localizationRequired);
        notificationMessage.Publish();
        return messageId;
    }

    public void Dismiss(Guid messageId)
    {
        DismissNotificationMessage dismissNotificationMessage = new(messageId);
        dismissNotificationMessage.Publish();
    }
}
