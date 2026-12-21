namespace Lyt.Avalonia.Mvvm.Notifying;

public sealed partial class NotificationsPanelViewModel :
    ViewModel<NotificationsPanelView>,
    IRecipient<NotificationMessage>,
    IRecipient<DismissNotificationMessage>
{
    public ObservableCollection<NotificationViewModel> Notifications { get; set; } = []; 

    public NotificationsPanelViewModel()
    {
        this.Subscribe<NotificationMessage>();
        this.Subscribe<DismissNotificationMessage>();
    }

    public void Receive(NotificationMessage message)
        => Schedule.OnUiThread(60, () => { this.ReceiveOnUiThread(message); }, DispatcherPriority.Background);  

    public void ReceiveOnUiThread(NotificationMessage message)
    {
        var notificationViewModel = new NotificationViewModel(this, message);
        this.Notifications.Add(notificationViewModel);
    }

    public void Receive(DismissNotificationMessage message)
        => Schedule.OnUiThread(60, () => { this.ReceiveOnUiThread(message); }, DispatcherPriority.Background);

    public void ReceiveOnUiThread(DismissNotificationMessage message)
    {
        Guid messageId = message.MessageId;
        var vmToDismiss = 
            (from vm in this.Notifications where vm.MessageId == messageId select vm).FirstOrDefault(); 
        if ( vmToDismiss is not null)
        {
            vmToDismiss.Dismiss(); 
        }
    }

    internal void Dismiss(NotificationViewModel notificationViewModel) 
        => this.Notifications.Remove(notificationViewModel);     
}
