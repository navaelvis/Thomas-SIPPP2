using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Reportes_ResultadosDeFormaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resultado de formaciones" });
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
            drpFormaciones.DataSource = MetodosFormacion.ObtenerTodos(conZupla);
            drpFormaciones.DataValueField = "id";
            drpFormaciones.DataTextField = "descripcion";
            drpFormaciones.DataBind();
            drpFormaciones.Items.Insert(0, "Seleccione...");

            drpEmpresas.DataSource = MetodosEmpresa.ObtenerTodos(conZupla);
            drpEmpresas.DataValueField = "id";
            drpEmpresas.DataTextField = "codigoDeEmpresa";
            drpEmpresas.DataBind();
            drpEmpresas.Items.Insert(0, "Seleccione...");

            drpTutores.DataSource = MetodosTutor.ObtenerTodos(conZupla);
            drpTutores.DataValueField = "id";
            drpTutores.DataTextField = "nombreDeTutor";
            drpTutores.DataBind();
            drpTutores.Items.Insert(0, "Seleccione...");

            //drpParticipantes.DataSource = MetodosTrabajador.ObtenerTodos(conZupla);
            //drpParticipantes.DataTextField = "nombre";
            //drpParticipantes.DataValueField = "id";
            //drpParticipantes.DataBind();
            //drpParticipantes.Items.Insert(0, "Seleccione...");

        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        tblResultado.Visible = true;

        lblDesde.Text = txtDesde.Text;
        lblHasta.Text = txtHasta.Text;

        List<rrhhFormacion> _formaciones = MetodosFormacion.ObtenerTodos(conZupla);
        List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
        List<rrhhFormacionTrabajador> _participantes = MetodosFormacionTrabajador.ObtenerTodos(conZupla);
        List<rrhhFormacionCriterio> _criterios = MetodosFormacionCriterio.ObtenerTodos(conZupla);
        List<rrhhFormacionEvaluacion> _evaluaciones = MetodosFormacionEvaluacion.ObtenerTodos(conZupla);
        List<rrhhFormacionEscala> _escala = MetodosFormacionEscala.ObtenerTodos(conZupla);

        IEnumerable<rrhhFormacion> _formacionesFiltradas = _formaciones;
        if (txtDesde.Text != "" && txtHasta.Text != "")
            _formacionesFiltradas = _formacionesFiltradas.Where(fo => fo.FechaFin >= DateTime.Parse(txtDesde.Text) && fo.FechaFin <= DateTime.Parse(txtHasta.Text));
        if (drpFormaciones.SelectedIndex > 0)
            _formacionesFiltradas = _formacionesFiltradas.Where(fo => fo.Id.ToString() == drpFormaciones.SelectedValue);
        if (drpEmpresas.SelectedIndex > 0)
            _formacionesFiltradas = _formacionesFiltradas.Where(fo => fo.IdEmpresa.ToString() == drpEmpresas.SelectedValue);
        if(drpTutores.SelectedIndex > 0)
            _formacionesFiltradas = _formacionesFiltradas.Where(fo => fo.IdTutor.ToString() == drpTutores.SelectedValue);

        foreach (rrhhFormacionCriterio _criterio in _criterios)
        {
            if (_criterio.CodigoDeCriterio == "OM o PM")
                continue;

            TableCell _tcCriterio = new TableCell { Width = new Unit(25) };
            _tcCriterio.Controls.Add(
                new LiteralControl(
                    @"<div id = ""ctl00_ContentPlaceHolder1_divCriterios"" style = ""top: 250px; position: absolute;"">" +
                    @"<b title = """ + _criterio.Descripcion + @"""" +
                       @"style = ""border: 1px solid rgb(0, 0, 0); border-image: none; left: -75px; top: 185px; width: 170px; height: 27px; font-size: 13px; position: absolute; transform: rotate(270deg);"">" + _criterio.CodigoDeCriterio + "</b></div>"));

            trCriterios.Cells.Add(_tcCriterio);
        }

        bool _lineaSombreada = true;
        foreach (rrhhFormacion _formacion in _formacionesFiltradas)
        {
            TableRow _trFormacion = new TableRow { BackColor = _lineaSombreada ? Color.LightGray : Color.White };
            _trFormacion.Cells.Add(new TableCell { Text = _formacion.Descripcion });
            TableRow _trLinea = new TableRow { };
            _trLinea.Cells.Add(new TableCell { Text = "<hr />", ColumnSpan = 50 });

            List<rrhhFormacionTrabajador> _trabajadoresFormacion = _participantes.Where(par => par.IdFormacion == _formacion.Id).ToList();
            List<rrhhFormacionEvaluacion> _evaluacionesFormacion = _evaluaciones.Where(eva => _trabajadoresFormacion.Any(tra => tra.Id == eva.IdFormacionTrabajador)).ToList();

            foreach (rrhhFormacionCriterio _criterio in _criterios)
            {
                if (_criterio.CodigoDeCriterio == "OM o PM")
                    continue;

                TableCell _tcCriterio = new TableCell {
                    Text = _evaluacionesFormacion.Any(eva => eva.IdCriterio == _criterio.Id && eva.IdEscala.HasValue) ?
                    string.Format("{0}", _evaluacionesFormacion.Sum(eva => eva.IdCriterio == _criterio.Id && eva.IdEscala.HasValue ? eva.IdEscala.Value : 0) /
                        _evaluacionesFormacion.Count(eva => eva.IdCriterio == _criterio.Id && eva.IdEscala.HasValue)) : "",
                    HorizontalAlign = HorizontalAlign.Center,
                    Width = new Unit(25), BorderWidth = new Unit(1)
                };

                _trFormacion.Cells.Add(_tcCriterio);
            }

            tblResultado.Rows.AddRange(new TableRow[] { _trFormacion, _trLinea });
            _lineaSombreada = !_lineaSombreada;
        }
    }
}