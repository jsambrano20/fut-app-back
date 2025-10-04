using Futfinder.Services;
using Futfinder.Services.Interfaces;

namespace Futfinder.Middleware
{
    public static class ServicesRegister
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IAppService<,>), typeof(AppService<,>));
            services.AddScoped<IUsuarioAppService, UsuarioAppService>();

            return services;
        }
    }
}
