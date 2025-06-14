using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Reportes_SugerenciasDeFormacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    string _columnaParaOrdenarResultados = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Sugerencias de formación" });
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

    protected void drpPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPeriodo.SelectedIndex > 0)
            drpPeriodo.BackColor = Color.White;
        else
            drpPeriodo.BackColor = Color.Orange;
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        rrhhPeriodo _periodo = MetodosPeriodo.Buscar(int.Parse(drpPeriodo.SelectedValue), conZupla);
        lblDesde.Text = _periodo.Desde;
        lblHasta.Text = _periodo.Hasta;

        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
        List<rrhhEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorPeriodo(int.Parse(drpPeriodo.SelectedValue), conZupla);
        IEnumerable<rrhhEvaluacion> _evaluacionesFiltradas = _evaluaciones;

        if (drpDepartamento.SelectedIndex > 0)
            _evaluacionesFiltradas = _evaluacionesFiltradas.Where(eva => eva.Departamento == drpDepartamento.SelectedItem.Text);
        if(drpEvaluador.SelectedIndex > 0)
            _evaluacionesFiltradas = _evaluacionesFiltradas.Where(eva => eva.IdEvaluador.ToString() == drpEvaluador.SelectedItem.Value);
        if(drpCargo.SelectedIndex > 0)
            _evaluacionesFiltradas = _evaluacionesFiltradas.Where(eva => eva.Cargo == drpCargo.SelectedItem.Text);

        switch (_columnaParaOrdenarResultados)
        {
            case "":
                break;
            case "formacion":
                _evaluacionesFiltradas = _evaluacionesFiltradas.OrderBy(eva => eva.Formacion);
                break;
            case "mejoramiento":
                _evaluacionesFiltradas = _evaluacionesFiltradas.OrderBy(eva => eva.Mejoramiento);
                break;
            case "desarrollo":
                _evaluacionesFiltradas = _evaluacionesFiltradas.OrderBy(eva => eva.Desarrollo);
                break;
        }

        List<rrhhRangoDeEvaluacion> _rangos = MetodosRangoDeEvaluacion.ObtenerTodos(conZupla);

        List<Tuple<string, string, string, string, string, string>> _resultado = new List<Tuple<string, string, string, string, string, string>>();
        _evaluacionesFiltradas.ToList().ForEach(eva =>
            {
                string _evaluador = _trabajadores.Where(tra => tra.id == eva.IdEvaluador).First().Nombre;
                string _evaluado = _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Nombre;
                string _cargo = _trabajadores.Where(tra => tra.id == eva.IdTrabajador).First().Cargo;
                string _formacion = eva.Formacion;
                string _mejoramiento = eva.Mejoramiento;
                string _desarrollo = eva.Desarrollo;

                _resultado.Add(new Tuple<string, string, string, string, string, string>(_evaluador, _evaluado, _cargo, _formacion, _mejoramiento, _desarrollo));
            }
        );

        grvResultado.DataSource =
            _resultado.Select(res => new { evaluador = res.Item1, evaluado = res.Item2, cargo = res.Item3, formacion = res.Item4, mejoramiento = res.Item5, desarrollo = res.Item6 });
        grvResultado.DataBind();

        tblResultado.Visible = true;
    }

    protected void grvResultado_Sorting(object sender, GridViewSortEventArgs e)
    {
        _columnaParaOrdenarResultados = e.SortExpression;
        btnGenerarReporte_Click(sender, new EventArgs());
    }
}