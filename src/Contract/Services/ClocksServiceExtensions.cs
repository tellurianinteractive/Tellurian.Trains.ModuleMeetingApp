using Microsoft.Extensions.DependencyInjection;

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public static class ClocksServiceExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IClocksService"/>, <see cref="IClockAdministratorService"/> and <see cref="IClockService"/>
        /// as one scoped instance, using the registered <see cref="HttpClient"/>.
        /// </summary>
        public IServiceCollection AddClocksService()
        {
            services.AddScoped<IClocksService, ClocksService>();
            services.AddScoped<IClockAdministratorService>(provider => provider.GetRequiredService<IClocksService>());
            services.AddScoped<IClockService>(provider => provider.GetRequiredService<IClocksService>());
            return services;
        }
    }
}
