using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using VPowerProbetag.Services;


namespace VPowerProbetag.Config
{

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            var typen = typeof(BaseService).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(BaseService)));

            foreach (var typ in typen)
                services.AddScoped(typ);

            services.AddValidatorsFromAssemblyContaining<BaseService>();

            return services;
        }
    }
}
