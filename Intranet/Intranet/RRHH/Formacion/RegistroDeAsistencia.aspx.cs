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

public partial class RRHH_Formacion_RegistroDeAsistencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registrio de aistencia a Formaciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFormacion.Substring(0, 1) == "1")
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
            drpFormaciones.DataTextField = "descripcion";
            drpFormaciones.DataValueField = "id";
            drpFormaciones.DataBind();
            drpFormaciones.Items.Insert(0, "Selecciones...");
        }

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("participante"),
            new DataColumn("asistio")
        });
    }

    protected void drpFormaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpFormaciones.SelectedIndex > 0)
            CargarDatos();
    }

    private void CargarDatos()
    {
        rrhhFormacion _formacion = MetodosFormacion.Buscar(int.Parse(drpFormaciones.SelectedValue), conZupla);
        List<rrhhFormacionTrabajador> _participantes = MetodosFormacionTrabajador.BuscarPorIdFormacion(_formacion.Id, conZupla);
        List<rrhhTrabajador> _trabajaodres = MetodosTrabajador.ObtenerTodos(conZupla);

        foreach (rrhhFormacionTrabajador _participante in _participantes)
            _dt.Rows.Add(_participante.Id, _trabajaodres.First(tra => tra.id == _participante.IdTrabajador).Nombre, _participante.Asistio);

        grvParticipantes.DataSource = _dt;
        grvParticipantes.DataBind();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHFormacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        foreach (GridViewRow _participante in grvParticipantes.Rows)
        {
            if (_participante.RowType == DataControlRowType.DataRow)
                MetodosFormacionTrabajador.RegistrarAsistencia(int.Parse(((Label)_participante.Cells[0].Controls[1]).ToolTip), ((CheckBox)_participante.Cells[1].Controls[1]).Checked, conZupla);
        }

        lblInfo.Text = "Registro actualizado con éxito.";
        lblInfo.ForeColor = System.Drawing.Color.Green;

        if (drpFormaciones.SelectedIndex > 0)
            CargarDatos();
    }
}