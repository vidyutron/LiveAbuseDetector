using LiveAbuseDetector.Endpoints;

namespace LiveAbuseDetector.Extensions
{
    public static class EndpointRouteBuilderExtensions
    {
        public static IEndpointRouteBuilder MapChatServerEndpoints(
            this IEndpointRouteBuilder app)
        {
            // HTTP endpoint to test filtering
            app.MapFilterEndpoints();

            // WebSocket Chat
            app.MapChatEndpoints();

            return app;
        }
    }
}
