using Anfx.Profuturo.Sofom.Domain.Entities;
using System.Globalization;

namespace Anfx.Profuturo.Sofom.Domain.Extensions;

public static class PlanExtensions
{
    public static bool EstaVigente(this COT_Plan plan)
    {
        return EstaVigente(plan, DateTime.Now.Date);
    }

    public static bool EstaVigente(this COT_Plan plan, DateTime fechaReferencia)
    {
        if (plan == null ||
            !plan.FechaVigenciaIni.HasValue ||
            !plan.FechaVigenciaFin.HasValue)
            return false;

        return fechaReferencia >= plan.FechaVigenciaIni.Value.Date &&
               fechaReferencia <= plan.FechaVigenciaFin.Value.Date;
    }

    public static decimal CalcularMontoFinalAFP(
        this COT_Plan plan,
        decimal ingresosMensuales,
        decimal porcentajePensionAlimentacion
    )
    {
        var montoCalculadoAFX = ingresosMensuales * ((plan.porcentajeDescuento??0) / 100.00m);
        var montoPACalculadoAFX = porcentajePensionAlimentacion > 0
            ? ingresosMensuales * (porcentajePensionAlimentacion / 100.00m)
            : 0;

        var montoFinalCalculadoAFX = montoCalculadoAFX - montoPACalculadoAFX;
        return montoFinalCalculadoAFX < 0 ? 0 : montoFinalCalculadoAFX;
    }


    public static (bool EsValido, string Mensaje) ValidarCapacidadPago(
        this COT_Plan plan,
        decimal ingresosMensuales,
        decimal porcentajePensionAlimentacion,
        decimal capacidadPagoInforme)
    {
        var montoFinal = plan.CalcularMontoFinalAFP(
            ingresosMensuales,
            porcentajePensionAlimentacion);

        if (capacidadPagoInforme > montoFinal)
        {
            var montoFormateado = montoFinal.ToString("C", new CultureInfo("es-MX"));
            var mensaje = $"SU CAPACIDAD DE PAGO ES DE {montoFormateado}";

            return (false, mensaje);
        }

        return (true, string.Empty);
    }

    public static (bool EsValido, string Mensaje) ValidarPorcentajeDescuento(
        this COT_Plan plan,
        decimal porcentajePensionAlimentacion
    )
    {
        if (plan.porcentajeDescuento <= porcentajePensionAlimentacion)
        {
            return (false, "El porcentaje de pensión alimenticia no puede ser mayor o igual al descuento del plan");
        }

        return (true, string.Empty);
    }


    public static (bool EsValido, string Mensaje) ValidarCotizacionCapacidadDescuento(
        this COT_Plan plan,
        int tipoCotizacion,
        decimal porcentajePensionAlimentacion,
        decimal ingresosMensuales,
        decimal capacidadPagoInforme
    )
    {
        // Solo aplica para TipoCotizacion == 1
        if (tipoCotizacion != 1)
            return (true, string.Empty);

        // 1. Validar porcentaje de descuento
        var (validoDescuento, mensajeDescuento) = plan.ValidarPorcentajeDescuento(
            porcentajePensionAlimentacion);

        if (!validoDescuento)
            return (false, mensajeDescuento);

        // 2. Validar capacidad de pago
        var (validoCapacidad, mensajeCapacidad) = plan.ValidarCapacidadPago(
            ingresosMensuales,
            porcentajePensionAlimentacion,
            capacidadPagoInforme);

        return (validoCapacidad, mensajeCapacidad);
    }
}
