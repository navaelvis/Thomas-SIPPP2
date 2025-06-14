using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Indicadores_Medicion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registrar medición" });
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
        else if (Environment.MachineName == "ELVISNAVA")
        {
            //Response.Redirect("~/Login.aspx");
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 2;

            drpProcesos.DataSource = MetodosProceso.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProceso);
            drpProcesos.DataTextField = "codigoProceso";
            drpProcesos.DataValueField = "id";
            drpProcesos.DataBind();
            drpProcesos.Items.Insert(0, "Seleccione...");

            drpIndicadores.Items.Insert(0, "Seleccione el proceso...");
        }
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarControles();
        CargarDatos();
    }

    protected void drpProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarControles();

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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcIndicador.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (!FormularioEsValido())
        {
            lblInfo.Text = "Revise los datos y vuelva a intentar.";
            lblInfo.ForeColor = System.Drawing.Color.Orange;
            return;
        }

        

        if(txtResultadoDeMedicion.ToolTip == "")
        {
            sgcMedicion _medicion = new sgcMedicion();
            _medicion.IdIndicador = int.Parse(drpIndicadores.SelectedValue);
            _medicion.Meta = MetodosIndicadorParametro.BuscarPorIdIndicador(int.Parse(drpIndicadores.SelectedValue), conZupla)
                .Where(indPar => indPar.FechaDeVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1)).OrderByDescending(indPar => indPar.FechaDeVigencia).First().ValorDeControl;
            _medicion.Periodo = (drpMes.SelectedIndex + 1).ToString().PadLeft(2, '0') + "-" + txtAno.Text;
            _medicion.Resultado = txtResultadoDeMedicion.Text != "" ? decimal.Parse(txtResultadoDeMedicion.Text) : (decimal?)null;
            _medicion.AnalisisDeDatos = txtAnalisisDeDatos.Text;
            _medicion.Observacion = txtObservaciones.Text;
            _medicion.AccionesParaSeguimiento = txtAccionParaSeguimiento.Text;
            _medicion.Planificado = txtPlanificado.Text != "" ? decimal.Parse(txtPlanificado.Text) : (decimal?)null;
            _medicion.Ejecutado = txtEjecutado.Text != "" ? decimal.Parse(txtEjecutado.Text) : (decimal?)null;
            _medicion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

            if (MetodosMedicion.Insertar(_medicion, conZupla))
            {
                lblInfo.Text = "Registro ingresado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
        }
        else
        {
            sgcMedicion _medicion = MetodosMedicion.Buscar(int.Parse(txtResultadoDeMedicion.ToolTip), conZupla);

            _medicion.Meta = MetodosIndicadorParametro.BuscarPorIdIndicador(int.Parse(drpIndicadores.SelectedValue), conZupla)
                .Where(indPar => indPar.FechaDeVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1)).OrderByDescending(indPar => indPar.FechaDeVigencia).First().ValorDeControl;
            _medicion.Resultado = txtResultadoDeMedicion.Text != "" ? decimal.Parse(txtResultadoDeMedicion.Text) : (decimal?)null;
            _medicion.AnalisisDeDatos = txtAnalisisDeDatos.Text;
            _medicion.Observacion = txtObservaciones.Text;
            _medicion.AccionesParaSeguimiento = txtAccionParaSeguimiento.Text;
            _medicion.Planificado = txtPlanificado.Text != "" ? decimal.Parse(txtPlanificado.Text) : (decimal?)null;
            _medicion.Ejecutado = txtEjecutado.Text != "" ? decimal.Parse(txtEjecutado.Text) : (decimal?)null;
            _medicion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

            if (MetodosMedicion.Actualizar(_medicion, conZupla))
            {
                lblInfo.Text = "Registro actualizado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
        }
    }

    private bool FormularioEsValido()
    {
        //decimal _resultado = 0;
        //return drpProcesos.SelectedIndex > 0 &&
        //    drpIndicadores.SelectedIndex > 0 &&
        //    decimal.TryParse(txtResultadoDeMedicion.Text, out _resultado);

        return drpProcesos.SelectedIndex > 0 &&
            drpIndicadores.SelectedIndex > 0;
    }

    protected void txtAno_TextChanged(object sender, EventArgs e)
    {
        LimpiarControles();
        CargarDatos();
    }

    private void CargarDatos()
    {
        if (drpIndicadores.SelectedIndex < 1)
        {
            return;
        }

        sgcIndicador _indicador = MetodosIndicador.Buscar(int.Parse(drpIndicadores.SelectedValue), conZupla);
        List<sgcIndicadorParametro> _indicadorParametros = MetodosIndicadorParametro.BuscarPorIdIndicador(_indicador.Id, conZupla);
        txtMeta.Text = _indicadorParametros.Where(indPar => indPar.FechaDeVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1)).OrderByDescending(indPar => indPar.FechaDeVigencia).First().ValorDeControl;

        sgcMedicion _medicion = MetodosMedicion.BuscarPorPeriodoIndicador(
            (drpMes.SelectedIndex + 1).ToString().PadLeft(2, '0') + "-" + txtAno.Text,
            int.Parse(drpIndicadores.SelectedValue), conZupla);
        if (_medicion != null)
        {
            txtResultadoDeMedicion.Text = _medicion.Resultado.ToString();
            txtResultadoDeMedicion.ToolTip = _medicion.Id.ToString();
            txtAnalisisDeDatos.Text = _medicion.AnalisisDeDatos;
            txtObservaciones.Text = _medicion.Observacion;
            txtAccionParaSeguimiento.Text = _medicion.AccionesParaSeguimiento;
            txtPlanificado.Text = _medicion.Planificado.ToString();
            txtEjecutado.Text = _medicion.Ejecutado.ToString();

        }
    }

    protected void drpIndicadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarControles();

        CargarDatos();        
    }

    private void LimpiarControles()
    {
        lblInfo.Text = "";
        txtMeta.Text = txtResultadoDeMedicion.Text = txtResultadoDeMedicion.ToolTip =
            txtAnalisisDeDatos.Text = txtResultadoDeMedicion.Text = txtObservaciones.Text =
            txtAccionParaSeguimiento.Text = txtPlanificado.Text = txtEjecutado.Text = "";
    }
}