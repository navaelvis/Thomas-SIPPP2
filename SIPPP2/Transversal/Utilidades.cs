using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using Android.App;
using Android.Views.InputMethods;

namespace zupla.SIP.Transversal
{
    public class Utilidades
    {
        public static string[] LlenarListaDeOpciones(object[] pLista, string pNombreDelCampo)
        {
            string[] _resp = new string[pLista.Length + 1];
            _resp[0] = "...";
            for (int i = 1; i < pLista.Length + 1; i++)
            {
                _resp[i] = pLista[i - 1].GetType().GetProperty(pNombreDelCampo, typeof(string)).GetValue(pLista[i - 1]).ToString();
            }
            return _resp;
        }

        public static string ExtraerVariable(string pRespuesta, string pNombreDeVariable)
        {
            var _cadenaPartiendoDeVariable = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + pNombreDeVariable) + "<a:".Length + pNombreDeVariable.Length + ">".Length);
            return _cadenaPartiendoDeVariable.Length > 0 && !_cadenaPartiendoDeVariable.StartsWith("i:nil") && !_cadenaPartiendoDeVariable.StartsWith(">") ? _cadenaPartiendoDeVariable.Substring(0, _cadenaPartiendoDeVariable.IndexOf("</a")) : "";
        }

        public static List<T> DevolverListaParaSpinner<T>(string pRespuesta, T pTipo2)
        {
            List<T> _respuesta = new List<T>();

            string _tipo = pTipo2.ToString().Substring(pTipo2.ToString().LastIndexOf(".") + 1);
            //string _datos = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + pTipo.Name + ">"));
            //_datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
            string _datos = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + _tipo + ">"));
            _datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);

            while (_datos.Length > 0)
            {
                //string _dato = _datos.Substring(_datos.IndexOf("<a:" + pTipo.Name + ">"), _datos.IndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
                string _dato = _datos.Substring(_datos.IndexOf("<a:" + _tipo + ">"), _datos.IndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);
                _datos = _datos.Replace(_dato, "");

                var _nuevoObjeto = (T)Activator.CreateInstance(pTipo2.GetType());
                SetAllProperties(_dato, _nuevoObjeto);

                _respuesta.Add(_nuevoObjeto);
            }

            return _respuesta;
        }

        public static IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipo(IEnumerable<System.Xml.Linq.XNode> pNodos, string pNombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in pNodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(pNombreDeNodos))
                    return pNodos;
                else
                    return DevolverNodosDeTipo(((System.Xml.Linq.XElement)_nodo).Nodes(), pNombreDeNodos);
            }

            return null;
        }

        public static string[] DevolverListaParaSpinnerXML(System.Xml.Linq.XDocument pRespuesta, Type pTipo)
        {
            string[] _respuesta = new string[100];

            IEnumerable<System.Xml.Linq.XNode> _nodos = DevolverNodosDeTipo(pRespuesta.Nodes(), pTipo.Name);

            int _indice = 0;
            foreach (System.Xml.Linq.XNode _nodo in _nodos)
            {
                _respuesta[_indice] = _nodo.ToString();
            }

            return new string[1];
        }

        public static IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipoXML(IEnumerable<System.Xml.Linq.XNode> pNodos, string pNombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in pNodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(pNombreDeNodos))
                    return pNodos;
                else
                    return DevolverNodosDeTipoXML(((System.Xml.Linq.XElement)_nodo).Nodes(), pNombreDeNodos);
            }

            return null;
        }

        public static void SetAllProperties<T>(string pDato, T newObject)
        {
            var properties = typeof(T).GetProperties();

            foreach (var propertyInfo in properties)
            {
                if (!propertyInfo.Name.Contains("Specified"))
                    SetPropertyValue(pDato, newObject, propertyInfo);
            }
        }

        public static void SetPropertyValue<T>(string pDato, T pNuevoObjeo, PropertyInfo pProp)
        {
            var _tipo = Nullable.GetUnderlyingType(pProp.PropertyType) ?? pProp.PropertyType;
            string _dato = ExtraerVariable(pDato, pProp.Name);
            //var columnAttribute = pProp.FindAttribute<SqlMetaAttribute>();

            //if (columnAttribute == null) return;

            //propertyInfo.SetValue(newObject, row.GetValue<object>(columnAttribute.ColumnName), null);
            if (pProp.PropertyType.FullName.Contains("System.Nullable`1[[System.Int32"))
                pProp.SetValue(pNuevoObjeo, Convert.ChangeType(_dato == "" ? 0.ToString() : _dato, _tipo), null);
            else if (pProp.PropertyType.FullName.Contains("System.Int32"))
                pProp.SetValue(pNuevoObjeo, int.Parse(ExtraerVariable(pDato, pProp.Name)), null);
            else if (pProp.PropertyType.FullName.Contains("System.String"))
                pProp.SetValue(pNuevoObjeo, string.Format("{0}", (ExtraerVariable(pDato, pProp.Name))), null);
            else
                throw new Exception("No se ha considerado el tipo " + pProp.PropertyType.FullName + " para la asignación de variable por reflección");
        }

        public static void EsconderTeclado(Activity activity)
        {
            InputMethodManager inputMethodManager =
                (InputMethodManager)activity.GetSystemService(
                    Activity.InputMethodService);
            inputMethodManager.HideSoftInputFromWindow(
                activity.CurrentFocus.WindowToken, 0);
            //activity.CurrentFocus.ApplicationWindowToken, 0);
        }
    }
}