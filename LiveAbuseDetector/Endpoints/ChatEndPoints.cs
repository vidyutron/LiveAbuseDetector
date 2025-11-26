using LiveAbuseDetector.WebSockets;

namespace LiveAbuseDetector.Endpoints
{
    public static class ChatEndpoints
    {
        public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/ws/chat", async (HttpContext context, ChatRoomHandler handler) =>
            {
                if (!context.WebSockets.IsWebSocketRequest)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }

                var socket = await context.WebSockets.AcceptWebSocketAsync();

                await handler.HandleAsync(socket);
            });

            return app;
        }
    }

}
