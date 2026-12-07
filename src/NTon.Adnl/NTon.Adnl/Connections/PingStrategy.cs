using NTon.Adnl.TL;

namespace NTon.Adnl.Connections;

public class PingStrategy(
    AdnlClient client,
    TimeSpan pingTimeout,
    Func<long, ITLSchema> pingMessageBuilder,
    CancellationToken cancellationToken
)
{
    public TimeSpan PingTimeout { get; } = pingTimeout;
    public AdnlClient Client { get; } = client;
    public DateTime LastActivity { get; protected set; }
    public TimeSpan MaxTimeout { get; protected set; } = TimeSpan.FromMilliseconds(pingTimeout.TotalMilliseconds * 1.5);
    public TimeSpan MinTimeout { get; protected set; } = TimeSpan.FromMilliseconds(pingTimeout.TotalMilliseconds * 0.75);
    public TimeSpan Latency { get; private set; } = TimeSpan.MaxValue;

    private bool _started;
    public void Start()
    {
        if (_started)
            return;

        _started = true;
        NotifyActivity();
        SetTimer(PingTimeout);
    }
    public void Stop() => _started = false;
    protected virtual void StartPing()
    {
        if (!_started)
            return;

        DateTime now = DateTime.UtcNow;

        if (LastActivity.Add(MaxTimeout) < now)
        {
            OnTimeout();
        }
        else
        {
            if (now - LastActivity > MinTimeout)
            {
                SendPing(now.Ticks);
                SetTimer(PingTimeout);
            }
            else
            {
                TimeSpan nextActivity = LastActivity.Add(PingTimeout) - now;

                SetTimer(nextActivity);
            }
        }
    }
    protected void SetTimer(TimeSpan dueTime)
    {
        Task.Delay(dueTime, cancellationToken)
            .ContinueWith(_ => StartPing(), TaskContinuationOptions.NotOnCanceled);
    }
    protected virtual void OnTimeout() => Client.Disconnect();
    protected virtual void SendPing(long ticks) => Client.SendMessage(pingMessageBuilder(ticks));
    public virtual void NotifyPong(IPingPong pong) => Latency = TimeSpan.FromTicks(DateTime.UtcNow.Ticks - pong.Id);
    public virtual void NotifyActivity() => LastActivity = DateTime.UtcNow;
}