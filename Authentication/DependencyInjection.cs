using Application;
using Infrastructure; // Add this using directive if AddInfrastructureDI is defined in the Infrastructure namespace

namespace Authentication
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthenticationDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddInfrastructureDI(configuration)
                .AddApplicationDI();
            return services;
        }
    }
}
