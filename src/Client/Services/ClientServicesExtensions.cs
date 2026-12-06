namespace Tellurian.Trains.MeetingApp.Client.Services;

internal static class ClientServicesExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddClientServices()
        {
            services.AddSingleton(TimeProvider.System);
            services.AddScoped<IRegistrationsService, RegistrationsService>();
            services.AddScoped<IToastService, ToastService>();
            services.AddScoped<IAppUpdateService, AppUpdateService>();
            return services;
        }
    }
}
