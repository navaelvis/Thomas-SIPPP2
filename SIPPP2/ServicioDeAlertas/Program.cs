using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Transversal.Enums;
using Transversal.Utilidades;

namespace ServicioDeAlertas
{
    class Program
    {
        static Conexion _conZupla = new Conexion(TipoBaseDatos.MySql);
        static private Timer _temporizadorDeAlertasDeCompra = new Timer();
        static genConfiguracion _configuracion;
        static genAlerta _alerta;

        static void Main(string[] args)
        {
            frmMain _frmMain = new frmMain();
            _frmMain.ShowDialog();

            //DateTime _hoy = DateTime.Now;
            //TimeSpan _tiempoHastaElProximoLunes = new TimeSpan(6 - (int)_hoy.DayOfWeek + 1, 24 - _hoy.Hour - 1, 60 - _hoy.Minute - 1, 60 - _hoy.Second);

            //_configuracion = MetodosConfiguracion.ObtenerTodos(_conZupla).First();
            //_alerta = MetodosAlerta.ObtenerTodos(_conZupla).FirstOrDefault();

            //_temporizadorDeAlertasDeCompra.Interval = _alerta == null || _alerta.UltimaAlertaDeCompra.Day - DateTime.Now.Day > 7 ? _tiempoHastaElProximoLunes.TotalMilliseconds :
            //    _tiempoHastaElProximoLunes.TotalMilliseconds + (7 * 86400000);
            //;
            //_temporizadorDeAlertasDeCompra.Interval = new DateTime(2018, 3, 21, 15, 8, 0).Subtract(DateTime.Now).TotalMilliseconds;
            ////_temporizadorDeAlertasDeCompra.Elapsed += delegate (object sender, ElapsedEventArgs e)
            //{
            //    List<Tuple<string, string>> _ocsPorRecibir = new List<Tuple<string, string>>();
            //    List<Tuple<string, string>> _ocsPorEvaluar = new List<Tuple<string, string>>();
            //    List<Tuple<string, string>> _ocsPorCerrar = new List<Tuple<string, string>>();

            //    List<comOrdenCompra> _ocs = MetodosOrdenCompra.ObtenerTodos(_conZupla).Where(oc => oc.Aprobada && !oc.Cerrada && !oc.Cancelada).ToList();
            //    List<comRecepcion> _recepciones = MetodosRecepcion.ObtenerTodos(_conZupla);
            //    List<comEvaluacion> _evaluacion = MetodosEvaluacion.ObtenerTodos(_conZupla);
            //    List<genUsuario> _usuarios = MetodosUsuario.ObtenerTodos(_conZupla);

            //    foreach (comOrdenCompra _oc in _ocs.Where(oc => oc.Solictante != ""))
            //    {
            //        if (!_recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id))
            //            _ocsPorRecibir.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));

            //        if (!_evaluacion.Any(eva => eva.IdOrdenCompra.HasValue && eva.IdOrdenCompra.Value == _oc.Id))
            //            _ocsPorEvaluar.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));

            //        bool _ocYaEstaPorRecibir = false;
            //        _ocsPorRecibir.ForEach((oc) => { if (oc.Item2 == _oc.NumeroOrdenCompra) { _ocYaEstaPorRecibir = true; return; } });

            //        bool _ocYaEstaPorEvaluar = false;
            //        _ocsPorEvaluar.ForEach((oc) => { if (oc.Item2 == _oc.NumeroOrdenCompra) { _ocYaEstaPorEvaluar = true; return; } });

            //        if (!_ocYaEstaPorRecibir || !_ocYaEstaPorEvaluar)
            //            _ocsPorCerrar.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));
            //    }

            //    foreach (var _oc in _ocs.Where(oc => new List<string> { "enava", "srincon", "handrades" }.Contains(oc.Solictante)).GroupBy(oc => oc.Solictante))
            //    //foreach (var _oc in _ocs.GroupBy(oc => oc.Solictante))
            //    {
            //        if (_oc.Key == "")
            //            continue;

            //        string _emailDelSolicitante = _usuarios.First(usu => usu.UserName == _oc.Key).Email;
            //        if (Utilidades.EnviarAlertaDeOrdenesDeCompraPendiente(
            //            _emailDelSolicitante,
            //            _ocsPorRecibir.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList(),
            //            _ocsPorEvaluar.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList(),
            //            _ocsPorCerrar.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList()
            //        ))
            //        {

            //            if (_alerta != null)
            //            {
            //                _alerta.UserName = "enava";
            //                _alerta.UltimaAlertaDeCompra = DateTime.Now;
            //                MetodosAlerta.Insertar(_alerta, _conZupla);
            //            }
            //            else
            //            {
            //                _alerta.UltimaAlertaDeCompra = DateTime.Now;
            //                MetodosAlerta.Actualizar(_alerta, _conZupla);
            //            }
            //        }
            //    }

            //    _temporizadorDeAlertasDeCompra.Interval = _configuracion.DiasParaEnvioDeAlertaDeCompra * 86400000;
            //    _temporizadorDeAlertasDeCompra.Enabled = true;
            //};

            //_temporizadorDeAlertasDeCompra.Enabled = true;

            Console.Write("Presione cualquier tecla para terminar...");
            Console.ReadKey();
        }
    }
}
