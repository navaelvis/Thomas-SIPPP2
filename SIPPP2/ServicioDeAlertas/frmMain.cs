using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transversal.Enums;
using Transversal.Utilidades;

namespace ServicioDeAlertas
{
    public partial class frmMain : Form
    {
        static Conexion _conZupla = new Conexion(TipoBaseDatos.MySql);
        static private Timer _temporizadorDeAlertasDeCompra = new Timer();
        static genConfiguracion _configuracion;
        static genAlerta _alerta;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            DateTime _hoy = DateTime.Now;
            TimeSpan _tiempoHastaElProximoLunes = new TimeSpan(6 - (int)_hoy.DayOfWeek + 1, 24 - _hoy.Hour - 1, 60 - _hoy.Minute - 1, 60 - _hoy.Second);

            _configuracion = MetodosConfiguracion.ObtenerTodos(_conZupla).First();
            _alerta = MetodosAlerta.ObtenerTodos(_conZupla).FirstOrDefault();

            //_temporizadorDeAlertasDeCompra.Interval = _alerta == null || _alerta.UltimaAlertaDeCompra.Day - DateTime.Now.Day > 7 ? (int)_tiempoHastaElProximoLunes.TotalMilliseconds :
            //    (int)(_tiempoHastaElProximoLunes.TotalMilliseconds + (7 * 86400000));
            //;
            //_temporizadorDeAlertasDeCompra.Interval = (int)new DateTime(2018, 3, 21, 16, 3, 0).Subtract(DateTime.Now).TotalMilliseconds;
            _temporizadorDeAlertasDeCompra.Interval = (int)_tiempoHastaElProximoLunes.TotalMilliseconds;

            _temporizadorDeAlertasDeCompra.Tick += _temporizadorDeAlertasDeCompra_Tick;
            _temporizadorDeAlertasDeCompra.Enabled = true;
            _temporizadorDeAlertasDeCompra.Start();

            txtAlertasEnviadas.Text = _temporizadorDeAlertasDeCompra.Interval.ToString();
        }

        private void _temporizadorDeAlertasDeCompra_Tick(object sender, EventArgs e)
        {
            List<Tuple<string, string>> _ocsPorRecibir = new List<Tuple<string, string>>();
            List<Tuple<string, string>> _ocsPorEvaluar = new List<Tuple<string, string>>();
            List<Tuple<string, string>> _ocsPorCerrar = new List<Tuple<string, string>>();

            List<comOrdenCompra> _ocs = MetodosOrdenCompra.ObtenerTodos(_conZupla).Where(oc => oc.Aprobada && !oc.Cerrada && !oc.Cancelada).ToList();
            List<comRecepcion> _recepciones = MetodosRecepcion.ObtenerTodos(_conZupla);
            List<comEvaluacion> _evaluacion = MetodosEvaluacion.ObtenerTodos(_conZupla);
            List<genUsuario> _usuarios = MetodosUsuario.ObtenerTodos(_conZupla);

            foreach (comOrdenCompra _oc in _ocs.Where(oc => oc.Solictante != ""))
            {
                if (!_recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id))
                    _ocsPorRecibir.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));

                if (!_evaluacion.Any(eva => eva.IdOrdenCompra.HasValue && eva.IdOrdenCompra.Value == _oc.Id))
                    _ocsPorEvaluar.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));

                bool _ocYaEstaPorRecibir = false;
                _ocsPorRecibir.ForEach((oc) => { if (oc.Item2 == _oc.NumeroOrdenCompra) { _ocYaEstaPorRecibir = true; return; } });

                bool _ocYaEstaPorEvaluar = false;
                _ocsPorEvaluar.ForEach((oc) => { if (oc.Item2 == _oc.NumeroOrdenCompra) { _ocYaEstaPorEvaluar = true; return; } });

                if (!_ocYaEstaPorRecibir || !_ocYaEstaPorEvaluar)
                    _ocsPorCerrar.Add(new Tuple<string, string>(_usuarios.First(usu => usu.UserName == _oc.Solictante).UserName, _oc.NumeroOrdenCompra));
            }

            genConfiguracion _configuracion = MetodosConfiguracion.ObtenerTodos(_conZupla).FirstOrDefault();

            //foreach (var _oc in _ocs.Where(oc => new List<string> { "enava", "srincon", "handrades" }.Contains(oc.Solictante)).GroupBy(oc => oc.Solictante))
            foreach (var _oc in _ocs.GroupBy(oc => oc.Solictante))
            {
                if (_oc.Key == "")
                    continue;

                string _emailDelSolicitante = _usuarios.First(usu => usu.UserName == _oc.Key).Email;
                if (Utilidades.EnviarAlertaDeOrdenesDeCompraPendiente(
                    _configuracion != null && _configuracion.CorreoParaEnvioDeAlertaDeCompra != "" ? _configuracion.CorreoParaEnvioDeAlertaDeCompra : _emailDelSolicitante,
                    _ocsPorRecibir.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList(),
                    _ocsPorEvaluar.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList(),
                    _ocsPorCerrar.Where(oc => oc.Item1 == _oc.Key).Select(oc => oc.Item2).ToList()
                ))
                {
                    txtAlertasEnviadas.Text +=
                        _emailDelSolicitante + "\r";
                    _ocsPorRecibir.Where(oc => oc.Item1 == _oc.Key).ToList().ForEach(oc => {
                        txtAlertasEnviadas.Text += oc.Item2 + ", ";
                    });
                    txtAlertasEnviadas.Text += (char)10;
                    _ocsPorEvaluar.Where(oc => oc.Item1 == _oc.Key).ToList().ForEach(oc => {
                        txtAlertasEnviadas.Text += oc.Item2 + ", ";
                    });
                    txtAlertasEnviadas.Text += (char)10;
                    _ocsPorCerrar.Where(oc => oc.Item1 == _oc.Key).ToList().ForEach(oc => {
                        txtAlertasEnviadas.Text += oc.Item2 + ", ";
                    });
                    txtAlertasEnviadas.Text += (char)10;
                    txtAlertasEnviadas.Text += (char)10;

                    if (_alerta == null)
                    {
                        _alerta = new genAlerta();
                        _alerta.UserName = "enava";
                        _alerta.UltimaAlertaDeCompra = DateTime.Now;
                        MetodosAlerta.Insertar(_alerta, _conZupla);
                    }
                    else
                    {
                        _alerta.UltimaAlertaDeCompra = DateTime.Now;
                        MetodosAlerta.Actualizar(_alerta, _conZupla);
                    }
                }
            }

            _temporizadorDeAlertasDeCompra.Interval = _configuracion.DiasParaEnvioDeAlertaDeCompra * 86400000;
            _temporizadorDeAlertasDeCompra.Enabled = true;
        }
    }
}
