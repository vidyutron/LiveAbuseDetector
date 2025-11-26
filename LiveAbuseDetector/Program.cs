using LiveAbuseDetector.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register all services (Trie, AbuseFilter, loader, ChatRoomHandler, hosted service)
builder.Services.AddChatServiceServices();

var app = builder.Build();

app.UseWebSockets();
// Map HTTP + WebSocket endpoints
app.MapChatServerEndpoints();

app.Run();