using System.Collections.Concurrent;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Tests.Helpers;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlUdp;

public class PacketSequenceTest
{
    public TestLoggerFactory TestLoggerFactory { get; } = new();
    private readonly int _startTime = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    private readonly PacketSequence _packetSequence;
    public PacketSequenceTest()
    {
        _packetSequence = new PacketSequence(_startTime, TestLoggerFactory.Default);

        Assert.Equal(0UL, _packetSequence.SeqNo);
        Assert.Equal(0UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(0UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(0, _packetSequence.ReinitDate);
    }

    [Fact]
    public void IncrementSequence()
    {
        for (ulong i = 1; i <= 3; i++)
        {
            Assert.Equal(i, _packetSequence.GetNextSeqNo());
            Assert.Equal(i, _packetSequence.SeqNo);
            Assert.Equal(0UL, _packetSequence.ConfirmSeqNo);
            Assert.Equal(0UL, _packetSequence.AskSeqNo);
            Assert.Equal(0UL, _packetSequence.ReceivedSeqNoMask);
            Assert.Equal(0, _packetSequence.ReinitDate);
        }
    }

    [Fact]
    public async Task ReinitDateTooNew()
    {
        int reinitDate = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + PacketSequence.ReinitDateWindow + 1;
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: too new peer reinit date {reinitDate}."
        );

        Assert.Equal(PacketSequence.CheckResult.Drop, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { ReinitDate = reinitDate }
        ));
        await assertTask;
    }

    [Fact]
    public void ReinitFromZeroDate()
    {
        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 1 }
        ));
        _packetSequence.GetNextSeqNo();

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(0, _packetSequence.ReinitDate);

        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 2, ReinitDate = 1000 }
        ));

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(2UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(3UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);
    }

    [Fact]
    public async Task ReinitFromNonZeroDate()
    {
        int reinitDate = 2000;
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Forced reinit to date {reinitDate}."
        );
        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { ReinitDate = 1000, SeqNo = 1 }
        ));
        _packetSequence.GetNextSeqNo();

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);
        Assert.False(assertTask.IsCompleted);

        Assert.Equal(PacketSequence.CheckResult.Reinit, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 1, ReinitDate = reinitDate }
        ));

        Assert.Equal(0UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(2000, _packetSequence.ReinitDate);
        await assertTask;
    }

    [Fact]
    public async Task ReinitOldDate()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: old peer reinit date 500 (current: 1000)."
        );

        _packetSequence.GetNextSeqNo();
        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { ReinitDate = 1000, SeqNo = 1 }
        ));

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(1000, _packetSequence.ReinitDate);
        Assert.False(assertTask.IsCompleted);

        Assert.Equal(PacketSequence.CheckResult.Drop, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 2, ReinitDate = 500 }
        ));

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(1000, _packetSequence.ReinitDate);
        await assertTask;
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void ReinitInvalidDate(int reinitDate)
    {
        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { ReinitDate = 1000, SeqNo = 1 }
        ));
        _packetSequence.GetNextSeqNo();

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);

        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 2, ReinitDate = reinitDate }
        ));

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(2UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(3UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);
    }

    [Fact]
    public void ReinitSameDate()
    {
        int reinitDate = 1000;
        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { ReinitDate = reinitDate, SeqNo = 1 }
        ));
        _packetSequence.GetNextSeqNo();

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);

        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { SeqNo = 2, ReinitDate = reinitDate }
        ));

        Assert.Equal(1UL, _packetSequence.SeqNo);
        Assert.Equal(2UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(0UL, _packetSequence.AskSeqNo);
        Assert.Equal(3UL, _packetSequence.ReceivedSeqNoMask);
        Assert.Equal(1000, _packetSequence.ReinitDate);
    }

    [Fact]
    public async Task DstReinitDateGeatherThanStartTime()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: too new our reinit date {_startTime} (packet: {_startTime + 1})."
        );

        Assert.Equal(PacketSequence.CheckResult.Drop, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { DstReinitDate = _startTime + 1, SeqNo = 1 }
        ));
        await assertTask;

        Assert.Equal(PacketSequence.CheckResult.Accept, _packetSequence.CheckIncomingPacket(
            new PacketContentsSlim { DstReinitDate = _startTime, SeqNo = 2 }
        ));
    }

    [Fact]
    public void IncrementConfirmSeqNo()
    {
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0UL)]
    [InlineData(1UL)]
    public void SeqNoInvalid(ulong? seqNo)
    {
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );
        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = seqNo })
        );
    }

    [Fact]
    public async Task SeqNoDuplicate()
    {
        ulong seqNo = 1;
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: duplicate seqno {seqNo}."
        );

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = seqNo })
        );
        Assert.False(assertTask.IsCanceled);
        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = seqNo })
        );
        await assertTask;
    }

    [Fact]
    public async Task SeqNoOutsideWindow()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: too old seqno 1 (current: {PacketSequence.SeqNoWindow + 1})."
        );

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = PacketSequence.SeqNoWindow + 1 })
        );
        Assert.False(assertTask.IsCanceled);
        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );

        await assertTask;
    }

    [Fact]
    public void ConfirmSeqNoValid()
    {
        for (int i = 0; i < 3; i++)
            _packetSequence.GetNextSeqNo();

        Assert.Equal(3UL, _packetSequence.SeqNo);
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim
            {
                SeqNo = 1,
                ConfirmSeqNo = 2
            })
        );
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim
            {
                SeqNo = 2,
                ConfirmSeqNo = 3
            })
        );
    }

    [Fact]
    public async Task ConfirmSeqNoInvalid()
    {
        ulong seqNo = 1;
        ulong confirmSeqNo = 5;
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Packet dropped: confirm_seqno {confirmSeqNo} > our seqno {seqNo}."
        );

        _packetSequence.GetNextSeqNo();

        Assert.Equal(seqNo, _packetSequence.SeqNo);
        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim
            {
                SeqNo = seqNo,
                ConfirmSeqNo = confirmSeqNo
            })
        );
        await assertTask;
    }

    [Fact]
    public void BitmaskCheck()
    {
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 8 })
        );
        Assert.Equal(129UL, _packetSequence.ReceivedSeqNoMask);

        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );
        Assert.Equal(129UL, _packetSequence.ReceivedSeqNoMask);

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 2 })
        );
        Assert.Equal(193UL, _packetSequence.ReceivedSeqNoMask);

        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 8 })
        );
        Assert.Equal(193UL, _packetSequence.ReceivedSeqNoMask);
    }

    [Fact]
    public void BitmaskRollover()
    {
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 1 })
        );
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = 65 })
        );
        Assert.Equal(1UL, _packetSequence.ReceivedSeqNoMask);
    }

    [Fact]
    public void BothSeqNoAndConfirmSeqNo()
    {
        _packetSequence.GetNextSeqNo();
        _packetSequence.GetNextSeqNo();

        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim
            {
                SeqNo = 1,
                ConfirmSeqNo = 1
            })
        );
        Assert.Equal(1UL, _packetSequence.ConfirmSeqNo);
        Assert.Equal(1UL, _packetSequence.AskSeqNo);
    }

    [Fact]
    public async Task ConcurrentAccess()
    {
        List<Task> tasks = [];
        ConcurrentBag<PacketSequence.CheckResult> results = [];

        for (int i = 0; i < 1000; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                PacketContentsSlim packet = new() { SeqNo = 1 };
                results.Add(_packetSequence.CheckIncomingPacket(packet));
            }, TestContext.Current.CancellationToken));
        }

        await Task.WhenAll([.. tasks]);

        Assert.Single(results, r => r == PacketSequence.CheckResult.Accept);
        Assert.Equal(999, results.Count(r => r == PacketSequence.CheckResult.Drop));
    }

    [Fact]
    public void MaxSeqNo()
    {
        Assert.Equal(
            PacketSequence.CheckResult.Accept,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim { SeqNo = ulong.MaxValue })
        );
    }

    [Fact]
    public void AllPropertiesAreNull()
    {
        Assert.Equal(
            PacketSequence.CheckResult.Drop,
            _packetSequence.CheckIncomingPacket(new PacketContentsSlim())
        );
    }
}