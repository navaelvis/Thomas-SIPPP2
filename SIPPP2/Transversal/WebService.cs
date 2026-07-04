using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.IO;
using System.Xml.Linq;

namespace zupla.SIP.Transversal
{
    public class WebService
    {
        public string Url { get; set; }
        public string MethodName { get; set; }
        public Dictionary<string, string> Params = new Dictionary<string, string>();
        public XDocument ResultXML;
        public string ResultString;

        public WebService()
        {

        }

        public WebService(string url, string methodName)
        {
            Url = url;
            MethodName = methodName;
        }

        /// <summary>
        /// Invokes service
        /// </summary>
        public void Invoke()
        {
            Invoke(true);
        }

        /// <summary>
        /// Invokes service
        /// </summary>
        /// <param name="encode">Added parameters will encode? (default: true)</param>
        public void Invoke(bool encode)
        {
            //string soapStr = @"<?xml version=""1.0"" encoding=""utf-8""?><soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" ><soap:Body><{0} xmlns=""http://tempuri.org/"">{1}</{0}></soap:Body></soap:Envelope>";
            //string soapStr = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Header><Action s:mustUnderstand=""1"" xmlns=""http://schemas.microsoft.com/ws/2005/05/addressing/none"">http://tempuri.org/Termoformado/ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2</Action></s:Header><s:Body><ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2 xmlns=""http://tempuri.org/""><pFecha>28/09/2016</pFecha><pCodigoDeTurno>T1</pCodigoDeTurno><pCodigoDeMaquina>L-02</pCodigoDeMaquina></ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2></s:Body></s:Envelope>";
            //string soapStr = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2 xmlns=""http://tempuri.org/""><pFecha>28/09/2016</pFecha><pCodigoDeTurno>T1</pCodigoDeTurno><pCodigoDeMaquina>L-02</pCodigoDeMaquina></ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2></s:Body></s:Envelope>";
            //string soapStr = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2 xmlns=""http://tempuri.org/"">{1}</ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2></s:Body></s:Envelope>";
            string soapStr = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><{0} xmlns=""http://tempuri.org/"">{1}</{0}></s:Body></s:Envelope>";

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Url);
            req.Headers.Add("SOAPAction", @"http://tempuri.org/" + MethodName);
            req.ContentType = "text/xml;charset=\"utf-8\"";
            req.Accept = "text/xml";
            req.Method = "POST";

            using (Stream stm = req.GetRequestStream())
            {
                string postValues = "";
                foreach (var param in Params)
                {
                    if (encode)
                    {
                        //postValues += string.Format("<{0}>{1}</{0}>", HttpUtility.UrlEncode(param.Key), HttpUtility.UrlEncode(param.Value));
                    }
                    else
                        postValues += string.Format("<{0}>{1}</{0}>", param.Key, param.Value);
                }

                soapStr = string.Format(soapStr, MethodName.IndexOf('/') > 0 ? MethodName.Split('/').ElementAt(1) : MethodName, postValues);
                using (StreamWriter stmw = new StreamWriter(stm))
                {
                    stmw.Write(soapStr);
                }
            }

            try
            {
                var _response = req.GetResponse();
                using (StreamReader responseReader = new StreamReader(_response.GetResponseStream()))
                {
                    string result = responseReader.ReadToEnd();
                    ResultXML = XDocument.Parse(result);
                    ResultString = result;
                }
            }
            catch (WebException webExp)
            {
                var s = webExp.Message;
            }
        }
    }
}