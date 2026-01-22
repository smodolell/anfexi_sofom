using Anfx.Profuturo.Sofom.Application.Common.Settings;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.Services;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.RegularExpressions;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Anfx.Profuturo.Sofom.Infrastructure.Services;

internal class DocumentoService(
    ApplicationDbContext dbContext,
    IConfiguration configuration,
    IHostEnvironment hostEnvironment,
    IOptions<AppConfig> options,
    ILogger<DocumentoService> logger
) : IDocumentoService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IConfiguration _configuration = configuration;
    private readonly IHostEnvironment _hostEnvironment = hostEnvironment;
    private readonly ILogger<DocumentoService> _logger = logger;
    private readonly AppConfig _config = options.Value;
    private string CondusefPensionadosIMSS => _config.Condusef_Pensionados_IMSS;
    private string CondusefJubiladosIMSS => _config.Condusef_Jubilados_IMSS;
    private string CondusefNomina => _config.CondusefNomina;
    private string Condusef => _config.Condusef;
    private string DirectorioLogos => _config.DirectorioLogos;
    public async Task<MemoryStream> CrearPdfDocContractuales(int idSolicitud, string NombreArchivo)
    {

        _dbContext.Database.SetCommandTimeout(400);

        MemoryStream ms = new MemoryStream();
        var oSolicitud = _dbContext.OT_Solicitud
            .Include(i => i.IdSolicitanteNavigation)
            .Include(i => i.IdAsesorNavigation)
            .Include(i => i.IdCotizadorNavigation)
                .ThenInclude(i => i.COT_TablaAmortiza)
            .FirstOrDefault(r => r.IdSolicitud == idSolicitud);

        if (oSolicitud == null) throw new Exception("Solicitud no encontrada");

        var solicitante = oSolicitud.IdSolicitanteNavigation;

        var resultado = new MemoryStream();
        string pdfTemplate_1 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_BURO_DE_CREDITO_SOFOM_PENSIONADOS_IMSS.pdf");
        string pdfTemplate_2 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CONTRATO_SOFOM_PENSIONADOS_IMSS.pdf");
        string pdfTemplate_3 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_PAGARE_SOFOM_PENSIONADOS_IMSS.pdf");
        string pdfTemplate_4 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO.pdf");
        string pdfTemplate_5 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CONTRATO_SOFOM_PENSIONADOS.pdf");
        string pdfTemplate_6 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_BURO_PENSIONADOS.pdf");
        string pdfTemplate_7 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO_PENSIONADOS.pdf");
        string pdfTemplate_8 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_PAGARE_PENSIONADOS.pdf");
        string pdfTemplate_9 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_BURO_SOFOM.pdf");
        string pdfTemplate_10 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CONTRATO_SOFOM.pdf");
        string pdfTemplate_11 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO_SOFOM.pdf");
        string pdfTemplate_12 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_PAGARE_SOFOM.pdf");
        string pdfTemplate_13 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_BURO_DE_CREDITO_JUBILADOS_IMSS.pdf");
        string pdfTemplate_14 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CONTRATO_JUBILADOS_IMSS.pdf");
        string pdfTemplate_15 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_PAGARE_JUBILADOS_IMSS.pdf");
        string pdfTemplate_16 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO_JUBILADOS_IMSS.pdf");
        string pdfTemplate_17 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "AvisoDePrivacidadCompletoIMSS.pdf");
        string pdfTemplate_18 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "AvisoDePrivacidadCompletoJubilados.pdf");
        string contrato_CPS = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO_JUBILADOS_IMSS.pdf");
        string pdfTemplate_19 = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_Elementos_Auditoria.pdf");

        var oCotizacion = oSolicitud.IdCotizadorNavigation;

        //List<COT_TablaAmortizaItem> cotTablaAmortiza = _dbContext.Database.SqlQueryRaw<COT_TablaAmortizaItem>($"usp_GetTablaPagosNewInDB @IdCotizador = {oCotizacion.IdCotizador}").ToList();
        List<COT_TablaAmortizaItem> cotTablaAmortiza = _dbContext.Database.SqlQueryRaw<COT_TablaAmortizaItem>("EXEC usp_GetTablaPagosNewInDB @IdCotizador = {0}", oCotizacion.IdCotizador).ToList();

        var oTipoSeguro = _dbContext.COT_TipoSeguro.Where(x => x.IdTipoSeguro == oCotizacion.IdTipoSeguro).FirstOrDefault();
        var tipoSeguroDesc = (oTipoSeguro != null) ? oTipoSeguro.Descripcion : "";

        var planComicion =
            _dbContext.COT_PlanComision.FirstOrDefault(
                s => s.IdPlan == oCotizacion.IdPlan && s.IdPlazo == oCotizacion.IdPlazo);

        var seguro = oCotizacion.Seguro;

        //int pagos = int.Parse(oCotizacion.NumeroPagosFijos.ToString().Split('.')[0]);
        int pagos = Convert.ToInt32(oCotizacion.NumeroPagosFijos);

        var mensualidad = oCotizacion.PagoFijoTotalAproximadoMensual;
        decimal? CAT = oCotizacion.CalculoCAT ?? 0;
        decimal? tasa = oCotizacion.Tasa;
        var numSolCredito = oCotizacion.Folio;
        var MensualidadPagar = oCotizacion.PagoFijoTotalAproximadoMensual;
        var numPlazos = Decimal.ToInt32(oCotizacion.NumeroPagosFijos);
        var plazos = numPlazos.ToString().Substring(0, 2);
        var montoPrestamo = oCotizacion.MontoSolicitar;
        NumLetra numLetra = new NumLetra();
        var montoPrestamoLetras = numLetra.Convertir(montoPrestamo.ToString(), false);
        var pagosLetras = numLetra.Convertir(pagos.ToString(), false);
        var mensualidadLetras = numLetra.Convertir(mensualidad.ToString(), false);

        decimal suma = 0;
        decimal monto = 0;
        DateOnly fecha = new DateOnly();
        foreach (var item in oCotizacion.COT_TablaAmortiza)
        {
            if (item.NoPago == 1)
            {
                fecha = (DateOnly)item.FecInicial.Value;
            }
            suma = (decimal)(suma + item.Capital);
            monto = (decimal)(monto + item.Total);

        }
        var montoLetras = numLetra.Convertir(monto.ToString(), false);

        string nombreUsuario = oSolicitud.IdAsesorNavigation.NombreCompleto;
        //string Folio = oCotizacion.IdCotizador.ToString(CultureInfo.InvariantCulture);
        string Folio = oCotizacion.Folio;
        decimal montoServicioMedicoMensual = (cotTablaAmortiza.Count > 0) ? Convert.ToDecimal(cotTablaAmortiza[0].ServicioMedico) : 0;
        string palabraServicioMedico = (montoServicioMedicoMensual != 0) ? "mensual" : "";
        string Periodo = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago)
                .DescPeriodicidad;
        var oSolicitante = _dbContext.OT_Solicitante
            .Include(i => i.OT_SolicitantePF)
            .Include(i => i.OT_SolicitanteDireccion)
                .ThenInclude(i => i.IdColoniaNavigation)
            .FirstOrDefault(r => r.IdSolicitante == oSolicitud.IdSolicitante);
        if (oSolicitante == null) throw new Exception("Solicitante no encontrado");

        var chekTrabajador = false; // por ahora false por que no se tienen datos del usuario
        var chekJubilado = false; //oCotizacion.COT_Agencia.IdAgencia == 2 ? true : false;
        var chekPensionado = true; // por ahora false por que no se tienen datos del usuario
        string RFC = oSolicitante.RFC;
        var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
        var Nombre = cadena[0];
        var SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
        var oSolicitantePF = oSolicitante.OT_SolicitantePF;

        var ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
        var ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

        string CURP = oSolicitantePF.CURP;

        string TelefonoCasa = oSolicitantePF.TelefonoCasa;
        string Celular = oSolicitantePF.TelefonoCelular;
        string EstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;
        var matricula = oSolicitantePF.NSS;
        var claveDelegPago = oSolicitantePF.ClaveDelegacionPago;

        var DependenciaIMSS = "";
        DependenciaIMSS = _dbContext.Database.SqlQueryRaw<string>($" SELECT Delegacion Value FROM dbo.OT_DelegacionIMMS WHERE Clave='{oSolicitantePF.IdDependenciaIMSS}'").FirstOrDefault();

        var dependencia = DependenciaIMSS;
        var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();

        string Calle = "";
        string NumInterior = "";
        string NumExterior = "";
        if (oDireccion != null)
        {
            Calle = oDireccion.Calle;
            NumInterior = oDireccion.NumInterior;
            NumExterior = oDireccion.NumExterior;

        }

        var oColonia = oDireccion != null ? oDireccion.IdColoniaNavigation : null;

        var frecuenciaQuincenal = oCotizacion.FrecuenciaPago == 2;
        var frecuenciaMEnsual = oCotizacion.FrecuenciaPago == 3;

        var monto2 = pagos * MensualidadPagar ?? 0;
        string specifier = "P";
        CultureInfo culture;
        culture = CultureInfo.CreateSpecificCulture("ar-EG");

        //*********datos Pension*****************
        var pension = _dbContext.OT_Solicitante_InfoPension
            .Where(s => s.IdSolicitante == oSolicitante.IdSolicitante)
            .FirstOrDefault();

        string numEmpleado = "";
        string fechaJubilacion = "";
        int mes = DateTime.Now.Month;
        string fechaCo = "";

        fechaCo = DateTime.Now.Year + "-" + mes.ToString();


        var listafechaCorte = _dbContext.COT_CalendarioFechasCorte.Where(m => m.IdAgencia == 4).ToList();

        string FechaCorte = "";

        foreach (var lisfecha in listafechaCorte)
        {
            if (fechaCo == lisfecha.DiaInicio.Value.Year + "-" + lisfecha.DiaInicio.Value.Month)
            {
                FechaCorte = lisfecha.DiaInicio.Value.Day + "/" + lisfecha.DiaInicio.Value.Month + "/" +
                             lisfecha.DiaInicio.Value.Year;
            }
        }

        var listafechaCortePensiones = _dbContext.COT_CalendarioFechasCorte.Where(m => m.IdAgencia == 3).ToList();

        string FechaCortePensiones = "";

        foreach (var lisfecha in listafechaCortePensiones)
        {
            if (fechaCo == lisfecha.DiaInicio.Value.Year + "-" + lisfecha.DiaInicio.Value.Month)
            {

                FechaCortePensiones = lisfecha.DiaInicio.Value.Day + "/" + lisfecha.DiaInicio.Value.Month + "/" +
                                      lisfecha.DiaInicio.Value.Year;
            }
        }
        OT_SolicitantePFCuentaBancaria oOT_SolicitantePFCuentaBancarias = _dbContext.OT_SolicitantePFCuentaBancaria.Any(w => w.IdSolicitante == oSolicitante.IdSolicitante) ? _dbContext.OT_SolicitantePFCuentaBancaria.First(w => w.IdSolicitante == oSolicitante.IdSolicitante) : new OT_SolicitantePFCuentaBancaria();

        OC_ElementosAuditoria oOC_ElementosAuditoria = _dbContext.OC_ElementosAuditoria.Any(a => a.Folio == Folio) ? _dbContext.OC_ElementosAuditoria.First(a => a.Folio == Folio) : new OC_ElementosAuditoria();

        string FirmaSolicitante = "";
        string FirmaSolicitante_1 = "";
        string FirmaSolicitante_2 = "";
        string NombreCompleto = ""; ;

        if (oOC_ElementosAuditoria != null)
        {
            NombreCompleto = Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno;
            FirmaSolicitante = Folio.ToUpper() + " " + oOC_ElementosAuditoria.FechaHoraValidacionToken.ToString("dd/MM/yyyy hh:mm:ss tt", new CultureInfo("en-US"));
            FirmaSolicitante_1 = FirmaSolicitante;
            FirmaSolicitante = FirmaSolicitante + " " + NombreCompleto;
            FirmaSolicitante_2 = NombreCompleto;
        }

        bool check = false;
        if (pension != null)
        {
            numEmpleado = pension.NumeroEmpleado;
            fechaJubilacion = pension.FechaJubilacionPension != null
                ? pension.FechaJubilacionPension.Value.ToShortDateString()
                : new DateTime().ToShortDateString();
            //fechaJubilacion = pension.FechaJubilacionPension.Value.ToShortDateString();
            DateTime fechaCondicion = new DateTime(1988, 3, 1, 0, 0, 0);
            int result = DateTime.Compare(pension.FechaJubilacionPension ?? new DateTime(), fechaCondicion);
            if (result < 0)
                check = false;
            else if (result == 0)
                check = true;
            else
                check = true;
        }
        switch (NombreArchivo)
        {
            case "CartaBuróIMSS":

                #region cartaBuroImss

                PdfReader pdfReader_1 = new PdfReader(pdfTemplate_1);
                PdfStamper pdfStamper_1 = new PdfStamper(pdfReader_1, ms);
                AcroFields pdfFormFields_1 = pdfStamper_1.AcroFields;

                TextInfo myTI = new CultureInfo("en-US", false).TextInfo;

                var nombre = myTI.ToTitleCase(Nombre.ToLower());
                var segNombre = myTI.ToTitleCase(SegundoNombre.ToLower());
                var apPaterno = myTI.ToTitleCase(ApellidoPaterno.ToLower());
                var apMaterno = myTI.ToTitleCase(ApellidoMaterno.ToLower());


                var nombreCompleto = nombre + " " + segNombre + " " + apPaterno + " " + apMaterno;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************

                DateTime thisDay_1 = oSolicitud.FechaAlta ?? DateTime.Today;

                PdfContentByte cb1 = null;
                cb1 = pdfStamper_1.GetOverContent(1);

                pdfFormFields_1.SetField("Folio_Buro", Folio);
                pdfFormFields_1.SetField("NombreSolitante_Buro", nombreCompleto);
                pdfFormFields_1.SetField("RFC_Buro", RFC);
                pdfFormFields_1.SetField("Domicilio_Buro", myTI.ToTitleCase(Calle.ToLower()) + ", " + NumExterior + " - " + NumInterior);
                pdfFormFields_1.SetField("Colonia_Buro", myTI.ToTitleCase(oColonia.Colonia1.ToLower()));
                pdfFormFields_1.SetField("Municipio_Buro", myTI.ToTitleCase(oColonia.Municipio.ToLower()));
                pdfFormFields_1.SetField("Estado_Buro", myTI.ToTitleCase(oColonia.Estado.ToLower()));
                pdfFormFields_1.SetField("CodigoPostal_Buro", oColonia.CodigoPostal);
                pdfFormFields_1.SetField("Telefonos_Buro", TelefonoCasa + " - " + Celular);
                pdfFormFields_1.SetField("FechaActual_Buro", "Mexico, D.F. " + thisDay_1.ToShortDateString());
                pdfFormFields_1.SetField("NombreUsuario_Buro", myTI.ToTitleCase(nombreUsuario.ToLower()));
                pdfFormFields_1.SetField("NombreFirmaCliente_Buro", nombreCompleto);
                pdfFormFields_1.SetField("CondusefIMSS_Buro", this.CondusefPensionadosIMSS);
                pdfStamper_1.Close();
                resultado = ms;
                break;


            #endregion cartaBuroImss

            case "CartaBuroPensiones":

                #region CartaBuroPensiones

                PdfReader pdfReader_1_CBP = new PdfReader(pdfTemplate_6);
                PdfStamper pdfStamper_1_CBP = new PdfStamper(pdfReader_1_CBP, ms);
                AcroFields pdfFormFields_CBP = pdfStamper_1_CBP.AcroFields;

                TextInfo myTI_CBP = new CultureInfo("en-US", false).TextInfo;

                var nombre_CBP = myTI_CBP.ToTitleCase(Nombre.ToLower());
                var segNombre_CBP = myTI_CBP.ToTitleCase(SegundoNombre.ToLower());
                var apPaterno_CBP = myTI_CBP.ToTitleCase(ApellidoPaterno.ToLower());
                var apMaterno_CBP = myTI_CBP.ToTitleCase(ApellidoMaterno.ToLower());


                var nombreCompleto_CBP = nombre_CBP + " " + segNombre_CBP + " " + apPaterno_CBP + " " +
                                         apMaterno_CBP;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields_CBP.SetField("Folio", Folio);
                pdfFormFields_CBP.SetField("NombreSolitante", nombreCompleto_CBP);
                pdfFormFields_CBP.SetField("RFC", RFC);
                pdfFormFields_CBP.SetField("Domicilio",
                    myTI_CBP.ToTitleCase(Calle.ToLower()) + ", " + NumExterior + " - " + NumInterior);
                pdfFormFields_CBP.SetField("Municipio", myTI_CBP.ToTitleCase(oColonia.Municipio.ToLower()));
                pdfFormFields_CBP.SetField("CodigoPostal", oColonia.CodigoPostal);
                pdfFormFields_CBP.SetField("Telefonos", TelefonoCasa + " - " + Celular);
                DateTime thisDay_1_CBP = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_CBP.SetField("FechaActual", thisDay_1_CBP.ToShortDateString());
                pdfFormFields_CBP.SetField("Estado", oColonia.Estado);

                //pdfFormFields_CBP.SetField("NombreUsuario", ConvertirTipoTitulo(nombreUsuario));
                pdfFormFields_CBP.SetField("NombreFirmaCliente", nombreCompleto_CBP);
                pdfFormFields_CBP.SetField("Colonia", myTI_CBP.ToTitleCase(oColonia.Colonia1.ToLower()));

                pdfFormFields_CBP.SetField("FirmaSolicitante", FirmaSolicitante);

                PdfContentByte cb1_CBP = null;
                cb1 = pdfStamper_1_CBP.GetOverContent(1);


                ColumnText ct1_CBP = new ColumnText(cb1);
                ct1_CBP.Alignment = Element.ALIGN_LEFT;
                ct1_CBP.Leading = Convert.ToUInt64(12);

                ct1_CBP.SetSimpleColumn(PageSize.A4.Left + 37, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 780);

                ct1_CBP.Go();

                pdfStamper_1_CBP.Close();

                resultado = ms;
                break;

            #endregion CartaBuroPensiones

            case "CartaBuroSOFOM":

                #region CartaBuroSOFOM

                PdfReader pdfReader_CBS = new PdfReader(pdfTemplate_9);
                PdfStamper pdfStamper_CBS = new PdfStamper(pdfReader_CBS, ms);
                AcroFields pdfFormFields_CBS = pdfStamper_CBS.AcroFields;

                TextInfo myTI_CBS = new CultureInfo("en-US", false).TextInfo;

                var nombre_CBS = myTI_CBS.ToTitleCase(Nombre.ToLower());
                var segNombre_CBS = myTI_CBS.ToTitleCase(SegundoNombre.ToLower());
                var apPaterno_CBS = myTI_CBS.ToTitleCase(ApellidoPaterno.ToLower());
                var apMaterno_CBS = myTI_CBS.ToTitleCase(ApellidoMaterno.ToLower());
                var nombreCompleto_CBS = nombre_CBS + " " + segNombre_CBS + " " + apPaterno_CBS + " " +
                                         apMaterno_CBS;

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************

                pdfFormFields_CBS.SetField("Folio", Folio);
                pdfFormFields_CBS.SetField("NombreSolitante", nombreCompleto_CBS);
                pdfFormFields_CBS.SetField("RFC", RFC);
                pdfFormFields_CBS.SetField("Domicilio",
                    myTI_CBS.ToTitleCase(Calle.ToLower()) + ", " + NumExterior + " - " + NumInterior);
                pdfFormFields_CBS.SetField("Municipio", myTI_CBS.ToTitleCase(oColonia.Municipio.ToLower()));
                pdfFormFields_CBS.SetField("CodigoPostal", oColonia.CodigoPostal);
                pdfFormFields_CBS.SetField("Telefonos", TelefonoCasa + " - " + Celular);
                DateTime thisDay_1_CBS = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_CBS.SetField("FechaActual", thisDay_1_CBS.ToShortDateString());
                pdfFormFields_CBS.SetField("Estado", oColonia.Estado);
                pdfFormFields_CBS.SetField("Colonia", myTI_CBS.ToTitleCase(oColonia.Colonia1.ToLower()));
                pdfFormFields_CBS.SetField("NombreSolitante0", nombreCompleto_CBS);

                //pdfFormFields_CBS.SetField("NumCondusef", Reader.Condusef);
                pdfFormFields_CBS.SetField("NumCondusef", "");
                pdfStamper_CBS.Close();

                resultado = ms;
                break;

            #endregion CartaBuroSOFOM

            case "ContratoIMSS":

                #region ContratoIMSS

                PdfReader pdfReader_2 = new PdfReader(pdfTemplate_2);
                PdfStamper pdfStamper_2 = new PdfStamper(pdfReader_2, ms);
                AcroFields pdfFormFields_2 = pdfStamper_2.AcroFields;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                string EstadoCuentaImss = oSolicitantePF.PreguntaEstadoCuenta;



                //hoja 1
                pdfFormFields_2.SetField("CAT_Contrato", CAT.Value.ToString("F"));
                pdfFormFields_2.SetField("Tasa_Contrato", tasa.Value.ToString("F"));
                pdfFormFields_2.SetField("MontoPrestamo_Contrato", montoPrestamo.ToString("N"));
                pdfFormFields_2.SetField("Mensualidad_Contrato", monto2.ToString("N"));
                pdfFormFields_2.SetField("Pagos_Contrato", pagos.ToString());
                pdfFormFields_2.SetField("Pagos_Meses", pagos.ToString() + " meses.");
                pdfFormFields_2.SetField("Seguro_Contrato", seguro.Value.ToString("N"));
                pdfFormFields_2.SetField("CondusefIMSS_Contrato", this.CondusefPensionadosIMSS);


                if (EstadoCuenta == "Envió correo electrónico")
                {
                    pdfFormFields_2.SetField("Opc1_Contrato", "X");
                }
                else
                {
                    if (EstadoCuenta == "Consulta vía Internet")
                    {
                        pdfFormFields_2.SetField("Opc2_Contrato", "X");
                    }
                    else
                    {
                        pdfFormFields_2.SetField("Opc3_Contrato", "X");
                    }
                }

                //hoja 2
                pdfFormFields_2.SetField("Folio_Contrato", Folio);
                pdfFormFields_2.SetField("DiaDePago_Contrato", "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES");


                //hoja 3
                pdfFormFields_2.SetField("TasaPen_Contrato", tasa.Value.ToString("F"));
                pdfFormFields_2.SetField("TasaPen_Contrato2", (tasa.Value / 12).ToString("F"));

                //hoja 7
                DateTime thisDay_2 = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_2.SetField("Dia_Contrato", thisDay_2.ToString("dd"));
                pdfFormFields_2.SetField("Mes_Contrato", thisDay_2.ToString("MMMM"));
                pdfFormFields_2.SetField("Anio2_Contrato", thisDay_2.ToString("yyyy"));

                //hoja 8
                //var fechaAct1 = thisDay_2.ToString("dd") + " del mes de " + thisDay_2.ToString("MMMM") +
                //              " del año " + thisDay_2.ToString("yyyy") + ".";

                pdfFormFields_2.SetField("NombreSolicitante_Contrato", Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_2.SetField("lblNumContrato_Contrato", numSolCredito);
                pdfFormFields_2.SetField("Fecha_Contrato", thisDay_2.ToShortDateString());
                pdfFormFields_2.SetField("Periodo_Contrato", Periodo);


                /***** TABLA AMORTIZA *****/
                iTextSharp.text.Font fntTableFontHdr = FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.BOLD,
                    BaseColor.White);
                iTextSharp.text.Font fntTableFont = FontFactory.GetFont("Arial", 6, iTextSharp.text.Font.NORMAL,
                    BaseColor.Black);

                PdfPTable tableAux = new PdfPTable(8);
                tableAux.WidthPercentage = 100;
                tableAux.HorizontalAlignment = 2;

                PdfPTable table = new PdfPTable(8);
                table.WidthPercentage = 100;
                table.HorizontalAlignment = 2;

                PdfPCell head1 = new PdfPCell(new Phrase("No. de Periodo", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head2 = new PdfPCell(new Phrase("Fecha de Vencimiento", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head3 = new PdfPCell(new Phrase("Saldo Inicial", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head4 = new PdfPCell(new Phrase("Capital (A bono al principal)", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head5 = new PdfPCell(new Phrase("Interés ordinarios", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head6 = new PdfPCell(new Phrase("IVA de los intereses", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head7 = new PdfPCell(new Phrase("Total a Pagar préstamo", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head8 = new PdfPCell(new Phrase("Saldo Final (saldo insoluto)", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head9 = new PdfPCell(new Phrase("T O T A L :", fntTableFontHdr))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                };

                PdfPCell cell1 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell2 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell3 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell4 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell5 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell6 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell7 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell8 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell cellCap = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellInt = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellIva = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellTotal = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellSalFin = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                table.AddCell(head1);
                table.AddCell(head2);
                table.AddCell(head3);
                table.AddCell(head4);
                table.AddCell(head5);
                table.AddCell(head6);
                table.AddCell(head7);
                table.AddCell(head8);

                tableAux.AddCell(head1);
                tableAux.AddCell(head2);
                tableAux.AddCell(head3);
                tableAux.AddCell(head4);
                tableAux.AddCell(head5);
                tableAux.AddCell(head6);
                tableAux.AddCell(head7);
                tableAux.AddCell(head8);



                decimal totalCapital = 0;
                decimal totalInteres = 0;
                decimal totalIva = 0;
                decimal total = 0;
                decimal totalSaldoFinal = 0;
                int index = 0;
                var oTablaAmortiza = _dbContext.COT_TablaAmortiza.Where(r => r.IdCotizador == oCotizacion.IdCotizador).ToList();
                foreach (var item in oTablaAmortiza)
                {
                    index = index + 1;

                    cell1.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont);
                    DateOnly fechaVencimiento = (DateOnly)item.FecVencimiento;
                    cell2.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont);
                    cell3.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"), fntTableFont);
                    cell4.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont);
                    cell5.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont);
                    cell6.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont);
                    cell7.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont);
                    cell8.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"), fntTableFont);
                    if (index > 50)
                    {
                        tableAux.AddCell(cell1);
                        tableAux.AddCell(cell2);
                        tableAux.AddCell(cell3);
                        tableAux.AddCell(cell4);
                        tableAux.AddCell(cell5);
                        tableAux.AddCell(cell6);
                        tableAux.AddCell(cell7);
                        tableAux.AddCell(cell8);

                    }
                    else
                    {
                        table.AddCell(cell1);
                        table.AddCell(cell2);
                        table.AddCell(cell3);
                        table.AddCell(cell4);
                        table.AddCell(cell5);
                        table.AddCell(cell6);
                        table.AddCell(cell7);
                        table.AddCell(cell8);

                    }


                    totalCapital = (decimal)(totalCapital + item.Capital);
                    totalInteres = (decimal)(totalInteres + item.Interes);
                    totalIva = (decimal)(totalIva + item.IVA);
                    total = (decimal)(total + item.Total);
                    totalSaldoFinal = (decimal)(totalSaldoFinal + item.SaldoFinal);

                }
                cellCap.Phrase = new Phrase("$" + totalCapital.ToString("N"), fntTableFont);
                cellInt.Phrase = new Phrase("$" + totalInteres.ToString("N"), fntTableFont);
                cellIva.Phrase = new Phrase("$" + totalIva.ToString("N"), fntTableFont);
                cellTotal.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont);
                cellSalFin.Phrase = new Phrase("");

                if (oTablaAmortiza.Count > 50)
                {
                    tableAux.AddCell(head9);
                    tableAux.AddCell(cellCap);
                    tableAux.AddCell(cellInt);
                    tableAux.AddCell(cellIva);
                    tableAux.AddCell(cellTotal);
                    tableAux.AddCell(cellSalFin);
                }
                else
                {

                    table.AddCell(head9);
                    table.AddCell(cellCap);
                    table.AddCell(cellInt);
                    table.AddCell(cellIva);
                    table.AddCell(cellTotal);
                    table.AddCell(cellSalFin);
                }

                PdfContentByte cb = null;
                cb = pdfStamper_2.GetOverContent(8);

                ColumnText ct = new ColumnText(cb);
                ct.Alignment = Element.ALIGN_CENTER;
                ct.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 267);
                ct.AddElement(table);
                ct.Go();

                PdfContentByte cb1pn = null;
                cb1pn = pdfStamper_2.GetOverContent(9);
                ColumnText ct1np = new ColumnText(cb1pn);
                ct1np.Alignment = Element.ALIGN_CENTER;
                ct1np.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                if (oTablaAmortiza.Count > 50)
                {
                    ct1np.AddElement(tableAux);
                    ct1np.Go();
                }

                /**********************************************************/
                PdfContentByte cb5 = null;
                cb5 = pdfStamper_2.GetOverContent(1);

                if (oTablaAmortiza.Count > 50)
                {
                    PdfContentByte cb61 = null;
                    cb61 = pdfStamper_2.GetOverContent(9);
                    ColumnText ct61 = new ColumnText(cb61);
                    ct61.Alignment = Element.ALIGN_LEFT;
                    ct61.SetSimpleColumn(PageSize.A4.Left + 28, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                        PageSize.A4.Top - 811);
                    ct61.AddText(
                        new Phrase(
                            //"Registro de Contrato de Adhesión Núm: 14096-140-024394/01-00183-0116",
                            "Registro de Contrato de Adhesión CONDUSEF Núm: " + this.CondusefPensionadosIMSS,
                            FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));

                    ct61.Go();
                }


                PdfContentByte cb62 = null;
                cb62 = pdfStamper_2.GetOverContent(8);
                ColumnText ct62 = new ColumnText(cb62);
                ct62.Alignment = Element.ALIGN_LEFT;
                ct62.SetSimpleColumn(PageSize.A4.Left + 28, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 811);
                ct62.AddText(
                    new Phrase(
                        "Registro de Contrato de Adhesión CONDUSEF Núm: " + this.CondusefPensionadosIMSS,
                        FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));

                ct62.Go();


                /**********************************************************/

                pdfStamper_2.Close();

                resultado = ms;
                break;

            #endregion ContratoIMSS

            case "ContratoPensiones":

                #region ContratoPensiones

                PdfReader pdfReader_5 = new PdfReader(pdfTemplate_5);
                PdfStamper pdfStamper_5 = new PdfStamper(pdfReader_5, ms);
                AcroFields pdfFormFields_5 = pdfStamper_5.AcroFields;

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields_5.SetField("Folio", Folio);
                pdfFormFields_5.SetField("NombreSolicitante",
                    "(" + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno + "):");
                pdfFormFields_5.SetField("MontoPrestamo", montoPrestamo.ToString("N"));
                pdfFormFields_5.SetField("TasaPension", tasa.Value.ToString("F") + "%");
                pdfFormFields_5.SetField("Pagos", pagos.ToString());
                pdfFormFields_5.SetField("Mensualidad", monto2.ToString("N"));
                pdfFormFields_5.SetField("CAT", CAT.Value.ToString("F") + "%");
                pdfFormFields_5.SetField("DiaDePago",
                    "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES");
                //pdfFormFields_5.SetField("Seguro", seguro.ToString("N"));
                pdfFormFields_5.SetField("Seguro", "$" + "0");
                pdfFormFields_5.SetField("Apoderado", "Ricardo Troncoso Estrada");

                //pdfFormFields_5.SetField("Folio", Folio + "-2");//#

                pdfFormFields_5.SetField("fechaCorte", FechaCortePensiones.ToString());
                pdfFormFields_5.SetField("TasaPen", tasa.Value.ToString("F"));
                if (EstadoCuenta == "Envió correo electrónico")
                {
                    pdfFormFields_5.SetField("Opc1", "X");
                }
                else
                {
                    if (EstadoCuenta == "Consulta vía Internet")
                    {
                        pdfFormFields_5.SetField("Opc2", "X");
                    }
                    else
                    {
                        pdfFormFields_5.SetField("Opc3", "X");
                    }
                }
                var _COT_TablaAmortiza = _dbContext.COT_TablaAmortiza.Where(w => w.IdCotizador == oCotizacion.IdCotizador).ToList();
                //pdfFormFields_5.SetField("Folio", Folio + "-3");//#
                var fechaSol = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_5.SetField("NumCredito", "");
                pdfFormFields_5.SetField("FechaElaboracion", fechaSol.ToShortDateString());
                pdfFormFields_5.SetField("MontoFunerario", "0");
                pdfFormFields_5.SetField("PrimaSeguro", "0");

                pdfFormFields_5.SetField("NumCredito", "");
                pdfFormFields_5.SetField("PeriodoPago", "$ " + Convert.ToDecimal(_COT_TablaAmortiza[0].Total).ToString("N") + " mensual");
                pdfFormFields_5.SetField("FechaElaboracion", fechaSol.ToShortDateString());

                bool SiNoGastoFunerario = false;// oCotizacion.SeguroGastosFunerario;
                if (oCotizacion.IdTipoSeguro == 2)
                {
                    if (SiNoGastoFunerario)
                    {
                        pdfFormFields_5.SetField("MontoFunerario", (oCotizacion.Seguro ?? 0).ToString("N") + " pago único");
                        pdfFormFields_5.SetField("PrimaSeguro", "0");
                    }
                    else
                    {
                        pdfFormFields_5.SetField("MontoFunerario", "0");
                        pdfFormFields_5.SetField("PrimaSeguro", "0");
                    }
                    //pdfFormFields.SetField("ChekFunerarioSi", SiNoGastoFunerario ? "Yes" : "");
                    //pdfFormFields.SetField("ChekFunerarioNo", SiNoGastoFunerario == false ? "Yes" : "");
                }

                if (oCotizacion.IdTipoSeguro == 1)
                {
                    pdfFormFields_5.SetField("MontoFunerario", "0");
                    pdfFormFields_5.SetField("PrimaSeguro", (oCotizacion.Seguro ?? 0).ToString("N"));
                    //pdfFormFields.SetField("ChekFunerarioSi", "");
                    //pdfFormFields.SetField("ChekFunerarioNo", "");
                }

                pdfFormFields_5.SetField("ServicioMedico", montoServicioMedicoMensual.ToString("N") + " " + palabraServicioMedico);

                DateTime thisDay_5 = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_5.SetField("Dia", thisDay_5.ToString("dd"));
                pdfFormFields_5.SetField("Mes", thisDay_5.ToString("MM"));
                pdfFormFields_5.SetField("Anio", thisDay_5.ToString("yyyy"));
                pdfFormFields_5.SetField("Mes_2", thisDay_5.ToString("MMMM"));
                pdfFormFields_5.SetField("Anio_2", thisDay_5.ToString("yy") + ".");

                pdfFormFields_5.SetField("FirmaSolicitante", FirmaSolicitante);
                pdfFormFields_5.SetField("FirmaSolicitante_1", FirmaSolicitante_1);
                pdfFormFields_5.SetField("FirmaSolicitante_2", FirmaSolicitante_2);

                //pdfFormFields_5.SetField("Folio", Folio + "-4");//#
                /***** TABLA AMORTIZA *****/
                iTextSharp.text.Font fntTableFontHdr2 = FontFactory.GetFont("Arial", 7,
                    iTextSharp.text.Font.BOLD, BaseColor.Black);
                iTextSharp.text.Font fntTableFont2 = FontFactory.GetFont("Arial", 6, iTextSharp.text.Font.NORMAL,
                    BaseColor.Black);

                PdfPTable table2 = new PdfPTable(9);
                table2.WidthPercentage = 100;
                table2.HorizontalAlignment = 1;

                // pdfFormFields_5.SetField("Folio", Folio + "-5");//#

                PdfPCell head1_ = new PdfPCell(new Phrase("No. de Periodo", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head2_ = new PdfPCell(new Phrase("Fecha de Vencimiento", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head3_ = new PdfPCell(new Phrase("Saldo Inicial", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head4_ = new PdfPCell(new Phrase("Capital (Abono al principal)", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head5_ = new PdfPCell(new Phrase("Intereses ordinarios", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head6_ = new PdfPCell(new Phrase("IVA de los intereses", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head7_ = new PdfPCell(new Phrase("Total a Pagar Préstamo", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head8_ = new PdfPCell(new Phrase("Saldo Final (saldo insoluto)", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head81_ = new PdfPCell(new Phrase("Costo Servicio Médico", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head9_ = new PdfPCell(new Phrase("T O T A L:", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                };

                PdfPCell head10_ = new PdfPCell(new Phrase("", fntTableFontHdr2))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell cell1_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell2_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell3_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell4_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell5_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell6_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell7_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell8_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell81_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellCap_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellInt_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellIva_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellTotal_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellSalFin_ = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                table2.AddCell(head1_);
                table2.AddCell(head2_);
                table2.AddCell(head3_);
                table2.AddCell(head4_);
                table2.AddCell(head5_);
                table2.AddCell(head6_);
                table2.AddCell(head7_);
                table2.AddCell(head8_);
                table2.AddCell(head81_);

                // pdfFormFields_5.SetField("Folio", Folio + "-6");//#

                decimal totalCapital2 = 0;
                decimal totalInteres2 = 0;
                decimal totalIva2 = 0;
                decimal total2 = 0;
                decimal totalSaldoFinal2 = 0;


                cotTablaAmortiza = _dbContext.Database.SqlQueryRaw<COT_TablaAmortizaItem>("EXEC usp_GetTablaPagosNewInDB @IdCotizador = {0}", oCotizacion.IdCotizador).ToList();
                var totalFilasPension = cotTablaAmortiza.Count; //oCotizacion.COT_TablaAmortiza.Count;

                foreach (var item in cotTablaAmortiza)
                {
                    cell1_.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont2);
                    DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                    cell2_.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont2);
                    cell3_.Phrase = new Phrase("$" + item.SaldoInicial.ToString("N"), fntTableFont2);
                    cell4_.Phrase = new Phrase("$" + item.Capital.ToString("N"), fntTableFont2);
                    cell5_.Phrase = new Phrase("$" + item.Interes.ToString("N"), fntTableFont2);
                    cell6_.Phrase = new Phrase("$" + item.IVA.ToString("N"), fntTableFont2);
                    cell7_.Phrase = new Phrase("$" + item.Total.ToString("N"), fntTableFont2);
                    cell8_.Phrase = new Phrase("$" + item.SaldoFinal.ToString("N"), fntTableFont2);
                    cell81_.Phrase = new Phrase("$" + item.ServicioMedico.ToString("N"), fntTableFont2);

                    table2.AddCell(cell1_);
                    table2.AddCell(cell2_);
                    table2.AddCell(cell3_);
                    table2.AddCell(cell4_);
                    table2.AddCell(cell5_);
                    table2.AddCell(cell6_);
                    table2.AddCell(cell7_);
                    table2.AddCell(cell8_);
                    table2.AddCell(cell81_);

                    totalCapital2 = (decimal)(totalCapital2 + item.Capital);
                    totalInteres2 = (decimal)(totalInteres2 + item.Interes);
                    totalIva2 = (decimal)(totalIva2 + item.IVA);
                    total2 = (decimal)(total2 + item.Total);
                    totalSaldoFinal2 = (decimal)(totalSaldoFinal2 + item.SaldoFinal);

                }

                // pdfFormFields_5.SetField("Folio", Folio + "-7");//#
                table2.AddCell(head9_);

                cellCap_.Phrase = new Phrase("$" + totalCapital2.ToString("N"), fntTableFont2);
                cellInt_.Phrase = new Phrase("$" + totalInteres2.ToString("N"), fntTableFont2);
                cellIva_.Phrase = new Phrase("$" + totalIva2.ToString("N"), fntTableFont2);
                cellTotal_.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont2);
                cellSalFin_.Phrase = new Phrase("");
                //cellSalFin.Phrase = new Phrase("$" + totalSaldoFinal.ToString("N"), fntTableFont);

                table2.AddCell(cellCap_);
                table2.AddCell(cellInt_);
                table2.AddCell(cellIva_);
                table2.AddCell(cellTotal_);
                table2.AddCell(cellSalFin_);
                table2.AddCell(cellSalFin_);

                // pdfFormFields_5.SetField("Folio", Folio + "-8");//#

                PdfContentByte cb7 = null;
                cb7 = pdfStamper_5.GetOverContent(9);

                ColumnText ct7 = new ColumnText(cb7);
                ct7.Alignment = Element.ALIGN_CENTER;
                ct7.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 255);
                ct7.AddElement(table2);
                ct7.Go();
                // pdfFormFields_5.SetField("Folio", Folio + "-a");//#
                /**********************************************************/
                PdfContentByte cb8 = null;
                cb5 = pdfStamper_5.GetOverContent(1);

                ColumnText ct8 = new ColumnText(cb5);
                ct8.Alignment = Element.ALIGN_LEFT;
                ct8.Leading = Convert.ToUInt64(12);

                ct8.SetSimpleColumn(PageSize.A4.Left + 203, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 559);
                //  pdfFormFields_5.SetField("Folio", Folio + "-b");//#
                ct8.Go();

                for (int i = 2; i < 8; i++)
                {
                    if (i != 6)
                    {
                        PdfContentByte cb6 = null;
                        cb6 = pdfStamper_5.GetOverContent(i);
                        ColumnText ct6 = new ColumnText(cb6);
                        ct6.Alignment = Element.ALIGN_LEFT;
                        ct6.SetSimpleColumn(PageSize.A4.Left + 28, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                            PageSize.A4.Top - 811);

                    }
                    else
                    {
                        PdfContentByte cb6 = null;
                        cb6 = pdfStamper_5.GetOverContent(i);
                        ColumnText ct6 = new ColumnText(cb6);
                        ct6.Alignment = Element.ALIGN_JUSTIFIED;
                        ct6.Leading = Convert.ToUInt64(12);
                        ct6.SetSimpleColumn(PageSize.A4.Left + 28, PageSize.A4.Bottom, PageSize.A4.Right - 9,
                            PageSize.A4.Top - 740);


                        ct6.Go();
                    }
                }

                if (totalFilasPension > 56)
                {
                    if (totalFilasPension > 56 && totalFilasPension < 126)
                    {
                        iTextSharp.text.Rectangle size = pdfReader_5.GetPageSizeWithRotation(1);
                        pdfStamper_5.InsertPage(10, size);

                        PdfPTable table_3 = new PdfPTable(9);
                        table_3.WidthPercentage = 100;
                        table_3.HorizontalAlignment = 1;

                        foreach (var item in cotTablaAmortiza)
                        {
                            if (item.NoPago > 56 && item.NoPago < 126)
                            {
                                cell1_.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont2);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont2);
                                cell3_.Phrase = new Phrase("$" + item.SaldoInicial.ToString("N"),
                                    fntTableFont2);
                                cell4_.Phrase = new Phrase("$" + item.Capital.ToString("N"), fntTableFont2);
                                cell5_.Phrase = new Phrase("$" + item.Interes.ToString("N"), fntTableFont2);
                                cell6_.Phrase = new Phrase("$" + item.IVA.ToString("N"), fntTableFont2);
                                cell7_.Phrase = new Phrase("$" + item.Total.ToString("N"), fntTableFont2);
                                cell8_.Phrase = new Phrase("$" + item.SaldoFinal.ToString("N"),
                                    fntTableFont2);
                                cell81_.Phrase = new Phrase("$" + item.ServicioMedico.ToString("N"), fntTableFont2);

                                table_3.AddCell(cell1_);
                                table_3.AddCell(cell2_);
                                table_3.AddCell(cell3_);
                                table_3.AddCell(cell4_);
                                table_3.AddCell(cell5_);
                                table_3.AddCell(cell6_);
                                table_3.AddCell(cell7_);
                                table_3.AddCell(cell8_);
                                table_3.AddCell(cell81_);


                            }
                        }

                        table_3.AddCell(head9_);
                        //table_3.AddCell(head10_);
                        //table_3.AddCell(head10_);

                        cellCap_.Phrase = new Phrase("$" + totalCapital2.ToString("N"), fntTableFont2);
                        cellInt_.Phrase = new Phrase("$" + totalInteres2.ToString("N"), fntTableFont2);
                        cellIva_.Phrase = new Phrase("$" + totalIva2.ToString("N"), fntTableFont2);
                        cellTotal_.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont2);
                        cellSalFin_.Phrase = new Phrase("");
                        //cellSalFin.Phrase = new Phrase("$" + totalSaldoFinal.ToString("N"), fntTableFont);

                        table_3.AddCell(cellCap_);
                        table_3.AddCell(cellInt_);
                        table_3.AddCell(cellIva_);
                        table_3.AddCell(cellTotal_);
                        table_3.AddCell(cellSalFin_);
                        table_3.AddCell(cellSalFin_);

                        PdfContentByte hoja10 = null;
                        hoja10 = pdfStamper_5.GetOverContent(10);

                        ColumnText columna10 = new ColumnText(hoja10);
                        columna10.Alignment = Element.ALIGN_CENTER;
                        columna10.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna10.AddElement(table_3);
                        columna10.Go();





                    }


                }


                /**********************************************************/

                pdfStamper_5.Close();

                resultado = ms;
                break;

            #endregion ContratoPensiones

            case "ContratoSOFOM":

                #region ContratoSOFOM


                PdfReader pdfReader_CS = new PdfReader(pdfTemplate_10);
                PdfStamper pdfStamper_CS = new PdfStamper(pdfReader_CS, ms);
                AcroFields pdfFormFields_CS = pdfStamper_CS.AcroFields;

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields_CS.SetField("Folio", Folio);
                pdfFormFields_CS.SetField("NombreSolicitante",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_CS.SetField("MontoPrestamo", "$" + montoPrestamo.ToString("N"));
                //var t = "Ordinaria " + tasa.Value.ToString("F") + "%" + " IVA Fija";
                pdfFormFields_CS.SetField("TasaPension", tasa.Value.ToString("F") + "%");
                pdfFormFields_CS.SetField("TasaPen", tasa.Value.ToString("F"));
                pdfFormFields_CS.SetField("Pagos", pagos.ToString());
                //pdfFormFields_CS.SetField("PeriodoPago", "$ " + Convert.ToDecimal(oCotizacion.COT_TablaAmortiza[0].Total).ToString("N") + " mensual");
                pdfFormFields_CS.SetField("Mensualidad", "$" + monto2.ToString("N"));
                pdfFormFields_CS.SetField("CAT", CAT.Value.ToString("F") + "%");
                pdfFormFields_CS.SetField("DiaDePago",
                    "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES");

                pdfFormFields_CS.SetField("Seguro", "$" + "0");
                //pdfFormFields_CS.SetField("Seguro", "$" + seguro.ToString("N"));
                pdfFormFields_CS.SetField("lblNumContrato", numSolCredito);
                // pdfFormFields_CS.SetField("fechaCorte", FechaCorte == null ? "" : FechaCorte.DiaInicio.ToString());
                pdfFormFields_CS.SetField("fechaCorte", FechaCorte.ToString());
                //pdfFormFields_CS.SetField("fechaCorte", "01");


                if (EstadoCuenta == "Envió correo electrónico")
                {
                    pdfFormFields_CS.SetField("Opc1", "X");
                }
                else
                {
                    if (EstadoCuenta == "Consulta vía Internet")
                    {
                        pdfFormFields_CS.SetField("Opc2", "X");
                    }
                    else
                    {
                        pdfFormFields_CS.SetField("Opc3", "X");
                    }
                }


                DateTime thisDay_CS = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_CS.SetField("Dia", thisDay_CS.ToString("dd"));
                pdfFormFields_CS.SetField("Mes", thisDay_CS.ToString("MM"));
                pdfFormFields_CS.SetField("Anio", thisDay_CS.ToString("yyyy"));
                pdfFormFields_CS.SetField("Mes_2", thisDay_CS.ToString("MMMM"));
                pdfFormFields_CS.SetField("Anio_2", thisDay_CS.ToString("yy") + ".");

                var fechaAct = thisDay_CS.ToString("dd") + " del mes de " + thisDay_CS.ToString("MMMM") +
                               " del año " + thisDay_CS.ToString("yyyy") + ".";
                pdfFormFields_CS.SetField("Fecha", fechaAct);

                bool SiNoGastoFunerarioSofom = false;//oCotizacion.SeguroGastosFunerario;
                if (oCotizacion.IdTipoSeguro == 2)
                {
                    if (SiNoGastoFunerarioSofom)
                    {
                        //pdfFormFields_CS.SetField("MontoFunerario", (oCotizacion.Seguro??0).ToString("N") + " pago único");
                        pdfFormFields_CS.SetField("MontoFunerario", (oCotizacion.Seguro ?? 0).ToString("N"));
                        pdfFormFields_CS.SetField("PrimaSeguro", "0");
                    }
                    else
                    {
                        pdfFormFields_CS.SetField("MontoFunerario", "");
                        pdfFormFields_CS.SetField("PrimaSeguro", "0");
                    }
                    //pdfFormFields.SetField("ChekFunerarioSi", SiNoGastoFunerario ? "Yes" : "");
                    //pdfFormFields.SetField("ChekFunerarioNo", SiNoGastoFunerario == false ? "Yes" : "");
                }

                if (oCotizacion.IdTipoSeguro == 1)
                {
                    pdfFormFields_CS.SetField("MontoFunerario", "0");
                    pdfFormFields_CS.SetField("PrimaSeguro", (oCotizacion.Seguro ?? 0).ToString("N"));
                    //pdfFormFields.SetField("ChekFunerarioSi", "");
                    //pdfFormFields.SetField("ChekFunerarioNo", "");
                }

                //pdfFormFields_CS.SetField("ServicioMedico", montoServicioMedicoMensual.ToString("N") + " " + palabraServicioMedico);
                //pdfFormFields_CS.SetField("MontoFunerario", (oCotizacion.Seguro??0).ToString("N"));
                //pdfFormFields_CS.SetField("PrimaSeguro", (oCotizacion.Seguro??0).ToString("N"));

                pdfFormFields_CS.SetField("NumCondusef", this.Condusef);
                /***** TABLA AMORTIZA *****/
                iTextSharp.text.Font fntTableFontHdrCS = FontFactory.GetFont("Arial", 7,
                    iTextSharp.text.Font.BOLD, BaseColor.Black);
                iTextSharp.text.Font fntTableFontCS = FontFactory.GetFont("Arial", 6,
                    iTextSharp.text.Font.NORMAL, BaseColor.Black);

                PdfPTable tableCS = new PdfPTable(8);
                tableCS.WidthPercentage = 100;
                tableCS.HorizontalAlignment = 1;

                PdfPCell head1_CS = new PdfPCell(new Phrase("N° de Periodo", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head2_CS = new PdfPCell(new Phrase("Fecha de Vencimiento", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head3_CS = new PdfPCell(new Phrase("Saldo Inicial", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head4_CS = new PdfPCell(new Phrase("Capital (Abono al principal)", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head5_CS = new PdfPCell(new Phrase("Interés ordinarios", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head6_CS = new PdfPCell(new Phrase("IVA de los intereses", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head7_CS = new PdfPCell(new Phrase("Total a Pagar", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head8_CS = new PdfPCell(new Phrase("Saldo Final (saldo insoluto)", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                //PdfPCell head81_CS = new PdfPCell(new Phrase("Costo Servicio Médico", fntTableFontHdrCS))
                //{
                //    BackgroundColor = BaseColor.White,
                //    VerticalAlignment = Element.ALIGN_MIDDLE,
                //    HorizontalAlignment = Element.ALIGN_CENTER
                //};
                PdfPCell head9_CS = new PdfPCell(new Phrase("Total", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell head10_CS = new PdfPCell(new Phrase("", fntTableFontHdrCS))
                {
                    BackgroundColor = BaseColor.White,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell cell1_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell2_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell3_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell4_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell5_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell6_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell7_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell8_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                //PdfPCell cell81_CS = new PdfPCell()
                //{
                //    VerticalAlignment = Element.ALIGN_MIDDLE,
                //    HorizontalAlignment = Element.ALIGN_CENTER
                //};

                PdfPCell cellCap_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellInt_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellIva_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellTotal_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellSalFin_CS = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                tableCS.AddCell(head1_CS);
                tableCS.AddCell(head2_CS);
                tableCS.AddCell(head3_CS);
                tableCS.AddCell(head4_CS);
                tableCS.AddCell(head5_CS);
                tableCS.AddCell(head6_CS);
                tableCS.AddCell(head7_CS);
                tableCS.AddCell(head8_CS);
                //tableCS.AddCell(head81_CS);

                decimal totalCapital2CS = 0;
                decimal totalInteres2CS = 0;
                decimal totalIva2CS = 0;
                decimal total2CS = 0;
                decimal totalSaldoFinal2CS = 0;

                var totalFilas = oCotizacion.COT_TablaAmortiza.Count;

                foreach (var item in oCotizacion.COT_TablaAmortiza)
                {
                    cell1_CS.Phrase = new Phrase(item.NoPago.ToString(), fntTableFontCS);
                    DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                    cell2_CS.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFontCS);
                    cell3_CS.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"), fntTableFontCS);
                    cell4_CS.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFontCS);
                    cell5_CS.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFontCS);
                    cell6_CS.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFontCS);
                    cell7_CS.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFontCS);
                    cell8_CS.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"), fntTableFontCS);

                    tableCS.AddCell(cell1_CS);
                    tableCS.AddCell(cell2_CS);
                    tableCS.AddCell(cell3_CS);
                    tableCS.AddCell(cell4_CS);
                    tableCS.AddCell(cell5_CS);
                    tableCS.AddCell(cell6_CS);
                    tableCS.AddCell(cell7_CS);
                    tableCS.AddCell(cell8_CS);

                    totalCapital2CS = (decimal)(totalCapital2CS + item.Capital);
                    totalInteres2CS = (decimal)(totalInteres2CS + item.Interes);
                    totalIva2CS = (decimal)(totalIva2CS + item.IVA);
                    total2CS = (decimal)(total2CS + item.Total);
                    totalSaldoFinal2CS = (decimal)(totalSaldoFinal2CS + item.SaldoFinal);


                }

                tableCS.AddCell(head9_CS);
                tableCS.AddCell(head10_CS);
                tableCS.AddCell(head10_CS);

                cellCap_CS.Phrase = new Phrase("$" + totalCapital2CS.ToString("N"), fntTableFontCS);
                cellInt_CS.Phrase = new Phrase("$" + totalInteres2CS.ToString("N"), fntTableFontCS);
                cellIva_CS.Phrase = new Phrase("$" + totalIva2CS.ToString("N"), fntTableFontCS);
                cellTotal_CS.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFontCS);
                cellSalFin_CS.Phrase = new Phrase("");
                //cellSalFin.Phrase = new Phrase("$" + totalSaldoFinal.ToString("N"), fntTableFont);

                tableCS.AddCell(cellCap_CS);
                tableCS.AddCell(cellInt_CS);
                tableCS.AddCell(cellIva_CS);
                tableCS.AddCell(cellTotal_CS);
                tableCS.AddCell(cellSalFin_CS);


                PdfContentByte cb7CS = null;
                cb7CS = pdfStamper_CS.GetOverContent(8);

                ColumnText ct7CS = new ColumnText(cb7CS);
                ct7CS.Alignment = Element.ALIGN_CENTER;
                ct7CS.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 257);
                ct7CS.AddElement(tableCS);
                ct7CS.Go();

                if (totalFilas < 55)
                {
                    ct7CS.AddElement(
                        new Phrase("Registro de Contrato de Adhesión CONDUSEF Núm.: " + this.Condusef + ".",
                            FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                    ct7CS.Go();
                }


                if (totalFilas > 56)
                {
                    if (totalFilas > 56 && totalFilas < 126)
                    {
                        iTextSharp.text.Rectangle size = pdfReader_CS.GetPageSizeWithRotation(1);
                        pdfStamper_CS.InsertPage(9, size);

                        PdfPTable table_3 = new PdfPTable(8);
                        table_3.WidthPercentage = 100;
                        table_3.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 56 && item.NoPago < 126)
                            {
                                cell1_CS.Phrase = new Phrase(item.NoPago.ToString(), fntTableFontCS);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_CS.Phrase = new Phrase(fechaVencimiento.ToShortDateString(),
                                    fntTableFontCS);
                                cell3_CS.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFontCS);
                                cell4_CS.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"),
                                    fntTableFontCS);
                                cell5_CS.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"),
                                    fntTableFontCS);
                                cell6_CS.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFontCS);
                                cell7_CS.Phrase = new Phrase("$" + item.Total.Value.ToString("N"),
                                    fntTableFontCS);
                                cell8_CS.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFontCS);

                                table_3.AddCell(cell1_CS);
                                table_3.AddCell(cell2_CS);
                                table_3.AddCell(cell3_CS);
                                table_3.AddCell(cell4_CS);
                                table_3.AddCell(cell5_CS);
                                table_3.AddCell(cell6_CS);
                                table_3.AddCell(cell7_CS);
                                table_3.AddCell(cell8_CS);


                            }
                        }

                        table_3.AddCell(head9_CS);
                        table_3.AddCell(head10_CS);
                        table_3.AddCell(head10_CS);

                        cellCap_CS.Phrase = new Phrase("$" + totalCapital2CS.ToString("N"), fntTableFontCS);
                        cellInt_CS.Phrase = new Phrase("$" + totalInteres2CS.ToString("N"), fntTableFontCS);
                        cellIva_CS.Phrase = new Phrase("$" + totalIva2CS.ToString("N"), fntTableFontCS);
                        cellTotal_CS.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFontCS);
                        cellSalFin_CS.Phrase = new Phrase("");
                        //cellSalFin.Phrase = new Phrase("$" + totalSaldoFinal.ToString("N"), fntTableFont);

                        table_3.AddCell(cellCap_CS);
                        table_3.AddCell(cellInt_CS);
                        table_3.AddCell(cellIva_CS);
                        table_3.AddCell(cellTotal_CS);
                        table_3.AddCell(cellSalFin_CS);

                        PdfContentByte hoja10 = null;
                        hoja10 = pdfStamper_CS.GetOverContent(9);

                        ColumnText columna10 = new ColumnText(hoja10);
                        columna10.Alignment = Element.ALIGN_CENTER;
                        columna10.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna10.AddElement(table_3);
                        columna10.Go();

                        columna10.AddElement(
                            new Phrase(
                                "Registro de Contrato de Adhesión CONDUSEF Núm.: " + this.Condusef + ".",
                                FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                        columna10.Go();



                    }


                }


                /**********************************************************/

                pdfStamper_CS.Close();

                resultado = ms;
                break;

            #endregion ContratoSOFOM

            case "PagaréIMSS":

                #region PagaréIMSS

                PdfReader pdfReader_3 = new PdfReader(pdfTemplate_3);
                PdfStamper pdfStamper_3 = new PdfStamper(pdfReader_3, ms);
                AcroFields pdfFormFields_3 = pdfStamper_3.AcroFields;

                //hoja 1

                DateTime thisDay_3 = oSolicitud.FechaAlta ?? DateTime.Today;

                pdfFormFields_3.SetField("Folio_Pagare", Folio);
                pdfFormFields_3.SetField("Calle_Pagare", Calle);
                pdfFormFields_3.SetField("NumExt_Pagare", NumExterior);
                pdfFormFields_3.SetField("NumInt_Pagare", NumInterior);
                pdfFormFields_3.SetField("Colonia_Pagare", oColonia.Colonia1);
                pdfFormFields_3.SetField("Municipio_Pagare", oColonia.Municipio);
                pdfFormFields_3.SetField("CodigoPostal_Pagare", oColonia.CodigoPostal);
                pdfFormFields_3.SetField("Estado_Pagare", oColonia.Estado);
                pdfFormFields_3.SetField("Dia_Pagare", thisDay_3.ToString("dd"));
                pdfFormFields_3.SetField("Mes_Pagare", thisDay_3.ToString("MMMM"));
                pdfFormFields_3.SetField("Anio_Pagare", thisDay_3.ToString("yyyy") + ".");
                pdfFormFields_3.SetField("CondusefIMSS_Pagare", this.CondusefPensionadosIMSS);

                PdfContentByte pcb1 = null;
                pcb1 = pdfStamper_3.GetOverContent(1);
                ColumnText ct2 = new ColumnText(pcb1);
                ct2.Alignment = Element.ALIGN_JUSTIFIED;
                ct2.Leading = Convert.ToUInt64(12);


                ct2.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 172);

                ct2.AddText(
                    new Phrase(
                        "Por este PAGARÉ, " + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " +
                        ApellidoMaterno +
                        " me obligo a pagar incondicionalmente a la orden de Profuturo GNP, S.A. de C.V., SOFOM, E.N.R la cantidad de " +
                        "$ " + montoPrestamo.ToString("N") + " (" + montoPrestamoLetras.ToLower() +
                        ") cantidad que debo y causará interés ordinario a la tasa del " +
                        tasa.Value.ToString("F") +
                        " % anual fija más el Impuesto al Valor Agregado correspondiente, " +
                        "pagaderos en el domicilio ubicado en Boulevard Adolfo López Mateos número 2009, piso \"4\", colonia Los Alpes, " +
                        "Alcaldía Álvaro Obregón, Código Postal 01010, en la CDMX. \n \n",
                        FontFactory.GetFont("Arial", 9)));

                ct2.AddText(
                    new Phrase(
                        "El valor del pagaré se cubrirá mediante " + pagos.ToString() + " (" +
                        pagosLetras.Substring(0, pagosLetras.IndexOf("P")) +
                        ") pagos consecutivos e ininterrumpidos, cada uno por la cantidad de $ " +
                        mensualidad.Value.ToString("N") + " (" + mensualidadLetras.ToLower() + ")" +
                        " mismos que realizaré a mas tardar el dia 01 de cada mes.",
                        FontFactory.GetFont("Arial", 9)));
                ct2.Go();
                PdfContentByte cb3 = null;
                cb3 = pdfStamper_3.GetOverContent(1);

                pdfStamper_3.Close();

                resultado = ms;
                break;

            #endregion PagaréIMSS

            case "PagarePensiones":

                #region PagarePensiones

                PdfReader pdfReader_PP = new PdfReader(pdfTemplate_8);
                PdfStamper pdfStamper_PP = new PdfStamper(pdfReader_PP, ms);
                AcroFields pdfFormFields_PP = pdfStamper_PP.AcroFields;

                pdfFormFields_PP.SetField("Folio", Folio);
                pdfFormFields_PP.SetField("NombreSolicitante",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                //-----------pdfFormFields_3.SetField("PagosMensuales", "$" + suma.ToString("N"));
                pdfFormFields_PP.SetField("PagosMensuales", "$" + montoPrestamo.ToString("N"));
                pdfFormFields_PP.SetField("Tasa", tasa.Value.ToString("F") + "%");

                pdfFormFields_PP.SetField("Calle", Calle);
                pdfFormFields_PP.SetField("NumExt", NumExterior);
                pdfFormFields_PP.SetField("NumInt", NumInterior);
                pdfFormFields_PP.SetField("Colonia", oColonia.Colonia1);
                pdfFormFields_PP.SetField("Municipio", oColonia.Municipio);
                pdfFormFields_PP.SetField("CodigoPostal", oColonia.CodigoPostal);
                pdfFormFields_PP.SetField("Estado", oColonia.Estado);
                DateTime thisDay_PP = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_PP.SetField("Dia", thisDay_PP.ToString("dd"));
                pdfFormFields_PP.SetField("Mes", thisDay_PP.ToString("MM"));
                pdfFormFields_PP.SetField("Anio", thisDay_PP.ToString("yyyy") + ".");


                pdfFormFields_PP.SetField("MontoPedido", montoPrestamo.ToString("N"));
                pdfFormFields_PP.SetField("Plazo", pagos.ToString());
                pdfFormFields_PP.SetField("PagosMensuales", mensualidad.Value.ToString("N"));
                pdfFormFields_PP.SetField("PagosLetras", mensualidadLetras.ToLower());

                pdfFormFields_PP.SetField("FirmaSolicitante", FirmaSolicitante);

                PdfContentByte pcb1_PP = null;
                pcb1 = pdfStamper_PP.GetOverContent(1);
                ColumnText ct2_PP = new ColumnText(pcb1);
                ct2_PP.Alignment = Element.ALIGN_JUSTIFIED;
                ct2_PP.Leading = Convert.ToUInt64(12);


                ct2_PP.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 200);

                //ct2_PP.AddText(new Phrase("Por este PAGARÉ, " + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno + " me obligo a pagar incondicionalmente a la orden de Profuturo Pensiones, S.A. de C.V., la cantidad de " +
                //                       "$ " + montoPrestamo.ToString("N") + " (" + montoPrestamoLetras.ToLower() + ") cantidad que causará interés ordinario a la tasa del " + tasa.Value.ToString("F") + " % Anual fija más el Impuesto al Valor Agregado correspondiente, " +
                //                       "pagaderos en el domicilio ubicado en Boulevard Adolfo López Mateos número 2009, piso \"4\", colonia Los Alpes, " +
                //                       "Delegación Álvaro Obregón,Código Postal 01010, en México, Ciudad de México. \n \n", FontFactory.GetFont("Arial", 10)));

                //ct2_PP.AddText(
                //    new Phrase(
                //        "El valor del pagaré se cubrirá mediante " + pagos.ToString() + " (" + pagosLetras.Substring(0, pagosLetras.IndexOf("P")) + ") pagos consecutivos e ininterrumpidos, cada uno por la cantidad de $ " + mensualidad.Value.ToString("N") + " (" + mensualidadLetras.ToLower() + ")",
                //        FontFactory.GetFont("Arial", 10)));
                var phrase = new Phrase();


                phrase.Add(new Chunk(
                    "Por este PAGARÉ, " + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " +
                    ApellidoMaterno +
                    " me obligo a pagar incondicionalmente a la orden de ",
                    FontFactory.GetFont("Arial", 10)));

                phrase.Add(new Chunk("Profuturo Pensiones S.A. de C.V., ", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));


                phrase.Add(new Chunk(
                      "la cantidad de " +
                      "$ " + montoPrestamo.ToString("N") +
                      " cantidad que debo y  causará interés ordinario a la tasa del " +
                      tasa.Value.ToString("F") +
                      " % anual fija más el Impuesto al Valor Agregado correspondiente, " +
                      "pagaderos en el domicilio ubicado en Boulevard Adolfo López Mateos número 2009, piso \"4\", colonia Los Alpes, " +
                      "Alcaldía Álvaro Obregón,Código Postal 01010, en la CDMX. \n \n",
                      FontFactory.GetFont("Arial", 10)));

                ct2_PP.AddText(phrase);

                //ct2_PP.AddText(
                //     new Phrase(
                //         "Por este PAGARÉ, " + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " +
                //         ApellidoMaterno +
                //         " me obligo a pagar incondicionalmente a la orden de Profuturo Pensiones S.A. de C.V., la cantidad de " +
                //         "$ " + montoPrestamo.ToString("N") +
                //         " cantidad que debo y  causará interés ordinario a la tasa del " +
                //         tasa.Value.ToString("F") +
                //         " % anual fija más el Impuesto al Valor Agregado correspondiente, " +
                //         "pagaderos en el domicilio ubicado en Boulevard Adolfo López Mateos número 2009, piso \"4\", colonia Los Alpes, " +
                //         "Delegación Álvaro Obregón,Código Postal 01010, en la CDMX. \n \n",
                //         FontFactory.GetFont("Arial", 10)));

                ct2_PP.AddText(
                    new Phrase(
                        "El valor del pagaré se cubrirá mediante " + pagos.ToString() +
                        " pagos consecutivos e ininterrumpidos, cada uno por la cantidad de $ " +
                        mensualidad.Value.ToString("N") + " (" + mensualidadLetras.ToLower() +
                        ") mismos que realizaré a mas tardar el día 01 de cada mes.",
                        FontFactory.GetFont("Arial", 10)));

                ct2_PP.Go();

                pdfStamper_PP.Close();

                resultado = ms;
                break;

            #endregion PagarePensiones

            case "PagareSOFOM ":

                #region PagareSOFOM

                PdfReader pdfReader_PS = new PdfReader(pdfTemplate_12);
                PdfStamper pdfStamper_PS = new PdfStamper(pdfReader_PS, ms);
                AcroFields pdfFormFields_PS = pdfStamper_PS.AcroFields;

                pdfFormFields_PS.SetField("Folio", Folio);
                pdfFormFields_PS.SetField("NombreSolicitante",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                //-----------pdfFormFields_3.SetField("PagosMensuales", "$" + suma.ToString("N"));
                pdfFormFields_PS.SetField("PagosMensuales", "" + montoPrestamo.ToString("N"));
                pdfFormFields_PS.SetField("Tasa", tasa.Value.ToString("F"));
                pdfFormFields_PS.SetField("Plazo", pagos.ToString());
                pdfFormFields_PS.SetField("Mensualidad", "$" + mensualidad.Value.ToString("N"));
                pdfFormFields_PS.SetField("MensualidadLetras", mensualidadLetras.ToLower());
                pdfFormFields_PS.SetField("Calle", Calle);
                pdfFormFields_PS.SetField("NumExt", NumExterior);
                pdfFormFields_PS.SetField("NumInt", NumInterior);
                pdfFormFields_PS.SetField("Colonia", oColonia.Colonia1);
                pdfFormFields_PS.SetField("Municipio", oColonia.Municipio);
                pdfFormFields_PS.SetField("CodigoPostal", oColonia.CodigoPostal);
                pdfFormFields_PS.SetField("Estado", oColonia.Estado);
                DateTime thisDay_PS = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_PS.SetField("Dia", thisDay_PS.ToString("dd"));
                pdfFormFields_PS.SetField("Mes", thisDay_PS.ToString("MM"));
                pdfFormFields_PS.SetField("Anio", thisDay_PS.ToString("yyyy") + ".");

                pdfFormFields_PS.SetField("NumCondusef", this.Condusef);



                pdfStamper_PS.Close();

                resultado = ms;
                break;

            #endregion PagareSOFOM

            case "CartaPago ":

                #region CartaPago


                PdfReader pdfReader_4 = new PdfReader(pdfTemplate_4);
                PdfStamper pdfStamper_4 = new PdfStamper(pdfReader_4, ms);
                AcroFields pdfFormFields_4 = pdfStamper_4.AcroFields;
                DateTime thisDay_4 = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_4.SetField("lblDia", thisDay_4.ToString("dd"));
                pdfFormFields_4.SetField("lblMes", thisDay_4.ToString("MMMM"));
                pdfFormFields_4.SetField("lblAnio", thisDay_4.ToString("yyyy"));
                pdfFormFields_4.SetField("lblNumContrato", numSolCredito);
                pdfFormFields_4.SetField("lblNumApellidoPaterno", ApellidoPaterno);
                pdfFormFields_4.SetField("lblNumApellidoMaterno", ApellidoMaterno);
                pdfFormFields_4.SetField("lblNombre", Nombre + " " + SegundoNombre);
                matricula = oSolicitantePF.NSS;
                matricula = oSolicitantePF.NSS;
                var mat = Convert.ToString(matricula);
                if (mat.Length < 11)
                {
                    mat = "0" + mat;
                }
                tasa = (tasa / 12);
                pdfFormFields_4.SetField("lblMatricula", mat.ToString());
                pdfFormFields_4.SetField("lblDelegacion", dependencia);
                pdfFormFields_4.SetField("lblClave", claveDelegPago);
                pdfFormFields_4.SetField("ChekTrabajador", chekTrabajador == true ? "Yes" : "");
                pdfFormFields_4.SetField("ChekJubilado", chekJubilado == true ? "Yes" : "");
                pdfFormFields_4.SetField("ChekPensionado", chekPensionado == true ? "Yes" : "");
                //pdfFormFields_4.SetField("lblTasaInteres", tasa.Value.ToString("F") + "%");
                pdfFormFields_4.SetField("lblTasaInteres", (tasa.Value / 100).ToString(specifier, culture));
                pdfFormFields_4.SetField("lblCat", CAT.Value.ToString("N") + "%");
                pdfFormFields_4.SetField("lblImportePrestamo", montoPrestamo.ToString("N"));
                pdfFormFields_4.SetField("lblRetencionPMensual", MensualidadPagar.Value.ToString("N"));
                pdfFormFields_4.SetField("lblNumeroDescuento", numPlazos.ToString());
                pdfFormFields_4.SetField("lblMontoTotalRetener", monto2.ToString("N"));
                pdfFormFields_4.SetField("lblNombreCompleto",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_4.SetField("lblMontoAPrestrarInt", montoPrestamo.ToString("N"));
                pdfFormFields_4.SetField("lblMontoAPrestrarString", "( " + montoPrestamoLetras + " )");
                pdfFormFields_4.SetField("lblPlazo", plazos);
                pdfFormFields_4.SetField("lblSumatoriaMensualidades", monto2.ToString("N"));
                pdfFormFields_4.SetField("lblSumatoriaMensualidadString", "( " + montoLetras + " )");
                pdfFormFields_4.SetField("PagosMensuales", "$" + suma.ToString("N"));

                var oSolicitantePFCuentaBancaria = _dbContext.OT_SolicitantePFCuentaBancaria.FirstOrDefault(r => r.IdSolicitante == oSolicitante.IdSolicitante);

                var numeroCuenta = "";
                var banco = "";
                var cuentaClabe = "";
                if (oSolicitantePFCuentaBancaria != null)
                {
                    numeroCuenta = oSolicitantePFCuentaBancaria.CuentaClabe.Substring(6);
                    banco = oSolicitantePFCuentaBancaria.Banco;
                    cuentaClabe = oSolicitantePFCuentaBancaria.CuentaClabe.ToString();
                }
                //solicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().CuentaClabe.Substring(6);
                //numeroCuenta = numeroCuenta.Substring(0, 11);
                pdfFormFields_4.SetField("checkFrecuenciaQuincenal", frecuenciaQuincenal ? "Yes" : "");
                pdfFormFields_4.SetField("checkFrecuenciaMensual", frecuenciaMEnsual ? "Yes" : "");
                pdfFormFields_4.SetField("lblNumeroCuenta", numeroCuenta);
                //pdfFormFields_4.SetField("lblNumeroClave",oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().CuentaClabe.ToString());
                pdfFormFields_4.SetField("lblNumeroClave", cuentaClabe);
                //pdfFormFields_4.SetField("lblBanco",oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().Banco);
                pdfFormFields_4.SetField("lblBanco", banco);
                pdfFormFields_4.SetField("lblLugar", "Ciudad de México");

                //****************************

                PdfContentByte cb2 = null;
                cb2 = pdfStamper_4.GetOverContent(1);


                PdfContentByte cb4 = null;
                cb4 = pdfStamper_4.GetOverContent(1);


                ColumnText ct4 = new ColumnText(cb4);
                ct4.Alignment = Element.ALIGN_LEFT;
                ct4.Leading = Convert.ToUInt64(12);

                ct4.SetSimpleColumn(PageSize.A4.Left + 48, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 750);

                ct4.Go();

                pdfStamper_4.Close();

                resultado = ms;
                break;

            #endregion CartaPago

            case "CartaPagosPensiones":

                #region CartaPagosPensiones

                PdfReader pdfReader_CPP = new PdfReader(pdfTemplate_7);
                PdfStamper pdfStamper_CPP = new PdfStamper(pdfReader_CPP, ms);
                AcroFields pdfFormFields_CPP = pdfStamper_CPP.AcroFields;
                DateTime thisDay_CPP = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_CPP.SetField("lblDia", thisDay_CPP.ToString("dd"));
                pdfFormFields_CPP.SetField("lblMes", thisDay_CPP.ToString("MMMM"));
                pdfFormFields_CPP.SetField("lblAnio", thisDay_CPP.ToString("yyyy"));

                pdfFormFields_CPP.SetField("FirmaSolicitante", FirmaSolicitante);

                //****************************

                PdfContentByte cb2_CPP = null;
                cb2_CPP = pdfStamper_CPP.GetOverContent(1);


                PdfContentByte cb4_CPP = null;
                cb4_CPP = pdfStamper_CPP.GetOverContent(1);


                ColumnText ct4_CPP = new ColumnText(cb4_CPP);
                ct4_CPP.Alignment = Element.ALIGN_LEFT;
                ct4_CPP.Leading = Convert.ToUInt64(12);

                ct4_CPP.SetSimpleColumn(PageSize.A4.Left + 48, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 750);

                ct4_CPP.Go();

                pdfStamper_CPP.Close();

                resultado = ms;
                break;

            #endregion CartaPagosPensiones

            case "CartaPagoSOFOM":

                #region CartaPagoSOFOM

                PdfReader pdfReader_CPS = new PdfReader(pdfTemplate_11);
                PdfStamper pdfStamper_CPS = new PdfStamper(pdfReader_CPS, ms);
                AcroFields pdfFormFields_CPS = pdfStamper_CPS.AcroFields;
                DateTime thisDay_CPS = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_CPS.SetField("lblDia", thisDay_CPS.ToString("dd"));
                pdfFormFields_CPS.SetField("lblMes", thisDay_CPS.ToString("MMMM"));
                pdfFormFields_CPS.SetField("lblAnio", thisDay_CPS.ToString("yyyy"));
                pdfFormFields_CPS.SetField("lblNombreCompletoCliente",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);

                pdfFormFields_CPS.SetField("NumCondusef", this.Condusef);

                //****************************

                PdfContentByte cb2_CPS = null;
                cb2_CPS = pdfStamper_CPS.GetOverContent(1);


                PdfContentByte cb4_CPS = null;
                cb4_CPS = pdfStamper_CPS.GetOverContent(1);


                ColumnText ct4_CPS = new ColumnText(cb4_CPS);
                ct4_CPS.Alignment = Element.ALIGN_LEFT;
                ct4_CPS.Leading = Convert.ToUInt64(12);

                ct4_CPS.SetSimpleColumn(PageSize.A4.Left + 48, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 750);

                ct4_CPS.Go();

                pdfStamper_CPS.Close();

                resultado = ms;
                break;

            #endregion CartaPagoSOFOM

            case "CartaBuróJubiladosIMSS":

                #region CartaBuróJubiladosIMSS

                PdfReader pdfReader_13 = new PdfReader(pdfTemplate_13);
                PdfStamper pdfStamper_13 = new PdfStamper(pdfReader_13, ms);
                AcroFields pdfFormFields_13 = pdfStamper_13.AcroFields;

                TextInfo myTI_13 = new CultureInfo("en-US", false).TextInfo;

                var nombre_13 = myTI_13.ToTitleCase(Nombre.ToLower());
                var segNombre_13 = myTI_13.ToTitleCase(SegundoNombre.ToLower());
                var apPaterno_13 = myTI_13.ToTitleCase(ApellidoPaterno.ToLower());
                var apMaterno_13 = myTI_13.ToTitleCase(ApellidoMaterno.ToLower());


                var nombreCompleto_13 = nombre_13 + " " + segNombre_13 + " " + apPaterno_13 + " " + apMaterno_13;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                //pdfFormFields_13.SetField("Folio", Folio);
                //pdfFormFields_13.SetField("NombreSolitante", nombreCompleto_13);
                //pdfFormFields_13.SetField("RFC", RFC);
                //pdfFormFields_13.SetField("Domicilio",
                //    myTI_13.ToTitleCase(Calle.ToLower()) + ", " + NumExterior + " - " + NumInterior);
                //pdfFormFields_13.SetField("Municipio", myTI_13.ToTitleCase(oColonia.Municipio.ToLower()));
                //pdfFormFields_13.SetField("Estado", myTI_13.ToTitleCase(oColonia.Estado.ToLower()));
                //pdfFormFields_13.SetField("CodigoPostal", oColonia.CodigoPostal);
                //pdfFormFields_13.SetField("Telefonos", TelefonoCasa + " - " + Celular);
                DateTime thisDay_13 = oSolicitud.FechaAlta ?? DateTime.Today;
                //pdfFormFields_13.SetField("FechaActual", "Ciudad de México - " + thisDay_13.ToShortDateString());
                //pdfFormFields_13.SetField("NombreUsuario", myTI_13.ToTitleCase(nombreUsuario.ToLower()));
                //pdfFormFields_13.SetField("NombreFirmaCliente", nombreCompleto_13);

                //pdfFormFields_13.SetField("Colonia", myTI_13.ToTitleCase(oColonia.Colonia1.ToLower()));
                //pdfFormFields_13.SetField("CondusefJubiladosIMSS", this.CondusefJubiladosIMSS);

                //PdfContentByte cb1 = null;
                //cb1 = pdfStamper_1.GetOverContent(1);

                //Phrase Folio_BuroJubiladosImss = new Phrase(Folio, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
                Phrase NombreSolitante_BuroJubiladosImss = new Phrase(nombreCompleto_13, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase RFC_BuroJubiladosImss = new Phrase(RFC, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Domicilio_BuroJubiladosImss = new Phrase(myTI_13.ToTitleCase(Calle.ToLower()) + ", " + NumExterior + " - " + NumInterior, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Municipio_BuroJubiladosImss = new Phrase(myTI_13.ToTitleCase(oColonia.Municipio.ToLower()), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Estado_BuroJubiladosImss = new Phrase(myTI_13.ToTitleCase(oColonia.Estado.ToLower()), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Colonia_BuroJubiladosImss = new Phrase(myTI_13.ToTitleCase(oColonia.Colonia1.ToLower()), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CodigoPostal_BuroJubiladosImss = new Phrase(oColonia.CodigoPostal, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Telefonos_BuroJubiladosImss = new Phrase(TelefonoCasa + " - " + Celular, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase FechaActual_BuroJubiladosImss = new Phrase(thisDay_13.ToShortDateString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase NombreUsuario_BuroJubiladosImss = new Phrase(myTI_13.ToTitleCase(nombreUsuario.ToLower()), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase NombreFirmaCliente_BuroJubiladosImss = new Phrase(nombreCompleto_13, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CondusefJubiladosIMSS_BuroJubiladosImss = new Phrase(this.CondusefJubiladosIMSS, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD));
                //LlenarCampo(pdfStamper_13, 1, Folio_BuroJubiladosImss, 79, 727, 148, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_13, 1, NombreSolitante_BuroJubiladosImss, 87, 505, 610, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_13, 1, RFC_BuroJubiladosImss, 140, 487, 610, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, Domicilio_BuroJubiladosImss, 130, 469, 565, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_13, 1, Colonia_BuroJubiladosImss, 431, 469, 565, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, Municipio_BuroJubiladosImss, 130, 450, 565, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_13, 1, Estado_BuroJubiladosImss, 255, 450, 566, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, CodigoPostal_BuroJubiladosImss, 140, 432, 369, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, Telefonos_BuroJubiladosImss, 140, 414, 449, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, FechaActual_BuroJubiladosImss, 255, 394, 454, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, NombreUsuario_BuroJubiladosImss, 87, 358, 303, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_13, 1, NombreFirmaCliente_BuroJubiladosImss, 180, 266, 449, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_13, 1, CondusefJubiladosIMSS_BuroJubiladosImss, 313, 50, 565, 10, Element.ALIGN_LEFT);

                pdfStamper_13.Close();

                resultado = ms;
                break;

            #endregion CartaBuróJubiladosIMSS

            case "ContratoJubiladosIMSS":

                #region ContratoJubiladosIMSS

                PdfReader pdfReader_14 = new PdfReader(pdfTemplate_14);
                PdfStamper pdfStamper_14 = new PdfStamper(pdfReader_14, ms);
                AcroFields pdfFormFields_14 = pdfStamper_14.AcroFields;

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                //pdfFormFields_14.SetField("Folio", Folio);
                //pdfFormFields_14.SetField("NombreCliente", Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                //pdfFormFields_14.SetField("MontoPrestamo", "$" + montoPrestamo.ToString("N"));
                //pdfFormFields_14.SetField("Tasa", tasa.Value.ToString("F"));
                //pdfFormFields_14.SetField("TasaMensual", (tasa.Value / 12).ToString("F"));
                //pdfFormFields_14.SetField("Pagos", pagos.ToString());
                //pdfFormFields_14.SetField("Mensualidad", "$" + monto2.ToString("N"));
                //pdfFormFields_14.SetField("CAT", CAT.Value.ToString("F") + "%");
                //pdfFormFields_14.SetField("DiaDePago", "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES");
                //pdfFormFields_14.SetField("Seguro", "$" + seguro.ToString("N"));
                ////DateTime thisDay_14 = oSolicitud.FechaAlta ?? DateTime.Today;

                //pdfFormFields_14.SetField("TasaMora", tasa.Value.ToString("F") + "%" + "");
                //pdfFormFields_14.SetField("Monto", montoPrestamo.ToString("N"));
                //pdfFormFields_14.SetField("Capital", "$" + montoPrestamo.ToString("N"));
                //pdfFormFields_14.SetField("Plazo", pagos.ToString());
                //pdfFormFields_14.SetField("Plazo2", pagos.ToString() + " meses.");
                //pdfFormFields_14.SetField("PrimaSeguro", "$" + seguro.ToString("N"));
                //pdfFormFields_14.SetField("FechaElaboracion", thisDay_14.ToShortDateString());

                //pdfFormFields_14.SetField("FechaActual", thisDay_14.ToString("dd") + " del mes de " + thisDay_14.ToString("MMMM") + " del año " + thisDay_14.ToString("yyyy") + ".");
                //pdfFormFields_14.SetField("Contrato", Folio);
                //pdfFormFields_14.SetField("Periodo", Periodo);
                //pdfFormFields_14.SetField("Comision", "Gasto de Cobranza $200.00 + IVA (por evento)");

                //hoja 1
                Phrase CAT_ContratoJI = new Phrase(CAT.Value.ToString("F") + "%", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase TasaMora_ContratoJI = new Phrase(tasa.Value.ToString("F") + "%" + "", FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
                Phrase MontoPrestamo_ContratoJI = new Phrase("$" + montoPrestamo.ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Mensualidad_ContratoJI = new Phrase(monto2.ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Pagos_ContratoJI = new Phrase(pagos.ToString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Seguro_ContratoJI = new Phrase("$" + (seguro ?? 0).ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Estado_Cuenta = new Phrase("X", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                if (EstadoCuenta == "Envió correo electrónico")
                {
                    LlenarCampo(pdfStamper_14, 1, Estado_Cuenta, 104, 320, 196, 10, Element.ALIGN_CENTER);
                    //pdfFormFields_14.SetField("Opc1", "X");
                }
                else
                {
                    if (EstadoCuenta == "Consulta vía Internet")
                    {
                        LlenarCampo(pdfStamper_14, 1, Estado_Cuenta, 390, 320, 196, 10, Element.ALIGN_CENTER);
                        //fFormFields_14.SetField("Opc2", "X");
                    }
                    else
                    {
                        LlenarCampo(pdfStamper_14, 1, Estado_Cuenta, 575, 320, 196, 10, Element.ALIGN_CENTER);
                        //pdfFormFields_14.SetField("Opc3", "X");
                    }
                }
                //pdfFormFields_14.SetField("CondusefJubiladosIMSS", this.CondusefJubiladosIMSS);
                Phrase CondusefJubiladosIMSS_ContratoJI = new Phrase(this.CondusefJubiladosIMSS, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD));
                LlenarCampo(pdfStamper_14, 1, CondusefJubiladosIMSS_ContratoJI, 253.12, 183, 586.5, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper_14, 1, CAT_ContratoJI, 40.43, 590, 143.31, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_14, 1, TasaMora_ContratoJI, 249.12, 597, 295.38, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_14, 1, MontoPrestamo_ContratoJI, 356, 582, 586.5, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 1, Mensualidad_ContratoJI, 456, 582, 586.5, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 1, Pagos_ContratoJI, 32, 521, 368.54, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 1, Seguro_ContratoJI, 40.43, 359, 143.31, 10, Element.ALIGN_CENTER);

                //hoja 2
                Phrase Folio_ContratoJI = new Phrase(Folio, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase MontoPrestamo_Contrato_2 = new Phrase(montoPrestamo.ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase DiaDePago_ContratoJI = new Phrase("DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                LlenarCampo(pdfStamper_14, 2, Folio_ContratoJI, 60.93, 694, 127.61, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 2, MontoPrestamo_Contrato_2, 259.12, 122, 350, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 2, DiaDePago_ContratoJI, 350.47, 111, 573.49, 10, Element.ALIGN_CENTER);

                //hoja 3
                Phrase MontoPrestamo_Contrato_3 = new Phrase(montoPrestamo.ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Plazo2_ContratoJI = new Phrase(pagos.ToString() + " meses.", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Tasa_ContratoJI = new Phrase(tasa.Value.ToString("F"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase TasaMensual_ContratoJI = new Phrase((tasa.Value / 12).ToString("F"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                LlenarCampo(pdfStamper_14, 3, MontoPrestamo_Contrato_3, 35, 633, 82.85, 130, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_14, 3, Plazo2_ContratoJI, 84.41, 411, 215.83, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 3, Tasa_ContratoJI, 175.09, 315, 215.83, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_14, 3, TasaMensual_ContratoJI, 91.41, 305, 215.83, 10, Element.ALIGN_LEFT);

                //hoja 7

                DateTime thisDay_14 = oSolicitud.FechaAlta ?? DateTime.Today;
                Phrase Dia_ContratoJI = new Phrase(thisDay_14.ToString("dd"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Mes_ContratoJI = new Phrase(thisDay_14.ToString("MM"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Anio_ContratoJI = new Phrase(thisDay_14.ToString("yyyy") + "", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                LlenarCampo(pdfStamper_14, 7, Dia_ContratoJI, 360.39, 626, 371.15, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 7, Mes_ContratoJI, 436.54, 626, 541.3, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 7, Anio_ContratoJI, 528.25, 626, 629.27, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 7, CondusefJubiladosIMSS_ContratoJI, 192, 426, 629.27, 10, Element.ALIGN_LEFT);

                //hoja 8

                Phrase NombreCliente_ContratoJI = new Phrase(Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Contrato_ContratoJI = new Phrase(Folio, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Pagos_ContratoJI_8 = new Phrase(pagos.ToString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase FechaElaboracion_ContratoJI = new Phrase(thisDay_14.ToShortDateString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Capital_ContratoJI = new Phrase("$" + montoPrestamo.ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Periodo_ContratoJI = new Phrase(Periodo, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Comision_ContratoJI = new Phrase("Gasto de Cobranza $200.00 + IVA (por evento)", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase PrimaSeguro_ContratoJI = new Phrase("$" + (seguro ?? 0).ToString("N"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                LlenarCampo(pdfStamper_14, 8, NombreCliente_ContratoJI, 143.66, 745, 440.63, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, Contrato_ContratoJI, 175.83, 733, 300.66, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, Pagos_ContratoJI_8, 133.66, 722, 278.16, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, FechaElaboracion_ContratoJI, 172.83, 708, 495.26, 30, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, Capital_ContratoJI, 388, 733, 532.91, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, Periodo_ContratoJI, 388, 720, 518.5, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, Comision_ContratoJI, 368, 708, 632.91, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_14, 8, PrimaSeguro_ContratoJI, 388, 695, 532.91, 10, Element.ALIGN_LEFT);


                //Phrase FechaActual_ContratoJI = new Phrase(thisDay_14.ToString("dd") + " del mes de " + thisDay_14.ToString("MMMM") + " del año " + thisDay_14.ToString("yyyy") + ".", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));




                /***** TABLA AMORTIZA *****/
                iTextSharp.text.Font fntTableFontHdr_14 = FontFactory.GetFont("Arial", 7,
                    iTextSharp.text.Font.BOLD, BaseColor.White);
                iTextSharp.text.Font fntTableFont_14 = FontFactory.GetFont("Arial", 6,
                    iTextSharp.text.Font.NORMAL, BaseColor.Black);

                PdfPTable table_14 = new PdfPTable(8);
                table_14.WidthPercentage = 100;
                table_14.HorizontalAlignment = 1;

                PdfPCell head1_14 = new PdfPCell(new Phrase("No. de Periodo", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head2_14 = new PdfPCell(new Phrase("Fecha de Vencimiento", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head3_14 = new PdfPCell(new Phrase("Saldo Inicial", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head4_14 = new PdfPCell(new Phrase("Capital (Abono al principal)", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head5_14 = new PdfPCell(new Phrase("Intereses ordinarios", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head6_14 = new PdfPCell(new Phrase("IVA de los intereses", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head7_14 = new PdfPCell(new Phrase("Total a Pagar Préstamo", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head8_14 = new PdfPCell(new Phrase("Saldo Final (saldo insoluto)", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head9_14 = new PdfPCell(new Phrase("T O T A L", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                };

                PdfPCell cell1_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell2_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell3_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell4_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell5_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell6_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell7_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell8_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell cellCap_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellInt_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellIva_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellTotal_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellSalFin_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                table_14.AddCell(head1_14);
                table_14.AddCell(head2_14);
                table_14.AddCell(head3_14);
                table_14.AddCell(head4_14);
                table_14.AddCell(head5_14);
                table_14.AddCell(head6_14);
                table_14.AddCell(head7_14);
                table_14.AddCell(head8_14);

                decimal totalCapital_14 = 0;
                decimal totalInteres_14 = 0;
                decimal totalIva_14 = 0;
                decimal total_14 = 0;
                decimal totalSaldoFinal_14 = 0;

                foreach (var item in oCotizacion.COT_TablaAmortiza)
                {
                    cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                    DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                    cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                    cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"), fntTableFont_14);
                    cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                    cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                    cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                    cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                    cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"), fntTableFont_14);

                    table_14.AddCell(cell1_14);
                    table_14.AddCell(cell2_14);
                    table_14.AddCell(cell3_14);
                    table_14.AddCell(cell4_14);
                    table_14.AddCell(cell5_14);
                    table_14.AddCell(cell6_14);
                    table_14.AddCell(cell7_14);
                    table_14.AddCell(cell8_14);

                    totalCapital_14 = (decimal)(totalCapital_14 + item.Capital);
                    totalInteres_14 = (decimal)(totalInteres_14 + item.Interes);
                    totalIva_14 = (decimal)(totalIva_14 + item.IVA);
                    total_14 = (decimal)(total_14 + item.Total);
                    totalSaldoFinal_14 = (decimal)(totalSaldoFinal_14 + item.SaldoFinal);

                }

                table_14.AddCell(head9_14);

                cellCap_14.Phrase = new Phrase("$" + totalCapital_14.ToString("N"), fntTableFont_14);
                cellInt_14.Phrase = new Phrase("$" + totalInteres_14.ToString("N"), fntTableFont_14);
                cellIva_14.Phrase = new Phrase("$" + totalIva_14.ToString("N"), fntTableFont_14);
                cellTotal_14.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont_14);
                cellSalFin_14.Phrase = new Phrase("");
                //cellSalFin.Phrase = new Phrase("$" + totalSaldoFinal.ToString("N"), fntTableFont);

                table_14.AddCell(cellCap_14);
                table_14.AddCell(cellInt_14);
                table_14.AddCell(cellIva_14);
                table_14.AddCell(cellTotal_14);
                table_14.AddCell(cellSalFin_14);


                PdfContentByte cb_14 = null;
                cb_14 = pdfStamper_14.GetOverContent(8);

                ColumnText ct_14 = new ColumnText(cb_14);
                ct_14.Alignment = Element.ALIGN_CENTER;
                ct_14.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 190);
                ct_14.AddElement(table_14);
                ct_14.Go();

                PdfContentByte cb5_14 = null;
                cb5_14 = pdfStamper_14.GetOverContent(8);


                ColumnText ct5_14 = new ColumnText(cb5_14);
                ct5_14.Alignment = Element.ALIGN_LEFT;
                ct5_14.Leading = Convert.ToUInt64(12);

                ct5_14.SetSimpleColumn(PageSize.A4.Left + 42, PageSize.A4.Bottom, PageSize.A4.Right - 40,
                    PageSize.A4.Top - 815);
                //ct5_14.AddText(
                //    new Phrase(
                //        "Inscripción en el Registro de Contratos de Adhesión de la Comisión Nacional para la Protección y Defensa de los Usuarios de Servicios Financieros (CONDUSEF), No.: " + "14096-140-027786/02-04889-1019",
                //        FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD)));
                ct5_14.AddText(
                   new Phrase(
                       "Registro de Contrato de Adhesión CONDUSEF Núm.: " + this.CondusefJubiladosIMSS,
                       FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD)));
                ct5_14.Go();

                pdfStamper_14.Close();

                resultado = ms;
                break;

            #endregion ContratoJubiladosIMSS

            case "PagaréJubiladosIMSS":

                #region PagaréJubiladosIMSS

                PdfReader pdfReader_15 = new PdfReader(pdfTemplate_15);
                PdfStamper pdfStamper_15 = new PdfStamper(pdfReader_15, ms);
                AcroFields pdfFormFields_15 = pdfStamper_15.AcroFields;

                // pdfFormFields_15.SetField("Folio", Folio);
                //pdfFormFields_15.SetField("NombreSolicitante",
                //    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);

                // pdfFormFields_15.SetField("PagosMensuales", "$" + montoPrestamo.ToString("N"));
                //pdfFormFields_15.SetField("Tasa", tasa.Value.ToString("F") + "%");

                //pdfFormFields_15.SetField("Calle", Calle);
                //pdfFormFields_15.SetField("NumExt", NumExterior);
                //pdfFormFields_15.SetField("NumInt", NumInterior);
                //pdfFormFields_15.SetField("Colonia", oColonia.Colonia1);
                //pdfFormFields_15.SetField("Municipio", oColonia.Municipio);
                //pdfFormFields_15.SetField("CodigoPostal", oColonia.CodigoPostal);
                //pdfFormFields_15.SetField("Estado", oColonia.Estado);
                //DateTime thisDay_15 = oSolicitud.FechaAlta ?? DateTime.Today;
                //pdfFormFields_15.SetField("Dia", thisDay_15.ToString("dd"));
                //pdfFormFields_15.SetField("Mes", thisDay_15.ToString("MM"));
                //pdfFormFields_15.SetField("Anio", thisDay_15.ToString("yyyy") + ".");
                //pdfFormFields_15.SetField("Fecha", thisDay_15.ToString("dd") + " de " + thisDay_15.ToString("MMMM") + " del " + thisDay_15.ToString("yyyy") + ".");
                //pdfFormFields_15.SetField("CondusefJubiladosIMSS", this.CondusefJubiladosIMSS);

                Phrase Folio_PagareJubiladosImss = new Phrase(Folio, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
                // Phrase NombreSolicitante_PagareJubiladosImss = new Phrase(Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Calle_PagareJubiladosImss = new Phrase(Calle, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase NumExt_PagareJubiladosImss = new Phrase(NumExterior, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase NumInt_PagareJubiladosImss = new Phrase(NumInterior, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Colonia_PagareJubiladosImss = new Phrase(oColonia.Colonia1, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Municipio_PagareJubiladosImss = new Phrase(oColonia.Municipio, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CodigoPostal_PagareJubiladosImss = new Phrase(oColonia.CodigoPostal, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Estado_PagareJubiladosImss = new Phrase(oColonia.Estado, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                DateTime thisDay_15 = oSolicitud.FechaAlta ?? DateTime.Today;
                //Phrase Dia_Pagare = new Phrase(thisDay_15.ToString("dd"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                //Phrase Mes_Pagare = new Phrase(thisDay_15.ToString("MM"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                //Phrase Anio_Pagare = new Phrase(thisDay_15.ToString("yyyy") + ".", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Fecha_PagareJubiladosImss = new Phrase(thisDay_15.ToString("dd") + " de " + thisDay_15.ToString("MMMM") + " del " + thisDay_15.ToString("yyyy") + ".", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CondusefJubiladosIMSS = new Phrase(this.CondusefJubiladosIMSS, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD));

                LlenarCampo(pdfStamper_15, 1, Folio_PagareJubiladosImss, 395.39, 698, 480.37, 10, Element.ALIGN_LEFT);
                //LlenarCampo(pdfStamper_15, 1, NombreSolicitante_PagareJubiladosImss, 115.95, 295.77, 609.51, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, Calle_PagareJubiladosImss, 115.95, 291, 609.51, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, NumExt_PagareJubiladosImss, 145.38, 278, 188.07, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_15, 1, NumInt_PagareJubiladosImss, 269.4, 278, 318.2, 10, Element.ALIGN_CENTER);
                LlenarCampo(pdfStamper_15, 1, Colonia_PagareJubiladosImss, 125.51, 264, 599.29, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, Municipio_PagareJubiladosImss, 190.8, 251, 375.18, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, CodigoPostal_PagareJubiladosImss, 412.24, 251, 517.46, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, Estado_PagareJubiladosImss, 125.55, 238, 269.91, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, Fecha_PagareJubiladosImss, 370.46, 189, 517.46, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper_15, 1, CondusefJubiladosIMSS, 294.42, 64.5, 517.46, 10, Element.ALIGN_CENTER);

                PdfContentByte pcb1_15 = null;
                pcb1_15 = pdfStamper_15.GetOverContent(1);
                ColumnText ct2_15 = new ColumnText(pcb1_15);
                ct2_15.Alignment = Element.ALIGN_JUSTIFIED;
                ct2_15.Leading = Convert.ToUInt64(12);


                ct2_15.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 200);

                ct2_15.AddText(
                    new Phrase(
                        "Por este PAGARÉ, " + Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " +
                        ApellidoMaterno +
                        " me obligo a pagar incondicionalmente a la orden de Profuturo GNP, S.A. de C.V., SOFOM, E.N.R la cantidad de " +
                        "$ " + montoPrestamo.ToString("N") + " (" + montoPrestamoLetras.ToLower() +
                        ") cantidad que debo y causará interés ordinario a la tasa del " + tasa.Value.ToString("F") +
                        " % anual fija más el Impuesto al " +
                        "Valor Agregado correspondiente, pagaderos en el domicilio ubicado en Boulevard Adolfo López " +
                        "Mateos número 2009, piso '4', colonia Los Alpes, Alcaldía Álvaro Obregón, Código Postal " +
                        "01010, en la CDMX. \n \n",
                        FontFactory.GetFont("Arial", 10)));

                ct2_15.AddText(
                    new Phrase(
                        "El valor del pagaré se cubrirá mediante " + pagos.ToString() + " (" +
                        pagosLetras.Substring(0, pagosLetras.IndexOf("P")) +
                        ") pagos consecutivos e ininterrumpidos, cada uno por la cantidad de $ " +
                        mensualidad.Value.ToString("N") + " (" + mensualidadLetras.ToLower() + ") " + "mismo que relizaré a mas tardar el dia 01 de cada mes.",
                        FontFactory.GetFont("Arial", 10)));


                ct2_15.Go();


                //PdfContentByte cb3_15 = null;
                //cb3_15 = pdfStamper_15.GetOverContent(1);


                //ColumnText ct3_15 = new ColumnText(cb3_15);
                //ct3_15.Alignment = Element.ALIGN_LEFT;
                //ct3_15.Leading = Convert.ToUInt64(12);

                //ct3_15.SetSimpleColumn(PageSize.A4.Left + 42, PageSize.A4.Bottom, PageSize.A4.Right - 35, PageSize.A4.Top - 750);
                //ct3_15.AddText(
                //    new Phrase(
                //        "Registro de Contrato de Adhesión CONDUSEF Núm.: 14096-140-024394/01-00183-0116",
                //        FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));

                //ct3_15.Go();

                pdfStamper_15.Close();

                resultado = ms;
                break;

            #endregion PagaréJubiladosIMSS

            case "CartaPagoJubiladoIMSS":

                #region CartaPagoJubiladoIMSS

                PdfReader pdfReader_16 = new PdfReader(pdfTemplate_16);
                PdfStamper pdfStamper_16 = new PdfStamper(pdfReader_16, ms);
                AcroFields pdfFormFields_16 = pdfStamper_16.AcroFields;
                DateTime thisDay_16 = oSolicitud.FechaAlta ?? DateTime.Today;
                pdfFormFields_16.SetField("lblDia", thisDay_16.ToString("dd"));
                pdfFormFields_16.SetField("lblMes", thisDay_16.ToString("MMMM"));
                pdfFormFields_16.SetField("lblAnio", thisDay_16.ToString("yyyy"));
                pdfFormFields_16.SetField("lblNumContrato", numSolCredito);
                pdfFormFields_16.SetField("lblNumApellidoPaterno", ApellidoPaterno);
                pdfFormFields_16.SetField("lblNumApellidoMaterno", ApellidoMaterno);
                pdfFormFields_16.SetField("lblNombre", Nombre + " " + SegundoNombre);
                matricula = oSolicitantePF.NSS;
                var matr = Convert.ToString(matricula);
                if (matr.Length < 11)
                {
                    matr = "0" + matr;
                }
                tasa = (tasa / 12);
                pdfFormFields_16.SetField("lblMatricula", numEmpleado);
                pdfFormFields_16.SetField("lblDelegacion", dependencia);
                pdfFormFields_16.SetField("lblClave", claveDelegPago);
                pdfFormFields_16.SetField("ChekTrabajador", "");
                pdfFormFields_16.SetField("ChekJubilado", "Yes");
                pdfFormFields_16.SetField("ChekPensionado", "");
                pdfFormFields_16.SetField("ChekEdad10", check == false ? "Yes" : "");
                pdfFormFields_16.SetField("ChekEdad11", check == true ? "Yes" : "");

                pdfFormFields_16.SetField("lblTasaInteres", (tasa.Value / 100).ToString(specifier, culture));
                pdfFormFields_16.SetField("lblCat", CAT.Value.ToString("N") + "%");
                pdfFormFields_16.SetField("lblImportePrestamo", "$" + montoPrestamo.ToString("N"));
                pdfFormFields_16.SetField("lblRetencionPMensual", "$" + MensualidadPagar.Value.ToString("N"));
                pdfFormFields_16.SetField("lblNumeroDescuento", numPlazos.ToString());
                pdfFormFields_16.SetField("lblMontoTotalRetener", "$" + monto2.ToString("N"));
                pdfFormFields_16.SetField("lblNombreCompleto",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_16.SetField("lblMontoAPrestrarInt", "$" + montoPrestamo.ToString("N"));
                pdfFormFields_16.SetField("lblMontoAPrestrarString", "( " + montoPrestamoLetras + " )");
                pdfFormFields_16.SetField("lblPlazo", plazos);
                pdfFormFields_16.SetField("lblSumatoriaMensualidades", monto2.ToString("N"));
                pdfFormFields_16.SetField("lblSumatoriaMensualidadString", "( " + montoLetras + " )");
                pdfFormFields_16.SetField("PagosMensuales", "$" + suma.ToString("N"));

                var letra1 = numLetra.Convertir(montoPrestamo.ToString(), false);
                var letra2 = numLetra.Convertir(MensualidadPagar.Value.ToString(), false);
                var letra3 = numLetra.Convertir(monto2.ToString(), false);

                pdfFormFields_16.SetField("lblImportePrestamoLetra",
                    "( " + letra1.Replace("PESOS", "pesos") + " )");
                pdfFormFields_16.SetField("lblRetencionPMensualLetra",
                    "( " + letra2.Replace("PESOS", "pesos") + " )");
                pdfFormFields_16.SetField("lblMontoTotalRetenerLetra",
                    "( " + letra3.Replace("PESOS", "pesos") + " )");

                //{fer}***********************
                var numeroCuenta_16 = oOT_SolicitantePFCuentaBancarias.CuentaClabe.Substring(6);
                numeroCuenta = numeroCuenta_16.Substring(0, 11);
                pdfFormFields_16.SetField("checkFrecuenciaQuincenal", frecuenciaQuincenal ? "Yes" : "");
                pdfFormFields_16.SetField("checkFrecuenciaMensual", frecuenciaMEnsual ? "Yes" : "");
                pdfFormFields_16.SetField("lblNumeroCuenta", numeroCuenta);
                pdfFormFields_16.SetField("lblNumeroClave", oOT_SolicitantePFCuentaBancarias.CuentaClabe.ToString());
                pdfFormFields_16.SetField("lblBanco", oOT_SolicitantePFCuentaBancarias.Banco);
                pdfFormFields_16.SetField("lblLugar", "Ciudad de México");

                //****************************

                PdfContentByte cb2_16 = null;
                cb2_16 = pdfStamper_16.GetOverContent(1);


                PdfContentByte cb4_16 = null;
                cb4_16 = pdfStamper_16.GetOverContent(1);


                ColumnText ct4_16 = new ColumnText(cb4_16);
                ct4_16.Alignment = Element.ALIGN_LEFT;
                ct4_16.Leading = Convert.ToUInt64(12);

                ct4_16.SetSimpleColumn(PageSize.A4.Left + 48, PageSize.A4.Bottom, PageSize.A4.Right - 35,
                    PageSize.A4.Top - 750);

                ct4_16.Go();

                pdfStamper_16.Close();

                resultado = ms;
                break;

            #endregion CartaPagoJubiladoIMSS

            case "PlantillaSOL":
                resultado = CrearPdfSOL(idSolicitud);
                break;
            case "PlantillaSOL_Jubilado":
                resultado = CrearPdfSOL(idSolicitud);
                break;
            case "PlantillaSOLPensiones":
                resultado = CrearPdfSOL(idSolicitud);
                break;
            case "PLANTILLA_SOL_PENSIONES_SOFOM":
                resultado = CrearPdfSOL(idSolicitud);
                break;
            case "SolicitudCreditoNomina":
                resultado = CrearPdfSOL(idSolicitud);
                break;
            case "CartaIntruccionDescuentoNomina":
                resultado = AutorizacionDesuentoNomina(solicitante.IdSolicitante);
                break;
            case "CartaBuroCreditoNomina":
                resultado = CartaBuroNomina(solicitante.IdSolicitante);
                break;
            case "CartaBuroCreditoNominaVacio":
                resultado = CartaBuroNominaVacio();
                break;
            case "ContratoCreditoNomina":
                resultado = ContratoNomina(solicitante.IdSolicitante);
                break;
            case "CartaDomiciliacionNomina":
                resultado = DomiciliacionNomina(solicitante.IdSolicitante);
                break;
            case "PagareNomina":
                resultado = PagareNomina(solicitante.IdSolicitante);
                break;
            case "AutorizacionNomina":
                resultado = AutorizacionNomina(solicitante.IdSolicitante);
                break;
            case "LegalesNomina":
                resultado = LegalesNomina(solicitante.IdSolicitante);
                break;
            case "CartaIntruccionReetructuraIMSS":
                resultado = await CartaInstruccionReestructuraIMSS(idSolicitud);
                break;
            case "Jubilados_DomiciliacionPDF":
                resultado = Jubilados_DomiciliacionPDF(solicitante.IdSolicitante);
                break;
            case "Jubilados_AnexoDispocionesLegalesPDF":
                resultado = Jubilados_AnexoDispocionesLegalesPDF();
                break;
            case "Pensionados_AnexoDisposicionesLegalesPDF":
                resultado = Pensionados_AnexoDisposicionesLegalesPDF();
                break;
            case "AddemdumConvenioPrestamosIMSS":
                resultado = AddemdumConvenioPrestamosIMSS(solicitante);
                break;
            case "AvisoPrivacidadComp":
                #region AvisoPrivacidadComp

                PdfReader pdfReader_17 = new PdfReader(pdfTemplate_17);
                PdfStamper pdfStamper_17 = new PdfStamper(pdfReader_17, ms);
                AcroFields pdfFormFields_17 = pdfStamper_17.AcroFields;
                DateTime thisDay_17 = oSolicitud.FechaAlta ?? DateTime.Today;

                pdfFormFields_17.SetField("NombreCompleto",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_17.SetField("Fecha",
                    thisDay_17.ToString("dd") + " de " + thisDay_17.ToString("MMMM") + " de " + thisDay_17.ToString("yyyy") + ".");
                pdfStamper_17.Close();

                resultado = ms;

                #endregion AvisoPrivacidadComp
                break;
            case "AvisoPrivacidadJubiladoComp":
                #region AvisoPrivacidadJubiladoComp
                PdfReader pdfReader_APjub = new PdfReader(pdfTemplate_18);
                PdfStamper pdfStamper_APjub = new PdfStamper(pdfReader_APjub, ms);
                AcroFields pdfFormFields_APjub = pdfStamper_APjub.AcroFields;
                DateTime thisDay_18 = oSolicitud.FechaAlta ?? DateTime.Today;

                pdfFormFields_APjub.SetField("NombreCompleto",
                    Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_APjub.SetField("Fecha",
                    thisDay_18.ToString("dd") + " de " + thisDay_18.ToString("MMMM") + " de " + thisDay_18.ToString("yyyy") + ".");

                pdfStamper_APjub.Close();

                resultado = ms;

                #endregion AvisoPrivacidadJubiladoComp
                break;
            case "Carta Libranza":
                resultado = CartaLibranza(idSolicitud, solicitante.IdSolicitante);
                break;
            case "PlantillaElementosAuditoria":
                #region ElementosAuditoria

                string directorioExpediente = _configuration["AppConfig:DirectorioExpediente"] ?? "";

                PdfReader pdfReader_PEA = new PdfReader(pdfTemplate_19);
                PdfStamper pdfStamper_PEA = new PdfStamper(pdfReader_PEA, ms);
                AcroFields pdfFormFields_PEA = pdfStamper_PEA.AcroFields;

                pdfFormFields_PEA.SetField("NombreProspecto", Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
                pdfFormFields_PEA.SetField("CURPProspecto", CURP);
                pdfFormFields_PEA.SetField("FolioAnfexi", Folio);
                pdfFormFields_PEA.SetField("Coordenadas", oOC_ElementosAuditoria.CoordenadasUbicacion);
                pdfFormFields_PEA.SetField("TelefonoToken", oOC_ElementosAuditoria.TelefonoCelular);
                pdfFormFields_PEA.SetField("FechaConfirmacion", oOC_ElementosAuditoria.FechaHoraConfirmacion.ToString("dd/MM/yyyy hh:mm:ss tt", new CultureInfo("en-US")));
                pdfFormFields_PEA.SetField("FechaValidacionToken", oOC_ElementosAuditoria.FechaHoraValidacionToken.ToString("dd/MM/yyyy hh:mm:ss tt", new CultureInfo("en-US")));

                string pathSelfie = Path.Combine(directorioExpediente, oOC_ElementosAuditoria.Selfie ?? "");
                string pathAnversoINE = Path.Combine(directorioExpediente, oOC_ElementosAuditoria.AnversoINE ?? "");
                string pathReversoINE = Path.Combine(directorioExpediente, oOC_ElementosAuditoria.ReversoINE);

                ColocarImagenEnCampo(pdfFormFields_PEA, pdfStamper_PEA, "Selfie", pathSelfie);

                ColocarImagenEnCampo(pdfFormFields_PEA, pdfStamper_PEA, "AnversoINE", pathAnversoINE);

                ColocarImagenEnCampo(pdfFormFields_PEA, pdfStamper_PEA, "ReversoINE", pathReversoINE);

                pdfFormFields_PEA.SetField("SelloConservacion", "");

                pdfStamper_PEA.Close();

                resultado = ms;

                #endregion ElementosAuditoria

                break;
            default:
                break;
        }

        return resultado;

    }

    public async Task<MemoryStream> GenerarPdfCompleto(int idSolicitud)
    {
        MemoryStream mss = new MemoryStream();
        try
        {
            List<string> ListaTipoDocImprimir = new List<string>();
            Stream target = new MemoryStream();
            MemoryStream ms = new MemoryStream();
            iTextSharp.text.Document doc = new iTextSharp.text.Document();

            PdfCopy copy = new PdfCopy(doc, target);
            doc.Open();
            copy.SetLinearPageMode();
            PdfReader readerX = null;

            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "PlantillaSOL").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "CartaBuróIMSS").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "PagaréIMSS").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "ContratoIMSS").NombreArchivo);

            foreach (var docu in ListaTipoDocImprimir)
            {
                ms = new MemoryStream();
                ms = await CrearPdfDocContractuales(idSolicitud, docu);
                readerX = new PdfReader(ms.GetBuffer());

                for (int i = 1; i <= readerX.NumberOfPages; i++)
                {
                    copy.AddPage(copy.GetImportedPage(readerX, i));
                }
            }

            if (readerX != null)
            {
                readerX.Close();
            }
            ms.Dispose();

            if (doc != null)
            {
                doc.Close();
            }

            mss = (MemoryStream)target;
            return await Task.FromResult(mss);

        }
        catch (Exception ex)
        {

            return mss;
        }
    }

    public async Task<MemoryStream> GenerarPdfCompletoPensiones(int idSolicitud)
    {

        MemoryStream mss = new MemoryStream();
        try
        {
            List<string> ListaTipoDocImprimir = new List<string>();
            Stream target = new MemoryStream();
            MemoryStream ms = new MemoryStream();
            iTextSharp.text.Document doc = new iTextSharp.text.Document();

            PdfCopy copy = new PdfCopy(doc, target);
            doc.Open();
            copy.SetLinearPageMode();
            PdfReader readerX = null;

            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "PlantillaSOLPensiones").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "PagarePensiones").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "ContratoPensiones").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "CartaPagosPensiones").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "CartaBuroPensiones").NombreArchivo);
            ListaTipoDocImprimir.Add(_dbContext.OT_TipoDocImprimir.FirstOrDefault(s => s.NombreArchivo == "PlantillaElementosAuditoria").NombreArchivo);

            foreach (var docu in ListaTipoDocImprimir)
            {
                ms = new MemoryStream();
                ms = await CrearPdfDocContractuales(idSolicitud, docu);
                readerX = new PdfReader(ms.GetBuffer());

                for (int i = 1; i <= readerX.NumberOfPages; i++)
                {
                    copy.AddPage(copy.GetImportedPage(readerX, i));
                }
            }

            if (readerX != null)
            {
                readerX.Close();
            }
            ms.Dispose();

            if (doc != null)
            {
                doc.Close();
            }

            mss = (MemoryStream)target;
            return await Task.FromResult(mss);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error CRÍTICO en GenerarPdfCompletoPensiones para Solicitud ID: {IdSolicitud}", idSolicitud);
            return mss;
        }
    }

    public void LlenarCampo(PdfStamper pdfStamper, int numHoja, Phrase texto, double x, double y, double xw, double yh, int alineacion)
    {

        PdfContentByte cb = null;
        cb = pdfStamper.GetOverContent(numHoja);

        ColumnText ctext = new ColumnText(cb);

        ctext.Alignment = alineacion;


        ctext.SetSimpleColumn(texto, Convert.ToSingle(x), Convert.ToSingle(y), Convert.ToSingle(xw), Convert.ToSingle(yh), 0, alineacion);

        ctext.Go();
    }


    public MemoryStream CrearPdfSOL(int idSolicitud)
    {
        MemoryStream ms = new MemoryStream();

        var solicitante = _dbContext.OT_Solicitante
            .Include(i => i.OT_SolicitantePF)
            .FirstOrDefault(r => r.OT_Solicitud.Any(a => a.IdSolicitud == idSolicitud));

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = solicitante.OT_SolicitantePF;
            var oSolicitud = solicitante.OT_Solicitud.FirstOrDefault();
            var oCotizacion = oSolicitud.IdCotizadorNavigation;
            var oAgencia = _dbContext.COT_Agencia.Where(w => w.IdAgencia == oCotizacion.IdAgencia).FirstOrDefault();//oCotizacion.IdAgenciaNavigation;
            var cotBeneficiosAdicionales = _dbContext.COT_Cotizador_BeneficiosAdicionales
                .Where(x => x.IdCotizador == oCotizacion.IdCotizador && x.IdBeneficioAdicionalNavigation.IdBeneficiosAdicionales == 1)
                .FirstOrDefault();
            var beneficiosAdicionales = _dbContext.BeneficiosAdicionales;

            var solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(a => a.IdSolicitante == solicitante.IdSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(a => a.IdSolicitante == solicitante.IdSolicitante) : new OT_Solicitante_InfoPension();//solicitante.OT_Solicitante_InfoPension.FirstOrDefault();

            string pdfTemplate = "";

            if (oAgencia.IdAgencia == 2 || oAgencia.IdAgencia == 18)
            {
                if (oAgencia.IdAgencia == 18)
                {
                    pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "PlantillaSOL_Jubilado.pdf");
                }
                else
                {
                    pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "PlantillaSOL.pdf");
                }

                #region agenciaIMSS

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************
                int IdEjecutivo = int.Parse(oSolicitud.IdAsesorNavigation.NumeroEmpleado);
                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio; //IdCotizador.ToString(CultureInfo.InvariantCulture);
                string SuapSipre = oCotizacion.SuapSipre;
                string StrConvenio = oAgencia.Nombre;
                var oSolicitante = oSolicitud.IdSolicitanteNavigation;

                //IdSolicitante = oSolicitante.IdSolicitante;
                string RFC = oSolicitante.RFC;
                string Email = oSolicitante.Email;
                DateTime FechaNacimiento = oSolicitante.FechaNacimiento;
                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;
                string TelefonoCasa = oSolicitantePF.TelefonoCasa;
                string Celular = oSolicitantePF.TelefonoCelular;
                string CniaTelefonica = (oSolicitantePF.IdCiaTelefonica != 0 ||
                                         oSolicitantePF.IdCiaTelefonica != null)
                    ? _dbContext.CompaniaTelefonica.FirstOrDefault(
                        s => s.IdCiaTelefonica == (oSolicitantePF.IdCiaTelefonica ?? 0)).Descripcion
                    : "";
                string GrupoPago = oSolicitantePF.GrupoPago > 10
                    ? oSolicitantePF.GrupoPago.ToString()
                    : "0" + oSolicitantePF.GrupoPago.ToString();
                string ClaveDelegacionPago = oSolicitantePF.ClaveDelegacionPago;
                string IdEntidadFederativa = oSolicitantePF.IdEntidadFederativa;
                string Nss = oSolicitantePF.NSS.ToString();
                if (Nss.Length <= 10)
                {
                    Nss = "0" + Nss;
                }
                //se agrego una validacion para el caso de la agencia 3
                var DependenciaImss = "";
                if (oCotizacion.IdAgencia != 3 && oCotizacion.IdAgencia != 4)
                {
                    DependenciaImss = _dbContext.Database.SqlQuery<string>($" SELECT Delegacion FROM dbo.OT_DelegacionIMMS WHERE Clave='{oSolicitantePF.IdDependenciaIMSS}'").FirstOrDefault();

                }
                else
                {
                    DependenciaImss = "";
                }

                string Pais = oSolicitantePF.Pais.ToUpper();
                string OcupacionOGiro = oSolicitantePF.OcupacionOGiro.ToUpper();
                string NumeroSerieElectronica = oSolicitantePF.NumeroSerieElectronica;
                string CargoFederal = oSolicitantePF.CargoFederal;
                string CargoFederalPariente = oSolicitantePF.CargoFederalPariente;
                bool AutorizoDatosPersonales = oSolicitantePF.AutorizoDatosPersonales == 1 ? true : false;
                bool idGenero = oSolicitantePF.IdGenero == 1 ? true : false;
                string Nacionalidad = oSolicitantePF.Nacionalidad;
                bool SiNoCargoFederal = CargoFederal != null && CargoFederal != "" ? true : false;
                bool SiNoCargoFederalPariente = !string.IsNullOrEmpty(CargoFederalPariente) ? true : false;
                string PaisNacimiento = oSolicitantePF.PaisNacimiento.ToUpper();
                string ClaveCurp = oSolicitantePF.CURP.ToUpper();
                string PreguntaEstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;

                var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();
                string Calle = oDireccion.Calle.ToUpper();
                string NumInterior = oDireccion.NumInterior;
                string NumExterior = oDireccion.NumExterior;

                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";

                var oColonia = oDireccion.IdColoniaNavigation;
                //**********datos cotizador***************
                var montoPresta = oCotizacion.MontoSolicitar;
                var tasaAnual = oCotizacion.Tasa;
                var descuento = oCotizacion.PagoFijoTotalAproximadoMensual;
                var meses = oCotizacion.NumeroPagosFijos;
                //*********datos Pension*****************
                var pension =
                    _dbContext.OT_Solicitante_InfoPension.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante)
                        .FirstOrDefault();
                string numEmpleado = "";
                string fechaJubilacion = "";
                if (pension != null)
                {
                    numEmpleado = pension.NumeroEmpleado;
                    fechaJubilacion = pension.FechaJubilacionPension.Value.ToShortDateString();
                }
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                if (oAgencia.IdAgencia == 18)
                {
                    pdfFormFields.SetField("Folio", Folio);
                    //pdfFormFields.SetField("SuapSipre", SuapSipre);
                    pdfFormFields.SetField("FechaSolicitud", FechaSolicitud.ToShortDateString());
                    pdfFormFields.SetField("PrimerNombre", Nombre);
                    pdfFormFields.SetField("SegundoNombre", SegundoNombre);
                    pdfFormFields.SetField("ApellidoPaterno", ApellidoPaterno);
                    pdfFormFields.SetField("ApellidoMaterno", ApellidoMaterno);
                    pdfFormFields.SetField("GrupoPago", GrupoPago);
                    pdfFormFields.SetField("DelegacionPago", ClaveDelegacionPago);

                    pdfFormFields.SetField("ChekFemenino", idGenero == false ? "Yes" : ""); //Check box
                    pdfFormFields.SetField("ChekMasculino", idGenero == true ? "Yes" : ""); //Check box

                    pdfFormFields.SetField("EntidadNacimiento", IdEntidadFederativa);
                    pdfFormFields.SetField("PaisNacimiento", PaisNacimiento);
                    pdfFormFields.SetField("Nacionalidad", Nacionalidad);
                    pdfFormFields.SetField("FechaNacimiento", FechaNacimiento.ToShortDateString());
                    pdfFormFields.SetField("ClaveCURP", ClaveCurp);
                    pdfFormFields.SetField("nss", Nss);
                    pdfFormFields.SetField("rfc", RFC);
                    pdfFormFields.SetField("dependenciaIMSS", DependenciaImss);
                    pdfFormFields.SetField("DomicilioParticular", Calle + ", " + NumExterior + ", " + NumInterior);
                    pdfFormFields.SetField("Colonia", oColonia.Colonia1);
                    pdfFormFields.SetField("Municipio", oColonia.Municipio);
                    pdfFormFields.SetField("Ciudad", oColonia.Ciudad);
                    pdfFormFields.SetField("Estado", oColonia.Estado);
                    pdfFormFields.SetField("Pais", Pais);
                    pdfFormFields.SetField("CodPostal", oColonia.CodigoPostal);
                    pdfFormFields.SetField("TelCasa", TelefonoCasa);
                    pdfFormFields.SetField("TelCelular", Celular);
                    pdfFormFields.SetField("CompaniaTelefonica", CniaTelefonica);
                    pdfFormFields.SetField("CorreoElectronico", Email);
                    pdfFormFields.SetField("Ocupacion", OcupacionOGiro);
                    pdfFormFields.SetField("FirmaElectronica", NumeroSerieElectronica);

                    pdfFormFields.SetField("ChekCargoFederalSi", SiNoCargoFederal ? "Yes" : "");
                    pdfFormFields.SetField("ChekCargoFederalNo", SiNoCargoFederal == false ? "Yes" : "");

                    pdfFormFields.SetField("CargoFederal", CargoFederal);

                    pdfFormFields.SetField("ChekCargoFederalParienteSi", SiNoCargoFederalPariente ? "Yes" : "");
                    pdfFormFields.SetField("ChekCargoFederalParienteNo", SiNoCargoFederalPariente == false ? "Yes" : "");

                    pdfFormFields.SetField("CargoFederalPariente", CargoFederalPariente);
                    pdfFormFields.SetField("MontoPrestamo", String.Format("{0:C}", montoPresta));
                    pdfFormFields.SetField("TasaInteres", String.Format("{0:N}", tasaAnual ?? 0) + "%");
                    pdfFormFields.SetField("DescuentoMensual", String.Format("{0:C}", descuento ?? 0));
                    pdfFormFields.SetField("PlazoMeses", meses.ToString("####"));
                    pdfFormFields.SetField("Banco", NomBanco);
                    pdfFormFields.SetField("NumeroCuenta", CuentaClabe);

                    pdfFormFields.SetField("AutorizoSi", AutorizoDatosPersonales ? "Yes" : "");
                    pdfFormFields.SetField("AutorizoNo", AutorizoDatosPersonales != true ? "Yes" : "");

                    pdfFormFields.SetField("NumEmpleado", numEmpleado);
                    pdfFormFields.SetField("FechaJubilacionPension", fechaJubilacion);
                    pdfFormFields.SetField("Cuenta", Cuenta);
                    pdfFormFields.SetField("NombreCompleto", oSolicitante.Nombres_RazonSocial.Replace("-", " "));

                    pdfFormFields.SetField("Matricula", numEmpleado);
                    pdfFormFields.SetField("CondusefJubiladosIMSS", this.CondusefJubiladosIMSS);
                }
                else
                {
                    //var ruta = HttpContext.Current.Server.MapPath("~/Content/imagenes/" + "tilde.png");
                    var ruta = Path.Combine(hostEnvironment.ContentRootPath, "imagenes", "tilde.png");

                    var pdfContentByte = pdfStamper.GetOverContent(1);
                    Image image = Image.GetInstance(ruta);
                    image.ScaleToFit(75f, 10F);
                    //hoja 1
                    Phrase Folio_Imss = new Phrase(Folio, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
                    Phrase SuapSipre_Imss = new Phrase(SuapSipre, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
                    Phrase FechaSolicitud_Imss = new Phrase(FechaSolicitud.ToShortDateString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase PrimerNombre_Imss = new Phrase(Nombre + " " + SegundoNombre, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    //Phrase SegundoNombre_Imss = new Phrase(SegundoNombre, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase ApellidoPaterno_Imss = new Phrase(ApellidoPaterno, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase ApellidoMaterno_Imss = new Phrase(ApellidoMaterno, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase GrupoPago_Imss = new Phrase(GrupoPago, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase DelegacionPago_Imss = new Phrase(ClaveDelegacionPago, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                    if (idGenero)
                    {
                        image.SetAbsolutePosition(465, 652);
                        pdfContentByte.AddImage(image);
                    }
                    else
                    {
                        image.SetAbsolutePosition(412, 652);
                        pdfContentByte.AddImage(image);
                    }

                    Phrase EntidadNacimiento_Imss = new Phrase(IdEntidadFederativa, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase PaisNacimiento_Imss = new Phrase(PaisNacimiento, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Nacionalidad_Imss = new Phrase(Nacionalidad, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase FechaNacimiento_Imss = new Phrase(FechaNacimiento.ToShortDateString(), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase ClaveCURP_Imss = new Phrase(ClaveCurp, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase nss_Imss = new Phrase(Nss, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase rfc_Imss = new Phrase(RFC, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase DomicilioParticular_Imss = new Phrase(Calle + ", " + NumExterior + ", " + NumInterior, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Colonia_Imss = new Phrase(oColonia.Colonia1, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Municipio_Imss = new Phrase(oColonia.Municipio, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Ciudad_Imss = new Phrase(oColonia.Ciudad, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Estado_Imss = new Phrase(oColonia.Estado, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Pais_Imss = new Phrase(Pais, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase CodPostal_Imss = new Phrase(oColonia.CodigoPostal, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase TelCasa_Imss = new Phrase(TelefonoCasa, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase TelCelular_Imss = new Phrase(Celular, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase CompaniaTelefonica_Imss = new Phrase(CniaTelefonica, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase CorreoElectronico_Imss = new Phrase(Email, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Ocupacion_Imss = new Phrase(OcupacionOGiro, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase FirmaElectronica_Imss = new Phrase(NumeroSerieElectronica, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                    if (SiNoCargoFederal)
                    {
                        image.SetAbsolutePosition(306, 493);
                        pdfContentByte.AddImage(image);
                    }
                    else
                    {
                        image.SetAbsolutePosition(348, 493);
                        pdfContentByte.AddImage(image);

                    }

                    Phrase CargoFederal_Imss = new Phrase(CargoFederal, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                    if (SiNoCargoFederalPariente)
                    {
                        image.SetAbsolutePosition(306, 466);
                        pdfContentByte.AddImage(image);
                    }
                    else
                    {
                        image.SetAbsolutePosition(348, 466);
                        pdfContentByte.AddImage(image);

                    }

                    Phrase CargoFederalPariente_Imss = new Phrase(CargoFederalPariente, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase MontoPrestamo_Imss = new Phrase(String.Format("{0:C}", montoPresta), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase TasaInteres_Imss = new Phrase(String.Format("{0:N}", tasaAnual ?? 0) + "%", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase DescuentoMensual_Imss = new Phrase(String.Format("{0:C}", descuento ?? 0), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase PlazoMeses_Imss = new Phrase(meses.ToString("####"), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Banco_Imss = new Phrase(NomBanco, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase NumeroCuenta_Imss = new Phrase(CuentaClabe, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));

                    if (AutorizoDatosPersonales)
                    {
                        image.SetAbsolutePosition(523, 263);
                        pdfContentByte.AddImage(image);
                    }
                    else
                    {
                        image.SetAbsolutePosition(570, 263);
                        pdfContentByte.AddImage(image);

                    }
                    iTextSharp.text.Font FontArial9Normal = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL);
                    Phrase NumEmpleado_Imss = new Phrase(numEmpleado, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase FechaJubilacionPension_Imss = new Phrase(fechaJubilacion, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Cuenta_Imss = new Phrase(Cuenta, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase NombreCompleto_Imss = new Phrase(oSolicitante.Nombres_RazonSocial.Replace("-", " "), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Matricula_Imss = new Phrase(numEmpleado, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                    Phrase Condusef_Imss = new Phrase(this.CondusefPensionadosIMSS, FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, new BaseColor(50, 50, 154)));

                    LlenarCampo(pdfStamper, 1, Folio_Imss, 215, 719, 576.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, SuapSipre_Imss, 435, 719, 576.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, FechaSolicitud_Imss, 415, 709, 576.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, PrimerNombre_Imss, 40, 666.5, 400, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, ApellidoPaterno_Imss, 283.5, 666.5, 421, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, ApellidoMaterno_Imss, 427, 666.5, 586.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, GrupoPago_Imss, 40, 647.5, 201.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, DelegacionPago_Imss, 177, 647.5, 368.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, EntidadNacimiento_Imss, 40.25, 628.5, 201.25, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, PaisNacimiento_Imss, 177.09, 628.69, 327.57, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, Nacionalidad_Imss, 332.88, 628.69, 430.46, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, FechaNacimiento_Imss, 436, 628.5, 586.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, ClaveCURP_Imss, 40.5, 610, 201, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, nss_Imss, 177, 610, 313, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, rfc_Imss, 319, 610, 408.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, DomicilioParticular_Imss, 41, 591, 368, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, Colonia_Imss, 375, 591, 586, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, Municipio_Imss, 40.75, 572, 200.75, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Ciudad_Imss, 177, 572, 400, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Estado_Imss, 375, 572, 586.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Pais_Imss, 41.15, 553.34, 201.46, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, CodPostal_Imss, 178.5, 553, 311.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, TelCasa_Imss, 319.5, 553, 434.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, TelCelular_Imss, 443, 553, 586, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, CorreoElectronico_Imss, 40.49, 534.75, 351.47, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Ocupacion_Imss, 40.49, 515.83, 311.97, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, FirmaElectronica_Imss, 319.5, 515.5, 585.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, CargoFederal_Imss, 376.37, 491.93, 584.46, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, CargoFederalPariente_Imss, 376.17, 464, 584.66, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, MontoPrestamo_Imss, 41, 424.5, 168.5, 10, Element.ALIGN_CENTER);
                    LlenarCampo(pdfStamper, 1, TasaInteres_Imss, 175, 424.5, 322, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, DescuentoMensual_Imss, 329, 424.5, 457, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, PlazoMeses_Imss, 465.5, 424.5, 584, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Banco_Imss, 40.5, 390, 279, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, NumeroCuenta_Imss, 293, 390, 583.5, 10, Element.ALIGN_LEFT);
                    LlenarCampo(pdfStamper, 1, Condusef_Imss, 245, 125.5, 583.5, 10, Element.ALIGN_LEFT);
                }



                pdfStamper.Close();
                return ms;

                #endregion agenciaIMSS
            }
            if (oAgencia.IdAgencia == 3)
            {
                pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "PlantillaSOLPensiones.pdf");

                #region Pensiones

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                string StrConvenio = oAgencia.Nombre;
                var oSolicitante = oSolicitud.IdSolicitanteNavigation;

                string RFC = oSolicitante.RFC;
                string Email = oSolicitante.Email;
                DateTime FechaNacimiento = oSolicitante.FechaNacimiento;
                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : string.Empty;
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;
                string TelefonoCasa = oSolicitantePF.TelefonoCasa;
                string Celular = oSolicitantePF.TelefonoCelular;
                string CniaTelefonica = (oSolicitantePF.IdCiaTelefonica != 0 ||
                                         oSolicitantePF.IdCiaTelefonica != null)
                    ? _dbContext.CompaniaTelefonica.FirstOrDefault(
                        s => s.IdCiaTelefonica == (oSolicitantePF.IdCiaTelefonica ?? 0)).Descripcion
                    : string.Empty;
                string GrupoPago = oSolicitantePF.GrupoPago > 10
                    ? oSolicitantePF.GrupoPago.ToString()
                    : "0" + oSolicitantePF.GrupoPago.ToString();
                string ClaveDelegacionPago = oSolicitantePF.ClaveDelegacionPago;
                string IdEntidadFederativa = oSolicitantePF.IdEntidadFederativa;
                string Nss = oSolicitantePF.NSS.ToString();
                if (Nss.Length <= 10)
                {
                    Nss = "0" + Nss;
                }
                //se agrego una validacion para el caso de la agencia 3
                var DependenciaImss = "";
                if (oCotizacion.IdAgencia != 3 && oCotizacion.IdAgencia != 4)
                {
                    DependenciaImss = _dbContext.Database.SqlQuery<string>($" SELECT Delegacion FROM dbo.OT_DelegacionIMMS WHERE Clave='{oSolicitantePF.IdDependenciaIMSS}'").FirstOrDefault();

                }
                else
                {
                    DependenciaImss = "";
                }

                string Pais = oSolicitantePF.Pais;
                string OcupacionOGiro = oSolicitantePF.OcupacionOGiro;
                string NumeroSerieElectronica = oSolicitantePF.NumeroSerieElectronica;
                string CargoFederal = oSolicitantePF.CargoFederal;
                string CargoFederalPariente = oSolicitantePF.CargoFederalPariente;
                bool AutorizoDatosPersonales = oSolicitantePF.AutorizoDatosPersonales == 1 ? true : false;
                bool idGenero = oSolicitantePF.IdGenero == 1 ? true : false;
                string Nacionalidad = oSolicitantePF.Nacionalidad;
                bool SiNoCargoFederal = CargoFederal != null && CargoFederal != "" ? true : false;
                bool SiNoCargoFederalPariente = !string.IsNullOrEmpty(CargoFederalPariente) ? true : false;
                string PaisNacimiento = oSolicitantePF.PaisNacimiento;
                string ClaveCurp = oSolicitantePF.CURP;
                string PreguntaEstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;



                bool SiNoGastoFunerario = false; //oCotizacion.SeguroGastosFunerario ?? false;
                bool SiNoBeneficiosAdicionales = (cotBeneficiosAdicionales != null) ? true : false;
                var cuentaBancaria = _dbContext.OT_SolicitantePFCuentaBancaria.Any(w => w.IdSolicitante == oSolicitante.IdSolicitante) ? _dbContext.OT_SolicitantePFCuentaBancaria.First(w => w.IdSolicitante == oSolicitante.IdSolicitante).CuentaBancaria : "";


                var oDireccion = _dbContext.OT_SolicitanteDireccion.Any(a => a.IdSolicitante == oSolicitante.IdSolicitante) ? _dbContext.OT_SolicitanteDireccion.First(a => a.IdSolicitante == oSolicitante.IdSolicitante) : new OT_SolicitanteDireccion();
                string Calle = oDireccion.Calle ?? "";
                string NumInterior = oDireccion.NumInterior ?? "";
                string NumExterior = oDireccion.NumExterior ?? "";

                var oCuentaBancaria = _dbContext.OT_SolicitantePFCuentaBancaria.Any(w => w.IdSolicitante == oSolicitante.IdSolicitante) ? _dbContext.OT_SolicitantePFCuentaBancaria.First(w => w.IdSolicitante == oSolicitante.IdSolicitante) : new OT_SolicitantePFCuentaBancaria();//oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe ?? "";
                string NomBanco = _dbContext.Banco.Any(m => m.IdBanco == oCuentaBancaria.IdBanco) ? _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1 : "";

                var oColonia = _dbContext.Colonia.Any(w => w.IdColonia == oDireccion.IdColonia) ? _dbContext.Colonia.First(w => w.IdColonia == oDireccion.IdColonia) : new Colonia();//oDireccion.IdColoniaNavigation;
                                                                                                                                                                             //**********datos cotizador***************
                var montoPresta = oCotizacion.MontoSolicitar;
                var tasaAnual = oCotizacion.Tasa;
                var descuento = oCotizacion.PagoFijoTotalAproximadoMensual;
                var meses = oCotizacion.NumeroPagosFijos;
                //***********datos pension****************

                var noOferta = solPensiones.NumeroOferta;
                var montoPension = solPensiones.MontoPension;

                var porcentajeDescMensual = (montoPension != null && montoPension != 0)
                    ? (descuento / solPensiones.MontoPension) * 100
                    : 0;

                string FirmaSolicitante = "";
                OC_ElementosAuditoria oOC_ElementosAuditoria = _dbContext.OC_ElementosAuditoria.FirstOrDefault(f => f.Folio == Folio);

                if (oOC_ElementosAuditoria != null)
                {
                    FirmaSolicitante = Folio.ToUpper() + " " + oOC_ElementosAuditoria.FechaHoraValidacionToken.ToString("dd/MM/yyyy hh:mm:ss tt", new CultureInfo("en-US"));
                    FirmaSolicitante = FirmaSolicitante + " " + (ApellidoPaterno ?? "") + " " + (ApellidoMaterno ?? "") + " " + (Nombre ?? "") + " " + (SegundoNombre ?? "");
                }


                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("Folio", Folio ?? "");
                pdfFormFields.SetField("FechaSolicitud", FechaSolicitud.ToShortDateString() ?? "");
                pdfFormFields.SetField("PrimerNombre", Nombre ?? "");
                pdfFormFields.SetField("SegundoNombre", SegundoNombre ?? "");
                pdfFormFields.SetField("ApellidoPaterno", ApellidoPaterno ?? "");
                pdfFormFields.SetField("ApellidoMaterno", ApellidoMaterno ?? "");
                pdfFormFields.SetField("GrupoPago", GrupoPago ?? "");
                pdfFormFields.SetField("DelegacionPago", ClaveDelegacionPago ?? "");

                pdfFormFields.SetField("ChekFemenino", idGenero == false ? "Yes" : string.Empty); //Check box
                pdfFormFields.SetField("ChekMasculino", idGenero == true ? "Yes" : string.Empty); //Check box

                pdfFormFields.SetField("EntidadNacimiento", IdEntidadFederativa ?? "");
                pdfFormFields.SetField("PaisNacimiento", (PaisNacimiento ?? "").ToUpper());
                pdfFormFields.SetField("Nacionalidad", (Nacionalidad ?? "").ToUpper());
                pdfFormFields.SetField("FechaNacimiento", FechaNacimiento.ToShortDateString());
                pdfFormFields.SetField("ClaveCURP", ClaveCurp ?? "");
                pdfFormFields.SetField("nss", Nss ?? "");
                pdfFormFields.SetField("rfc", RFC ?? "");
                pdfFormFields.SetField("dependenciaIMSS", DependenciaImss ?? "");
                pdfFormFields.SetField("DomicilioParticular", Calle + ", " + NumExterior + ", " + NumInterior);
                pdfFormFields.SetField("Colonia", oColonia.Colonia1 ?? "");
                pdfFormFields.SetField("Municipio", oColonia.Municipio ?? "");
                pdfFormFields.SetField("Ciudad", oColonia.Ciudad ?? "");
                pdfFormFields.SetField("Estado", oColonia.Estado ?? "");
                pdfFormFields.SetField("Pais", (Pais ?? "").ToUpper());
                pdfFormFields.SetField("CodPostal", oColonia.CodigoPostal ?? "");
                pdfFormFields.SetField("TelCasa", TelefonoCasa ?? "");
                pdfFormFields.SetField("TelCelular", Celular ?? "");
                pdfFormFields.SetField("CompaniaTelefonica", CniaTelefonica ?? "");
                pdfFormFields.SetField("CorreoElectronico", Email ?? "");
                pdfFormFields.SetField("Ocupacion", (OcupacionOGiro ?? "").ToUpper());
                pdfFormFields.SetField("FirmaElectronica", NumeroSerieElectronica ?? "");

                pdfFormFields.SetField("ChekCargoFederalSi", SiNoCargoFederal ? "Yes" : string.Empty);
                pdfFormFields.SetField("ChekCargoFederalNo", SiNoCargoFederal == false ? "Yes" : string.Empty);

                pdfFormFields.SetField("CargoFederal", CargoFederal ?? "");

                pdfFormFields.SetField("ChekCargoFederalParienteSi", SiNoCargoFederalPariente ? "Yes" : string.Empty);
                pdfFormFields.SetField("ChekCargoFederalParienteNo", SiNoCargoFederalPariente == false ? "Yes" : string.Empty);

                pdfFormFields.SetField("CargoFederalPariente", CargoFederalPariente ?? "");
                pdfFormFields.SetField("MontoPrestamo", String.Format("{0:C}", montoPresta));
                pdfFormFields.SetField("TasaInteres", String.Format("{0:N}", tasaAnual ?? 0) + "%");
                pdfFormFields.SetField("DescuentoMensual", String.Format("{0:C}", descuento ?? 0));
                pdfFormFields.SetField("PlazoMeses", meses.ToString("####"));
                pdfFormFields.SetField("Banco", NomBanco ?? "");
                pdfFormFields.SetField("NumeroCuenta", CuentaClabe ?? "");

                pdfFormFields.SetField("AutorizoSi", AutorizoDatosPersonales ? "Yes" : string.Empty);
                pdfFormFields.SetField("AutorizoNo", AutorizoDatosPersonales != true ? "Yes" : string.Empty);

                //*******info pension*******
                pdfFormFields.SetField("NoDeOferta", noOferta ?? "");
                pdfFormFields.SetField("Nombres", (Nombre ?? "") + " " + (SegundoNombre ?? ""));
                pdfFormFields.SetField("MontoDeLaPension", String.Format("{0:C}", montoPension));
                pdfFormFields.SetField("DescuentoMensualPorcentaje",
                    String.Format("{0:N}", porcentajeDescMensual ?? 0) + "%");
                pdfFormFields.SetField("NombreCompleto",
                    (ApellidoPaterno ?? "") + " " + (ApellidoMaterno ?? "") + " " + (Nombre ?? "") + " " + (SegundoNombre ?? ""));
                pdfFormFields.SetField("LugarFecha",
                    "México, Ciudad de México , " + FechaSolicitud.ToShortDateString());

                if (oCotizacion.IdTipoSeguro == 2)
                {
                    pdfFormFields.SetField("ChekFunerarioSi", SiNoGastoFunerario ? "Yes" : string.Empty);
                    pdfFormFields.SetField("ChekFunerarioNo", SiNoGastoFunerario == false ? "Yes" : string.Empty);
                }
                else
                {
                    pdfFormFields.SetField("ChekFunerarioSi", "");
                    pdfFormFields.SetField("ChekFunerarioNo", "");
                }
                pdfFormFields.SetField("ChekServicioMedicoSi", SiNoBeneficiosAdicionales ? "Yes" : string.Empty);
                pdfFormFields.SetField("ChekServicioMedicoNo", SiNoBeneficiosAdicionales == false ? "Yes" : string.Empty);

                pdfFormFields.SetField("CuentaBancaria", cuentaBancaria ?? "");

                pdfFormFields.SetField("FirmaSolicitante", FirmaSolicitante ?? "");

                pdfStamper.Close();
                return ms;

                #endregion Pensiones
            }
            if (oAgencia.IdAgencia == 4)
            {
                pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "PLANTILLA_SOL_PENSIONES_SOFOM.pdf");

                #region Pensiones_Sofom

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                int IdEjecutivo = int.Parse(oSolicitud.IdAsesorNavigation.NumeroEmpleado);
                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio; //IdCotizador.ToString(CultureInfo.InvariantCulture);
                string StrConvenio = oAgencia.Nombre;
                var oSolicitante = oSolicitud.IdSolicitanteNavigation;

                string RFC = oSolicitante.RFC;
                string Email = oSolicitante.Email;
                DateTime FechaNacimiento = oSolicitante.FechaNacimiento;
                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;
                string TelefonoCasa = oSolicitantePF.TelefonoCasa;
                string Celular = oSolicitantePF.TelefonoCelular;
                string CniaTelefonica = (oSolicitantePF.IdCiaTelefonica != 0 ||
                                         oSolicitantePF.IdCiaTelefonica != null)
                    ? _dbContext.CompaniaTelefonica.FirstOrDefault(
                        s => s.IdCiaTelefonica == (oSolicitantePF.IdCiaTelefonica ?? 0)).Descripcion
                    : "";
                string GrupoPago = oSolicitantePF.GrupoPago > 10
                    ? oSolicitantePF.GrupoPago.ToString()
                    : "0" + oSolicitantePF.GrupoPago.ToString();
                string ClaveDelegacionPago = oSolicitantePF.ClaveDelegacionPago;
                string IdEntidadFederativa = oSolicitantePF.IdEntidadFederativa;
                string Nss = oSolicitantePF.NSS.ToString();
                if (Nss.Length <= 10)
                {
                    Nss = "0" + Nss;
                }
                //se agrego una validacion para el caso de la agencia 3
                var DependenciaImss = "";
                if (oCotizacion.IdAgencia != 3 && oCotizacion.IdAgencia != 4)
                {
                    DependenciaImss = _dbContext.Database.SqlQuery<string>($" SELECT Delegacion FROM dbo.OT_DelegacionIMMS WHERE Clave='{oSolicitantePF.IdDependenciaIMSS}'").FirstOrDefault();
                }
                else
                {
                    DependenciaImss = "";
                }

                string Pais = oSolicitantePF.Pais;
                string OcupacionOGiro = oSolicitantePF.OcupacionOGiro;
                string NumeroSerieElectronica = oSolicitantePF.NumeroSerieElectronica;
                string CargoFederal = oSolicitantePF.CargoFederal;
                string CargoFederalPariente = oSolicitantePF.CargoFederalPariente;
                bool AutorizoDatosPersonales = oSolicitantePF.AutorizoDatosPersonales == 1 ? true : false;
                bool idGenero = oSolicitantePF.IdGenero == 1 ? true : false;
                string Nacionalidad = oSolicitantePF.Nacionalidad;
                bool SiNoCargoFederal = CargoFederal != null && CargoFederal != "" ? true : false;
                bool SiNoCargoFederalPariente = !string.IsNullOrEmpty(CargoFederalPariente) ? true : false;
                string PaisNacimiento = oSolicitantePF.PaisNacimiento;
                string ClaveCurp = oSolicitantePF.CURP;
                string PreguntaEstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;


                var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();
                string Calle = oDireccion.Calle;
                string NumInterior = oDireccion.NumInterior;
                string NumExterior = oDireccion.NumExterior;

                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;

                var oColonia = oDireccion.IdColoniaNavigation;
                //**********datos cotizador***************
                var montoPresta = oCotizacion.MontoSolicitar;
                var tasaAnual = oCotizacion.Tasa;
                var descuento = oCotizacion.PagoFijoTotalAproximadoMensual;
                var meses = oCotizacion.NumeroPagosFijos;
                //***********datos pension****************

                var noOferta = solPensiones.NumeroOferta ?? "";
                var montoPension = solPensiones.MontoPension;
                var porcentajeDescMensual = (montoPension != null && montoPension != 0)
                    ? (descuento / solPensiones.MontoPension) * 100
                    : 0;

                bool SiNoGastoFunerario = false; //oCotizacion.SeguroGastosFunerario ?? false;

                var cuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().CuentaBancaria;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("Folio", Folio);
                pdfFormFields.SetField("FechaSolicitud", FechaSolicitud.ToShortDateString());
                pdfFormFields.SetField("PrimerNombre", Nombre);
                pdfFormFields.SetField("SegundoNombre", SegundoNombre);
                pdfFormFields.SetField("ApellidoPaterno", ApellidoPaterno);
                pdfFormFields.SetField("ApellidoMaterno", ApellidoMaterno);
                pdfFormFields.SetField("ApellidosNombres",
                    ApellidoPaterno + (ApellidoMaterno.Count() > 0 ? " " + ApellidoMaterno : "") + ", " + Nombre +
                    (SegundoNombre.Count() > 0 ? " " + SegundoNombre : ""));
                pdfFormFields.SetField("GrupoPago", GrupoPago);
                pdfFormFields.SetField("DelegacionPago", ClaveDelegacionPago);

                pdfFormFields.SetField("ChekFemenino", idGenero == false ? "Yes" : ""); //Check box
                pdfFormFields.SetField("ChekMasculino", idGenero == true ? "Yes" : ""); //Check box

                pdfFormFields.SetField("EntidadNacimiento", IdEntidadFederativa);
                pdfFormFields.SetField("PaisNacimiento", PaisNacimiento.ToUpper());
                pdfFormFields.SetField("Nacionalidad", Nacionalidad.ToUpper());
                pdfFormFields.SetField("FechaNacimiento", FechaNacimiento.ToShortDateString());
                pdfFormFields.SetField("ClaveCURP", ClaveCurp);
                pdfFormFields.SetField("nss", Nss);
                pdfFormFields.SetField("rfc", RFC);
                pdfFormFields.SetField("dependenciaIMSS", DependenciaImss);
                pdfFormFields.SetField("DomicilioParticular", Calle + ", " + NumExterior + ", " + NumInterior);
                pdfFormFields.SetField("Colonia", oColonia.Colonia1);
                pdfFormFields.SetField("Municipio", oColonia.Municipio);
                pdfFormFields.SetField("Ciudad", oColonia.Ciudad);
                pdfFormFields.SetField("Estado", oColonia.Estado);
                pdfFormFields.SetField("Pais", Pais.ToUpper());
                pdfFormFields.SetField("CodPostal", oColonia.CodigoPostal);
                pdfFormFields.SetField("TelCasa", TelefonoCasa);
                pdfFormFields.SetField("TelCelular", Celular);
                pdfFormFields.SetField("CompaniaTelefonica", CniaTelefonica);
                pdfFormFields.SetField("CorreoElectronico", Email);
                pdfFormFields.SetField("Ocupacion", OcupacionOGiro.ToUpper());
                pdfFormFields.SetField("FirmaElectronica", NumeroSerieElectronica);

                pdfFormFields.SetField("ChekCargoFederalSi", SiNoCargoFederal ? "Yes" : "");
                pdfFormFields.SetField("ChekCargoFederalNo", SiNoCargoFederal == false ? "Yes" : "");

                pdfFormFields.SetField("CargoFederal", CargoFederal);

                pdfFormFields.SetField("ChekCargoFederalParienteSi", SiNoCargoFederalPariente ? "Yes" : "");
                pdfFormFields.SetField("ChekCargoFederalParienteNo", SiNoCargoFederalPariente == false ? "Yes" : "");

                pdfFormFields.SetField("CargoFederalPariente", CargoFederalPariente);
                pdfFormFields.SetField("MontoPrestamo", String.Format("{0:C}", montoPresta));
                pdfFormFields.SetField("TasaInteres", String.Format("{0:N}", tasaAnual ?? 0) + "%");
                pdfFormFields.SetField("DescuentoMensual", String.Format("{0:C}", descuento ?? 0));
                pdfFormFields.SetField("PlazoMeses", meses.ToString("####"));
                pdfFormFields.SetField("Banco", NomBanco);
                pdfFormFields.SetField("NumeroCuenta", CuentaClabe);

                pdfFormFields.SetField("AutorizoSi", AutorizoDatosPersonales ? "Yes" : "");
                pdfFormFields.SetField("AutorizoNo", AutorizoDatosPersonales != true ? "Yes" : "");

                //*******info pension*******
                pdfFormFields.SetField("NoDeOferta", noOferta ?? "");
                pdfFormFields.SetField("Nombres", Nombre + " " + SegundoNombre);
                pdfFormFields.SetField("MontoDeLaPension", String.Format("{0:C}", montoPension));
                pdfFormFields.SetField("DescuentoMensualPorcentaje",
                    String.Format("{0:N}", porcentajeDescMensual ?? 0) + "%");
                pdfFormFields.SetField("NombreCompleto",
                    ApellidoPaterno + " " + ApellidoMaterno + " " + Nombre + " " + SegundoNombre);
                pdfFormFields.SetField("LugarFecha", "México D.F. , " + FechaSolicitud.ToShortDateString());

                if (oCotizacion.IdTipoSeguro == 2)
                {
                    pdfFormFields.SetField("ChekGastoFunerarioSi", SiNoGastoFunerario ? "Yes" : "");
                    pdfFormFields.SetField("ChekGastoFunerarioNo", SiNoGastoFunerario == false ? "Yes" : "");
                }
                else
                {
                    pdfFormFields.SetField("ChekGastoFunerarioSi", "");
                    pdfFormFields.SetField("ChekGastoFunerarioNo", "");
                }

                pdfFormFields.SetField("CuentaBancaria", cuentaBancaria);

                //pdfFormFields.SetField("NumCondusef", Reader.Condusef);
                pdfFormFields.SetField("NumCondusef", "");

                pdfStamper.Close();
                return ms;

                #endregion Pensiones_Sofom
            }
            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "PlantillaSOL_Nomina.pdf");

                #region Nomina

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                int IdEjecutivo = int.Parse(oSolicitud.IdAsesorNavigation.NumeroEmpleado);
                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                string StrConvenio = oAgencia.Nombre;
                var oSolicitante = oSolicitud.IdSolicitanteNavigation;

                string RFC = oSolicitante.RFC;
                string Email = oSolicitante.Email;
                DateTime FechaNacimiento = oSolicitante.FechaNacimiento;
                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string estadoCivil = oSolicitantePF.IdEstadoCivil == 1 ? "SOLTERO" : "CASADO";

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;
                string TelefonoCasa = oSolicitantePF.TelefonoCasa;
                string Celular = oSolicitantePF.TelefonoCelular;

                string CniaTelefonica = (oSolicitantePF.IdCiaTelefonica != 0 ||
                                         oSolicitantePF.IdCiaTelefonica != null)
                    ? _dbContext.CompaniaTelefonica.FirstOrDefault(
                        s => s.IdCiaTelefonica == (oSolicitantePF.IdCiaTelefonica ?? 0)).Descripcion
                    : "";
                string GrupoPago = oSolicitantePF.GrupoPago > 10
                    ? oSolicitantePF.GrupoPago.ToString()
                    : "0" + oSolicitantePF.GrupoPago.ToString();
                string ClaveDelegacionPago = oSolicitantePF.ClaveDelegacionPago;
                string IdEntidadFederativa = oSolicitantePF.IdEntidadFederativa;
                string Nss = oSolicitantePF.NSS.ToString();
                if (Nss.Length <= 10)
                {
                    Nss = "0" + Nss;
                }

                string Pais = oSolicitantePF.Pais;
                string OcupacionOGiro = oSolicitantePF.OcupacionOGiro;
                string NumeroSerieElectronica = oSolicitantePF.NumeroSerieElectronica;
                string CargoFederal = oSolicitantePF.CargoFederal;
                string CargoFederalPariente = oSolicitantePF.CargoFederalPariente;
                bool AutorizoDatosPersonales = oSolicitantePF.AutorizoDatosPersonales == 1 ? true : false;
                bool idGenero = oSolicitantePF.IdGenero == 1 ? true : false;
                string Nacionalidad = oSolicitantePF.Nacionalidad;
                bool SiNoCargoFederal = CargoFederal != null && CargoFederal != "" ? true : false;
                bool SiNoCargoFederalPariente = !string.IsNullOrEmpty(CargoFederalPariente) ? true : false;
                string PaisNacimiento = oSolicitantePF.PaisNacimiento;
                string ClaveCurp = oSolicitantePF.CURP;
                string PreguntaEstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;


                var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();
                string Calle = oDireccion.Calle;
                string NumInterior = oDireccion.NumInterior;
                string NumExterior = oDireccion.NumExterior;
                string tipoDomicilio = oDireccion.TipoDomicilio;
                string entrCalle1 = oDireccion.EntreCalleUno;
                string entrCalle2 = oDireccion.EntreCalleDos;
                string antiguedad = oDireccion.TiempoEnAnio.ToString();

                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";
                string NroSucursal = oCuentaBancaria.NroSucursal.ToString();

                var oColonia = oDireccion.IdColoniaNavigation;
                //**********datos cotizador***************
                var montoPresta = oCotizacion.MontoSolicitar;
                var tasaAnual = oCotizacion.Tasa;
                var descuento = oCotizacion.PagoFijoTotalAproximadoMensual;
                var meses = oCotizacion.NumeroPagosFijos;

                var plazoAño = _dbContext.SB_Periodicidad.FirstOrDefault(f => f.IdPeriodicidad == oCotizacion.FrecuenciaPago).NroPagosAnio;
                var plazoCalculado = (_dbContext.COT_Plazo.FirstOrDefault(s => s.IdPlazo == oCotizacion.IdPlazo).Plazo / 12) * plazoAño;

                //*********datos Pension*****************
                var pension = _dbContext.OT_Solicitante_InfoPension.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante).FirstOrDefault();
                string numEmpleado = "";
                string fechaJubilacion = "";
                if (pension != null)
                {
                    numEmpleado = pension.NumeroEmpleado;
                }

                var idNomina = oCotizacion.IdNomina;
                var EmpresaNomina = "";
                if (idNomina != null && idNomina != 0)
                {
                    //EmpresaNomina = _dbContext.COT_Nomina.FirstOrDefault(s => s.IdNomina == idNomina).Nombre;
                    EmpresaNomina = _dbContext.Database.SqlQuery<string>($" SELECT Nombre FROM dbo.COT_Nomina WHERE IdNomina='{idNomina}'").FirstOrDefault();
                }

                var infoLaboral = "";//_dbContext.OT_SolicitantePFInfoLaborals.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante).FirstOrDefault();
                string escolaridad = ""; //infoLaboral.Escolaridad;
                string noDependienteEconomico = ""; //infoLaboral.NoDependientesEc.ToString();
                string nomEmpresa = ""; //infoLaboral.NombreEmpresa;
                string ocupacion = ""; //infoLaboral.Actividad;
                string antiguedadLaboral = ""; //Convert.ToInt32(infoLaboral.Antiguedad).ToString();
                string tipoEmpleo = ""; //infoLaboral.TipoEmpleo;
                var sueldoMensual = ""; //infoLaboral.IngresoMensual;
                var bonos = ""; //infoLaboral.BonosEIncentivos;
                string periodicidadBonos = "";
                //switch (infoLaboral.IngresoPeriodicidad)
                switch (4)
                {
                    case 1:
                        periodicidadBonos = "Semanal";
                        break;
                    case 2:
                        periodicidadBonos = "Catorcenal";
                        break;
                    case 3:
                        periodicidadBonos = "Quincenal";
                        break;
                    case 4:
                        periodicidadBonos = "Mensual";
                        break;
                }
                decimal otrosIngresos = 0;//infoLaboral.OtrosIngresos ?? 0;
                string otrosIngresosDescripcion = ""; //infoLaboral.OtrosIngresosDescripcion;
                string telefonoOficina = ""; // infoLaboral.TelefonoTrabajo.ToString();

                //******************************************************CAMPOS REFERENCIAS PERSONALES ***********************************************
                var refPer1 = ""; //_dbContext.OT_SolicitantePF_Nomina_Referencia.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante && s.IdTipoReferencia == 1).FirstOrDefault();
                string ref1Nombre = ""; //refPer1.Nombre;
                string ref1Domicilio = ""; // refPer1.Calle + ", " + refPer1.NumeroExterior + ", " + (refPer1.numeroInterior != null ? (refPer1.numeroInterior + ", ") : "") +  refPer1.Colonia.CodigoPostal;
                string ref1TelParticular = ""; // refPer1.TelefonoCasa;
                string ref1TelOficina = ""; // refPer1.TelefonoOficina;
                string ref1Parentezco = ""; // refPer1.Parentesco;
                string ref1CorreoElectronico = ""; // refPer1.CorreoElectronico;

                //***********************************************************************************************************************************

                Nombre = SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre;
                string telefonoCasaLada = TelefonoCasa != "" ? TelefonoCasa.Substring(0, 2) : "";
                string telefonoCelularLada = Celular != "" ? Celular.Substring(0, 2) : "";
                string telefonoOficinaLada = telefonoOficina != "" ? telefonoOficina.Substring(0, 2) : "";
                TelefonoCasa = TelefonoCasa != "" ? TelefonoCasa.Substring(2) : "";
                Celular = Celular != "" ? Celular.Substring(2) : "";
                telefonoOficina = telefonoOficina != "" ? telefonoOficina.Substring(2) : "";

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("Folio", Folio);
                pdfFormFields.SetField("FechaSolicitud", FechaSolicitud.ToShortDateString());
                pdfFormFields.SetField("PrimerNombre", Nombre);
                pdfFormFields.SetField("SegundoNombre", SegundoNombre);
                pdfFormFields.SetField("ApellidoPaterno", ApellidoPaterno);
                pdfFormFields.SetField("ApellidoMaterno", ApellidoMaterno);
                pdfFormFields.SetField("GrupoPago", GrupoPago);
                pdfFormFields.SetField("DelegacionPago", ClaveDelegacionPago);

                pdfFormFields.SetField("ChekFemenino", idGenero == false ? "Yes" : ""); //Check box
                pdfFormFields.SetField("ChekMasculino", idGenero == true ? "Yes" : ""); //Check box

                pdfFormFields.SetField("EntidadNacimiento", IdEntidadFederativa);
                pdfFormFields.SetField("PaisNacimiento", PaisNacimiento);
                pdfFormFields.SetField("Nacionalidad", Nacionalidad);
                pdfFormFields.SetField("FechaNacimiento", FechaNacimiento.ToShortDateString());
                pdfFormFields.SetField("EstadoCivil", estadoCivil);
                pdfFormFields.SetField("Escolaridad", escolaridad);
                pdfFormFields.SetField("NoDependienteEconomico", noDependienteEconomico);
                pdfFormFields.SetField("ClaveCURP", ClaveCurp);
                pdfFormFields.SetField("nss", Nss);
                pdfFormFields.SetField("rfc", RFC);
                pdfFormFields.SetField("DomicilioParticular", Calle);
                pdfFormFields.SetField("Colonia", oColonia.Colonia1);
                pdfFormFields.SetField("Municipio", oColonia.Municipio);
                pdfFormFields.SetField("Ciudad", oColonia.Ciudad);
                pdfFormFields.SetField("Estado", oColonia.Estado);
                pdfFormFields.SetField("Pais", Pais);
                pdfFormFields.SetField("CodPostal", oColonia.CodigoPostal);

                pdfFormFields.SetField("CompaniaTelefonica", CniaTelefonica);
                pdfFormFields.SetField("CorreoElectronico", Email);
                pdfFormFields.SetField("Ocupacion", OcupacionOGiro);
                pdfFormFields.SetField("FirmaElectronica", NumeroSerieElectronica);

                pdfFormFields.SetField("ChekCargoFederalSi", SiNoCargoFederal ? "Yes" : "");
                pdfFormFields.SetField("ChekCargoFederalNo", SiNoCargoFederal == false ? "Yes" : "");

                pdfFormFields.SetField("CargoFederal", CargoFederal);

                pdfFormFields.SetField("ChekCargoFederalParienteSi", SiNoCargoFederalPariente ? "Yes" : "");
                pdfFormFields.SetField("ChekCargoFederalParienteNo", SiNoCargoFederalPariente == false ? "Yes" : "");

                pdfFormFields.SetField("CargoFederalPariente", CargoFederalPariente);
                pdfFormFields.SetField("MontoPrestamo", String.Format("{0:C}", montoPresta));
                pdfFormFields.SetField("TasaInteres", String.Format("{0:N}", tasaAnual ?? 0) + "%");
                pdfFormFields.SetField("DescuentoMensual", String.Format("{0:C}", descuento ?? 0));

                pdfFormFields.SetField("PlazoMeses", plazoCalculado.ToString("####"));
                pdfFormFields.SetField("Banco", NomBanco);
                pdfFormFields.SetField("NumeroCuenta", CuentaClabe);

                pdfFormFields.SetField("AutorizoSi", AutorizoDatosPersonales ? "Yes" : "");
                pdfFormFields.SetField("AutorizoNo", AutorizoDatosPersonales != true ? "Yes" : "");

                pdfFormFields.SetField("NumEmpleado", numEmpleado);
                pdfFormFields.SetField("FechaJubilacionPension", fechaJubilacion);
                pdfFormFields.SetField("Cuenta", Cuenta);

                pdfFormFields.SetField("NoExterior", NumExterior);
                pdfFormFields.SetField("NoInterior", NumInterior);
                pdfFormFields.SetField("TipoDomicilio", tipoDomicilio);
                pdfFormFields.SetField("entreCalle1", entrCalle1);
                pdfFormFields.SetField("entreCalle2", entrCalle2);
                pdfFormFields.SetField("antiguedad", antiguedad);
                //******************************************************CAMPOS TELEFONO ***********************************************
                pdfFormFields.SetField("TelCasaLada", telefonoCasaLada);
                pdfFormFields.SetField("TelCelularLada", telefonoCelularLada);
                pdfFormFields.SetField("TelCasa", TelefonoCasa);
                pdfFormFields.SetField("TelCelular", Celular);
                pdfFormFields.SetField("TelOficina", telefonoOficina);
                pdfFormFields.SetField("TelOficinaLada", telefonoOficinaLada);

                //******************************************************CAMPOS INFORMACION LABORAL ***********************************************
                pdfFormFields.SetField("InfoLabEmpresa", EmpresaNomina);
                pdfFormFields.SetField("InfoLabOcupacion", ocupacion);
                pdfFormFields.SetField("InfoLabAntiguedad", antiguedadLaboral);
                pdfFormFields.SetField("InfoLabTipoEmpleo", tipoEmpleo);
                pdfFormFields.SetField("InfoLabSueldoMensual", String.Format("{0:C}", sueldoMensual));
                pdfFormFields.SetField("InfoLabBonos", String.Format("{0:C}", bonos));
                pdfFormFields.SetField("InfoLabPeriodicidadBonos", periodicidadBonos);
                pdfFormFields.SetField("InfoLabOtrosIngresos", String.Format("{0:C}", otrosIngresos));
                pdfFormFields.SetField("InfoLabOtrosDesc", otrosIngresosDescripcion);
                //******************************************************CAMPOS REFERENCIAS PERSONALES ***********************************************
                pdfFormFields.SetField("RefPers1Nombre", ref1Nombre);
                pdfFormFields.SetField("RefPers1Domicilio", ref1Domicilio);
                pdfFormFields.SetField("RefPers1Telefono", ref1TelParticular);
                pdfFormFields.SetField("RefPers1TelOficina", ref1TelOficina);
                pdfFormFields.SetField("RefPers1Perentesco", ref1Parentezco);
                pdfFormFields.SetField("RefPers1Correo", ref1CorreoElectronico);
                pdfFormFields.SetField("NumSucursal", NroSucursal);
                //pdfFormFields.SetField("Condusef", this.CondusefNomina);
                pdfFormFields.SetField("Condusef", "");

                pdfStamper.Close();
                return ms;

                #endregion Nomina
            }
            return new MemoryStream();
        }


    }
    public MemoryStream AddemdumConvenioPrestamosIMSS(OT_Solicitante Solicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "ADDENDUM AL CONVENIO PRESTAMOS IMSS.pdf");

            PdfReader pdfReader = new PdfReader(pdfTemplate);
            PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
            AcroFields pdfFormFields = pdfStamper.AcroFields;

            //*******************************************************************************************************

            var cadena = Solicitante.Nombres_RazonSocial.Split('-');
            string Nombre = cadena[0];
            string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
            var oSolicitantePF = Solicitante.OT_SolicitantePF;

            string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
            string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

            var oSolicitud = Solicitante.OT_Solicitud.FirstOrDefault();
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);

            string contrato = "";

            var cc = _dbContext.Contrato.FirstOrDefault(s => s.IdSolicitud == oSolicitud.IdSolicitud);
            if (cc != null)
            {
                contrato = cc.Contrato1;
            }

            Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno +
                        (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");

            //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
            Phrase nombre = new Phrase(Nombre, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));
            Phrase contratoNum = new Phrase(contrato, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL));

            LlenarCampo(pdfStamper, 1, nombre, 125.18, 746.50, 530.6, 10, Element.ALIGN_LEFT);
            LlenarCampo(pdfStamper, 1, contratoNum, 180.07, 734.10, 260.05, 10, Element.ALIGN_LEFT);

            pdfStamper.Close();
            return ms;


        }
    }
    public async Task<MemoryStream> CartaInstruccionReestructuraIMSS(int idSolicitud)
    {
        //mss = new MemoryStream();

        Stream target = new MemoryStream();
        MemoryStream ms = new MemoryStream();
        iTextSharp.text.Document doc = new iTextSharp.text.Document();

        PdfCopy copy = new PdfCopy(doc, target);
        doc.Open();
        copy.SetLinearPageMode();
        PdfReader readerX = null;

        //List<int> listIds = new List<int>();
        var rees =
            _dbContext.RC_Reestructuracion.Where(s => s.IdSolicitudNew == idSolicitud).ToList();


        foreach (var docu in rees)
        {
            ms = new MemoryStream();
            ms = await ReestructuraIMSS(docu.IdSolicitud);
            readerX = new PdfReader(ms.GetBuffer());
            for (int i = 1; i <= readerX.NumberOfPages; i++)
            {
                copy.AddPage(copy.GetImportedPage(readerX, i));
            }
        }

        if (readerX != null)
        {
            readerX.Close();
        }
        ms.Dispose();

        if (doc != null)
        {
            doc.Close();
        }

        ms = (MemoryStream)target;
        return ms;
    }
    public async Task<MemoryStream> ReestructuraIMSS(int idSolicitudRees)
    {
        MemoryStream ms = new MemoryStream();
        using (ms = new MemoryStream())
        {

            var solReestrucutura = _dbContext.OT_Solicitud
                .Include(i => i.IdSolicitanteNavigation)
                .Include(i => i.IdCotizadorNavigation)
                    .ThenInclude(t => t.COT_TablaAmortiza)
                .FirstOrDefault(s => s.IdSolicitud == idSolicitudRees);

            var oCotizacion = solReestrucutura.IdCotizadorNavigation;

            var planComicion = _dbContext.COT_PlanComision
                .FirstOrDefault(s => s.IdPlan == oCotizacion.IdPlan && s.IdPlazo == oCotizacion.IdPlazo);

            var seguro = oCotizacion.Seguro;
            int pagos = int.Parse(oCotizacion.NumeroPagosFijos.ToString().Split('.')[0]);

            var idContrato = _dbContext.Contrato
                .FirstOrDefault(s => s.IdSolicitud == solReestrucutura.IdSolicitud).IdContrato;
            var plazosPagados = _dbContext.Movimiento.Count(m => m.IdContrato == idContrato && m.SaldoTotal == 0);

            decimal? CAT = oCotizacion.CalculoCAT ?? 0;
            decimal? tasa = oCotizacion.Tasa;
            var numSolCredito = oCotizacion.Folio;
            var MensualidadPagar = oCotizacion.PagoFijoTotalAproximadoMensual;
            var numPlazos = Decimal.ToInt32(oCotizacion.NumeroPagosFijos) - plazosPagados;
            var plazos = numPlazos.ToString().Length > 2 ? numPlazos.ToString().Substring(0, 2) : numPlazos.ToString(); //////////////////

            var contrato = _dbContext.Contrato.FirstOrDefault(s => s.IdSolicitud == solReestrucutura.IdSolicitud);
            await _dbContext.Procedures.usp_ProcesaSaldoInsolutoAsync(contrato.IdContrato);
            var montoPrestamo = Convert.ToDecimal(_dbContext.Contrato.FirstOrDefault(s => s.IdContrato == contrato.IdContrato).SaldoInsoluto);//oCotizacion.MontoSolicitar;
            NumLetra numLetra = new NumLetra();

            decimal suma = 0;
            decimal monto = 0;
            DateOnly fecha = new DateOnly();
            foreach (var item in oCotizacion.COT_TablaAmortiza)
            {
                if (item.NoPago == 1)
                {
                    fecha = (DateOnly)item.FecInicial;
                }
                suma = (decimal)(suma + item.Capital);
                monto = (decimal)(monto + item.Total);

            }
            var montoLetras = numLetra.Convertir(monto.ToString(), false);

            var oSolicitante = solReestrucutura.IdSolicitanteNavigation;
            var chekTrabajador = false; // por ahora false por que no se tienen datos del usuario
            var chekJubilado = false;//oCotizacion.COT_Agencia.IdAgencia == 2 ? true : false;
            var chekPensionado = true; // por ahora false por que no se tienen datos del usuario

            string RFC = oSolicitante.RFC;
            var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
            var Nombre = cadena[0];
            var SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
            var oSolicitantePF = oSolicitante.OT_SolicitantePF;

            var ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
            var ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

            var matricula = oSolicitantePF.NSS;
            var claveDelegPago = oSolicitantePF.ClaveDelegacionPago;

            var DependenciaIMSS = "";

            DependenciaIMSS = _dbContext.Database.SqlQueryRaw<string>($" SELECT Delegacion Value FROM dbo.OT_DelegacionIMMS WHERE Clave='{oSolicitantePF.IdDependenciaIMSS}'").FirstOrDefault();

            var dependencia = DependenciaIMSS;

            var frecuenciaQuincenal = oCotizacion.FrecuenciaPago == 2;
            var frecuenciaMEnsual = oCotizacion.FrecuenciaPago == 3;

            var monto2 = (Convert.ToInt32(plazos) * MensualidadPagar ?? 0);
            string specifier = "P";
            CultureInfo culture;
            culture = CultureInfo.CreateSpecificCulture("ar-EG");

            //*********datos Pension*****************
            string numEmpleado = "";
            string fechaJubilacion = "";
            string fechaCo = "";

            string FechaCorte = "";

            string pdfTemplate_4 = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_CARTA_INSTRUCCION_PAGO.pdf");
            PdfReader pdfReader_4 = new PdfReader(pdfTemplate_4);
            PdfStamper pdfStamper_4 = new PdfStamper(pdfReader_4, ms);
            AcroFields pdfFormFields_4 = pdfStamper_4.AcroFields;
            DateTime thisDay_4 = solReestrucutura.FechaAlta ?? DateTime.Today;
            pdfFormFields_4.SetField("lblDia", thisDay_4.ToString("dd"));
            pdfFormFields_4.SetField("lblMes", thisDay_4.ToString("MMMM"));
            pdfFormFields_4.SetField("lblAnio", thisDay_4.ToString("yyyy"));
            pdfFormFields_4.SetField("lblNumContrato", numSolCredito);
            pdfFormFields_4.SetField("lblNumApellidoPaterno", ApellidoPaterno);
            pdfFormFields_4.SetField("lblNumApellidoMaterno", ApellidoMaterno);
            pdfFormFields_4.SetField("lblNombre", Nombre + " " + SegundoNombre);
            matricula = oSolicitantePF.NSS;
            matricula = oSolicitantePF.NSS;
            var mat = Convert.ToString(matricula);
            if (mat.Length < 11)
            {
                mat = "0" + mat;
            }
            tasa = (tasa / 12);
            pdfFormFields_4.SetField("lblMatricula", mat.ToString());
            pdfFormFields_4.SetField("lblDelegacion", dependencia);
            pdfFormFields_4.SetField("lblClave", claveDelegPago);
            pdfFormFields_4.SetField("ChekTrabajador", chekTrabajador == true ? "Yes" : "");
            pdfFormFields_4.SetField("ChekJubilado", chekJubilado == true ? "Yes" : "");
            pdfFormFields_4.SetField("ChekPensionado", chekPensionado == true ? "Yes" : "");
            pdfFormFields_4.SetField("lblTasaInteres", (tasa.Value / 100).ToString(specifier, culture));
            pdfFormFields_4.SetField("lblCat", CAT.Value.ToString("N") + "%");
            pdfFormFields_4.SetField("lblImportePrestamo", montoPrestamo.ToString("N"));
            pdfFormFields_4.SetField("lblRetencionPMensual", MensualidadPagar.Value.ToString("N"));
            pdfFormFields_4.SetField("lblNumeroDescuento", numPlazos.ToString());
            pdfFormFields_4.SetField("lblMontoTotalRetener", monto2.ToString("N"));
            pdfFormFields_4.SetField("lblNombreCompleto", Nombre + " " + SegundoNombre + " " + ApellidoPaterno + " " + ApellidoMaterno);
            pdfFormFields_4.SetField("lblMontoAPrestrarInt", montoPrestamo.ToString("N"));
            pdfFormFields_4.SetField("lblPlazo", plazos);
            pdfFormFields_4.SetField("lblSumatoriaMensualidades", monto2.ToString("N"));
            pdfFormFields_4.SetField("lblSumatoriaMensualidadString", "( " + montoLetras + " )");
            pdfFormFields_4.SetField("PagosMensuales", "$" + suma.ToString("N"));

            //{fer}***********************
            var numeroCuenta = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().CuentaClabe.Substring(6);
            numeroCuenta = numeroCuenta.Length >= 12 ? numeroCuenta.Substring(0, 11) : numeroCuenta; //////////////////
            pdfFormFields_4.SetField("checkFrecuenciaQuincenal", frecuenciaQuincenal ? "Yes" : "");
            pdfFormFields_4.SetField("checkFrecuenciaMensual", frecuenciaMEnsual ? "Yes" : "");
            pdfFormFields_4.SetField("lblNumeroCuenta", numeroCuenta);
            pdfFormFields_4.SetField("lblNumeroClave", oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().CuentaClabe.ToString());
            pdfFormFields_4.SetField("lblBanco", oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault().Banco);
            pdfFormFields_4.SetField("lblLugar", "Ciudad de México");

            PdfContentByte cb2 = null;
            cb2 = pdfStamper_4.GetOverContent(1);
            PdfContentByte cb4 = null;
            cb4 = pdfStamper_4.GetOverContent(1);


            ColumnText ct4 = new ColumnText(cb4);
            ct4.Alignment = Element.ALIGN_LEFT;
            ct4.Leading = Convert.ToUInt64(12);

            ct4.SetSimpleColumn(PageSize.A4.Left + 48, PageSize.A4.Bottom, PageSize.A4.Right - 35, PageSize.A4.Top - 750);

            ct4.Go();

            pdfStamper_4.Close();
            return ms;
        }
    }

    public MemoryStream AutorizacionDesuentoNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();


            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "plantila_Autorización_Descuentos_Nomina.pdf");

                #region Nomina

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

                OT_SolicitantePFCuentaBancaria oCuentaBancaria = _dbContext.OT_SolicitantePFCuentaBancaria.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_SolicitantePFCuentaBancaria.First(a => a.IdSolicitante == idSolicitante) : new OT_SolicitantePFCuentaBancaria();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.Any(m => m.IdBanco == oCuentaBancaria.IdBanco) ? _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1 : "";
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";
                string NroSucursal = oCuentaBancaria.NroSucursal.ToString();


                var infoLaboral = ""; //_dbContext.OT_SolicitantePFInfoLaborals.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante).FirstOrDefault();
                string nomEmpresa = ""; //infoLaboral.NombreEmpresa;
                var idNomina = oCotizacion.IdNomina;
                var EmpresaNomina = "";
                if (idNomina != null && idNomina != 0)
                {
                    EmpresaNomina = _dbContext.Database.SqlQuery<string>($" SELECT Nombre FROM dbo.COT_Nomina WHERE IdNomina='{idNomina}'").FirstOrDefault();
                }
                else
                {
                    EmpresaNomina = "";
                }


                var descPeriodicidad = "";
                var oPeriodicidad = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);
                if (oPeriodicidad != null)
                {
                    descPeriodicidad = oPeriodicidad.DescPeriodicidad.ToLower();
                }

                //***********************************************************************************************************************************

                Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno +
                         (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");

                DateTime fechaActual = DateTime.Now;
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("lblNominaFolio", Folio);
                PdfContentByte pcb1 = null;
                pcb1 = pdfStamper.GetOverContent(1);
                ColumnText ct2 = new ColumnText(pcb1);
                ct2.Alignment = Element.ALIGN_JUSTIFIED;
                ct2.Leading = Convert.ToUInt64(12);



                ct2.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 260);

                ct2.AddText(
                    new Phrase("Por medio de la presente, autorizo de manera irrevocable a " + EmpresaNomina +
                               "para que realice el descuento automático a cargo de mi nómina; " +
                               "derivado del préstamo que me fue otorgado por Profuturo GNP, S.A. de C.V., SOFOM, E.N.R., " +
                               "con relación al Contrato de Crédito Simple para Personas Físicas que he suscrito con dicha compañía el día " +
                               fechaActual.ToString("dd") + " de " + fechaActual.ToString("MMMM") + " de " +
                               fechaActual.ToString("yyyy") + " (en adelante \"El Préstamo\").",
                        FontFactory.GetFont("Arial", 9)));

                ct2.Go();

                ColumnText ct3 = new ColumnText(pcb1);
                ct3.Alignment = Element.ALIGN_JUSTIFIED;
                ct3.Leading = Convert.ToUInt64(12);
                ct3.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 321);
                ct3.AddText(
                    new Phrase(
                        "Finalmente, en caso de que exista algún tipo de incapacidad, falta de pago por parte de la empresa en la que presto mis servicios " +
                        "como empleado o cualquier otro impedimento para realizar los descuentos descritos en los párrafos que anteceden de la cuenta " +
                        "designada en mi Solicitud de Crédito, igualmente autorizo de manera irrevocable a Profuturo GNP, S.A. de C.V., SOFOM, E.N.R.,  " +
                        "para que realice el descuento automático " + descPeriodicidad + " a la Cuenta Número " +
                        Cuenta + ", del Banco " + NomBanco + " la cual se encuentra aperturada a mi nombre, " +
                        "obligándome a mantenerla vigente y con fondos suficientes en tanto persistan obligaciones de pago pendientes de cumplir; " +
                        "de no poder realizarse el citado descuento, en este acto me obligo a realizar el depósito del saldo vencido directamente en la " +
                        "Cuenta Bancaria que Profuturo GNP, S.A. de C.V., SOFOM, E.N.R., señale para tal efecto.",
                        FontFactory.GetFont("Arial", 9)));

                ct3.Go();

                pdfFormFields.SetField("lblNominaNombre", Nombre);

                pdfFormFields.SetField("lblNominaEmpresa", EmpresaNomina);

                pdfFormFields.SetField("lblCondusef", this.CondusefNomina);

                pdfStamper.Close();
                return ms;

                #endregion Nomina
            }
            return new MemoryStream();
        }


    }

    public MemoryStream CartaBuroNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);
            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();

            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "plantilla_Carta_Buro_Nomina.pdf");

                #region Nomina

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;
                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

                string telefonos = oSolicitantePF.TelefonoCasa +
                                   (oSolicitantePF.TelefonoCelular != ""
                                       ? " - " + oSolicitantePF.TelefonoCelular
                                       : "");

                string rfc = oSolicitante.RFC;

                var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();
                string Calle = oDireccion.Calle;
                string NumInterior = oDireccion.NumInterior;
                string NumExterior = oDireccion.NumExterior;
                string tipoDomicilio = oDireccion.TipoDomicilio;
                string entrCalle1 = oDireccion.EntreCalleUno;
                string entrCalle2 = oDireccion.EntreCalleDos;
                string antiguedad = oDireccion.TiempoEnAnio.ToString();

                var infoLaboral = "";//_dbContext.OT_SolicitantePFInfoLaboral.Where(s => s.IdSolicitante == oSolicitante.IdSolicitante).FirstOrDefault();

                //***********************************************************************************************************************************

                Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno + (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");
                Calle = Calle + (NumInterior == "" ? "" : " " + NumInterior) + ", " + NumExterior;
                telefonos = telefonos; // + (infoLaboral.TelefonoTrabajo != "" ? " - " + infoLaboral.TelefonoTrabajo : ""); --se comenta por no tener los datos de infolaboral

                var oColonia = oDireccion.IdColoniaNavigation;

                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("lblNominaNombre", Nombre);

                pdfFormFields.SetField("lblNominaRfc", rfc ?? "");
                pdfFormFields.SetField("lblNominaDomicilio", Calle ?? "");
                pdfFormFields.SetField("lblNominaColonia", oColonia.Colonia1 ?? "");
                pdfFormFields.SetField("lblNominaMunicipio", oColonia.Municipio ?? "");
                pdfFormFields.SetField("lblNominaEstado", oColonia.Estado ?? "");
                pdfFormFields.SetField("lblNominaCodigoPostal", oColonia.CodigoPostal);
                pdfFormFields.SetField("lblNominaTelefonos", telefonos ?? "");
                pdfFormFields.SetField("lblNominaLugarYFecha", "México, CDMX " + DateTime.Now.ToString("dd/MM/yyyy"));
                pdfFormFields.SetField("lblCondusef", this.CondusefNomina);

                pdfStamper.Close();
                return ms;

                #endregion Nomina
            }
            return new MemoryStream();
        }


    }

    public MemoryStream CartaBuroNominaVacio()
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "plantilla_Carta_Buro_Nomina.pdf");

            PdfReader pdfReader = new PdfReader(pdfTemplate);
            PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
            AcroFields pdfFormFields = pdfStamper.AcroFields;

            pdfStamper.Close();
            return ms;
        }
    }

    public MemoryStream ContratoNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            var idNomina = oCotizacion.IdNomina;
            var nomEmpresa = "";
            if (idNomina != null && idNomina != 0)
            {
                nomEmpresa = _dbContext.Database.SqlQuery<string>($" SELECT Nombre FROM dbo.COT_Nomina WHERE IdNomina='{idNomina}'").FirstOrDefault();
            }


            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();

            DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
            string Folio = oCotizacion.Folio;
            OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

            var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
            string Nombre = cadena[0];
            string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
            var oSolicitantePF = oSolicitante.OT_SolicitantePF;
            string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
            string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

            decimal? CAT = Math.Round(oCotizacion.CalculoCAT ?? 0, 1);
            var montoPrestamo = oCotizacion.MontoSolicitar;
            decimal? tasa = oCotizacion.Tasa;
            int pagos = int.Parse(oCotizacion.NumeroPagosFijos.ToString().Split('.')[0]);

            var planComicion =
                _dbContext.COT_PlanComision.FirstOrDefault(
                    s => s.IdPlan == oCotizacion.IdPlan && s.IdPlazo == oCotizacion.IdPlazo);
            var seg = "";//_dbContext.COT_ComisionPlazo.FirstOrDefault(tp => tp.IdPlazo == (oCotizacion.IdPlazo != 0 || oCotizacion.IdPlazo != null ? oCotizacion.IdPlazo : 1) && tp.IdComision == planComicion.IdComision);
            var seguro = oCotizacion.MontoSolicitar * (100 / 100);//oCotizacion.MontoSolicitar * (seg.COT_Comision.Porcentaje / 100);

            string EstadoCuenta = oSolicitantePF.PreguntaEstadoCuenta;

            decimal suma = 0;
            decimal monto = 0;
            DateTime fecha = new DateTime();
            foreach (var item in oCotizacion.COT_TablaAmortiza)
            {
                if (item.NoPago == 1)
                {
                    fecha = Convert.ToDateTime(item.FecInicial);
                }
                suma = (decimal)(suma + item.Capital);
                monto = (decimal)(monto + item.Total);

            }

            var periodicidad = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);


            var nombreEmpresa = nomEmpresa;

            var plazoCalculado = Convert.ToInt32(oCotizacion.NumeroPagosFijos);
            var monto2 = plazoCalculado * oCotizacion.PagoFijoTotalAproximadoMensual ?? 0;
            var numAmortizaciones = _dbContext.COT_Plazo.First(s => s.IdPlazo == oCotizacion.IdPlazo).Plazo;
            //plazoCalculado;

            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "Plantilla_Contrato_Nomina.pdf");

                PdfReader pdfReader_14 = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper_14 = new PdfStamper(pdfReader_14, ms);
                AcroFields pdfFormFields_14 = pdfStamper_14.AcroFields;
                var FechaDiaDePago = "";
                switch (oCotizacion.FrecuenciaPago)
                {
                    case 3:
                        FechaDiaDePago = "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES";
                        break;
                    case 2:
                        FechaDiaDePago = "Los días 15 y 30 de cada mes";
                        break;
                    case 1:
                        FechaDiaDePago = "Los días viernes de cada mes";
                        break;
                }
                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields_14.SetField("Folio", Folio);
                var nombreCompleto = Nombre + (!(string.IsNullOrEmpty(SegundoNombre.Trim())) ? " " + SegundoNombre : string.Empty) + (!(string.IsNullOrEmpty(ApellidoPaterno.Trim())) ? " " + ApellidoPaterno : string.Empty) + (!(string.IsNullOrEmpty(ApellidoMaterno.Trim())) ? " " + ApellidoMaterno : string.Empty);
                var lblCliente = $"CONTRATO DE APERTURA DE CRÉDITO SIMPLE PARA PERSONAS FÍSICAS QUE CELEBRAN POR UNA PARTE, EL C. {nombreCompleto}, EN LO SUCESIVO \"EL CLIENTE\" Y POR LA OTRA, PROFUTURO GNP, S.A. DE .C.V., SOFOM, E.N.R, EN LO SUCESIVO  “PROFUTURO” DE CONFORMIDAD CON LAS SIGUIENTES DECLARACIONES Y CLAUSULAS: ";
                pdfFormFields_14.SetField("Cliente", lblCliente);

                pdfFormFields_14.SetField("NombreSolicitante", nombreCompleto);
                pdfFormFields_14.SetField("MontoPrestamo", String.Format("{0:C}", montoPrestamo));
                pdfFormFields_14.SetField("Tasa", tasa.Value.ToString("F") + "%");
                pdfFormFields_14.SetField("Pagos", plazoCalculado.ToString());
                pdfFormFields_14.SetField("PlazoNormal", pagos.ToString());
                pdfFormFields_14.SetField("Mensualidad", String.Format("{0:C}", monto2));
                pdfFormFields_14.SetField("CAT", CAT.Value.ToString() + "%");
                pdfFormFields_14.SetField("FechaDiaDePago", FechaDiaDePago);
                pdfFormFields_14.SetField("DiaDePago", "DIA " + fecha.ToString("M-d").Split('-')[1] + " DE CADA MES");
                pdfFormFields_14.SetField("Seguro", String.Format("{0:C}", seguro));
                DateTime thisDay_14 = DateTime.Now;
                pdfFormFields_14.SetField("NumAmortizaciones", numAmortizaciones.ToString());
                pdfFormFields_14.SetField("DiasAmortizaciones", periodicidad.ParamDias.ToString());

                var parrafoOctava = $"necesarios con " + nombreEmpresa + ", a efecto de cubrir los pagos periódicos correspondientes, mencionados en ésta Cláusula, de la cantidad otorgada así como los intereses ordinarios que se llegaran a generar.";
                pdfFormFields_14.SetField("nomEmpresa", parrafoOctava); //oAgencia.Nombre);
                pdfFormFields_14.SetField("Capital", String.Format("{0:C}", oCotizacion.MontoSolicitar));
                pdfFormFields_14.SetField("Periodo", periodicidad.DescPeriodicidad);
                pdfFormFields_14.SetField("Condusef", _config.CondusefNomina);
                pdfFormFields_14.SetField("TasaLetras", tasa.Value.ToString("F") + "%");

                pdfFormFields_14.SetField("FechaDia", thisDay_14.ToString("dd"));
                pdfFormFields_14.SetField("FechaMes", thisDay_14.ToString("MMMM"));
                pdfFormFields_14.SetField("FechaAño", thisDay_14.ToString("yy"));
                pdfFormFields_14.SetField("Periodicidad", periodicidad.ParamDias.ToString());
                pdfFormFields_14.SetField("FechaElaboracion", thisDay_14.ToShortDateString());
                if (EstadoCuenta == "Envió correo electrónico")
                {
                    pdfFormFields_14.SetField("Opc1", "X");
                }
                else
                {
                    if (EstadoCuenta == "Consulta vía Internet")
                    {
                        pdfFormFields_14.SetField("Opc2", "X");
                    }
                    else
                    {
                        pdfFormFields_14.SetField("Opc3", "X");
                    }
                }

                pdfFormFields_14.SetField("Dia", thisDay_14.ToString("dd"));
                pdfFormFields_14.SetField("Mes", thisDay_14.ToString("MMMM"));
                pdfFormFields_14.SetField("Anio", thisDay_14.ToString("yyyy"));
                pdfFormFields_14.SetField("Anio2", thisDay_14.ToString("yyyy") + ".");
                pdfFormFields_14.SetField("Condusef", this.CondusefNomina);

                /***** TABLA AMORTIZA *****/
                Font fntTableFontHdr_14 = FontFactory.GetFont("Arial", 7, Font.BOLD, BaseColor.White);
                Font fntTableFont_14 = FontFactory.GetFont("Arial", 6, Font.NORMAL, BaseColor.Black);

                PdfPTable table_14 = new PdfPTable(8);
                table_14.WidthPercentage = 100;
                table_14.HorizontalAlignment = 1;

                PdfPCell head1_14 = new PdfPCell(new Phrase("No. de Pago (periodo)", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head2_14 = new PdfPCell(new Phrase("Fecha de Vencimiento", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head3_14 = new PdfPCell(new Phrase("Saldo Inicial", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head4_14 = new PdfPCell(new Phrase("Capital (Abono al principal)", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head5_14 = new PdfPCell(new Phrase("Interés ordinarios", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head6_14 = new PdfPCell(new Phrase("IVA", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head7_14 = new PdfPCell(new Phrase("Total a Pagar", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head8_14 = new PdfPCell(new Phrase("Saldo Final (Saldo insoluto)", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell head9_14 = new PdfPCell(new Phrase("T O T A L E S:", fntTableFontHdr_14))
                {
                    BackgroundColor = BaseColor.Black,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                };

                PdfPCell cell1_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell2_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell3_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell4_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell5_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell6_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell7_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cell8_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                PdfPCell cellCap_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellInt_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellIva_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellTotal_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                PdfPCell cellSalFin_14 = new PdfPCell()
                {
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                table_14.AddCell(head1_14);
                table_14.AddCell(head2_14);
                table_14.AddCell(head3_14);
                table_14.AddCell(head4_14);
                table_14.AddCell(head5_14);
                table_14.AddCell(head6_14);
                table_14.AddCell(head7_14);
                table_14.AddCell(head8_14);

                decimal totalCapital_14 = 0;
                decimal totalInteres_14 = 0;
                decimal totalIva_14 = 0;
                decimal total_14 = 0;
                decimal totalSaldoFinal_14 = 0;

                var totalFilas = oCotizacion.COT_TablaAmortiza.Count;

                foreach (var item in oCotizacion.COT_TablaAmortiza)
                {
                    cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                    DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                    cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                    cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"), fntTableFont_14);
                    cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                    cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                    cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                    cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                    cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"), fntTableFont_14);

                    table_14.AddCell(cell1_14);
                    table_14.AddCell(cell2_14);
                    table_14.AddCell(cell3_14);
                    table_14.AddCell(cell4_14);
                    table_14.AddCell(cell5_14);
                    table_14.AddCell(cell6_14);
                    table_14.AddCell(cell7_14);
                    table_14.AddCell(cell8_14);

                    totalCapital_14 = (decimal)(totalCapital_14 + item.Capital);
                    totalInteres_14 = (decimal)(totalInteres_14 + item.Interes);
                    totalIva_14 = (decimal)(totalIva_14 + item.IVA);
                    total_14 = (decimal)(total_14 + item.Total);
                    totalSaldoFinal_14 = (decimal)(totalSaldoFinal_14 + item.SaldoFinal);

                }

                table_14.AddCell(head9_14);

                cellCap_14.Phrase = new Phrase("$" + totalCapital_14.ToString("N"), fntTableFont_14);
                cellInt_14.Phrase = new Phrase("$" + totalInteres_14.ToString("N"), fntTableFont_14);
                cellIva_14.Phrase = new Phrase("$" + totalIva_14.ToString("N"), fntTableFont_14);
                cellTotal_14.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont_14);
                cellSalFin_14.Phrase = new Phrase("");

                table_14.AddCell(cellCap_14);
                table_14.AddCell(cellInt_14);
                table_14.AddCell(cellIva_14);
                table_14.AddCell(cellTotal_14);
                table_14.AddCell(cellSalFin_14);

                PdfContentByte cb_14 = null;
                cb_14 = pdfStamper_14.GetOverContent(9);

                ColumnText ct_14 = new ColumnText(cb_14);
                ct_14.Alignment = Element.ALIGN_CENTER;
                ct_14.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 200);

                ct_14.AddElement(table_14);
                ct_14.Go();

                if (totalFilas < 60)
                {
                    ct_14.AddElement(
                        new Phrase("Inscripción en el Registro de Contratos de Adhesión de la Comisión Nacional para la Protección y Defensa de los Usuarios de Servicios Financieros (CONDUSEF), No. " + _config.CondusefNomina,
                            FontFactory.GetFont("Arial", 9, Font.BOLD)));
                    ct_14.Go();
                }


                if (totalFilas > 61)
                {
                    if (totalFilas > 61 && totalFilas < 126)
                    {
                        Rectangle size = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(10, size);

                        PdfPTable table_3 = new PdfPTable(8);
                        table_3.WidthPercentage = 100;
                        table_3.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 61 && item.NoPago < 126)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_3.AddCell(cell1_14);
                                table_3.AddCell(cell2_14);
                                table_3.AddCell(cell3_14);
                                table_3.AddCell(cell4_14);
                                table_3.AddCell(cell5_14);
                                table_3.AddCell(cell6_14);
                                table_3.AddCell(cell7_14);
                                table_3.AddCell(cell8_14);


                            }
                        }

                        table_3.AddCell(head9_14);

                        cellCap_14.Phrase = new Phrase("$" + totalCapital_14.ToString("N"), fntTableFont_14);
                        cellInt_14.Phrase = new Phrase("$" + totalInteres_14.ToString("N"), fntTableFont_14);
                        cellIva_14.Phrase = new Phrase("$" + totalIva_14.ToString("N"), fntTableFont_14);
                        cellTotal_14.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont_14);
                        cellSalFin_14.Phrase = new Phrase("");

                        table_3.AddCell(cellCap_14);
                        table_3.AddCell(cellInt_14);
                        table_3.AddCell(cellIva_14);
                        table_3.AddCell(cellTotal_14);
                        table_3.AddCell(cellSalFin_14);

                        PdfContentByte hoja10 = null;
                        hoja10 = pdfStamper_14.GetOverContent(10);

                        ColumnText columna10 = new ColumnText(hoja10);
                        columna10.Alignment = Element.ALIGN_CENTER;
                        columna10.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna10.AddElement(table_3);
                        columna10.Go();

                        columna10.AddElement(
                            new Phrase(
                                "Inscripción en el Registro de Contratos de Adhesión de la Comisión Nacional para la Protección y Defensa de los Usuarios de Servicios Financieros (CONDUSEF), No. " + _config.CondusefNomina,
                                FontFactory.GetFont("Arial", 9, Font.BOLD)));
                        columna10.Go();

                    }

                    if (totalFilas > 125 && totalFilas < 190)
                    {
                        Rectangle size = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(10, size);

                        PdfPTable table_3 = new PdfPTable(8);
                        table_3.WidthPercentage = 100;
                        table_3.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 61 && item.NoPago < 126)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_3.AddCell(cell1_14);
                                table_3.AddCell(cell2_14);
                                table_3.AddCell(cell3_14);
                                table_3.AddCell(cell4_14);
                                table_3.AddCell(cell5_14);
                                table_3.AddCell(cell6_14);
                                table_3.AddCell(cell7_14);
                                table_3.AddCell(cell8_14);


                            }
                        }

                        PdfContentByte hoja10 = null;
                        hoja10 = pdfStamper_14.GetOverContent(10);

                        ColumnText columna10 = new ColumnText(hoja10);
                        columna10.Alignment = Element.ALIGN_CENTER;
                        columna10.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna10.AddElement(table_3);
                        columna10.Go();

                        //------------------------------------------------------------------
                        iTextSharp.text.Rectangle size2 = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(11, size2);

                        PdfPTable table_4 = new PdfPTable(8);
                        table_4.WidthPercentage = 100;
                        table_4.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 125 && item.NoPago < 191)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_4.AddCell(cell1_14);
                                table_4.AddCell(cell2_14);
                                table_4.AddCell(cell3_14);
                                table_4.AddCell(cell4_14);
                                table_4.AddCell(cell5_14);
                                table_4.AddCell(cell6_14);
                                table_4.AddCell(cell7_14);
                                table_4.AddCell(cell8_14);


                            }
                        }




                        table_4.AddCell(head9_14);

                        cellCap_14.Phrase = new Phrase("$" + totalCapital_14.ToString("N"), fntTableFont_14);
                        cellInt_14.Phrase = new Phrase("$" + totalInteres_14.ToString("N"), fntTableFont_14);
                        cellIva_14.Phrase = new Phrase("$" + totalIva_14.ToString("N"), fntTableFont_14);
                        cellTotal_14.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont_14);
                        cellSalFin_14.Phrase = new Phrase("");

                        table_4.AddCell(cellCap_14);
                        table_4.AddCell(cellInt_14);
                        table_4.AddCell(cellIva_14);
                        table_4.AddCell(cellTotal_14);
                        table_4.AddCell(cellSalFin_14);

                        PdfContentByte hoja11 = null;
                        hoja11 = pdfStamper_14.GetOverContent(11);

                        ColumnText columna11 = new ColumnText(hoja11);
                        columna11.Alignment = Element.ALIGN_CENTER;
                        columna11.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna11.AddElement(table_4);
                        columna11.Go();

                        columna11.AddElement(
                            new Phrase(
                                "Inscripción en el Registro de Contratos de Adhesión de la Comisión Nacional para la Protección y Defensa de los Usuarios de Servicios Financieros (CONDUSEF), No. " + _config.CondusefNomina,
                                FontFactory.GetFont("Arial", 9, Font.BOLD)));
                        columna11.Go();


                    }

                    if (totalFilas > 190 && totalFilas < 240)
                    {
                        Rectangle size = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(10, size);

                        PdfPTable table_3 = new PdfPTable(8);
                        table_3.WidthPercentage = 100;
                        table_3.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 61 && item.NoPago < 126)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_3.AddCell(cell1_14);
                                table_3.AddCell(cell2_14);
                                table_3.AddCell(cell3_14);
                                table_3.AddCell(cell4_14);
                                table_3.AddCell(cell5_14);
                                table_3.AddCell(cell6_14);
                                table_3.AddCell(cell7_14);
                                table_3.AddCell(cell8_14);
                            }
                        }

                        PdfContentByte hoja10 = null;
                        hoja10 = pdfStamper_14.GetOverContent(10);

                        ColumnText columna10 = new ColumnText(hoja10);
                        columna10.Alignment = Element.ALIGN_CENTER;
                        columna10.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna10.AddElement(table_3);
                        columna10.Go();

                        //------------------------------------------------------------------
                        Rectangle size2 = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(11, size2);

                        PdfPTable table_4 = new PdfPTable(8);
                        table_4.WidthPercentage = 100;
                        table_4.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 125 && item.NoPago < 191)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_4.AddCell(cell1_14);
                                table_4.AddCell(cell2_14);
                                table_4.AddCell(cell3_14);
                                table_4.AddCell(cell4_14);
                                table_4.AddCell(cell5_14);
                                table_4.AddCell(cell6_14);
                                table_4.AddCell(cell7_14);
                                table_4.AddCell(cell8_14);


                            }
                        }

                        PdfContentByte hoja11 = null;
                        hoja11 = pdfStamper_14.GetOverContent(11);

                        ColumnText columna11 = new ColumnText(hoja11);
                        columna11.Alignment = Element.ALIGN_CENTER;
                        columna11.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna11.AddElement(table_4);
                        columna11.Go();

                        //------------------------------------------------------------------
                        Rectangle size3 = pdfReader_14.GetPageSizeWithRotation(1);
                        pdfStamper_14.InsertPage(12, size3);

                        PdfPTable table_5 = new PdfPTable(8);
                        table_5.WidthPercentage = 100;
                        table_5.HorizontalAlignment = 1;

                        foreach (var item in oCotizacion.COT_TablaAmortiza)
                        {
                            if (item.NoPago > 190 && item.NoPago < 240)
                            {
                                cell1_14.Phrase = new Phrase(item.NoPago.ToString(), fntTableFont_14);
                                DateTime fechaVencimiento = Convert.ToDateTime(item.FecVencimiento);
                                cell2_14.Phrase = new Phrase(fechaVencimiento.ToShortDateString(), fntTableFont_14);
                                cell3_14.Phrase = new Phrase("$" + item.SaldoInicial.Value.ToString("N"),
                                    fntTableFont_14);
                                cell4_14.Phrase = new Phrase("$" + item.Capital.Value.ToString("N"), fntTableFont_14);
                                cell5_14.Phrase = new Phrase("$" + item.Interes.Value.ToString("N"), fntTableFont_14);
                                cell6_14.Phrase = new Phrase("$" + item.IVA.Value.ToString("N"), fntTableFont_14);
                                cell7_14.Phrase = new Phrase("$" + item.Total.Value.ToString("N"), fntTableFont_14);
                                cell8_14.Phrase = new Phrase("$" + item.SaldoFinal.Value.ToString("N"),
                                    fntTableFont_14);

                                table_5.AddCell(cell1_14);
                                table_5.AddCell(cell2_14);
                                table_5.AddCell(cell3_14);
                                table_5.AddCell(cell4_14);
                                table_5.AddCell(cell5_14);
                                table_5.AddCell(cell6_14);
                                table_5.AddCell(cell7_14);
                                table_5.AddCell(cell8_14);

                            }
                        }

                        table_5.AddCell(head9_14);

                        cellCap_14.Phrase = new Phrase("$" + totalCapital_14.ToString("N"), fntTableFont_14);
                        cellInt_14.Phrase = new Phrase("$" + totalInteres_14.ToString("N"), fntTableFont_14);
                        cellIva_14.Phrase = new Phrase("$" + totalIva_14.ToString("N"), fntTableFont_14);
                        cellTotal_14.Phrase = new Phrase("$" + monto2.ToString("N"), fntTableFont_14);
                        cellSalFin_14.Phrase = new Phrase("");

                        table_5.AddCell(cellCap_14);
                        table_5.AddCell(cellInt_14);
                        table_5.AddCell(cellIva_14);
                        table_5.AddCell(cellTotal_14);
                        table_5.AddCell(cellSalFin_14);


                        PdfContentByte hoja12 = null;
                        hoja12 = pdfStamper_14.GetOverContent(12);

                        ColumnText columna12 = new ColumnText(hoja12);
                        columna12.Alignment = Element.ALIGN_CENTER;
                        columna12.SetSimpleColumn(20, 5, PageSize.A4.Width, PageSize.A4.Height - 100);

                        columna12.AddElement(table_5);
                        columna12.Go();

                        columna12.AddElement(
                            new Phrase(
                                "Inscripción en el Registro de Contratos de Adhesión de la Comisión Nacional para la Protección y Defensa de los Usuarios de Servicios Financieros (CONDUSEF), No. " + _config.CondusefNomina,
                                FontFactory.GetFont("Arial", 9, Font.BOLD)));
                        columna12.Go();
                    }
                }

                PdfContentByte pcb1 = pdfStamper_14.GetOverContent(2);
                ColumnText ct3 = new ColumnText(pcb1);
                ct3.Alignment = Element.ALIGN_JUSTIFIED;
                ct3.Leading = Convert.ToUInt64(12);

                ct3.SetSimpleColumn(PageSize.A4.Left + 315, PageSize.A4.Bottom, PageSize.A4.Right - 13,
                    PageSize.A4.Top - 378);
                ct3.AddText(new Phrase("E. Que es empleado y presta sus servicios en la empresa " + nombreEmpresa + ".",
                    FontFactory.GetFont("Arial", 9)));
                ct3.Go();

                pdfStamper_14.Close();

                return ms;
            }
            return new MemoryStream();
        }


    }

    public MemoryStream DomiciliacionNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();

            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "plantilla_Domiciliacion_Nomina.pdf");

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

                var idNomina = oCotizacion.IdNomina;
                var EmpresaNomina = "";
                if (idNomina != null && idNomina != 0)
                {
                    //EmpresaNomina = _dbContext.COT_Nomina.FirstOrDefault(s => s.IdNomina == idNomina).Nombre;
                    EmpresaNomina = _dbContext.Database.SqlQuery<string>($" SELECT Nombre FROM dbo.COT_Nomina WHERE IdNomina='{idNomina}'").FirstOrDefault();
                }

                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";
                string NroSucursal = oCuentaBancaria.NroSucursal.ToString();


                var empresa = _dbContext.Empresa.FirstOrDefault(s => s.IdEmpresa == 1);
                string nomEmpresa = empresa.Empresa1;

                DateTime thisDay_14 = DateTime.Today;
                var periodicidad =
                    _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);

                var ultimaFecha = oCotizacion.COT_TablaAmortiza.OrderByDescending(s => s.IdTablaAmortiza).First().FecVencimiento;
                //***********************************************************************************************************************************

                Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno +
                         (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");


                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                pdfFormFields.SetField("Dia", thisDay_14.ToString("dd"));
                pdfFormFields.SetField("Mes", thisDay_14.ToString("MMMM"));
                pdfFormFields.SetField("Anio", thisDay_14.ToString("yyyy"));
                pdfFormFields.SetField("Anio2", thisDay_14.ToString("yyyy") + ".");

                pdfFormFields.SetField("Empresa", EmpresaNomina);
                pdfFormFields.SetField("Periodo", periodicidad.DescPeriodicidad);
                pdfFormFields.SetField("Banco", NomBanco);
                pdfFormFields.SetField("CuentaNum", Cuenta);
                pdfFormFields.SetField("CuentaClabe", CuentaClabe);
                pdfFormFields.SetField("TelCelular", oSolicitantePF.TelefonoCelular);

                pdfFormFields.SetField("Mensualidad",
                    String.Format("{0:C}", oCotizacion.PagoFijoTotalAproximadoMensual ?? 0));
                pdfFormFields.SetField("MontoPrestamo",
                    String.Format("{0:C}", oCotizacion.PagoFijoTotalAproximadoMensual ?? 0));

                pdfFormFields.SetField("chkAutorizacion", "X");
                pdfFormFields.SetField("Condusef", this.CondusefNomina);
                pdfFormFields.SetField("Nombre", Nombre);
                pdfFormFields.SetField("Fecha",
                    thisDay_14.ToString("dd") + " de " + thisDay_14.ToString("MMMM") + " de " +
                    thisDay_14.ToString("yyyy"));
                pdfStamper.Close();
                return ms;

            }
            return new MemoryStream();
        }


    }

    public MemoryStream PagareNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();

            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "plantilla_Pagare_Nomina.pdf");

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;


                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";
                string NroSucursal = oCuentaBancaria.NroSucursal.ToString();

                var empresa = _dbContext.Empresa.FirstOrDefault(s => s.IdEmpresa == 1);
                string nomEmpresa = empresa.Empresa1;

                DateTime thisDay_14 = DateTime.Today;
                var periodicidad = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);

                var ultimaFecha = oCotizacion.COT_TablaAmortiza.OrderByDescending(s => s.IdTablaAmortiza).First().FecVencimiento;

                NumLetra numLetra = new NumLetra();
                var montoPrestamoLetras = ConvierteaLetras((double)oCotizacion.MontoSolicitar).ToLower();

                decimal? tasa = oCotizacion.Tasa;

                var plazoAño = 0;
                var descPeriodicidad = "";
                var oPeriodicidad = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);
                if (oPeriodicidad != null)
                {
                    plazoAño = oPeriodicidad.NroPagosAnio;
                    descPeriodicidad = oPeriodicidad.DescPeriodicidad.ToLower();
                }

                var plazoCalculado = Convert.ToInt32(oCotizacion.NumeroPagosFijos);
                var plazoLetras = numLetra.ConvertirSinPesos(plazoCalculado.ToString(), false);
                decimal mensualidad = oCotizacion.COT_TablaAmortiza.FirstOrDefault().Total ?? 0;
                var mensualidadLetras = ConvierteaLetras((double)mensualidad).ToLower();
                var oDireccion = oSolicitante.OT_SolicitanteDireccion.FirstOrDefault();
                string Calle = oDireccion.Calle;
                string NumInterior = oDireccion.NumInterior;
                string NumExterior = oDireccion.NumExterior;

                var oColonia = oDireccion.IdColoniaNavigation;
                string colonia = oColonia.Colonia1 ?? "";
                string municipio = oColonia.Municipio ?? "";
                string estado = oColonia.Estado ?? "";
                string codigoPostal = oColonia.CodigoPostal ?? "";
                //***********************************************************************************************************************************

                Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno +
                         (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");


                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************

                pdfFormFields.SetField("Folio", Folio);

                pdfFormFields.SetField("Domicilio", Calle);
                pdfFormFields.SetField("Colonia", colonia);
                pdfFormFields.SetField("Municipio", municipio);
                pdfFormFields.SetField("Estado", estado);
                pdfFormFields.SetField("CodigoPostal", codigoPostal);
                pdfFormFields.SetField("NumInterior", NumInterior);
                pdfFormFields.SetField("NumExterior", NumExterior);
                pdfFormFields.SetField("Condusef", this.CondusefNomina);
                PdfContentByte pcb1 = null;
                pcb1 = pdfStamper.GetOverContent(1);
                ColumnText ct2 = new ColumnText(pcb1);
                ct2.Alignment = Element.ALIGN_JUSTIFIED;
                ct2.Leading = Convert.ToUInt64(12);


                ct2.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 230);
                var montoa = oCotizacion.MontoSolicitar.ToString("N");
                var mopnto = oCotizacion.MontoSolicitar.ToString("NN");
                ct2.AddText(
                    new Phrase(
                        "Por este PAGARÉ, " + Nombre +
                        " me obligo a pagar incondicionalmente a la orden de Profuturo GNP, S.A. de C.V., SOFOM, E.N.R la cantidad de " +
                        "$ " + oCotizacion.MontoSolicitar.ToString("N") + " (" +
                        montoPrestamoLetras.Replace("m.n.", "M.N.") + "). \n \n"
                        , FontFactory.GetFont("Arial", 10)));

                ct2.AddText(
                    new Phrase(
                        "Este pagaré causará intereses ordinarios a la tasa del " + tasa.Value.ToString("F") +
                        "% anual fija sobre saldos insolutos más el Impuesto al Valor Agregado correspondiente, " +
                        "pagaderos en el domicilio ubicado en Boulevard Adolfo López Mateos número 2009, piso \"4\". Colonia Los Alpes, Alcaldía Álvaro Obregón, Código Postal 01010, en CDMX. \n \n",
                        FontFactory.GetFont("Arial", 10)));

                ct2.AddText(
                    new Phrase(
                        "El valor del pagaré se cubrirá mediante " + plazoCalculado.ToString() + " (" + plazoLetras +
                        ") pagos, consecutivos e ininterrumpidos, cada uno por la cantidad de $" +
                        mensualidad.ToString("N") + " (" + mensualidadLetras.Replace("m.n.", "M.N.") +
                        ") Este pago " + descPeriodicidad +
                        " incluye la parte proporcional de capital e intereses ordinarios causados en el período. \n \n",
                        FontFactory.GetFont("Arial", 10)));

                ct2.AddText(
                    new Phrase(
                        "En el supuesto de no cubrir cualquiera de los pagos " + descPeriodicidad +
                        "es estipulados en este PAGARÉ a su vencimiento, se dará por vencido en forma anticipada por lo que Profuturo GNP, S.A. de C.V., SOFOM, E.N.R podrá reclamar la totalidad del monto restante. \n \n",
                        FontFactory.GetFont("Arial", 10)));

                ct2.AddText(
                    new Phrase(
                        "Para todo lo relativo al cumplimiento e interpretación del presente PAGARÉ el SUSCRIPTOR se somete a la jurisdicción de los tribunales competentes en la Ciudad de México, CDMX, renunciando expresamente a cualquier otro fuero que por razón de sus domicilios presentes o futuros les pudiera corresponder. \n \n",
                        FontFactory.GetFont("Arial", 10)));

                ct2.AddText(
                    new Phrase(
                        "Para efecto de este pagaré el (la) SUSCRIPTOR(A) señala para oír y recibir notificaciones, el siguiente domicilio: \n \n",
                        FontFactory.GetFont("Arial", 10)));


                ct2.Go();

                PdfContentByte cb3 = null;
                cb3 = pdfStamper.GetOverContent(1);
                ColumnText ct3 = new ColumnText(cb3);
                ct3.Alignment = Element.ALIGN_LEFT;
                ct3.Leading = Convert.ToUInt64(12);

                ct3.SetSimpleColumn(PageSize.A4.Left + 85, PageSize.A4.Bottom, PageSize.A4.Right - 68,
                    PageSize.A4.Top - 637);
                ct3.AddText(
                    new Phrase(
                        "Hecho y suscrito el presente PAGARÉ en la Ciudad de México, CDMX, a los " +
                        thisDay_14.ToString("dd") + " días del mes de " + thisDay_14.ToString("MMMM") + " del " +
                        thisDay_14.ToString("yyyy") + ". ",
                        FontFactory.GetFont("Arial", 10)));

                ct3.Go();
                var montoPrestamoLetras2 = ConvierteaLetras((double)2000).ToLower();
                pdfStamper.Close();
                return ms;

            }
            return new MemoryStream();
        }
    }

    public MemoryStream AutorizacionNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            string pdfTemplate = "";
            if (oCotizacion.IdPlan >= 19 && oCotizacion.IdPlan <= 31)
            {
                pdfTemplate = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "plantila_Carta_Autorizacion_Elipse.pdf");
            }
            else
            {
                pdfTemplate = Path.Combine(_hostEnvironment.ContentRootPath, "PdfDocuments", "plantila_Carta_Autorizacion_Nomina.pdf");
            }

            #region Nomina


            PdfReader pdfReader = new PdfReader(pdfTemplate);
            PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
            AcroFields pdfFormFields = pdfStamper.AcroFields;

            string folio = oCotizacion.Folio;
            DateTime fechaActual = DateTime.Now;
            OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

            var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
            string Nombre = cadena[0];
            string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
            var oSolicitantePF = oSolicitante.OT_SolicitantePF;

            string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
            string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

            Nombre = ApellidoPaterno + (ApellidoMaterno != "" ? " " + ApellidoMaterno : "") + " " +
                     (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre);
            var montoPrestamo = oCotizacion.MontoSolicitar;

            var idNomina = oCotizacion.IdNomina;
            var EmpresaNomina = "";
            if (idNomina != null && idNomina != 0)
            {
                EmpresaNomina = _dbContext.Database.SqlQuery<string>($" SELECT Nombre FROM dbo.COT_Nomina WHERE IdNomina='{idNomina}'").FirstOrDefault();
            }

            NumLetra numLetra = new NumLetra();
            var montoPrestamoLetras = numLetra.Convertir(montoPrestamo.ToString(), false);
            var plazo = _dbContext.COT_Plazo.FirstOrDefault(s => s.IdPlazo == oCotizacion.IdPlazo).Plazo;

            var plazoAño = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago).NroPagosAnio;
            var plazoCalculado = (_dbContext.COT_Plazo.FirstOrDefault(s => s.IdPlazo == oCotizacion.IdPlazo).Plazo / 12) * plazoAño;

            var periodo = "";
            switch (oCotizacion.FrecuenciaPago)
            {
                case 1:
                    periodo = "semanas";
                    break;
                case 2:
                    periodo = "quincenas";
                    break;
                case 3:
                    periodo = "meses";
                    break;
            }

            pdfFormFields.SetField("lblFecha",
                fechaActual.ToString("dd") + " de " + fechaActual.ToString("MMMM") + " de " +
                fechaActual.ToString("yyyy"));
            pdfFormFields.SetField("lblFolio", folio);
            pdfFormFields.SetField("lblEmpresaNomina", EmpresaNomina);

            PdfContentByte pcb1 = null;
            pcb1 = pdfStamper.GetOverContent(1);
            ColumnText ct2 = new ColumnText(pcb1);
            ct2.Alignment = Element.ALIGN_JUSTIFIED;
            ct2.Leading = Convert.ToUInt64(12);



            ct2.SetSimpleColumn(PageSize.A4.Left + 53, PageSize.A4.Bottom, PageSize.A4.Right - 50,
                PageSize.A4.Top - 350);

            ct2.AddText(
                new Phrase(
                    "Por medio de la presente, manifiesto que no tengo inconveniente en que el Sr. (a) " + Nombre +
                    ", " +
                    "solicite a PROFUTURO GNP, S.A. DE C.V., SOFOM, E.N.R, un crédito con descuento por nómina, Por un Monto de " +
                    "$ " + montoPrestamo.ToString("N") +
                    "(" + montoPrestamoLetras.ToLower() + ") un plazo de " + plazoCalculado + " " + "pagos" +
                    ", en los términos y condiciones que para el efecto se establezcan en el contrato de crédito " +
                    "que celebren (en lo sucesivo el “Préstamo”).", FontFactory.GetFont("Calibri", 10)));

            ct2.Go();

            ColumnText ct3 = new ColumnText(pcb1);
            ct3.Alignment = Element.ALIGN_JUSTIFIED;
            ct3.Leading = Convert.ToUInt64(12);
            ct3.SetSimpleColumn(PageSize.A4.Left + 53, PageSize.A4.Bottom, PageSize.A4.Right - 50,
                PageSize.A4.Top - 420);
            ct3.AddText(
                new Phrase(
                    "Del mismo modo hago constar que no tengo conocimiento si el solicitante se encuentra en algún supuesto de restricción " +
                    "o incapacidad por virtud del cual sea rechazado el otorgamiento del Préstamo.",
                    FontFactory.GetFont("Calibri", 10)));

            ct3.Go();



            pdfStamper.Close();
            return ms;

            #endregion Nomina
        }

    }

    public MemoryStream LegalesNomina(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            if (oAgencia.IdAgencia > 4 && oAgencia.IdAgencia < 18)
            {
                string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "LegalesNomina.pdf");

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;
                pdfFormFields.SetField("lblCondusef", this.CondusefNomina);
                PdfContentByte pcb1 = null;
                pcb1 = pdfStamper.GetOverContent(1);
                pdfStamper.Close();
                return ms;

            }

            return new MemoryStream();
        }


    }

    public MemoryStream Jubilados_AnexoDispocionesLegalesPDF()
    {
        MemoryStream ms = new MemoryStream();

        string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "AnexoDisposicionesLegales_JUBILADOS_IMSS.pdf");

        PdfReader pdfReader = new PdfReader(pdfTemplate);
        PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
        AcroFields pdfFormFields = pdfStamper.AcroFields;

        pdfFormFields.SetField("CondusefJubiladosIMSS", this.CondusefJubiladosIMSS);

        pdfStamper.Close();
        return ms;
    }

    public MemoryStream Pensionados_AnexoDisposicionesLegalesPDF()
    {
        MemoryStream ms = new MemoryStream();

        string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "AnexoDisposicionesLegales_PENSIONADOS_IMSS.pdf");

        PdfReader pdfReader = new PdfReader(pdfTemplate);
        PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
        AcroFields pdfFormFields = pdfStamper.AcroFields;

        pdfFormFields.SetField("CondusefPensionadosIMSS", this.CondusefPensionadosIMSS);

        pdfStamper.Close();
        return ms;
    }

    public MemoryStream Jubilados_DomiciliacionPDF(int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        using (ms = new MemoryStream())
        {
            var oSolicitantePf = _dbContext.OT_SolicitantePF.First(w => w.IdSolicitante == idSolicitante);

            var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(f => f.IdSolicitante == idSolicitante);
            var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
            var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
            var oAgencia = _dbContext.COT_Agencia.First(f => f.IdAgencia == oCotizacion.IdAgencia);

            OT_Solicitante_InfoPension solPensiones = _dbContext.OT_Solicitante_InfoPension.Any(f => f.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante_InfoPension.First(f => f.IdSolicitante == idSolicitante) : new OT_Solicitante_InfoPension();

            if (oAgencia.IdAgencia == 18)
            {
                //Documento para NOMINA
                //CartaIntruccionDescuentoNomina
                string pdfTemplate = Path.Combine(hostEnvironment.ContentRootPath, "PdfDocuments", "FormatoDomiciliacion_JUBILADOS_IMSS.pdf");

                PdfReader pdfReader = new PdfReader(pdfTemplate);
                PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
                AcroFields pdfFormFields = pdfStamper.AcroFields;

                //*******************************************************************************************************

                DateTime FechaSolicitud = DateTime.Parse((oSolicitud.FechaAlta ?? new DateTime()).ToString());
                string Folio = oCotizacion.Folio;
                OT_Solicitante oSolicitante = _dbContext.OT_Solicitante.Any(a => a.IdSolicitante == idSolicitante) ? _dbContext.OT_Solicitante.First(a => a.IdSolicitante == idSolicitante) : new OT_Solicitante();

                var cadena = oSolicitante.Nombres_RazonSocial.Split('-');
                string Nombre = cadena[0];
                string SegundoNombre = cadena.Length > 1 ? cadena[1] : "";
                var oSolicitantePF = oSolicitante.OT_SolicitantePF;

                string ApellidoMaterno = oSolicitantePF.ApellidoMaterno;
                string ApellidoPaterno = oSolicitantePF.ApellidoPaterno;

                var idNomina = oCotizacion.IdNomina;
                var EmpresaNomina = "";

                var oCuentaBancaria = oSolicitante.OT_SolicitantePFCuentaBancaria.FirstOrDefault();
                string CuentaClabe = oCuentaBancaria.CuentaClabe;
                string NomBanco = _dbContext.Banco.First(m => m.IdBanco == oCuentaBancaria.IdBanco).Banco1;
                string Cuenta = oCuentaBancaria.CuentaBancaria ?? "";
                string NroSucursal = oCuentaBancaria.NroSucursal.ToString();

                var _cot_plan = _dbContext.COT_Plan.First(f => f.IdPlan == oCotizacion.IdPlan);
                var _tipoCredito = _dbContext.TipoCredito.First(f => f.IdTipoCredito == _cot_plan.IdTipoCredito);
                var empresa = _dbContext.Empresa.FirstOrDefault(s => s.IdEmpresa == _tipoCredito.IdEmpresa);
                string nomEmpresa = empresa.Empresa1;
                var razonSocial = empresa.RazonSocial;

                DateTime thisDay_14 = oSolicitud.FechaAlta ?? DateTime.Today;
                var periodicidad = _dbContext.SB_Periodicidad.FirstOrDefault(s => s.IdPeriodicidad == oCotizacion.FrecuenciaPago);

                var ultimaFecha = oCotizacion.COT_TablaAmortiza.OrderByDescending(s => s.IdTablaAmortiza).First().FecVencimiento;
                //***********************************************************************************************************************************

                Nombre = (SegundoNombre != "" ? Nombre + " " + SegundoNombre : Nombre) + " " + ApellidoPaterno + (ApellidoMaterno != "" ? " " + ApellidoMaterno : "");


                //******************************************************CARGA LOS CAMPOS DEL PDF***********************************************
                Phrase Empresa_DomiciliacionJI = new Phrase(razonSocial, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Periodo_DomiciliacionJI = new Phrase(periodicidad.DescPeriodicidad, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Banco_DomiciliacionJI = new Phrase(NomBanco, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CuentaNum_DomiciliacionJI = new Phrase(Cuenta, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase CuentaClabe_DomiciliacionJI = new Phrase(CuentaClabe, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase TelCelular_DomiciliacionJI = new Phrase(oSolicitantePF.TelefonoCelular, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Mensualidad_DomiciliacionJI = new Phrase(String.Format("{0:C}", oCotizacion.PagoFijoTotalAproximadoMensual ?? 0), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase MontoPrestamo_DomiciliacionJI = new Phrase(String.Format("{0:C}", oCotizacion.PagoFijoTotalAproximadoMensual ?? 0), FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase chkAutorizacion_DomiciliacionJI = new Phrase("X", FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Nombre_DomiciliacionJI = new Phrase(Nombre, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL));
                Phrase Fecha_DomiciliacionJI = new Phrase(thisDay_14.ToString("dd") + " de " + thisDay_14.ToString("MMMM") + " de " + thisDay_14.ToString("yyyy"), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL));

                LlenarCampo(pdfStamper, 1, Fecha_DomiciliacionJI, 84, 660, 490.52, 10, Element.ALIGN_LEFT);

                LlenarCampo(pdfStamper, 1, Empresa_DomiciliacionJI, 90, 598, 480.37, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, Periodo_DomiciliacionJI, 90, 514, 609.51, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, Banco_DomiciliacionJI, 90, 460, 188.07, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, CuentaNum_DomiciliacionJI, 269.4, 417, 499.29, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, CuentaClabe_DomiciliacionJI, 367.51, 395, 599.29, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, TelCelular_DomiciliacionJI, 257.8, 375, 599.29, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, Mensualidad_DomiciliacionJI, 330, 354, 517.46, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, MontoPrestamo_DomiciliacionJI, 315, 236, 517.46, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, chkAutorizacion_DomiciliacionJI, 255.46, 214, 410.08, 10, Element.ALIGN_LEFT);
                LlenarCampo(pdfStamper, 1, Nombre_DomiciliacionJI, 85, 129, 437.65, 10, Element.ALIGN_LEFT);



                pdfStamper.Close();
                return ms;

            }
            return new MemoryStream();
        }


    }
    
    public MemoryStream CartaLibranza(int idSolicitud, int idSolicitante)
    {
        MemoryStream ms = new MemoryStream();

        var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
        var idCotizador = _dbContext.COT_SolicitudCotizador.First(f => f.IdSolicitud == oSolicitud.IdSolicitud).IdCotizador;
        var oCotizacion = _dbContext.COT_Cotizador.First(f => f.IdCotizador == idCotizador);
        var folio = oCotizacion.Folio;

        var idExpediente = _dbContext.EXP_Expediente.FirstOrDefault(s => s.IdDuenioExpediente == idSolicitante).IdExpediente;

        var idDocumento = 0;
        if (folio.Contains('I'))
        {
            idDocumento = _dbContext.EXP_Documento.FirstOrDefault(r => r.Descripcion == "CARTA LIBRANZA" && r.IdAgencia == 2).IdDocumento;
        }
        else
        {
            idDocumento = _dbContext.EXP_Documento.FirstOrDefault(r => r.Descripcion == "CARTA LIBRANZA" && r.IdAgencia == 18).IdDocumento;
        }

        var idConfig = _dbContext.EXP_DocumentoConfig.FirstOrDefault(s => s.IdDocumento == idDocumento && s.IdTipoPersonaAplica == 3).IdDocumentoConfig;

        var idExpDocumento = _dbContext.EXP_ExpedienteDocumento.FirstOrDefault(r => r.IdDocumentoConfig == idConfig && r.IdExpediente == idExpediente).IdExpedienteDocumento;

        var expArchivo = _dbContext.EXP_ExpedienteArchivo.OrderByDescending(r => r.FechaSubida).FirstOrDefault(r => r.IdExpedienteDocumento == idExpDocumento);

        if (expArchivo == null)
        {
            return ms;
        }

        var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

        var path = configuration["AppConfig:DirectorioExpediente"];
        var directorio = path + "/" + "/" + expArchivo.NombreUnico;

        string pdfTemplate = directorio;
        //HttpContext.Current.Server.MapPath(Reader.DirectorioExpedienteDig + "/OT/" + expArchivo.NombreUnico);

        var fileinfo = new FileInfo(pdfTemplate);

        var file = new FileStream(pdfTemplate, FileMode.Open, FileAccess.Read);
        var bytes = new byte[file.Length];
        file.Read(bytes, 0, (int)file.Length);
        ms.Write(bytes, 0, (int)file.Length);
        file.Close();

        PdfReader pdfReader = new PdfReader(pdfTemplate);
        PdfStamper pdfStamper = new PdfStamper(pdfReader, ms);
        AcroFields pdfFormFields = pdfStamper.AcroFields;

        pdfStamper.Close();
        return ms;
    }
    private void ColocarImagenEnCampo(AcroFields form, PdfStamper stamper, string nombreCampo, string pathImagen)
    {
        try
        {
            // Verificar que el archivo de imagen existe
            if (!File.Exists(pathImagen))
            {
                Console.WriteLine("Archivo no encontrado: " + pathImagen);
                return;
            }

            // Obtener el ítem del campo (cada campo puede tener varios widgets)
            AcroFields.Item fieldItem = form.GetFieldItem(nombreCampo);
            if (fieldItem == null || fieldItem.Size == 0)
            {
                Console.WriteLine("No se encontró el campo: " + nombreCampo);
                return;
            }

            // Tomar el primer widget asociado al campo
            PdfDictionary widget = fieldItem.GetWidget(0);
            if (widget == null)
            {
                Console.WriteLine("No se encontró el widget para el campo: " + nombreCampo);
                return;
            }

            // Obtener el arreglo que define el rectángulo (la posición) del widget
            PdfArray rectArray = widget.GetAsArray(PdfName.Rect);
            if (rectArray == null || rectArray.Size < 4)
            {
                Console.WriteLine("No se encontró el rectángulo del campo: " + nombreCampo);
                return;
            }

            // Extraer las coordenadas: (llx, lly) = esquina inferior izquierda, (urx, ury) = esquina superior derecha
            float llx = rectArray.GetAsNumber(0).FloatValue;
            float lly = rectArray.GetAsNumber(1).FloatValue;
            float urx = rectArray.GetAsNumber(2).FloatValue;
            float ury = rectArray.GetAsNumber(3).FloatValue;

            // Calcular ancho y alto del rectángulo
            float width = urx - llx;
            float height = ury - lly;

            // Cargar la imagen desde el archivo
            Image img = Image.GetInstance(pathImagen);

            // Escalar la imagen para que se ajuste al rectángulo (manteniendo el aspecto)
            img.ScaleToFit(width, height);

            // Calcular el offset para centrar la imagen en el área del campo
            float offsetX = (width - img.ScaledWidth) / 2;
            float offsetY = (height - img.ScaledHeight) / 2;
            float posX = llx + offsetX;
            float posY = lly + offsetY;
            img.SetAbsolutePosition(posX, posY);

            // Obtener el número de página donde se encuentra el campo; fieldItem.GetPage(index) devuelve un int
            int pageNum = fieldItem.GetPage(0);
            // Obtener el contenido de la página para dibujar la imagen
            PdfContentByte over = stamper.GetOverContent(pageNum);
            over.AddImage(img);

            // Limpiar el campo para evitar que se superponga texto
            form.SetField(nombreCampo, "");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al insertar imagen en el campo " + nombreCampo + ": " + ex.Message);
        }
    }
    public string ConvierteaLetras(double valor)
    {
        return _dbContext.Database.SqlQueryRaw<string>($"select dbo.fn_NumeroLetraMoneda({0})", valor).FirstOrDefault();
    }
}


public class COT_TablaAmortizaItem
{
    public int NoPago { get; set; }
    public DateTime FecVencimiento { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal SaldoFinal { get; set; }
    public decimal Capital { get; set; }
    public decimal Interes { get; set; }
    public decimal IVA { get; set; }
    //public decimal TotalRenta { get; set; }
    public decimal SeguroAuto { get; set; }
    public decimal SeguroVida { get; set; }
    public decimal GarantiaExtendida { get; set; }
    public decimal OtroCargo { get; set; }
    public decimal Total { get; set; }
    public bool EsValorResidual { get; set; }
    public DateTime FecInicial { get; set; }
    public DateTime FecFinal { get; set; }
    public bool Procesado { get; set; }
    public decimal ServicioMedico { get; set; }
    //public int IdBeneficio { get; set; }
}


public class NumLetra
{
    private readonly String[] UNIDADES = { "", "un ", "dos ", "tres ", "cuatro ", "cinco ", "seis ", "siete ", "ocho ", "nueve " };
    private readonly String[] DECENAS = {"diez ", "once ", "doce ", "trece ", "catorce ", "quince ", "dieciséis ",
        "diecisiete ", "dieciocho ", "diecinueve", "veinte ", "treinta ", "cuarenta ",
        "cincuenta ", "sesenta ", "setenta ", "ochenta ", "noventa "};
    private readonly String[] CENTENAS = {"", "ciento ", "doscientos ", "trecientos ", "cuatrocientos ", "quinientos ", "seiscientos ",
        "setecientos ", "ochocientos ", "novecientos "};

    private const String MONEDA = "PESOS";

    private Regex r;

    public String Convertir(String numero, bool mayusculas)
    {

        var literal = "";
        //si el numero utiliza (.) en lugar de (,) -> se reemplaza
        numero = numero.Replace(".", ",");

        //si el numero no tiene parte decimal, se le agrega ,00
        if (numero.IndexOf(",") == -1)
        {
            numero = numero + ",00";
        }
        //se valida formato de entrada -> 0,00 y 999 999 999,00
        r = new Regex(@"\d{1,9},\d{1,2}");
        var mc = r.Matches(numero);
        if (mc.Count <= 0)
        {
            //error, no se puede convertir
            return literal;
        }

        //se divide el numero 0000000,00 -> entero y decimal
        String[] Num = numero.Split(',');

        //de da formato al numero decimal
        String parte_decimal = MONEDA + " " + Num[1] + "/100 M.N.";
        //se convierte el numero a literal
        if (int.Parse(Num[0]) == 0)
        {
            //si el valor es cero                
            literal = "cero ";
        }
        else if (int.Parse(Num[0]) > 999999)
        {
            //si es millon
            literal = getMillones(Num[0]);
        }
        else if (int.Parse(Num[0]) > 999)
        {
            //si es miles
            literal = getMiles(Num[0]);
        }
        else if (int.Parse(Num[0]) > 99)
        {
            //si es centena
            literal = getCentenas(Num[0]);
        }
        else if (int.Parse(Num[0]) > 9)
        {
            //si es decena
            literal = getDecenas(Num[0]);
        }
        else
        {
            //sino unidades -> 9
            literal = getUnidades(Num[0]);
        }
        //devuelve el resultado en mayusculas o minusculas
        if (mayusculas)
        {
            return (literal + parte_decimal).ToUpper();
        }

        return (literal + parte_decimal);
    }

    public String ConvertirSinPesos(String numero, bool mayusculas)
    {

        var literal = "";
        //si el numero utiliza (.) en lugar de (,) -> se reemplaza
        numero = numero.Replace(".", ",");

        //si el numero no tiene parte decimal, se le agrega ,00
        if (numero.IndexOf(",") == -1)
        {
            numero = numero + ",00";
        }
        //se valida formato de entrada -> 0,00 y 999 999 999,00
        r = new Regex(@"\d{1,9},\d{1,2}");
        var mc = r.Matches(numero);
        if (mc.Count <= 0)
        {
            //error, no se puede convertir
            return literal;
        }

        //se divide el numero 0000000,00 -> entero y decimal
        String[] Num = numero.Split(',');

        //de da formato al numero decimal
        String parte_decimal = Num[1] + "/100 M.N.";
        //se convierte el numero a literal
        if (int.Parse(Num[0]) == 0)
        {
            //si el valor es cero                
            literal = "cero ";
        }
        else if (int.Parse(Num[0]) > 999999)
        {
            //si es millon
            literal = getMillones(Num[0]);
        }
        else if (int.Parse(Num[0]) > 999)
        {
            //si es miles
            literal = getMiles(Num[0]);
        }
        else if (int.Parse(Num[0]) > 99)
        {
            //si es centena
            literal = getCentenas(Num[0]);
        }
        else if (int.Parse(Num[0]) > 9)
        {
            //si es decena
            literal = getDecenas(Num[0]);
        }
        else
        {
            //sino unidades -> 9
            literal = getUnidades(Num[0]);
        }
        //devuelve el resultado en mayusculas o minusculas
        if (mayusculas)
        {
            return (literal + parte_decimal).ToUpper();
        }

        return (literal);
    }

    /* funciones para convertir los numeros a literales */

    private String getUnidades(String numero)
    {   // 1 - 9            
        //si tuviera algun 0 antes se lo quita -> 09 = 9 o 009=9
        var num = numero.Substring(numero.Length - 1);

        return UNIDADES[int.Parse(num)];
    }

    private String getDecenas(String num)
    {// 99                        
        var n = int.Parse(num);
        if (n < 10)
        {//para casos como -> 01 - 09
            return getUnidades(num);
        }

        if (n > 19)
        {//para 20...99
            var u = getUnidades(num);
            if (u.Equals(""))
            { //para 20,30,40,50,60,70,80,90
                return DECENAS[int.Parse(num.Substring(0, 1)) + 8];
            }

            return DECENAS[int.Parse(num.Substring(0, 1)) + 8] + "y " + u;
        }

        //numeros entre 11 y 19
        return DECENAS[n - 10];
    }

    private String getCentenas(String num)
    {
        // 999 o 099
        if (int.Parse(num) <= 99)
        {
            //por Ej. 099 
            //se quita el 0 antes de convertir a decenas
            return getDecenas(int.Parse(num) + "");
        }

        //es centena
        if (int.Parse(num) == 100)
        {
            //caso especial
            return " cien ";
        }

        return CENTENAS[int.Parse(num.Substring(0, 1))] + getDecenas(num.Substring(1));
    }

    private String getMiles(String numero)
    {// 999 999
     //obtiene las centenas
        var c = numero.Substring(numero.Length - 3);
        //obtiene los miles
        var m = numero.Substring(0, numero.Length - 3);
        //se comprueba que miles tenga valor entero
        if (int.Parse(m) <= 0)
        {
            return "" + getCentenas(c);
        }

        var n = getCentenas(m);

        return n + "mil " + getCentenas(c);
    }

    private String getMillones(String numero)
    { //000 000 000        
      //se obtiene los miles
        var miles = numero.Substring(numero.Length - 6);
        //se obtiene los millones
        var millon = numero.Substring(0, numero.Length - 6);
        string n;
        if (millon.Length > 1)
        {
            n = getCentenas(millon) + "millones ";
        }
        else
        {
            n = getUnidades(millon) + "millon ";
        }
        return n + getMiles(miles);
    }



}