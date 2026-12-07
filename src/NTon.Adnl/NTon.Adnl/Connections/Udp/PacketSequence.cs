using NTon.Adnl.TL;
using NTon.Logging;

namespace NTon.Adnl.Connections.Udp;

public class PacketSequence(int startTime, ILogger? logger = null)
{
    public const int SeqNoWindow = 64;
    public const int ReinitDateWindow = 60;
    public int StartTime { get; } = startTime;
    public ulong SeqNo { get; private set; }
    public ulong ConfirmSeqNo { get; private set; }
    public ulong AskSeqNo { get; private set; }
    public ulong ReceivedSeqNoMask { get; private set; }
    public int ReinitDate { get; private set; }

    private readonly Lock _syncRoot = new();
    public ulong GetNextSeqNo()
    {
        lock (_syncRoot)
            return ++SeqNo;
    }
    public CheckResult CheckIncomingPacket(PacketContents packet)
        => CheckPacketParams(packet.DstReinitDate, packet.ReinitDate, packet.SeqNo, packet.ConfirmSeqNo);
    public CheckResult CheckIncomingPacket(PacketContentsSlim packet)
        => CheckPacketParams(packet.DstReinitDate, packet.ReinitDate, packet.SeqNo, packet.ConfirmSeqNo);
    private CheckResult CheckPacketParams(int? dstReinitDate, int? reinitDate, ulong? seqNo, ulong? confirmSeqNo)
    {
        CheckResult checkResult = CheckResult.Accept;

        if (dstReinitDate.HasValue && !CheckDstReinitDate(dstReinitDate.Value, out checkResult))
            return checkResult;

        lock (_syncRoot)
        {
            if (reinitDate.HasValue && !Reinit(reinitDate.Value, out checkResult))
                return checkResult;

            if (!seqNo.HasValue || !CheckSeqNo(seqNo.Value))
                return CheckResult.Drop;

            if (confirmSeqNo.HasValue && !CheckConfirmSeqNo(confirmSeqNo.Value))
                return CheckResult.Drop;
        }

        return checkResult;
    }
    public bool Reinit(int reinitDate, out CheckResult checkResult)
    {
        if (reinitDate > 0)
        {
            if (reinitDate > (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + ReinitDateWindow)
            {
                checkResult = CheckResult.Drop;

#if DEBUG
                logger?.Debug($"Packet dropped: too new peer reinit date {reinitDate}.");
#endif

                return false;
            }

            int currentReinitDate = ReinitDate;

            if (currentReinitDate == 0)
            {
                ReinitDate = reinitDate;
            }
            else if (reinitDate > currentReinitDate)
            {
                checkResult = CheckResult.Reinit;
                ReinitDate = reinitDate;
                ConfirmSeqNo = 0;
                SeqNo = 0;
                AskSeqNo = 0;
                ReceivedSeqNoMask = 0;

#if DEBUG
                logger?.Debug($"Forced reinit to date {reinitDate}.");
#endif

                return true;
            }
            else if (reinitDate < currentReinitDate)
            {
                checkResult = CheckResult.Drop;

#if DEBUG
                logger?.Debug(
                    $"Packet dropped: old peer reinit date {reinitDate} (current: {currentReinitDate})."
                );
#endif

                return false;
            }
        }

        checkResult = CheckResult.Accept;

        return true;
    }
    private bool CheckDstReinitDate(int dstReinitDate, out CheckResult checkResult)
    {
        int startTime = StartTime;

        if (dstReinitDate > 0 && dstReinitDate != startTime)
        {
            if (dstReinitDate > startTime)
            {
                checkResult = CheckResult.Drop;

#if DEBUG
                logger?.Debug($"Packet dropped: too new our reinit date {startTime} (packet: {dstReinitDate}).");
#endif

                return false;
            }

            checkResult = CheckResult.DstReinit;

            return false;
        }

        checkResult = CheckResult.Accept;

        return true;
    }
    private bool CheckSeqNo(ulong seqNo)
    {
        if (seqNo == 0)
            return false;

        ulong confirmSeqNo = ConfirmSeqNo;

        if (seqNo == confirmSeqNo)
        {
#if DEBUG
            logger?.Debug($"Packet dropped: duplicate seqno {seqNo}.");
#endif

            return false;
        }

        if (seqNo < confirmSeqNo)
        {
            int diff = (int)(confirmSeqNo - seqNo);
            ulong currentMask = ReceivedSeqNoMask;
            ulong receivedMask = 1UL << diff;

            if (diff >= SeqNoWindow)
            {
#if DEBUG
                logger?.Debug($"Packet dropped: too old seqno {seqNo} (current: {confirmSeqNo}).");
#endif

                return false;
            }

            if ((currentMask & receivedMask) != 0)
            {
#if DEBUG
                logger?.Debug($"Packet dropped: duplicate seqno {seqNo}.");
#endif

                return false;
            }

            ReceivedSeqNoMask |= receivedMask;
        }
        else
        {
            ConfirmSeqNo = seqNo;
            int diff = (int)(seqNo - confirmSeqNo);

            if (diff >= SeqNoWindow)
            {
                ReceivedSeqNoMask = 1;
            }
            else
            {
                ReceivedSeqNoMask <<= diff;
                ReceivedSeqNoMask |= 1;
            }
        }

        return true;
    }
    private bool CheckConfirmSeqNo(ulong confirmSeqNo)
    {
        if (confirmSeqNo > 0)
        {
            ulong seqNo = SeqNo;

            if (confirmSeqNo > seqNo)
            {
#if DEBUG
                logger?.Debug($"Packet dropped: confirm_seqno {confirmSeqNo} > our seqno {seqNo}.");
#endif

                return false;
            }

            if (confirmSeqNo > AskSeqNo)
                AskSeqNo = confirmSeqNo;
        }

        return true;
    }
    public enum CheckResult
    {
        Accept,
        Drop,
        Reinit,
        DstReinit
    }
}