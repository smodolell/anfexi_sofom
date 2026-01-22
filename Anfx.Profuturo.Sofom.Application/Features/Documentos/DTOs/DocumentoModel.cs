using Anfx.Profuturo.Sofom.Application.Common.Models;
using System.Net.ServerSentEvents;

namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;

public class DocumentoModel
{
    public string Folio { get; set; }

    public int IdTipoDocumento { get; set; }
    public string Nombre { get; set; }
    public byte[] Documento { get; set; }
    public List<ErrorModel> Errores { get; set; } = new List<ErrorModel>();
}


public class DocumentDto
{
    public string estadoSolicitud { get; set; }
    public string estadoFase { get; set; }
    public string fechaOperacion { get; set; }
    public string comentario { get; set; }
    public List<FaseItem> historiaFases { get; set; }
    public bool error { get; set; }
    public bool success { get; set; }
    public List<ErrorModel> errores { get; set; }
}

public class FaseItem
{
    public string Fase { get; set; }
    public string EstadoFase { get; set; }
    public string fechaOperacion { get; set; }
    public string comentario { get; set; }
}