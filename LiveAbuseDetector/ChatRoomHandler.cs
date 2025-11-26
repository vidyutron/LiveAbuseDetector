using LiveAbuseDetector.Domain;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;

namespace LiveAbuseDetector
{
    public class ChatRoomHandler
    {
        private readonly IAbuseFilter _filter;

        private readonly ConcurrentDictionary<string, WebSocket> _clients
            = new();

        public ChatRoomHandler(IAbuseFilter filter)
        {
            _filter = filter;
        }

        public async Task HandleAsync(WebSocket socket)
        {
            string id = Guid.NewGuid().ToString();
            _clients[id] = socket;

            var buffer = new byte[4096];

            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(
                    buffer,
                    CancellationToken.None
                );

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                var cleaned = _filter.Filter(message);

                await BroadcastAsync(cleaned);
            }

            _clients.TryRemove(id, out _);
            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", default);
        }

        private Task BroadcastAsync(string message)
        {
            var data = Encoding.UTF8.GetBytes(message);
            var tasks = _clients.Values
                .Where(s => s.State == WebSocketState.Open)
                .Select(s => s.SendAsync(data, WebSocketMessageType.Text, true, default));

            return Task.WhenAll(tasks);
        }
    }

}
