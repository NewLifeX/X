using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using NewLife.Data;
using NewLife.Net;
using Xunit;

namespace XUnitTest.Net;

/// <summary>Concurrent UDP sends: several threads send through one listening socket at the same time</summary>
/// <remarks>
/// The kernel sends each datagram whole, so the send path takes no lock. Over real UDP sockets, these tests check that:
/// 1. each client gets only its own datagrams, whole, and in the order each thread sent them;
/// 2. turning broadcast on partway through does not affect unicast sends in progress;
/// 3. closing the server partway through makes senders get -1, with no exception and no hang.
/// </remarks>
[Collection("Net.D")]
public class UdpServerConcurrentSendTests
{
    private const Int32 ClientCount = 4;
    private const Int32 SendersPerClient = 2;
    private const Int32 Window = 32;
    private const Int32 HeaderSize = 12;

    /// <summary>Receiver: checks the owner, order and content of every datagram</summary>
    private sealed class Receiver : IDisposable
    {
        public readonly Socket Socket = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        public readonly Int32[] Received = new Int32[SendersPerClient];
        public String? Error;
        private readonly Int32 _index;

        public Receiver(Int32 index)
        {
            _index = index;
            Socket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
            Socket.ReceiveTimeout = 10_000;
        }

        public IPEndPoint EndPoint => (IPEndPoint)Socket.LocalEndPoint!;

        public void Run(Int32 total)
        {
            var buf = new Byte[4096];
            try
            {
                for (var i = 0; i < total; i++)
                {
                    var n = Socket.Receive(buf);
                    var client = BinaryPrimitives.ReadInt32LittleEndian(buf);
                    var sender = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(4));
                    var seq = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(8));

                    if (client != _index) throw new InvalidOperationException($"client {_index} received a datagram meant for client {client}");
                    if (seq != Received[sender]) throw new InvalidOperationException($"sender {sender}: expected sequence {Received[sender]}, got {seq}");
                    if (n != GetSize(seq)) throw new InvalidOperationException($"expected length {GetSize(seq)}, got {n}");
                    if (buf.AsSpan(HeaderSize, n - HeaderSize).IndexOfAnyExcept(GetFill(client, sender, seq)) >= 0) throw new InvalidOperationException("content mixed with another datagram");

                    Volatile.Write(ref Received[sender], seq + 1);
                }
            }
            catch (Exception ex)
            {
                Volatile.Write(ref Error, ex.Message);
            }
        }

        public void Dispose() => Socket.Dispose();
    }

    private static Int32 GetSize(Int32 seq) => HeaderSize + 1 + seq * 37 % 1200;

    private static Byte GetFill(Int32 client, Int32 sender, Int32 seq) => (Byte)(client * 31 + sender * 7 + seq);

    private static void Fill(Byte[] buf, Int32 client, Int32 sender, Int32 seq)
    {
        BinaryPrimitives.WriteInt32LittleEndian(buf, client);
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(4), sender);
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(8), seq);
        buf.AsSpan(HeaderSize, GetSize(seq) - HeaderSize).Fill(GetFill(client, sender, seq));
    }

    private static Int32 Send(UdpServer server, String entry, Byte[] buf, Int32 size, IPEndPoint remote) => entry switch
    {
        "segment" => server.OnSend(new ArraySegment<Byte>(buf, 0, size), remote),
        "span" => server.OnSend(new ReadOnlySpan<Byte>(buf, 0, size), remote),
        "packet" => server.OnSend(new ArrayPacket(buf, 0, size), remote),
        // Chained packet: header and content are separate segments
        "chain" => server.OnSend(new ArrayPacket(buf, 0, HeaderSize) { Next = new ArrayPacket(buf, HeaderSize, size - HeaderSize) }, remote),
        _ => throw new ArgumentOutOfRangeException(nameof(entry)),
    };

    private static void RunConcurrentSend(String entry, Int32 count, Boolean broadcast)
    {
        using var server = new UdpServer { Local = new NetUri(NetType.Udp, IPAddress.Any, 0) };
        Assert.True(server.Open());

        var receivers = Enumerable.Range(0, ClientCount).Select(e => new Receiver(e)).ToArray();
        var errors = new ConcurrentQueue<String>();
        var threads = new List<Thread>();
        using var start = new Barrier(ClientCount * SendersPerClient + (broadcast ? 1 : 0));

        foreach (var receiver in receivers)
        {
            threads.Add(new Thread(() => receiver.Run(count * SendersPerClient)));
        }

        for (var i = 0; i < ClientCount * SendersPerClient; i++)
        {
            var client = i / SendersPerClient;
            var sender = i % SendersPerClient;
            threads.Add(new Thread(() =>
            {
                var receiver = receivers[client];
                var remote = receiver.EndPoint;
                var buf = new Byte[4096];
                start.SignalAndWait();

                for (var seq = 0; seq < count; seq++)
                {
                    // Limit datagrams in flight, so a full receive buffer does not cause losses unrelated to sending
                    while (seq - Volatile.Read(ref receiver.Received[sender]) >= Window)
                    {
                        if (Volatile.Read(ref receiver.Error) != null) return;
                        Thread.Yield();
                    }

                    Fill(buf, client, sender, seq);
                    var size = GetSize(seq);
                    var rs = Send(server, entry, buf, size, remote);
                    if (rs != size)
                    {
                        errors.Enqueue($"sending {size} bytes returned {rs}");
                        return;
                    }
                }
            }));
        }

        if (broadcast)
        {
            threads.Add(new Thread(() =>
            {
                // An address ending in 255 turns broadcast on while unicast sends are running
                using var idle = new Receiver(-1);
                var remote = new IPEndPoint(IPAddress.Parse("127.255.255.255"), idle.EndPoint.Port);
                start.SignalAndWait();
                for (var i = 0; i < count; i++) server.OnSend(new Byte[16], 0, 16, remote);
            }));
        }

        try
        {
            foreach (var th in threads) { th.IsBackground = true; th.Start(); }
            foreach (var th in threads) Assert.True(th.Join(60_000), "concurrent sends did not finish in time");

            Assert.All(receivers, e => Assert.Null(e.Error));
            Assert.Empty(errors);
            Assert.All(receivers, e => Assert.All(e.Received, n => Assert.Equal(count, n)));
            if (broadcast) Assert.True(server.Client!.EnableBroadcast);
        }
        finally
        {
            foreach (var receiver in receivers) receiver.Dispose();
        }
    }

    [Theory(DisplayName = "UDP concurrent send: many threads and clients, intact and in order")]
    [InlineData("segment")]
    [InlineData("span")]
    [InlineData("packet")]
    [InlineData("chain")]
    public void ConcurrentSend_ManyRemotes_IntactAndOrdered(String entry) => RunConcurrentSend(entry, 2_000, false);

    [Fact(DisplayName = "UDP concurrent send: broadcast enabled midway, unicast unaffected")]
    public void ConcurrentSend_BroadcastEnabledMidway_UnicastUnaffected() => RunConcurrentSend("span", 2_000, true);

    [Fact(DisplayName = "UDP concurrent send: server closed midway, returns -1 without exception or hang")]
    public void ConcurrentSend_ServerClosedMidway_ReturnsMinusOne()
    {
        for (var round = 0; round < 20; round++)
        {
            using var receiver = new Receiver(0);
            using var server = new UdpServer { Local = new NetUri(NetType.Udp, IPAddress.Loopback, 0) };
            Assert.True(server.Open());

            var remote = receiver.EndPoint;
            var errors = new ConcurrentQueue<Exception>();
            var sent = 0;
            var threads = Enumerable.Range(0, 8).Select(_ => new Thread(() =>
            {
                var buf = new Byte[64];
                try
                {
                    while (server.OnSend(buf, 0, buf.Length, remote) == buf.Length) Interlocked.Increment(ref sent);
                }
                catch (Exception ex) { errors.Enqueue(ex); }
            })
            { IsBackground = true }).ToArray();
            foreach (var th in threads) th.Start();

            Assert.True(SpinWait.SpinUntil(() => Volatile.Read(ref sent) > 100, 10_000));
            server.Close("test");

            foreach (var th in threads) Assert.True(th.Join(10_000), "sender thread did not exit after close");
            Assert.Empty(errors);
            Assert.Equal(-1, server.OnSend(new Byte[64], 0, 64, remote));
        }
    }
}
