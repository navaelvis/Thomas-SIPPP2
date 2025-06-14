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
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Indicadores_AnlisisDeIndicador : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Análisis de indicador" });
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
                //Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            //Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();

            drpProcesos.DataSource = MetodosProceso.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProceso);
            drpProcesos.DataTextField = "codigoProceso";
            drpProcesos.DataValueField = "id";
            drpProcesos.DataBind();
            drpProcesos.Items.Insert(0, "Seleccione...");

            drpIndicadores.Items.Insert(0, "Seleccione el proceso...");
        }
    }

    protected void txtAno_TextChanged(object sender, EventArgs e)
    {
        if(FormularioEsValido())
        {

        }
    }

    protected void drpProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProcesos.SelectedIndex < 1)
        {
            drpIndicadores.Items.Clear();
            drpIndicadores.Items.Insert(0, "Seleccione el proceso...");
            return;
        }

        drpIndicadores.DataSource = MetodosIndicador.BuscarPorIdProceso(int.Parse(drpProcesos.SelectedValue), conZupla);
        drpIndicadores.DataTextField = "codigoDeIndicador";
        drpIndicadores.DataValueField = "id";
        drpIndicadores.DataBind();
        drpIndicadores.Items.Insert(0, "Seleccione...");
    }

    protected void drpIndicadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(FormularioEsValido())
        {
            CargarDatosEnLaGrafica(int.Parse(txtAno.Text), int.Parse(drpIndicadores.SelectedValue));
        }
    }

    private bool FormularioEsValido()
    {
        return txtAno.Text != "" &&
            drpIndicadores.SelectedIndex > 0;
    }

    protected void graAnalisisDeIndicador_Click(object sender, ImageMapEventArgs e)
    {
        string _mes = e.PostBackValue.Split(',').ElementAt(0);
        string _año = txtAno.Text;

        modDetalleDeIndicador.Show();

        drpIndicadores_SelectedIndexChanged(sender, new EventArgs());

        sgcMedicion _medicion = MetodosMedicion.BuscarPorPeriodoIndicador(
            e.PostBackValue, int.Parse(drpIndicadores.SelectedValue), conZupla);

        ((TextBox)detalleDeMedicion.FindControl("txtMeta")).Text = _medicion.Meta;
        ((TextBox)detalleDeMedicion.FindControl("txtResultadoDeMedicion")).Text = string.Format(_medicion.Resultado.ToString().IndexOf('.') > 0 ? "{0:n2}" : "{0:n0}", _medicion.Resultado);
        ((TextBox)detalleDeMedicion.FindControl("txtPlanificado")).Text = string.Format(_medicion.Planificado.ToString().IndexOf('.') > 0 ? "{0:n2}" : "{0:n0}", _medicion.Planificado);
        ((TextBox)detalleDeMedicion.FindControl("txtEjecutado")).Text = string.Format(_medicion.Ejecutado.ToString().IndexOf('.') > 0 ? "{0:n2}" : "{0:n0}", _medicion.Ejecutado);
        ((TextBox)detalleDeMedicion.FindControl("txtAnalisisDeDatos")).Text = _medicion.AnalisisDeDatos;
        ((TextBox)detalleDeMedicion.FindControl("txtObservaciones")).Text = _medicion.Observacion;
        ((TextBox)detalleDeMedicion.FindControl("txtAccionParaSeguimiento")).Text = _medicion.AccionesParaSeguimiento;

        ((TextBox)detalleDeMedicion.FindControl("txtAnalisisDeDatos")).ReadOnly = true;
        ((TextBox)detalleDeMedicion.FindControl("txtObservaciones")).ReadOnly = true;
        ((TextBox)detalleDeMedicion.FindControl("txtAccionParaSeguimiento")).ReadOnly = true;
    }

    private void CargarDatosEnLaGrafica(int pAno, int pIndicador)
    {
        List<sgcMedicion> _mediciones = new List<sgcMedicion>();
        if (pIndicador == 24 || pIndicador == 25)
        {
            _mediciones = MetodosMedicion.BuscarPorIdIndicador(pIndicador, conZupla)
                .OrderBy(med => med.Periodo.Split('-').ElementAt(1))
                //.ThenBy(med => med.Periodo.Split('-').ElementAt(0))
                .ToList();
        } 
        else
        {
            _mediciones = MetodosMedicion.BuscarPorAnoIndicador(pAno, pIndicador, conZupla);
        }

        if (_mediciones.Count <= 0)
            return;

        //sgcIndicadorParametro _parametro = MetodosIndicadorParametro.BuscarPorIdIndicador(pIndicador, conZupla)
        //    .Where(par => par.FechaDeVigencia.Year == pAno).First();

        decimal? _limiteInferior = null;
        decimal? _limiteSuperior = null;

        try
        {
            foreach (sgcMedicion _medicion in _mediciones)
            {
                var xParaMeta = string.Format("{0}", (Mes)int.Parse(_medicion.Periodo.Split('-').ElementAt(0)));
                var yParaMeta = _medicion.Meta.Replace("Ʃ%peso ponderado ≥", "").Replace("%", "").Replace(">=", "").Replace("<=", "").Replace("≥", "").Replace("≤", "").Replace("=", "").Replace(',', '.');
                var x2 = _medicion.Meta.Replace("%", "").Replace(">=", "");
                decimal y1 = 0;
                decimal y2 = 0;

                if (pIndicador == 24 || pIndicador == 25)
                    xParaMeta = string.Format("{0}-{1}", (Mes)int.Parse(_medicion.Periodo.Split('-').ElementAt(0)), _medicion.Periodo.Split('-').ElementAt(1).Substring(2, 2));

                if (_medicion.Resultado.HasValue)
                {
                    if (_medicion.Meta.Contains("VC"))
                    {
                        //_medicion.Meta = "15";
                        y1 = Math.Min(decimal.Parse(yParaMeta.Replace('.', ',').Split('V').ElementAt(0)), _limiteInferior.HasValue ? Math.Min(_medicion.Resultado.Value, _limiteInferior.Value) : _medicion.Resultado.Value);
                        y2 = Math.Max(decimal.Parse(yParaMeta.Replace('.', ',').Split('V').ElementAt(0)), _limiteSuperior.HasValue ? Math.Max(_medicion.Resultado.Value, _limiteSuperior.Value) : _medicion.Resultado.Value);
                    }
                    else if (!yParaMeta.Contains("N/A"))
                    {
                        y1 = Math.Min(decimal.Parse(yParaMeta.Replace('.', ',')), _limiteInferior.HasValue ? Math.Min(_medicion.Resultado.Value, _limiteInferior.Value) : _medicion.Resultado.Value);
                        y2 = Math.Max(decimal.Parse(yParaMeta.Replace('.', ',')), _limiteSuperior.HasValue ? Math.Max(_medicion.Resultado.Value, _limiteSuperior.Value) : _medicion.Resultado.Value);
                    }
                    else
                    {
                        y1 = _limiteInferior.HasValue ? Math.Min(_medicion.Resultado.Value, _limiteInferior.Value) : _medicion.Resultado.Value;
                        y2 = _limiteSuperior.HasValue ? Math.Max(_medicion.Resultado.Value, _limiteSuperior.Value) : _medicion.Resultado.Value;
                    }

                }

                _limiteInferior = _medicion.Resultado.HasValue && (!_limiteInferior.HasValue || _limiteInferior >= _medicion.Resultado) ? _medicion.Resultado : _limiteInferior;
                _limiteSuperior = !_limiteSuperior.HasValue || _limiteSuperior <= y2 ? y2 : _limiteSuperior;

                if (yParaMeta == "N/A")
                    graAnalisisDeIndicador.Series[0].LegendText = yParaMeta;
                else if (yParaMeta.Contains("VC"))
                {
                    graAnalisisDeIndicador.Series[0].Points.AddXY(xParaMeta, yParaMeta.Split('V').ElementAt(0));
                    graAnalisisDeIndicador.Series[0].LegendText = "Limites";
                    graAnalisisDeIndicador.Series[0].Color = Color.Red;

                    graAnalisisDeIndicador.Series[2].Points.AddXY(xParaMeta, yParaMeta.Split('C').ElementAt(1));
                    //graAnalisisDeIndicador.Series[2].IsVisibleInLegend = true;
                    graAnalisisDeIndicador.Series[2].Color = Color.Red;
                }
                else if (yParaMeta.Contains("+ o -"))
                {
                    graAnalisisDeIndicador.Series[0].Points.AddXY(xParaMeta, ((-1) * decimal.Parse(yParaMeta.Replace("+ o -", "").Replace('.', ','))));
                    graAnalisisDeIndicador.Series[0].LegendText = "Limites";
                    graAnalisisDeIndicador.Series[0].Color = Color.Red;

                    graAnalisisDeIndicador.Series[2].Points.AddXY(xParaMeta, decimal.Parse(yParaMeta.Replace("+ o -", "").Replace('.', ',')));
                    //graAnalisisDeIndicador.Series[2].IsVisibleInLegend = true;
                    graAnalisisDeIndicador.Series[2].Color = Color.Red;
                }
                else
                {
                    graAnalisisDeIndicador.Series[0].Points.AddXY(xParaMeta, yParaMeta);
                    graAnalisisDeIndicador.Series[0].MarkerSize = 15;
                    graAnalisisDeIndicador.Series[0].BorderWidth = 5;

                    //if (_limiteInferior != 0 && _limiteSuperior != 0)
                    //{
                    //    graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum = Math.Ceiling(double.Parse(_limiteInferior.ToString()) * 0.8);
                    //    graAnalisisDeIndicador.ChartAreas[0].AxisY.Maximum = Math.Ceiling(double.Parse(_limiteSuperior.ToString()) * 1.2);
                    //}
                }

                if (_limiteInferior != 0 && _limiteSuperior != 0)
                {
                    //graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum = Math.Ceiling(double.Parse(_limiteInferior.ToString()) * 0.8);
                    //graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum = Math.Round(_limiteInferior < 0 ? (double)_limiteInferior / (double)0.8 : (double)_limiteInferior * (double)0.8, 0);
                    //graAnalisisDeIndicador.ChartAreas[0].AxisY.Maximum = Math.Ceiling(double.Parse(_limiteSuperior.ToString()) * 1.2);
                }

                if (_medicion.Resultado.HasValue)
                {
                    DataPoint _punto = new DataPoint();
                    //_punto.SetValueXY(_medicion.Meta.Replace("%", "").Replace(">=", ""), _medicion.Resultado);
                    _punto.SetValueXY(xParaMeta, _medicion.Resultado);
                    _punto.PostBackValue = string.Format("{0}", _medicion.Periodo, _medicion.Resultado);

                    graAnalisisDeIndicador.Series[1].Points.Add(_punto);
                }
            }

            graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum = Math.Round(_limiteInferior < 0 ?
                                                                            (double)_limiteInferior / (double)0.8 :
                                                                            (double)_limiteInferior * (double)0.8, 0);
            graAnalisisDeIndicador.ChartAreas[0].AxisY.Maximum = Math.Ceiling(double.Parse(_limiteSuperior.ToString()) * 1.2);
        }
        catch (Exception ex)
        {

        }

        if (graAnalisisDeIndicador.ChartAreas[0].AxisY.Maximum == 0)
            graAnalisisDeIndicador.ChartAreas[0].AxisY.Maximum = 5;
        if (graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum == 0)
            graAnalisisDeIndicador.ChartAreas[0].AxisY.Minimum = -5;
    }
}