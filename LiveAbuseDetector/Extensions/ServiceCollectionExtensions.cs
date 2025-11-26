using LiveAbuseDetector.Application;
using LiveAbuseDetector.Domain;
using LiveAbuseDetector.Infrastructure;

namespace LiveAbuseDetector.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddChatServiceServices(this IServiceCollection services) {
            services.AddSingleton<Trie>();
            services.AddSingleton<IAbuseFilter, AbuseFilterService>();
            services.AddSingleton<AbuseWordFileLoader>();
            services.AddSingleton<ChatRoomHandler>();
            services.AddHostedService<TrieBootstrapper>();

            return services;
        
        }
    }
}
