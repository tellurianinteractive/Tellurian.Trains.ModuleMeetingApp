using Microsoft.Extensions.DependencyInjection;

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

public static class ClockEventsClientExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IClockEventsClient"/> as scoped, using the registered <see cref="HttpClient"/>.
        /// </summary>
        public IServiceCollection AddClockEventsClient() =>
            services.AddScoped<IClockEventsClient>(provider => new ClockEventsClient(provider.GetRequiredService<HttpClient>()));
    }

    extension(HttpClient http)
    {
        /// <summary>
        /// Creates an <see cref="IClockEventsClient"/> for an app without dependency injection.
        /// </summary>
        public IClockEventsClient CreateClockEventsClient() => new ClockEventsClient(http);
    }
}
