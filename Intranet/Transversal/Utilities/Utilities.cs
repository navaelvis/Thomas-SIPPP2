using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace Transversal.Utilidades
{
    /// <summary>
    /// Descripción breve de Utilities
    /// </summary>
    public partial class Utilidades
    {
        public Utilidades()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        /// <summary>
        /// Determina si el navegador corresponde con un dispositivo movil.
        /// </summary>
        /// <returns></returns>
        public static bool isMobileBrowser()
        {
            //GETS THE CURRENT USER CONTEXT
            HttpContext context = HttpContext.Current;

            //FIRST TRY BUILT IN ASP.NT CHECK
            if (context.Request.Browser.IsMobileDevice)
            {
                return true;
            }
            //THEN TRY CHECKING FOR THE HTTP_X_WAP_PROFILE HEADER
            if (context.Request.ServerVariables["HTTP_X_WAP_PROFILE"] != null)
            {
                return true;
            }
            //THEN TRY CHECKING THAT HTTP_ACCEPT EXISTS AND CONTAINS WAP
            if (context.Request.ServerVariables["HTTP_ACCEPT"] != null &&
                context.Request.ServerVariables["HTTP_ACCEPT"].ToLower().Contains("wap"))
            {
                return true;
            }
            //AND FINALLY CHECK THE HTTP_USER_AGENT 
            //HEADER VARIABLE FOR ANY ONE OF THE FOLLOWING
            if (context.Request.ServerVariables["HTTP_USER_AGENT"] != null)
            {
                //Create a list of all mobile types
                string[] mobiles =
                    new[]
                {
                    "midp", "j2me", "avant", "docomo", 
                    "novarra", "palmos", "palmsource", 
                    "240x320", "opwv", "chtml",
                    "pda", "windows ce", "mmp/", 
                    "blackberry", "mib/", "symbian", 
                    "wireless", "nokia", "hand", "mobi",
                    "phone", "cdm", "up.b", "audio", 
                    "SIE-", "SEC-", "samsung", "HTC", 
                    "mot-", "mitsu", "sagem", "sony"
                    , "alcatel", "lg", "eric", "vx", 
                    "NEC", "philips", "mmm", "xx", 
                    "panasonic", "sharp", "wap", "sch",
                    "rover", "pocket", "benq", "java", 
                    "pt", "pg", "vox", "amoi", 
                    "bird", "compal", "kg", "voda",
                    "sany", "kdd", "dbt", "sendo", 
                    "sgh", "gradi", "jb", "dddi", 
                    "moto", "iphone"
                };

                //Loop through each item in the list created above 
                //and check if the header contains that text
                foreach (string s in mobiles)
                {
                    if (context.Request.ServerVariables["HTTP_USER_AGENT"].
                                                        ToLower().Contains(s.ToLower()))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool ValidateUserAgaintsDomain(string userName, string password)
        {
            try
            {
                DirectoryEntry entry = new DirectoryEntry("LDAP://zupla.com.ve", userName, password);
                object nativeObject = entry.NativeObject;
                return true;
            }
            catch (DirectoryServicesCOMException cex)
            {
                //not authenticated; reason why is in cex
            }
            catch (Exception ex)
            {
                //not authenticated due to some other exception [this is optional]
            }

            return false;
        }

        public static bool isWindowsBasedBroser(Page pPagina)
        {
            HttpBrowserCapabilities browser = pPagina.Request.Browser;

            if (browser.Platform == "WinNT")
                return true;
            else
                return false;
        }

        public static bool EnviarCorreoDeCrobro(string pCliente, string pEmail1, string pEmail2, string pFactura, string pFechaDeFactura, string pMontoDeFactura, string pFechaDeVencimiento,
            string pComentario, string pRepresentante, string pTelefono,
            string pEmailRuta)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("cobranza@zupla.com.ve", "Zu123456**");
            //_clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            _clienteSmtp.EnableSsl = true;

            MailMessage _msg = new MailMessage();
            
            _msg.From = new MailAddress("cobranza@zupla.com.ve", "Departamento de cobranza");
            _msg.Sender = _msg.From;
            _msg.ReplyToList.Add(new MailAddress("cobranza@zupla.com.ve")); 
            _msg.ReplyToList.Add(new MailAddress(pEmailRuta));
            _msg.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

            if (!string.IsNullOrWhiteSpace(pEmail1) && !string.IsNullOrEmpty(pEmail1))
                _msg.To.Add(pEmail1);
            if (!string.IsNullOrWhiteSpace(pEmail2) && !string.IsNullOrEmpty(pEmail2))
                _msg.To.Add(pEmail2);
            if (!string.IsNullOrWhiteSpace(pEmailRuta) && !string.IsNullOrEmpty(pEmailRuta))
                _msg.CC.Add(pEmailRuta);
            _msg.Subject = "Aviso de cobro. Factura: " + pFactura;
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: 14px;\">";
            _msg.Body += "Saludos " + pCliente + "<br /><br />";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Nos ponemos en contacto con usted en referencia a la factura n&uacute;mero " + pFactura + " de fecha " + pFechaDeFactura + ", por Bs. " + pMontoDeFactura + ", con vencimiento al d&iacute;a " + pFechaDeVencimiento + "." + "<br /><br />";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "El motivo de la comunicaci&oacute;n es que hasta la fecha no hemos recibido la confirmaci&oacute;n del pago de la factura mencionada, por lo que le solicitamos se efectue el abono de la misma lo antes posible." + "<br /><br />";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Si tiene cualquier duda al respecto puede comunicarse ";
            _msg.Body += !string.IsNullOrWhiteSpace(pEmailRuta) && !string.IsNullOrEmpty(pEmailRuta) ?
                " al siguiente tel&eacute;fono " + pTelefono + "." + "<br /><br />" :
                " ó al número (0261) 419.35.68";

            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;" + "Si tiene cualquier duda al respecto puede comunicarse con el Sr. " + pRepresentante + " a el siguiente teléfono " + pTelefono + "." + "<br /><br />";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Le recordamos que el 4% por pronto pago es a 7 (siete) días, sin excepción." + "<br /><br /><br /><br />";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Le recordamos que puede disfrutar de un descuento del 4% por pronto pago." + "<br /><br /><br /><br />";

            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Agradecemos su receptividad." + "<br /><br />";
            _msg.Body += "Departamento de cobranza" + "<br />" +"Zuliana de Pl&aacute;sticos, C.A.";
            
            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool EnviarCorreoDeError(string pEmailSoporte, string pModulo, string pPagina, string pMsg, string pStackTrace)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("enava@zupla.com.ve", "ZuplaCAAdmin");
            _clienteSmtp.EnableSsl = true;

            MailMessage _msg = new MailMessage();
            _msg.From = new MailAddress("it@zupla.com.ve", "Departamento de sistemas");
                _msg.To.Add(pEmailSoporte);
            _msg.Subject = "Error en módulo: " + pModulo + " || Página: " + pPagina;
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: x-small;\">";
            _msg.Body += "<br /><br />";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "Error: " + pMsg + "<br /><br />";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;" + pStackTrace;

            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool EnviarCorreoDeOrdenDeCompraNueva(string pEmail, string pId, string pNumeroDeOrdenDeCompra, string pSolicitante, string pProveedor, string pTotalOrden, string pObservacion)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("enava@zupla.com.ve", "ZuplaCAAdmin");
            _clienteSmtp.EnableSsl = true;
            //_clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;

            MailMessage _msg = new MailMessage();
            _msg.From = new MailAddress("it@zupla.com.ve", "Departamento de sistemas");
            _msg.To.Add(pEmail);
            _msg.Subject = "Nueva orden de compra por aprobar";
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: x-small;\">";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += "Exite una nueva orden de compra por aprobar, es la n&#250mero <b>" + pNumeroDeOrdenDeCompra + "</b>";
            _msg.Body += "<br />";
            _msg.Body += "<br />";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += @"<table cellspacing=""0"" cellpadding=""0"" style=""font-family: Arial; font-size: x-small;"" >" +
                            @"<tr style=""background-color: #1A3112;"">" +
                                @"<td style=""border: 1px groove black"">N&ordm; de OC</td>" +
                                @"<td style=""border: 1px groove black"">Solicitante</td>" +
                                @"<td style=""border: 1px groove black"">Proveedor</td>" +
                                @"<td style=""border: 1px groove black"">Total orden</td>" +
                                @"<td style=""border: 1px groove black"">Observaci&oacute;n</td>" +
                            @"</tr>" +
                            @"<tr >" +
                                @"<td style=""border: 1px groove black"">" + pNumeroDeOrdenDeCompra + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pSolicitante + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pProveedor + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pTotalOrden + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pObservacion + "</td>" +
                            @"</tr>" +
                         "</table>";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += "<br />";
            _msg.Body += "<br />";
            _msg.Body += @"https://intranet.zupla.com.ve/IntranetMVC/Compras/OrdenesDeCompra/Aprobar";
            //_msg.Body += @"https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/Aprobar";
            //_msg.Body += "https://intranet.zupla.com.ve/Intranet/Compras/OrdenesCompra/AprobarOrdenDeCompra.aspx?oc=" + pNumeroDeOrdenDeCompra + "-" + pId;

            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool EnviarCorreoDeOrdenDeCompraAprobada(string pEmail, string pNumeroDeOrdenDeCompra, string pUsuarioQuienAprueba)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("enava@zupla.com.ve", "ZuplaCAAdmin");
            _clienteSmtp.EnableSsl = true;

            MailMessage _msg = new MailMessage();
            _msg.From = new MailAddress("it@zupla.com.ve", "Departamento de sistemas");
            _msg.To.Add(pEmail);
            _msg.Subject = App_GlobalResources.Recursos.NewPOforApproval;
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: x-small;\">";
            _msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += "La orden de compra n&#250mero <b>" + pNumeroDeOrdenDeCompra + "</b> ha sido aprobada por " + pUsuarioQuienAprueba;

            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool EnviarAlertaDeOrdenesDeCompraPendiente(string pEmail, List<string> pOcsPorRecibir, List<string> pOcsPorEvaluar, List<string> pOcsPorCerrar)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("enava@zupla.com.ve", "ZuplaCAAdmin");
            _clienteSmtp.EnableSsl = true;

            MailMessage _msg = new MailMessage();
            _msg.From = new MailAddress("it@zupla.com.ve", "Departamento de sistemas");
            _msg.To.Add(pEmail);
            _msg.Subject = "Recordatorio de OCs pendientes";
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: x-small;\">";
            _msg.Body += "Exite una o mas ordenes de compra pendiente para su proceso. <br />" +
                "A continuaci&#243;n el detalle: <br /><br />" +
                "<b>Por recibir&#09;Por evaluar&#09;Por cerrar" + "<br />";

            for (int i = 0; i < 100; i++)
            {
                string _ocPorRecibir = pOcsPorRecibir.Count > i ? pOcsPorRecibir[i] : "";
                string _ocPorEvaluar = pOcsPorEvaluar.Count > i ? pOcsPorEvaluar[i] : "";
                string _ocPorCerrar = pOcsPorCerrar.Count > i ? pOcsPorCerrar[i] : "";

                _msg.Body += _ocPorRecibir + "&#09;&#09;" + _ocPorEvaluar + "&#09;&#09;" + _ocPorCerrar + "<br />";
            }

            _msg.Body += "<br />";
            _msg.Body += "<br />";
            _msg.Body += "https://intranet.zupla.com.ve/Intranet/Compras/Reportes/OrdenDeCompra/OrdenesDeCompraAbiertas.aspx";

            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool EnviarCorreoDeRequisicionDeCompraNueva(string pEmail, string pId, string pNumeroDeOrdenDeCompra, string pSolicitante, string pUso)
        {
            SmtpClient _clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            _clienteSmtp.Credentials = new NetworkCredential("enava@zupla.com.ve", "ZuplaCAAdmin");
            _clienteSmtp.EnableSsl = true;

            MailMessage _msg = new MailMessage();
            _msg.From = new MailAddress("it@zupla.com.ve", "Departamento de sistemas");
            _msg.To.Add(pEmail);
            _msg.Subject = "Nueva orden de compra por aprobar";
            _msg.IsBodyHtml = true;

            _msg.Body = "<div style=\"font-family: Arial; font-size: x-small;\">";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += "Exite una nueva orden de compra por aprobar, es la n&#250mero <b>" + pNumeroDeOrdenDeCompra + "</b>";
            _msg.Body += "<br />";
            _msg.Body += "<br />";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += @"<table cellspacing=""0"" cellpadding=""0"" style=""font-family: Arial; font-size: x-small;"" >" +
                            @"<tr style=""background-color: #1A3112;"">" +
                                @"<td style=""border: 1px groove black"">N&ordm; de OC</td>" +
                                @"<td style=""border: 1px groove black"">Solicitante</td>" +
                                @"<td style=""border: 1px groove black"">Proveedor</td>" +
                                @"<td style=""border: 1px groove black"">Total orden</td>" +
                                @"<td style=""border: 1px groove black"">Observaci&oacute;n</td>" +
                            @"</tr>" +
                            @"<tr >" +
                                @"<td style=""border: 1px groove black"">" + pNumeroDeOrdenDeCompra + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pSolicitante + "</td>" +
                                @"<td style=""border: 1px groove black"">" + pUso + "</td>" +
                            @"</tr>" +
                         "</table>";
            //_msg.Body += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            _msg.Body += "<br />";
            _msg.Body += "<br />";
            _msg.Body += "https://intranet.zupla.com.ve/Intranet/Compras/OrdenesCompra/AprobarRequisicionDeCompra.aspx?req=" + pNumeroDeOrdenDeCompra + "-" + pId;

            try
            {
                _clienteSmtp.Send(_msg);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string TraducirHTML(string pCadena)
        {
            string res = "";
            if (pCadena.IndexOf("&#225;") > 0)
                res = pCadena.Replace("&#225;", "á");
            else if (pCadena.IndexOf("&#233;") > 0)
                res = pCadena.Replace("&#233;", "é");
            else if (pCadena.IndexOf("&#237;") > 0)
                res = pCadena.Replace("&#237;", "í");
            else if (pCadena.IndexOf("&#243;") > 0)
                res = pCadena.Replace("&#243;", "ó");
            else if (pCadena.IndexOf("&#250;") > 0)
                res = pCadena.Replace("&#250;", "ú");
            else if (pCadena.IndexOf("&#211;") > 0)
                res = pCadena.Replace("&#211;", "Ó");
            else if (pCadena.IndexOf("&#241;") > 0)
                res = pCadena.Replace("&#241;", "ñ");
            else if (pCadena.IndexOf("&lt;") > 0)
                res = pCadena.Replace("&lt;", "<");
            else if (pCadena.IndexOf("&gt;") > 0)
                res = pCadena.Replace("&gt;", ">");
            else if (pCadena.IndexOf("&#186;") > 0)
                res = pCadena.Replace("&#186;", "°");
            else
                res = pCadena;

            if (res.IndexOf("&#") > 0)
                res = TraducirHTML(res);

            return res;
        }

        public static T ConsumirServiciosWebAPI<T>(string uri, string contentType)
        {
            HttpClient cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Accept.Clear();
            cliente.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
            cliente.Timeout = new TimeSpan(0, 2, 0);
            var resultadoJson = EjecutarLaLlamadaAlWebAPI(cliente, uri).Result;
            return JsonConvert.DeserializeObject<T>(resultadoJson);
        }

        private static async Task<string> EjecutarLaLlamadaAlWebAPI(HttpClient cliente, string requestURI)
        {
            return await cliente.GetStringAsync(requestURI);
        }

        public enum Mes
        {
            Enero = 1,
            Febrero = 2,
            Marzo = 3,
            Abril = 4,
            Mayo = 5,
            Junio = 6,
            Julio = 7,
            Agosto = 8,
            Septiembre = 9,
            Octubre = 10,
            Noviembre = 11,
            Diciembre = 12
        }
    }
}