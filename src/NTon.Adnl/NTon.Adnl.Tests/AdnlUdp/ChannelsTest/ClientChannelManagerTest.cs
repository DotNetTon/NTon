using Moq;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Tests.Helpers;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class ClientChannelManagerTest : IDisposable
{
    private static readonly PubED25519 _ourPublicKey = new() { Key = Hash.CreateRandom() };
    private static readonly PubED25519 _peerPublicKey = new() { Key = Hash.CreateRandom() };
    private readonly TestLoggerFactory _testLoggerFactory = new();
    private readonly Mock<IClientChannelStorage> _channelStorage = new();
    private readonly ClientChannelManager _channelManager;
    private bool _isDisposed;
    public ClientChannelManagerTest()
    {
        _channelManager = new(
            _ourPublicKey,
            _peerPublicKey,
            _channelStorage.Object,
            _testLoggerFactory.Default
        );
    }

    [Fact]
    public void IncomingChannelRequest() => CreateByIncomingRequest();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    public void IncomingChannelRequestRepeat(int date)
    {
        AdnlCreateChannel firstCreateChannel = CreateByIncomingRequest();
        AdnlCreateChannel createChannel = firstCreateChannel with { Date = date };
        AdnlConfirmChannel? confirmChannel = _channelManager.OnCreateChannel(createChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.NotNull(confirmChannel);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.PeerKey);
        Assert.Equal(createChannel.Key, confirmChannel.PeerKey);
        Assert.Equal(_channelManager.OurCreateDate, confirmChannel.Date);

        if (date > firstCreateChannel.Date)
            Assert.Equal(date, _channelManager.PeerCreateDate);
        else
            Assert.Equal(firstCreateChannel.Date, _channelManager.PeerCreateDate);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(100)]
    [InlineData(1000)]
    public async Task TooNewIncomingRequest(int offset)
    {
        int date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + offset;
        Task assertTask = _testLoggerFactory.Default.AssertLog(
            $"Received too new create channel message. Date is {date}."
        );
        AdnlCreateChannel createChannel = new()
        {
            Key = Hash.CreateRandom(),
            Date = date
        };

        _channelManager.OnCreateChannel(createChannel);

        await assertTask;

        Assert.Null(_channelManager.Channel);
    }

    [Fact]
    public void UpdateChannelByIncomingRequest()
    {
        AdnlCreateChannel firstCreateChannel = CreateByIncomingRequest();
        Hash oldKey = _channelManager.Channel!.GetChannelKey();
        AdnlCreateChannel createChannel = firstCreateChannel with
        {
            Key = Hash.CreateRandom(),
            Date = firstCreateChannel.Date + 1
        };
        AdnlConfirmChannel? confirmChannel = _channelManager.OnCreateChannel(createChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.NotNull(confirmChannel);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.PeerKey);
        Assert.Equal(createChannel.Key, confirmChannel.PeerKey);
        Assert.Equal(_channelManager.OurCreateDate, confirmChannel.Date);
        Assert.Equal(createChannel.Date, _channelManager.PeerCreateDate);
        _channelStorage.Verify(x => x.Update(oldKey, _channelManager.Channel.GetChannelKey()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void OutdatedIncomingUpdateRequest(int date)
    {
        AdnlCreateChannel firstCreateChannel = CreateByIncomingRequest();
        AdnlCreateChannel createChannel = firstCreateChannel with
        {
            Key = Hash.CreateRandom(),
            Date = date
        };
        AdnlConfirmChannel? confirmChannel = _channelManager.OnCreateChannel(createChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.NotNull(confirmChannel);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.PeerKey);
        Assert.Equal(firstCreateChannel.Key, confirmChannel.PeerKey);
        Assert.Equal(_channelManager.OurCreateDate, confirmChannel.Date);
        Assert.Equal(firstCreateChannel.Date, _channelManager.PeerCreateDate);
    }

    [Fact]
    public void IncomingChannelRequestAfterDispose()
    {
        _channelManager.Dispose();

        AdnlCreateChannel createChannel = new()
        {
            Key = Hash.CreateRandom(),
            Date = 1
        };
        AdnlConfirmChannel? confirmChannel = _channelManager.OnCreateChannel(createChannel);

        Assert.Null(_channelManager.Channel);
        Assert.Null(confirmChannel);
        Assert.Equal(0, _channelManager.PeerCreateDate);
    }

    [Fact]
    public async Task WrongConfirmReceived()
    {
        Task assertTask = _testLoggerFactory.Default.AssertLog(
     "Peer key of the confirm channel message is not equals to our channel public key."
        );
        AdnlConfirmChannel confirmChannel = new()
        {
            Key = Hash.CreateRandom(),
            PeerKey = Hash.CreateRandom(),
            Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        await assertTask;

        Assert.Null(_channelManager.Channel);
    }



    [Fact]
    public void ChannelConfirmed() => CreateByOutgoingRequest();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    public void ChannelConfirmedRepeat(int date)
    {
        AdnlConfirmChannel firstConfirmChannel = CreateByOutgoingRequest();
        AdnlConfirmChannel confirmChannel = firstConfirmChannel with
        {
            Date = date
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.PeerKey);
        Assert.NotEqual(_channelManager.OurCreateDate, confirmChannel.Date);

        if (date > firstConfirmChannel.Date)
            Assert.Equal(date, _channelManager.PeerCreateDate);
        else
            Assert.Equal(firstConfirmChannel.Date, _channelManager.PeerCreateDate);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(100)]
    [InlineData(1000)]
    public async Task TooNewConfirmReceived(int offset)
    {
        int date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + offset;
        Task assertTask = _testLoggerFactory.Default.AssertLog(
            $"Received too new confirm channel message. Date is {date}."
        );
        AdnlConfirmChannel confirmChannel = new()
        {
            Key = Hash.CreateRandom(),
            PeerKey = Hash.CreateRandom(),
            Date = date
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        await assertTask;

        Assert.Null(_channelManager.Channel);
    }

    [Fact]
    public void UpdateChannelByNewConfirm()
    {
        AdnlConfirmChannel firstConfirmChannel = CreateByOutgoingRequest();
        Hash oldKey = _channelManager.Channel!.GetChannelKey();
        AdnlConfirmChannel confirmChannel = firstConfirmChannel with
        {
            Key = Hash.CreateRandom(),
            Date = firstConfirmChannel.Date + 1
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.NotNull(confirmChannel);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.Key);
        Assert.NotEqual(_channelManager.Channel.PeerChannelKey, firstConfirmChannel.Key);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.PeerKey);
        Assert.NotEqual(_channelManager.OurCreateDate, confirmChannel.Date);
        _channelStorage.Verify(x => x.Update(oldKey, _channelManager.Channel.GetChannelKey()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void OutdatedNewConfirm(int date)
    {
        AdnlConfirmChannel firstConfirmChannel = CreateByOutgoingRequest();
        AdnlConfirmChannel confirmChannel = firstConfirmChannel with
        {
            Key = Hash.CreateRandom(),
            Date = date
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, firstConfirmChannel.Key);
        Assert.NotEqual(_channelManager.Channel.PeerChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.PeerKey);
        Assert.NotEqual(_channelManager.OurCreateDate, confirmChannel.Date);
    }

    [Fact]
    public void ReceiveConfirmAfterDispose()
    {
        _channelManager.Dispose();

        AdnlConfirmChannel confirmChannel = new()
        {
            Key = Hash.CreateRandom(),
            PeerKey = _channelManager.Keys.PublicKey.Key,
            Date = 1
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        Assert.Null(_channelManager.Channel);
    }

    [Fact]
    public void RequestChannel()
    {
        List<IAdnlMessage> messages = [];

        _channelManager.AppendCreateChannelMessage(messages);

        Assert.Null(_channelManager.Channel);
        Assert.Single(messages);
        AdnlCreateChannel createChannel = Assert.IsType<AdnlCreateChannel>(messages[0]);
        Assert.Equal(_channelManager.Keys.PublicKey.Key, createChannel.Key);
        Assert.Equal(_channelManager.OurCreateDate, createChannel.Date);
        Assert.True(createChannel.Date <= (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    }

    [Fact]
    public void RequestChannelConcurrent()
    {
        RequestChannel();
        RequestChannel();
    }

    [Fact]
    public void RequestChannelAfterDispose()
    {
        List<IAdnlMessage> messages = [];

        _channelManager.Dispose();
        _channelManager.AppendCreateChannelMessage(messages);

        Assert.Empty(messages);
        Assert.Null(_channelManager.Channel);
    }

    [Fact]
    public void SkipRequestChannel()
    {
        CreateByIncomingRequest();

        List<IAdnlMessage> messages = [];

        _channelManager.AppendCreateChannelMessage(messages);

        Assert.Empty(messages);
        Assert.NotNull(_channelManager.Channel);
    }

    [Fact]
    public void Reset()
    {
        CreateByIncomingRequest();
        Hash oldKey = _channelManager.Channel!.GetChannelKey();
        _channelManager.Reset();

        Assert.Null(_channelManager.Channel);
        _channelStorage.Verify(x => x.Remove(oldKey));
    }
    private AdnlCreateChannel CreateByIncomingRequest()
    {
        AdnlCreateChannel createChannel = new()
        {
            Key = Hash.CreateRandom(),
            Date = 1
        };
        AdnlConfirmChannel? confirmChannel = _channelManager.OnCreateChannel(createChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.NotNull(confirmChannel);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.PeerKey);
        Assert.Equal(createChannel.Key, confirmChannel.PeerKey);
        Assert.Equal(_channelManager.OurCreateDate, confirmChannel.Date);
        Assert.Equal(createChannel.Date, _channelManager.PeerCreateDate);
        _channelStorage.Verify(x => x.Add(_channelManager.Channel.GetChannelKey()));

        return createChannel;
    }
    private AdnlConfirmChannel CreateByOutgoingRequest()
    {
        AdnlConfirmChannel confirmChannel = new()
        {
            Key = Hash.CreateRandom(),
            PeerKey = _channelManager.Keys.PublicKey.Key,
            Date = 1
        };

        _channelManager.OnConfirmChannel(confirmChannel);

        Assert.NotNull(_channelManager.Channel);
        Assert.Equal(_channelManager.Channel.PeerChannelKey, confirmChannel.Key);
        Assert.Equal(_channelManager.Channel.OurChannelKey, confirmChannel.PeerKey);
        Assert.NotEqual(_channelManager.OurCreateDate, confirmChannel.Date);
        Assert.Equal(confirmChannel.Date, _channelManager.PeerCreateDate);
        _channelStorage.Verify(x => x.Add(_channelManager.Channel.GetChannelKey()));

        return confirmChannel;
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _channelStorage.VerifyNoOtherCalls();
        }

        GC.SuppressFinalize(this);
    }
}