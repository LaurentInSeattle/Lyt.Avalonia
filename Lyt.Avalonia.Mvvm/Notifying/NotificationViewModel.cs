namespace Lyt.Avalonia.Mvvm.Notifying;

public sealed partial class NotificationViewModel : ViewModel<NotificationView>
{
    private const int NoDelay = 0;
    private const int MinDelay = 1_000;
    private const int MaxDelay = 60_000;

    internal readonly Guid MessageId;
    private readonly NotificationsPanelViewModel parent;

    [ObservableProperty]
    public partial SolidColorBrush ColorLevel { get; set; } = InformationLevel.Info.ToBrush();

    [ObservableProperty]
    public partial StreamGeometry IconGeometry { get; set; } = InformationLevel.Info.ToIconGeometry();

    [ObservableProperty]
    public partial string? Title { get; set; }

    [ObservableProperty]
    public partial string? Message { get; set; }

    private DispatcherTimer? dismissTimer;

    public NotificationViewModel(NotificationsPanelViewModel parent, NotificationMessage notificationMessage)
    {
        this.parent = parent;
        this.MessageId = notificationMessage.MessageId; 
        if( notificationMessage.LocalizationRequired)
        {
            this.Title = this.Localize(notificationMessage.Title);
            this.Message = this.Localize(notificationMessage.Message);
        }
        else
        {
            this.Title = notificationMessage.Title;
            this.Message = notificationMessage.Message;
        }

        this.IconGeometry = notificationMessage.Level.ToIconGeometry();
        this.ColorLevel = notificationMessage.Level.ToBrush();
        int dismissDelay = notificationMessage.DismissDelay;
        if (dismissDelay == NotificationViewModel.NoDelay)
        {
            // dismiss on click or explicit request: No timers, all done  
            return; 
        }

        // auto dismiss after delay
        if (dismissDelay < NotificationViewModel.MinDelay)
        {
            dismissDelay = NotificationViewModel.MinDelay;
        }
        else if (dismissDelay > NotificationViewModel.MaxDelay)
        {
            dismissDelay = NotificationViewModel.MaxDelay;
        }

        this.StopTimer();
        this.dismissTimer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromMilliseconds(dismissDelay),
            IsEnabled = true,
        };
        this.dismissTimer.Tick += this.DismissTimerTick;
    }

    ~NotificationViewModel() => this.StopTimer(); 

    [RelayCommand]
    public void OnDismiss() => this.Dismiss();

    public void Dismiss()
    {
        this.StopTimer();
        this.parent.Dismiss(this);
    }

    private void DismissTimerTick(object? _, EventArgs e) => this.Dismiss();

    private void StopTimer()
    {
        this.dismissTimer?.Stop();
        this.dismissTimer = null;
    }
}
