using Aplicacion.RRHH;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Reportes_ResultadoDeEvaluaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resultado de evaluaciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHReporte.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!IsPostBack)
        {
            drpPeriodo.DataSource = MetodosPeriodo.ObtenerTodos(conZupla).OrderByDescending(per => per.Id);
            drpPeriodo.DataValueField = "id";
            drpPeriodo.DataTextField = "codigoDePeriodo";
            drpPeriodo.DataBind();
            drpPeriodo.Items.Insert(0, "Seleccione...");

            //drpDepartamento.DataSource = MetodosTrabajador.ObtenerTodos(conZupla).Select(tra => new { Departamento = tra.Departamento }).Distinct();
            //drpDepartamento.DataValueField = "departamento";
            //drpDepartamento.DataTextField = "departamento";
            drpDepartamento.DataSource = MetodosDepartamento.ObtenerTodos(conZupla).OrderBy(dep => dep.Nombre);
            drpDepartamento.DataValueField = "nombre";
            drpDepartamento.DataTextField = "nombre";
            drpDepartamento.DataBind();
            drpDepartamento.Items.Insert(0, "Seleccione...");

            drpCargo.DataSource = MetodosCargo.ObtenerTodos(conZupla).OrderBy(car => car.CodigoDeCargo);
            drpCargo.DataValueField = "id";
            drpCargo.DataTextField = "CodigoDeCargo";
            drpCargo.DataBind();
            drpCargo.Items.Insert(0, "Seleccione...");

            drpEvaluador.DataSource = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Evaluador).OrderBy(tra => tra.Nombre);
            drpEvaluador.DataValueField = "id";
            drpEvaluador.DataTextField = "nombre";
            drpEvaluador.DataBind();
            drpEvaluador.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        rrhhPeriodo _periodo = MetodosPeriodo.Buscar(int.Parse(drpPeriodo.SelectedValue), conZupla);
        lblDesde.Text = _periodo.Desde;
        lblHasta.Text = _periodo.Hasta;

        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
        List<rrhhEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorPeriodoDepartamento(int.Parse(drpPeriodo.SelectedValue), drpDepartamento.SelectedValue, conZupla);
        List<rrhhRangoDeEvaluacion> _rangos = MetodosRangoDeEvaluacion.ObtenerTodos(conZupla);

        List<Tuple<string, string, decimal, string>> _resultado = new List<Tuple<string, string, decimal, string>>();
        _evaluaciones.ForEach(eva =>
            {
                string _nombre = _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Nombre;
                string _cargo = _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Cargo;
                decimal _evaluacion = ServicioRRHHEvaluacion.CalcularEvaluacion(MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(eva.Id, conZupla));
                
                string _rango = _rangos.Where(ran => Math.Floor(_evaluacion) >= ran.LimiteInferior && Math.Floor(_evaluacion) <= ran.LimiteSuperior).First().CodigoDeRango;
                _resultado.Add(new Tuple<string,string,decimal,string>(_nombre, _cargo, _evaluacion, _rango));
            }
        );
        //_evaluaciones.Select(eva => new Tuple<string, string, decimal, string>(
        //    _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Nombre,
        //    _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Cargo,
        //    ServicioRRHHEvaluacion.CalcularEvaluacion(MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(eva.Id, conZupla)),
        //    _rangos.Where(ran => ran.LimiteInferior < ServicioRRHHEvaluacion.CalcularEvaluacion(MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(eva.Id, conZupla)) &&
        //                         ServicioRRHHEvaluacion.CalcularEvaluacion(MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(eva.Id, conZupla)) <= ran.LimiteSuperior).First().CodigoDeRango
        //)).ToList();

        grvResultado.DataSource = _resultado.OrderByDescending(res => res.Item3).Select(res => new { nombre = res.Item1, cargo = res.Item2, puntuacion = string.Format("{0:n2}", Math.Round(res.Item3, 2)), rango = res.Item4 }).ToList();
        grvResultado.DataBind();

        tblResultado.Visible = true;
    }

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDepartamento.SelectedIndex > 0)
            drpDepartamento.BackColor = Color.White;
        else
            drpDepartamento.BackColor = Color.Orange;
    }

    protected void drpPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPeriodo.SelectedIndex > 0)
            drpPeriodo.BackColor = Color.White;
        else
            drpPeriodo.BackColor = Color.Orange;
    }
}