using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.Services;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Anfx.Profuturo.Sofom.Infrastructure.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace Anfx.Profuturo.Sofom.Infrastructure;

public static class PersitenceServiceRegistration
{

    public static IServiceCollection AddPersitenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in configuration");

        // Register DbContext with SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.CommandTimeout(30);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3);
                }
            );

            // Enable detailed logging in development
            var environment = configuration["ASPNETCORE_ENVIRONMENT"];
            if (environment?.Equals("Development", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
                options.LogTo(Console.WriteLine, LogLevel.Information);
            }
        });
        services.AddDbContextFactory<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        }, ServiceLifetime.Transient);


        // Register Generic Repository pattern
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        // Register repositories 
        //Solicitud
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<ISolicitudCotizadorRepository, SolicitudCotizadorRepository>();
        services.AddScoped<ISolicitanteRepository, SolicitanteRepository>();
        services.AddScoped<IFaseRepository, FaseRepository>();
        services.AddScoped<IContratoRepository, ContratoRepository>();
        services.AddScoped<IReestructuracionRepository, ReestructuracionRepository>();
        services.AddScoped<ICotizadorRepository, CotizadorRepository>();
        services.AddScoped<IAgenciaRepository, AgenciaRepository>();
        services.AddScoped<ICatalogoRepository, CatalogoRepository>();
        services.AddScoped<ITablaAmortizacionRepository, TablaAmortizacionRepository>();
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<IDatosSolicitudRepository, DatosSolicitudRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        
        
        services.AddScoped<IConsecutivoService, ConsecutivoService>();
        services.AddScoped<IBitacoraService, BitacoraService>();
        services.AddScoped<IServicioBase, ServicioBase>();
        services.AddScoped<IFaseService, FaseService>();
        services.AddScoped<IDocumentoService, DocumentoService>();


        



        return services;
    }
}
