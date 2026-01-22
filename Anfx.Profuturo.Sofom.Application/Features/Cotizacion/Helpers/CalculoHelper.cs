using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Microsoft.VisualBasic;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

public static class CalculoHelper
{
    // 1. Cálculos básicos de Valor Presente y Pago
    public static decimal CalcularValorPresente(
        decimal pagoPeriodico,
        decimal tasaPeriodica,
        int numeroPeriodos)
    {
        double pago = (double)pagoPeriodico;
        double tasa = (double)tasaPeriodica;

        var numerador = Math.Pow(1 + tasa, numeroPeriodos) - 1;
        var denominador = tasa * Math.Pow(1 + tasa, numeroPeriodos);
        var valorPresente = pago * (numerador / denominador);

        return (decimal)valorPresente;
    }

    public static decimal CalcularPagoPeriodico(
        decimal valorPresente,
        decimal tasaPeriodica,
        int numeroPeriodos)
    {
        double vp = (double)valorPresente;
        double tasa = (double)tasaPeriodica;

        var pago = Financial.Pmt(tasa, -numeroPeriodos, vp, 0);
        return (decimal)pago;
    }

    // 2. Cálculos de tasas
    public static decimal CalcularTasaConIVA(decimal tasaBase, decimal porcentajeIVA = 16)
    {
        return (tasaBase / 100) * (1 + (porcentajeIVA / 100));
    }

    public static double CalcularTasaPeriodica(
        decimal tasaAnualIVA,
        int nroPagosAnio)
    {
        return (double)((double)tasaAnualIVA / nroPagosAnio);
    }

    // 3. Cálculos relacionados con capacidad de pago
    public static decimal CalcularCapacidadDescuento(
        decimal ingresosMensuales,
        decimal porcentajeDescuento,
        decimal? capacidadPagoInforme = null)
    {
        if (capacidadPagoInforme.HasValue && capacidadPagoInforme > 0)
            return capacidadPagoInforme.Value;

        return ingresosMensuales * (porcentajeDescuento / 100);
    }

    public static decimal CalcularDescuentoConPensionAlimenticia(
        decimal capacidadPago,
        decimal montoPensionAlimenticia,
        decimal porcentajePension)
    {
        if (montoPensionAlimenticia > 0)
            return capacidadPago - (montoPensionAlimenticia * (porcentajePension / 100));

        return capacidadPago * (porcentajePension / 100);
    }

    // 4. Cálculos de montos mínimos/máximos
    public static decimal AplicarLimitesMonto(
        decimal montoCalculado,
        decimal? montoMinimo,
        decimal? montoMaximo)
    {
        if (montoMinimo.HasValue && montoCalculado < montoMinimo.Value)
            return montoMinimo.Value;

        if (montoMaximo.HasValue && montoCalculado > montoMaximo.Value)
            return montoMaximo.Value;

        return montoCalculado;
    }

    // 5. Cálculos de descuento máximo permitido (para tipo 2)
    public static decimal CalcularDescuentoMaximoPermitido(
        decimal ingresosMensuales,
        decimal? montoMinimoPension,
        decimal porcentajeDescuento,
        int? noPagosMes)
    {
        decimal montoMensual = ingresosMensuales;
        decimal descuentoPorPorcentaje = montoMensual * (porcentajeDescuento / 100);

        if (montoMinimoPension.HasValue && noPagosMes.HasValue && noPagosMes.Value > 0)
        {
            decimal descuentoPorMinimo = montoMensual - (montoMinimoPension.Value / noPagosMes.Value);
            return Math.Min(descuentoPorPorcentaje, descuentoPorMinimo);
        }

        return descuentoPorPorcentaje;
    }

    // 6. Cálculo de suma de flujos descontados
    public static decimal CalcularSumaFlujosDescontados(
        decimal flujoPeriodico,
        decimal tasaDescuento,
        int numeroPeriodos)
    {
        decimal suma = 0;

        for (int i = 1; i <= numeroPeriodos; i++)
        {
            var factorDescuento = Math.Pow(1 + (double)tasaDescuento, i);
            suma += (decimal)((double)flujoPeriodico / factorDescuento);
        }

        return suma;
    }

    // 7. Cálculos específicos para préstamos
    public static (decimal MontoPrestamo, decimal Seguro, decimal DescuentoMensual)
        CalcularPrestamoCapacidadDescuento(
            CalculoContextDto context,
            decimal porcentajePension)
    {
        double tasaPeriodica = CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        // Calcular descuento mensual considerando pensión alimenticia
        decimal descuentoMensual = CalcularDescuentoConPensionAlimenticia(
            context.CapacidadPagoInforme,
            context.MontoOrfandad,
            porcentajePension);

        // Limitar descuento mensual si es necesario
        descuentoMensual = Math.Min(descuentoMensual, context.MontoPrestamo);

        // Calcular monto del préstamo
        decimal montoPrestamo = CalcularValorPresente(
            descuentoMensual,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        // Aplicar límites del plan
        montoPrestamo = AplicarLimitesMonto(
            montoPrestamo,
            context.Plan.ImporteMinimo,
            context.Plan.ImporteMaximo);

        return (montoPrestamo, 0, descuentoMensual);
    }

    // 8. Helper para calcular número de pagos
    public static int CalcularNumeroPagos(int plazoAnios, int nroPagosAnio)
    {
        return (plazoAnios / 12) * nroPagosAnio;
    }

    // 9. Cálculo de seguro piramidado (tipo 4)
    public static decimal CalcularSeguroPiramidado(
        decimal montoBase,
        decimal porcentajeSeguro)
    {
        return montoBase * (1 + (1000 * (porcentajeSeguro / 100)) /
            (1000 - ((porcentajeSeguro / 100) * 1000)));
    }

    // 10. Validación de rangos de edad y monto
    public static bool ValidarRangoEdadMonto(
        int edadSolicitante,
        decimal montoPrestamo,
        IEnumerable<RangoFecha> rangos)
    {
        return rangos.Any(r =>
            edadSolicitante >= r.EdadMinima &&
            edadSolicitante <= r.EdadMaxima &&
            montoPrestamo <= (r.MontoPrestamo ?? decimal.MaxValue));
    }
}

// Clase de extensión para fórmulas complejas
public static class FormulasFinancieras
{
    // Fórmula del factor de descuento
    public static decimal CalcularFactorDescuento(decimal tasa, int periodos)
    {
        return (decimal)(Math.Pow(1 + (double)tasa, periodos));
    }

    // Fórmula para convertir tasa anual a efectiva mensual
    public static decimal ConvertirTasaAnualAMensual(decimal tasaAnual)
    {
        return (decimal)(Math.Pow(1 + (double)(tasaAnual / 100), 1.0 / 12) - 1);
    }

    // Fórmula para cálculo de saldo insoluto
    public static decimal CalcularSaldoInsoluto(
        decimal montoOriginal,
        decimal pagoPeriodico,
        decimal tasaPeriodica,
        int periodosPagados)
    {
        double monto = (double)montoOriginal;
        double pago = (double)pagoPeriodico;
        double tasa = (double)tasaPeriodica;

        var saldo = Financial.PV(tasa, -(periodosPagados), pago, 0);
        return (decimal)saldo;
    }
}