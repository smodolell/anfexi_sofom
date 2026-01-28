using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using System.Net.Http.Headers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

public class ConfirmarCotizacionContext
{
    public int IdCotizador { get; set; }
    public int IdSolicitud { get; set; }

    public required CotizadorOpcionDto Opcion { get; set; }
}
