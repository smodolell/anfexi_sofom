using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Factories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Coordinators;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Seguro;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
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


        // Calculadora strategies 
        services.AddScoped<ICalculadoraStrategy, CalculadoraCapacidadDescuento>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraCapacidadDescuento_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPensionSueldo>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPensionSueldo_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPrestamo_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoDepositar_IMSS>();

        // Estrategias de seguro 
        services.AddScoped<ISeguroStrategy, SeguroPiramidalStrategy>();
        services.AddScoped<ISeguroStrategy, SeguroGastosFunerariosStrategy>();
        services.AddScoped<ISeguroStrategy, SinSeguroStrategy>();

        // Registrar factory y coordinador
        services.AddScoped<ICalculadoraStrategyFactory, CalculadoraStrategyFactory>();
        services.AddScoped<CotizacionCoordinator>();

        return services; 
    }
}
