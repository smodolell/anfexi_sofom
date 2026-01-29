using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Contratos.Services;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Factories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Coordinators;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Seguro;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Factories;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;
using Anfx.Profuturo.Sofom.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Anfx.Profuturo.Sofom.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {

        services.AddValidatorsFromAssemblyContaining<Dummy>();
        // Register MediatR for CQRS pattern    
        services.AddMediatR(configuration=> {
            configuration.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
        // Register AutoMapper for object mapping     
        services.AddAutoMapper(Assembly.GetExecutingAssembly());


        // Calculadora strategies 
        services.AddScoped<ICalculoHelper, CalculoHelper>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraCapacidadDescuento>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraCapacidadDescuento_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPension>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPension_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoPrestamo_IMSS>();
        services.AddScoped<ICalculadoraStrategy, CalculadoraMontoDepositar_IMSS>();

        // Estrategias de seguro 
        services.AddScoped<ISeguroStrategy, SeguroPiramidalStrategy>();
        services.AddScoped<ISeguroStrategy, SeguroGastosFunerariosStrategy>();
        services.AddScoped<ISeguroStrategy, SinSeguroStrategy>();

        services.AddScoped<ICotizadorService, CotizadorService>();
        services.AddScoped<ISolicitudService, SolicitudService>();
        services.AddScoped<ITablaAmortizacionService, TablaAmortizacionService>();
        services.AddScoped<IFolioService, FolioService>();
        services.AddScoped<IReestructuracionService, ReestructuracionService>();

        // Registrar factory y coordinador
        services.AddScoped<ICalculadoraStrategyFactory, CalculadoraStrategyFactory>();
        services.AddScoped<CotizacionCoordinator>();



        services.AddTransient(typeof(ISagaOrchestrator<>), typeof(SagaOrchestrator<>));

        //Solicitud
        services.AddScoped<ISolicitudSagaFactory, SolicitudSagaFactory>();
        services.AddScoped<ActualizarFaseReestructuraStep>();
        services.AddScoped<ActualizarFaseStep>();
        services.AddScoped<ActualizarSolicitanteStep>();
        services.AddScoped<ActualizarSolicitudReestructuraStep>();
        services.AddScoped<BuscarColoniaStep>();
        services.AddScoped<CrearExpedienteStep>();
        services.AddScoped<CrearSolicitanteStep>();
        services.AddScoped<CreateSolicitudContext>();
        services.AddScoped<GeneraUsuarioOneClicStep>();
        services.AddScoped<GuardarDatosAdicionalesStep>();

        return services; 
    }
}
class Dummy { }