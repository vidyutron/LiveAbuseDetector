using LiveAbuseDetector.Domain;
using LiveAbuseDetector.Models;

namespace LiveAbuseDetector.Endpoints
{
    public static class FilterEndpoints
    {
        public static IEndpointRouteBuilder MapFilterEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/filter", (FilterRquest req, IAbuseFilter service) =>
            {
                var cleaned = service.Filter(req.message);
                return Results.Ok(new { req.message, cleaned });
            });

            return app;
        }
    }
}
