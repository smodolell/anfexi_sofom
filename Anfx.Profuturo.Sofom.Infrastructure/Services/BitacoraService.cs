using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;

namespace Anfx.Profuturo.Sofom.Infrastructure.Services;



public class BitacoraService : IBitacoraService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;

    public BitacoraService(IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public int IdBitacora { get; set; }

    public void GuardarRequest(string metodo, string datos, Object objeto)
    {
        using var db = _dbContextFactory.CreateDbContext();

        URL_Request req = new URL_Request();

        try
        {
            req.FechaRegistro = DateTime.Now;
            req.Metodo = metodo;
            if (datos != "")
            {
                req.LogEntrada = datos;
            }
            else
            {
                var jsonStringResult = JsonConvert.SerializeObject(objeto);
                req.LogEntrada = jsonStringResult;
            }

            req.token = "";
            db.URL_Request.Add(req);
            db.SaveChanges();

            IdBitacora = db.URL_Request.OrderByDescending(s => s.IdUrlRequest).FirstOrDefault().IdUrlRequest;
        }
        catch (Exception e) { }
    }

    public void GuardarResponse(Object objeto, string error)
    {
        using var db = _dbContextFactory.CreateDbContext();

        try
        {
            URL_Response res = new URL_Response();

            if (error == "Documento")
            {
                var doc = (DocumentoModel)objeto;

                res.IdUrlRequest = IdBitacora;
                res.FechaRegistro = DateTime.Now;
                res.LogSalida = "{Folio:" + doc.Folio + "," + "IdTipoDocumento:" + doc.IdTipoDocumento + ",Nombre:" + doc.Nombre + ",Documento:" + (doc.Documento != null ? doc.Documento.ToString() : "") + ",Errores:[{ Codigo:1010001,Mensaje:Operación exitosa}]}";
                res.Error = error;
            }
            else
            {
                var jsonStringResult = JsonConvert.SerializeObject(objeto);

                res.IdUrlRequest = IdBitacora;
                res.FechaRegistro = DateTime.Now;
                res.LogSalida = jsonStringResult.ToString();
                res.Error = error;
            }
            db.URL_Response.Add(res);
            db.SaveChanges();
        }
        catch (Exception ex) { }
    }

}
