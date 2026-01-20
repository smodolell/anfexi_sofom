using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using AutoMapper;
namespace Anfx.Profuturo.Sofom.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {        // Register MediatR for CQRS pattern    
                services.AddMediatR(configuration=> {

                    configuration.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());

                    });
        // Register AutoMapper for object mapping     
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        return services; 
    }
}
