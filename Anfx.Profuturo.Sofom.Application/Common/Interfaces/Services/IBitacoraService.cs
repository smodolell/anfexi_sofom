namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;

public interface IBitacoraService
{
    int IdBitacora { get; set; }

    void GuardarRequest(string metodo, string datos, object objeto);
    void GuardarResponse(object objeto, string error);
}
