using Aplicacion.Sistemas;
using Datos;
using Datos.General;
using Datos.Sistemas;
using Dominio.General;
using Dominio.Sistemas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Sistemas_Formularios_SilicitudDeDesarrollo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Sistemas";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Revisión de solicitudes de desarrollo de software" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SisRevisionDeSolicitud.Substring(0, 1) == "1")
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

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("titulo"),
            new DataColumn("descripcion"),
            new DataColumn("solicitante"),
            new DataColumn("fechaDeSolicitud"),
            new DataColumn("estado"),
            new DataColumn("fechaInicio"),
            new DataColumn("fechaFin"),
            new DataColumn("observacion")
        });

        CargarSolicitudesAlDt(MetodosSolicitud.ObtenerTodos(conZupla));

        if (!Page.IsPostBack)
        {
            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla);
            drpSolicitante.DataTextField = "nombre";
            drpSolicitante.DataValueField = "userName";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Seleccione...");
        }
    }

    private void CargarSolicitudesAlDt(List<sisSolicitud> pSolicitudes)
    {
        if (drpSolicitante.SelectedIndex >= 0)
            pSolicitudes = pSolicitudes.Where(sol => sol.Solicitante == drpSolicitante.SelectedItem.Text).ToList();

        _dt.Rows.Clear();

        foreach (sisSolicitud _solicitud in pSolicitudes)
        {
            _dt.Rows.Add(
                _solicitud.Id,
                _solicitud.Titulo,
                _solicitud.Descripcion,
                _solicitud.Solicitante,
                _solicitud.FechaDeSolicitud.ToShortDateString(),
                _solicitud.Estado,
                _solicitud.FechaInicio,
                _solicitud.FechaFin,
                _solicitud.Observacion
                );
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        foreach (DataRow _solicitud in _dt.Rows)
        {
            if (_solicitud["id"].ToString() == ((LinkButton)sender).ToolTip)
            {
                txtTitulo.Text = _solicitud["titulo"].ToString();
                txtDescripcion.Text = _solicitud["descripcion"].ToString();
                txtObservacion.Text = _solicitud["Observacion"].ToString();
            }
        }

        for (int _solicitud = 0; _solicitud < grvSolicitudes.Rows.Count; _solicitud++)
        {
            if (((LinkButton)grvSolicitudes.Rows[_solicitud].Cells[0].Controls[1]).ToolTip == ((LinkButton)sender).ToolTip)
            {
                grvSolicitudes.SelectedIndex = _solicitud;
                break;
            }
        }
    }

    protected void drpSolicitante_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<sisSolicitud> _solicitudes = MetodosSolicitud.BuscarPorSolicitante(drpSolicitante.SelectedItem.Text, conZupla);

        _dt.Rows.Clear();

        foreach (sisSolicitud _solicitud in _solicitudes)
        {
            _dt.Rows.Add(
                _solicitud.Id,
                _solicitud.Titulo,
                _solicitud.Descripcion,
                _solicitud.Solicitante,
                _solicitud.FechaDeSolicitud.ToShortDateString(),
                _solicitud.Estado,
                _solicitud.FechaInicio,
                _solicitud.FechaFin,
                _solicitud.Observacion
                );
        }

        if (_dt.Rows.Count == 0)
            _dt.Rows.Add("");

        grvSolicitudes.DataSource = _dt;
        grvSolicitudes.DataBind();

        grvSolicitudes.SelectedIndex = -1;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        sisSolicitud _solicitud = new sisSolicitud();
        if (grvSolicitudes.SelectedIndex >= 0)
            _solicitud = MetodosSolicitud.Buscar(int.Parse(((LinkButton)grvSolicitudes.SelectedRow.Cells[0].Controls[1]).ToolTip), conZupla);

        _solicitud.Titulo = txtTitulo.Text;
        _solicitud.Descripcion = txtDescripcion.Text;
        _solicitud.Observacion = txtObservacion.Text;
        _solicitud.Estado = "Solicitada";
        _solicitud.Solicitante = drpSolicitante.SelectedItem.Text;
        _solicitud.FechaDeSolicitud = DateTime.Parse(DateTime.Now.ToShortDateString());
        _solicitud.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

        ServiciosSisSolicitud.CrearActulizarSolicitud(_solicitud);

        LimpiarControles();

        CargarSolicitudesAlDt(MetodosSolicitud.ObtenerTodos(conZupla));

        grvSolicitudes.DataSource = _dt;
        grvSolicitudes.DataBind();

        grvSolicitudes.SelectedIndex = -1;

        lblInfo.Text = "Registro actualziado con éxito.";
    }

    private void LimpiarControles()
    {
        txtTitulo.Text = "";
        txtDescripcion.Text = "";
        txtObservacion.Text = "";

        lblInfo.Text = "";
    }
}