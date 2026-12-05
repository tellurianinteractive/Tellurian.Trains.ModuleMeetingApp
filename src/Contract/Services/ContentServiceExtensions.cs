using Microsoft.Extensions.DependencyInjection;

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public static class ContentServiceExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IContentService"/> as scoped, using the registered <see cref="HttpClient"/>.
        /// </summary>
        public IServiceCollection AddContentService() => services.AddScoped<IContentService, ContentService>();
    }
}
