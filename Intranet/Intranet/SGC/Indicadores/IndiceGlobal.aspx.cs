using Aplicacion.SGC;
using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Indicadores_IndiceGlobal : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Indice Global" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcIndicador.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            hoy = hoy.AddMonths(-1);
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        CargarDatos();
    }

    private void CargarDatos()
    {
        lblPeriodo.Text = drpMes.SelectedItem.Text + "-" + txtAno.Text.Substring(2, 2);
        DateTime _fechaConsultada = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);

        //if (_fechaConsultada.Month > DateTime.Now.Month - 1)
        //    _fechaConsultada = _fechaConsultada.AddMonths(DateTime.Now.Month - 1 - _fechaConsultada.Month);

        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        List<sgcIndicador> _indicadores = MetodosIndicador.ObtenerTodos(conZupla)
            //.Where(ind => ind.IdProceso == 4)
            .ToList();
        List<sgcIndicadorParametro> _indicadoresParametros = MetodosIndicadorParametro.ObtenerTodos(conZupla)
            //.Where(indPar => _indicadores.Any(ind => ind.Id == indPar.IdIndicador))
            .OrderByDescending(ind => ind.FechaDeVigencia).ToList();
        List<sgcIndiceGlobal> _indiceGlobal = MetodosIndiceGlobal.ObtenerTodos(conZupla)
            //.Where(indGlo => _indicadores.Any(ind => ind.Id == indGlo.IdIndicador))
            .OrderByDescending(ind => ind.FechaDeVigencia).ToList();
        List<sgcMedicion> _mediciones = MetodosMedicion.ObtenerTodos(conZupla)
            .Where(med =>
                new DateTime(int.Parse(med.Periodo.Substring(3, 4)), int.Parse(med.Periodo.Substring(0, 2)), 1) <=
                _fechaConsultada)
            .OrderByDescending(med => med.Periodo.Split('-').ElementAt(1) + med.Periodo.Split('-').ElementAt(0)).ToList();

        decimal _totalIndiceGlobal = 0;

        #region Filtra los indicadores segun su frecuencia
        string[] _frecuenciasIncluidas;
        if ((_fechaConsultada.Month) % 12 == 0)
            _frecuenciasIncluidas = new string[] { "Anual", "Semestral", "Cuatrimestral", "Trimestral", "Mensual" };
        else if ((_fechaConsultada.Month) % 6 == 0)
            _frecuenciasIncluidas = new string[] { "Semestral", "Trimestral", "Mensual" };
        else if ((_fechaConsultada.Month) % 4 == 0)
            _frecuenciasIncluidas = new string[] { "Cuatrimestral", "Mensual" };
        else if ((_fechaConsultada.Month) % 3 == 0)
            _frecuenciasIncluidas = new string[] { "Trimestral", "Mensual" };
        else
            _frecuenciasIncluidas = new string[] { "Mensual" };

        IEnumerable<sgcIndicador> _indicadoresSegunFrecuenciasIncluidas = ServicioSgcIndicador.FiltraIndicadoresSegunSuFrecuencia(_indicadores, _indicadoresParametros,
            _frecuenciasIncluidas, _fechaConsultada);
        IEnumerable<sgcIndicador> _indicadoresEnIndiceGlobal = ServicioSgcIndicador.FiltraIndicadoresSegunIndiceGlobal(_indicadores, _indiceGlobal);
        _indicadores = _indicadoresSegunFrecuenciasIncluidas.ToList();
        _indicadores.AddRange(_indicadoresEnIndiceGlobal.Where(idg => !_indicadores.Any(ind => ind.Id == idg.Id)));
        #endregion

        foreach (sgcProceso _proceso in _procesos.Where(pro => pro.OrdenEnSGC > 0).OrderBy(pro => pro.OrdenEnSGC))
        {
            IEnumerable<sgcIndicador> _indicadoresParaElProceso;

            TableRow _trProceso = new TableRow { };
            _trProceso.Font.Size = new FontUnit(13);
            TableCell _tcProceso = new TableCell { Text = "<b>" + _proceso.CodigoProceso + "<b />", HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Gray, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(2), BackColor = Color.FromName("#ddedf0"), Height = new Unit(40), Width = new Unit(160) };
            if (chkSoloIndiceGlobal.Checked)
            {
                _tcProceso.RowSpan = _indicadores.Count(ind => ind.IdProceso == _proceso.Id &&
                    (ind.Activo || _indiceGlobal.Any(indGlo => indGlo.IdIndicador == ind.Id &&
                                                               indGlo.FechaDeVigencia <= _fechaConsultada)));

                _indicadoresParaElProceso = _indicadores.Where(ind => ind.IdProceso == _proceso.Id &&
                    (ind.Activo || _indiceGlobal.Any(indGlo => indGlo.IdIndicador == ind.Id &&
                                                               indGlo.FechaDeVigencia <= _fechaConsultada)));
            }
            else
            {
                _tcProceso.RowSpan = _indicadores.Count(ind => ind.IdProceso == _proceso.Id && ind.Activo);

                _indicadoresParaElProceso = _indicadores.Where(ind => ind.IdProceso == _proceso.Id && ind.Activo);
            }
            _trProceso.Cells.Add(_tcProceso);

            bool _primeraLinea = true;
            foreach (sgcIndicador _indicador in _indicadoresParaElProceso)
            {
                List<sgcIndicadorParametro> _indicadoresParametrosParaElIndicadorActual = _indicadoresParametros.Where(indPar => indPar.IdIndicador == _indicador.Id).ToList();
                if (_indicador.CodigoDeIndicador.Contains("Preservar producto conforme por despacho"))
                {

                }

                Comparador _comparador = new Comparador();
                decimal _valorDeControl = _indicadoresParametros.Any(indPar => indPar.IdIndicador == _indicador.Id && indPar.FechaDeVigencia <= _fechaConsultada) ?
                    ServicioSgcIndicador.DeterminarValorDeControl(_indicadoresParametros.First(indPar => indPar.IdIndicador == _indicador.Id && indPar.FechaDeVigencia <= _fechaConsultada).ValorDeControl, ref _comparador) :
                    0;
                decimal? _resultado = (decimal?)null;
                string _commandArgument = "";
                decimal? _aporteAlIndice = (decimal?)null;
                decimal? _peso = (decimal?)null;
                bool _enControl = false;
                bool _mantenerEnIndice = false;

                if (_mediciones.Any(med => med.Periodo == string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year) && med.IdIndicador == _indicador.Id))
                {
                    _resultado = _mediciones.First(med => med.Periodo == string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year) && med.IdIndicador == _indicador.Id).Resultado;
                    _commandArgument = _mediciones.Where(med => med.Periodo == string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year) && med.IdIndicador == _indicador.Id).Select(med => med.IdIndicador + "|" + med.Periodo).First();
                }
                else if (_indicadoresParametros.Any(indPar => indPar.IdIndicador == _indicador.Id && indPar.FrecuenciaDeMedicion != "Mensual") &&
                    _indiceGlobal.Any(idg => idg.IdIndicador == _indicador.Id && idg.Peso.HasValue))
                {
                    _mantenerEnIndice = true;
                    _resultado = _mediciones.First(med => med.IdIndicador == _indicador.Id).Resultado;
                    _commandArgument = _mediciones.Where(med => med.IdIndicador == _indicador.Id).Select(med => med.IdIndicador + "|" + med.Periodo).First();
                }
                else if (_indicadoresParametros.OrderByDescending(indPar => indPar.FechaDeVigencia).First(indPar => indPar.IdIndicador == _indicador.Id).FrecuenciaDeMedicion != "Mensual")
                {
                    sgcMedicion medicion = MetodosMedicion.BuscarPorIdIndicador(_indicador.Id, conZupla).OrderByDescending(med => med.Periodo, new ComparadorDePeriodo()).First();
                    _resultado = medicion.Resultado;
                    _commandArgument = medicion.IdIndicador + "|" + medicion.Periodo;
                }

                if (_indiceGlobal.Any(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada))
                    _peso = _indiceGlobal.First(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada).Peso;

                #region Comparadores
                if (_indicador.CodigoDeIndicador == "Cumplimiento de los Objetivos de la Calidad")
                    ServicioSgcIndicador.CalcularConformidadDelIndicador(
                    int.Parse(_fechaConsultada.Year.ToString()), _fechaConsultada.Month, _indicadoresParametros, _indicador,
                    _comparador, _totalIndiceGlobal, _peso, _valorDeControl, ref _enControl, ref _aporteAlIndice
                    );
                else
                    ServicioSgcIndicador.CalcularConformidadDelIndicador(
                    int.Parse(_fechaConsultada.Year.ToString()), _fechaConsultada.Month, _indicadoresParametros, _indicador,
                    _comparador, _resultado, _peso, _valorDeControl, ref _enControl, ref _aporteAlIndice
                    );
                #endregion

                sgcMedicion _medicionParaActualizar = new sgcMedicion();
                if (_aporteAlIndice.HasValue)
                {
                    //// actualiza la base de datos para registrar el aporte al indice global
                    if (_mediciones.Any(med => med.Periodo == string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year) && med.IdIndicador == _indicador.Id))
                        _medicionParaActualizar = _mediciones.First(med => med.Periodo == string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year) && med.IdIndicador == _indicador.Id);
                    else if (_mantenerEnIndice)
                        _mediciones.First(med => med.IdIndicador == _indicador.Id);
                    _medicionParaActualizar.AporteAlIndiceGlobal = _aporteAlIndice;
                }

                TableCell _tcIndicador = new TableCell { Text = _indicador.CodigoDeIndicador, BorderColor = Color.Gray, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(2), BackColor = Color.White, Height = new Unit(40), Width = new Unit(400) };
                _tcIndicador.Font.Size = new FontUnit(11);
                TableCell _tcMeta = new TableCell
                {
                    Text = _indicadoresParametros.Any(indPar => indPar.IdIndicador == _indicador.Id && indPar.FechaDeVigencia <= _fechaConsultada) ?
                           _indicadoresParametros.First(indPar => indPar.IdIndicador == _indicador.Id && indPar.FechaDeVigencia <= _fechaConsultada).ValorDeControl :
                           "",
                    HorizontalAlign = HorizontalAlign.Center,
                    BorderColor = Color.Gray,
                    BorderStyle = BorderStyle.Groove,
                    BorderWidth = new Unit(2)
                };
                _tcMeta.Font.Size = new FontUnit(11);
                #region LinkButton de resultado
                LinkButton _btnResultado = new LinkButton
                {
                    Text = _resultado.HasValue ? string.Format("{0:n2}", _resultado.Value) : "",
                    //Text = _resultado.HasValue ? string.Format("{0:n3}", _resultado.Value) : "",
                    ForeColor = _enControl ? Color.Black : Color.Red,
                    CommandArgument = _commandArgument
                };
                _btnResultado.Click += _btnResultado_Click;
                #endregion
                TableCell _tcResultado = new TableCell
                {
                    Text = _resultado.HasValue ? string.Format("{0:n2}", _resultado.Value) : "",
                    //Text = _resultado.HasValue ? string.Format("{0:n3}", _resultado.Value) : "",
                    HorizontalAlign = HorizontalAlign.Center,
                    BorderColor = Color.Gray,
                    BorderStyle = BorderStyle.Groove,
                    BorderWidth = new Unit(2),
                    BackColor = Color.FromName("#d6e6f2"),
                    ForeColor = _enControl ? Color.Black : Color.Red
                };
                _tcResultado.Controls.Add(_btnResultado);
                _tcResultado.Font.Size = new FontUnit(11);
                TableCell _tcResultadoCumplimientoDelSGC = new TableCell
                {
                    Text = string.Format("{0:n2}", _totalIndiceGlobal),
                    //Text = string.Format("{0:n3}", _totalIndiceGlobal),
                    HorizontalAlign = HorizontalAlign.Center,
                    BorderColor = Color.Gray,
                    BorderStyle = BorderStyle.Groove,
                    BorderWidth = new Unit(2),
                    BackColor = Color.FromName("#d6e6f2"),
                    ForeColor = _enControl ? Color.Black : Color.Red,
                    ColumnSpan = 3
                };
                _tcResultadoCumplimientoDelSGC.Font.Size = new FontUnit(11);
                TableCell _tcPeso = new TableCell
                {
                    Text = _indiceGlobal.Any(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada) ?
                                                           (_indiceGlobal.First(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada).Peso.HasValue ?
                                                           string.Format("{0:n2}", _indiceGlobal.First(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada).Peso) : "-") :
                                                           //string.Format("{0:n3}", _indiceGlobal.First(ind => ind.IdIndicador == _indicador.Id && ind.FechaDeVigencia <= _fechaConsultada).Peso) :
                                                           "-",
                    HorizontalAlign = HorizontalAlign.Center,
                    BorderColor = Color.Gray,
                    BorderStyle = BorderStyle.Groove,
                    BorderWidth = new Unit(2),
                    BackColor = Color.White
                };
                _tcPeso.Font.Size = new FontUnit(11);
                TableCell _tcIndice = new TableCell
                {
                    Text = _aporteAlIndice.HasValue ? string.Format("{0:n2}", _aporteAlIndice.Value) : "-",
                    //TableCell _tcIndice = new TableCell
                    //{
                    //Text = _aporteAlIndice.HasValue ? string.Format("{0:n3}", _aporteAlIndice.Value) : "-",
                    HorizontalAlign = HorizontalAlign.Center,
                    BorderColor = Color.Gray,
                    BorderStyle = BorderStyle.Groove,
                    BorderWidth = new Unit(2),
                    BackColor = Color.FromName("#f7ecd7")
                };
                _tcIndice.Font.Size = new FontUnit(11);

                if (_primeraLinea)
                {
                    _primeraLinea = false;

                    if (_indicador.CodigoDeIndicador == "Cumplimiento de los Objetivos de la Calidad")
                    {
                        _trProceso.Cells.AddRange(
                        new TableCell[]
                        {
                            _tcIndicador, _tcMeta, _tcResultadoCumplimientoDelSGC
                        });
                    }
                    else
                        _trProceso.Cells.AddRange(
                            new TableCell[]
                            {
                            _tcIndicador, _tcMeta, _tcResultado, _tcPeso, _tcIndice
                            });
                    tblResumenDeIndicadores.Rows.Add(_trProceso);
                }
                else
                {
                    TableRow _trIndicador = new TableRow { };
                    _trIndicador.Font.Size = new FontUnit(12);
                    if (_indicador.CodigoDeIndicador == "Cumplimiento de los Objetivos de la Calidad")
                        _trIndicador.Cells.AddRange(
                        new TableCell[]
                        {
                            _tcIndicador, _tcMeta, _tcResultadoCumplimientoDelSGC
                        });
                    else
                        _trIndicador.Cells.AddRange(
                            new TableCell[]
                            {
                            _tcIndicador, _tcMeta, _tcResultado, _tcPeso, _tcIndice
                            });
                    tblResumenDeIndicadores.Rows.Add(_trIndicador);
                }

                if (_aporteAlIndice.HasValue)
                    _medicionParaActualizar.AporteAlIndiceGlobal = _aporteAlIndice.Value;
                MetodosMedicion.Actualizar(_medicionParaActualizar, conZupla);

                _totalIndiceGlobal += _aporteAlIndice.HasValue ? _aporteAlIndice.Value : 0;
                //_totalIndiceGlobal += _aporteAlIndice.HasValue ? Math.Round(_aporteAlIndice.Value, 3) : 0;
            }
        }

        ServicioSgcIndicador.RegistrarHistoricoDeIndiceGlobal(string.Format("{0}-{1}", (_fechaConsultada.Month).ToString().PadLeft(2, '0'), _fechaConsultada.Year), Math.Round(_totalIndiceGlobal, 2));

        CargarDatosEnLaGrafica(int.Parse(_fechaConsultada.Year.ToString()), _indicadores);
    }

    private void _btnResultado_Click(object sender, EventArgs e)
    {
        if (((LinkButton)sender).CommandArgument == "")
            return;

        int _idIndicador = int.Parse(((LinkButton)sender).CommandArgument.Split('|').ElementAt(0));
        string _periodo = ((LinkButton)sender).CommandArgument.Split('|').ElementAt(1);

        sgcMedicion _medicion = MetodosMedicion.BuscarPorPeriodoIndicador(
            _periodo, _idIndicador, conZupla);

        ((TextBox)detalleDeMedicion.FindControl("txtMeta")).Text = _medicion.Meta;
        ((TextBox)detalleDeMedicion.FindControl("txtResultadoDeMedicion")).Text = _medicion.Resultado.ToString();
        ((TextBox)detalleDeMedicion.FindControl("txtPlanificado")).Text = _medicion.Planificado.ToString();
        ((TextBox)detalleDeMedicion.FindControl("txtEjecutado")).Text = _medicion.Ejecutado.ToString();
        ((TextBox)detalleDeMedicion.FindControl("txtAnalisisDeDatos")).Text = _medicion.AnalisisDeDatos;
        ((TextBox)detalleDeMedicion.FindControl("txtObservaciones")).Text = _medicion.Observacion;
        ((TextBox)detalleDeMedicion.FindControl("txtAccionParaSeguimiento")).Text = _medicion.AccionesParaSeguimiento;

        ((TextBox)detalleDeMedicion.FindControl("txtAnalisisDeDatos")).ReadOnly = true;
        ((TextBox)detalleDeMedicion.FindControl("txtObservaciones")).ReadOnly = true;
        ((TextBox)detalleDeMedicion.FindControl("txtAccionParaSeguimiento")).ReadOnly = true;

        modDetalleDeIndicador.Show();

        ((LinkButton)sender).Focus();
    }

    protected void txtAno_TextChanged(object sender, EventArgs e)
    {
        //CargarDatos();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        //CargarDatos();
    }

    private void CargarDatosEnLaGrafica(int pAno, List<sgcIndicador> pIndicadores)
    {
        List<sgcIndiceGlobalHistorico> _historico = MetodosIndiceGlobalHistorico.ObtenerTodos(conZupla);
        List<sgcIndicador> _indicadores = MetodosIndicador.ObtenerTodos(conZupla).ToList();
        List<sgcIndicadorParametro> _indicadoresParametros = MetodosIndicadorParametro.ObtenerTodos(conZupla);
        List<sgcIndicador> _indicadoresQueMantienenElValorMasDeUnMesAño = _indicadores
            .Where(ind => _indicadoresParametros.Any(indPar => indPar.IdIndicador == ind.Id && indPar.FrecuenciaDeMedicion.ToLower() != "mensual")).ToList();
        List<sgcIndicador> _indicadoresQueMantienenElValorMasDeUnMesAñoCorriente = _indicadores
            .Where(ind => _indicadoresParametros.Any(indPar => indPar.IdIndicador == ind.Id && indPar.FrecuenciaDeMedicion.ToLower() != "mensual")).ToList();
        List<sgcIndicador> _indicadoresQueMantienenElValorMasDeUnMesAñoAnterior = _indicadores
            .Where(ind => _indicadoresParametros.Any(indPar => indPar.IdIndicador == ind.Id && indPar.FrecuenciaDeMedicion.ToLower() != "mensual")).ToList();
        List<sgcMedicion> _mediciones = MetodosMedicion.ObtenerTodos(conZupla);
        List<sgcMedicion> _medicionesAnoCorriente = _mediciones.Where(med => int.Parse(med.Periodo.Split('-').ElementAt(1)) == pAno).ToList();
        List<sgcMedicion> _medicionesAnoAnterior = _mediciones.Where(med => int.Parse(med.Periodo.Split('-').ElementAt(1)) == pAno - 1).ToList();
        List<sgcMedicion> _medicionesAnoCorrienteAntesDelPeriodo = _mediciones.Where(med => int.Parse(med.Periodo.Split('-').ElementAt(1)) == pAno).ToList();
        List<sgcMedicion> _medicionesAnoAnteriorAntesDelPeriodo = _mediciones.Where(med => int.Parse(med.Periodo.Split('-').ElementAt(1)) == pAno - 1).ToList();
        List<sgcMedicion> _medicionesAnoCorrienteFueraDelPeriodo = _medicionesAnoCorriente.Where(med => !_indicadoresQueMantienenElValorMasDeUnMesAñoCorriente.Any(ind => ind.IdProceso == med.IdIndicador)).ToList();
        List<sgcMedicion> _medicionesAnoAnteriorFueraDelPeriodo = _medicionesAnoAnterior.Where(med => !_indicadoresQueMantienenElValorMasDeUnMesAñoAnterior.Any(ind => ind.IdProceso == med.IdIndicador)).ToList();
        if (_mediciones.Count <= 0)
            return;

        _indicadoresQueMantienenElValorMasDeUnMesAñoCorriente = _indicadoresQueMantienenElValorMasDeUnMesAñoCorriente
            .Where(ind => !_medicionesAnoCorriente.Any(med => med.IdIndicador != ind.Id)).ToList();

        #region Año corriente
        //foreach (var _medicionesEnPeriodo in _medicionesAnoCorriente.OrderBy(med => med.Periodo).GroupBy(med => med.Periodo))
        //{
        //    var _valorX = string.Format("{0}", (Mes)int.Parse(_medicionesEnPeriodo.Key.Split('-').ElementAt(0)));
        //    decimal _resultadoIndiceGlobal = 0;

        //    foreach (sgcMedicion _medicion in _medicionesEnPeriodo)
        //        _resultadoIndiceGlobal += _medicion.AporteAlIndiceGlobal.HasValue ? _medicion.AporteAlIndiceGlobal.Value / 100 : 0;

        //    graIndiceGlobal.Series[0].Points.AddXY(_valorX, _resultadoIndiceGlobal);
        //}
        foreach (var _valorEnPeriodo in _historico
            .Where(his => his.Periodo.EndsWith(pAno.ToString()))
            .OrderBy(med => med.Periodo))
        {
            var _valorX = string.Format("{0}", (Mes)int.Parse(_valorEnPeriodo.Periodo.Split('-').ElementAt(0)));
            var _valorY = _valorEnPeriodo.Valor / 100;

            graIndiceGlobal.Series[0].Points.AddXY(_valorX, _valorY);
        }
        #endregion
        #region Año anterior
        //foreach (var _medicionesEnPeriodoAnoAnterior in _medicionesAnoAnterior.OrderBy(med => med.Periodo).GroupBy(med => med.Periodo))
        //{
        //    var _valorXAnoAnterior = string.Format("{0}", (Mes)int.Parse(_medicionesEnPeriodoAnoAnterior.Key.Split('-').ElementAt(0)));
        //    decimal _resultadoIndiceGlobalAnoAnterior = 0;

        //    foreach (sgcMedicion _medicion in _medicionesEnPeriodoAnoAnterior)
        //        _resultadoIndiceGlobalAnoAnterior += _medicion.AporteAlIndiceGlobal.HasValue ? _medicion.AporteAlIndiceGlobal.Value / 100 : 0;

        //    graIndiceGlobal.Series[1].Points.AddXY(_valorXAnoAnterior, _resultadoIndiceGlobalAnoAnterior);
        //}
        foreach (var _valorEnPeriodo in _historico
            .Where(his => his.Periodo.EndsWith((pAno - 1).ToString()))
            .OrderBy(med => med.Periodo))
        {
            var _valorX = string.Format("{0}", (Mes)int.Parse(_valorEnPeriodo.Periodo.Split('-').ElementAt(0)));
            var _valorY = _valorEnPeriodo.Valor / 100;

            graIndiceGlobal.Series[1].Points.AddXY(_valorX, _valorY);
        }
        #endregion

        graIndiceGlobal.Series[0].LegendText = string.Format("{0:n0}", pAno);
        graIndiceGlobal.Series[1].LegendText = string.Format("{0:n0}", pAno - 1);
    }
}

class ComparadorDePeriodo : IComparer<string>
{
    public int Compare(string x, string y)
    {
        int mesX = int.Parse(x.Substring(0, 2));
        int anoX = int.Parse(x.Substring(3, 4));

        int mesY = int.Parse(y.Substring(0, 2));
        int anoY = int.Parse(y.Substring(3, 4));

        if (anoX > anoY)
            return 1;
        else if (anoX < anoY)
            return -1;
        else
        {
            if (mesX > mesY)
                return 1;
            else if (mesX < mesY)
                return -1;
            else
                return 0;
        }
    }
}