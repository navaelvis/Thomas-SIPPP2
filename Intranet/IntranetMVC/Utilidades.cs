using Dominio.Ventas;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.General;

namespace IntranetMVC
{
    public partial class Utilidades
    {
        public static bool EsDispositivoMovil(string userAgent)
        {
            string[] mobiles = new[]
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

            foreach (string s in mobiles)
            {
                if (userAgent.ToLower().Contains(s.ToLower()))
                    return true;
            }

            return false;
        }

        public static DTOAutorizacion ObtenerAutorizacion(string usuario, string modulo)
        {
            DTOAutorizacion resultadoDeserializado = ConsumirServiciosWebAPI<DTOAutorizacion>(@"http://localhost/ServiciosWebAPI/General/genUsuario/ObtenerAutorizacion/" + usuario + "-" + modulo, "application/json");

            return resultadoDeserializado;
        }

        public static List<string> ObtenerRutasParaUsuario(string usuario)
        {
            if (usuario == null)
                return Utilidades.ConsumirServiciosWebAPI<List<venUsuarioRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venRuta/ObtenerTodos", "application/json").Select(rut => rut.CodigoRuta).ToList();
            else
                return Utilidades.ConsumirServiciosWebAPI<List<venUsuarioRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venRuta/BuscarRutasParaUsuario/" + usuario.Split(@"\").ElementAt(1), "application/json").Select(rut => rut.CodigoRuta).ToList();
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

        public static bool PostearEnServiciosWebAPI(string uri, string contentType, string data)
        {
            HttpClient cliente = new HttpClient();
            return EjecutarLaLlamadaPostAlWebAPI(
                cliente, 
                uri, 
                new StringContent(data, Encoding.UTF8, contentType)).Result;
        }

        public static string PostearEnServiciosWebAPIString(string uri, string contentType, string data)
        {
            HttpClient cliente = new HttpClient();
            return EjecutarLaLlamadaPostAlWebAPIString(
                cliente,
                uri,
                new StringContent(data, Encoding.UTF8, contentType)).Result;
        }

        private static async Task<bool> EjecutarLaLlamadaPostAlWebAPI(HttpClient cliente, string requestURI, StringContent data)
        {
            var result = await cliente.PostAsync(requestURI, data);
            return result.StatusCode == HttpStatusCode.OK;
        }

        private static async Task<string> EjecutarLaLlamadaPostAlWebAPIString(HttpClient cliente, string requestURI, StringContent data)
        {
            var result = await cliente.PostAsync(requestURI, data);
            return result.Content.ReadAsStringAsync().Result;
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
