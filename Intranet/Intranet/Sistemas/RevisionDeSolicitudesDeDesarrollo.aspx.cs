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

public partial class Sistemas_RevisionDeSolicitudesDeDesarrollo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    private List<sisSolicitud> _solicitudes = new List<sisSolicitud>();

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

        _solicitudes = MetodosSolicitud.ObtenerTodos(conZupla);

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

        CargarSolicitudesAlDt(_solicitudes);

        if (!Page.IsPostBack)
        {
            drpFiltroDeSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla);
            drpFiltroDeSolicitante.DataTextField = "nombre";
            drpFiltroDeSolicitante.DataValueField = "userName";
            drpFiltroDeSolicitante.DataBind();
            drpFiltroDeSolicitante.Items.Insert(0, "Todos");

            EnlazarSolicitudesAlGridView(_dt);
        }
    }

    private void CargarSolicitudesAlDt(List<sisSolicitud> pSolicitudes)
    {
        if (drpFiltroDeSolicitante.SelectedIndex >= 0)
            pSolicitudes = pSolicitudes.Where(sol => sol.Solicitante == drpFiltroDeSolicitante.SelectedItem.Text).ToList();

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

    private void EnlazarSolicitudesAlGridView(DataTable pDt)
    {
        grvSolicitudes.DataSource = pDt;
        grvSolicitudes.DataBind();

        grvSolicitudes.SelectedIndex = -1;
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        foreach (DataRow _solicitud in _dt.Rows)
        {
            if(_solicitud["id"].ToString() == ((LinkButton)sender).ToolTip)
            {
                txtTitulo.Text = _solicitud["titulo"].ToString();
                txtDescripcion.Text = _solicitud["descripcion"].ToString();
                txtFechaInicio.Text = _solicitud["fechaInicio"].ToString();
                txtFechaFin.Text = _solicitud["fechaFin"].ToString();
                txtObservacion.Text = _solicitud["observacion"].ToString();
                drpCambiarEstadoDeSolicitud.SelectedIndex = drpCambiarEstadoDeSolicitud.Items.IndexOf(drpCambiarEstadoDeSolicitud.Items.FindByValue(_solicitud["estado"].ToString()));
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

    protected void drpFiltroDeSolicitante_SelectedIndexChanged(object sender, EventArgs e)
    {
        FiltrarSolicitudes(drpFiltroDeSolicitante.SelectedItem.Text, drpFiltroDeEstado.SelectedItem.Text);
    }

    protected void drpFiltroDeEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        FiltrarSolicitudes(drpFiltroDeSolicitante.SelectedItem.Text, drpFiltroDeEstado.SelectedItem.Text);
    }

    private void FiltrarSolicitudes(string pSolicitante, string pEstado)
    {
        DataTable _dtTemp = new DataTable();
        _dtTemp.Columns.AddRange(new DataColumn[]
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

        foreach (DataRow _solicitud in _dt.Rows)
        {
            if (pSolicitante != "Todos" && _solicitud["solicitante"].ToString() != pSolicitante)
                continue;
            if (pEstado != "Todos" && _solicitud["estado"].ToString() != pEstado)
                continue;
            _dtTemp.Rows.Add(
                _solicitud[0],
                _solicitud[1],
                _solicitud[2],
                _solicitud[3],
                _solicitud[4],
                _solicitud[5],
                _solicitud[6],
                _solicitud[7],
                _solicitud[8]
                );
        }

        if (_dtTemp.Rows.Count == 0)
            _dtTemp.Rows.Add("");

        EnlazarSolicitudesAlGridView(_dtTemp);
    }

    private bool ValidarElFormulario()
    {
        return grvSolicitudes.SelectedIndex >= 0;
    }

    protected void LimpiarControles()
    {
        txtTitulo.Text = "";
        txtDescripcion.Text = "";
        txtFechaInicio.Text = "";
        txtFechaFin.Text = "";
        txtObservacion.Text = "";
        drpCambiarEstadoDeSolicitud.SelectedIndex = -1;

        lblInfo.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (!ValidarElFormulario())
            return;

        sisSolicitud _solicitud = MetodosSolicitud.Buscar(int.Parse(((LinkButton)grvSolicitudes.SelectedRow.Cells[0].Controls[1]).ToolTip), conZupla);
        _solicitud.FechaInicio = txtFechaInicio.Text != "" ? DateTime.Parse(txtFechaInicio.Text) : (DateTime?)null;
        _solicitud.FechaFin = txtFechaFin.Text != "" ? DateTime.Parse(txtFechaFin.Text) : (DateTime?)null;
        _solicitud.Observacion = txtObservacion.Text;
        _solicitud.Estado = drpCambiarEstadoDeSolicitud.SelectedValue;
        _solicitud.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

        ServiciosSisSolicitud.CrearActulizarSolicitud(_solicitud);

        LimpiarControles();

        CargarSolicitudesAlDt(MetodosSolicitud.ObtenerTodos(conZupla));
        EnlazarSolicitudesAlGridView(_dt);

        lblInfo.Text = "Registro actualziado con éxito.";
    }
}