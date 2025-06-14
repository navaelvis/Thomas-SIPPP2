using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Plantas_Turnos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de turnos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProTurno.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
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

        List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
        grvTurnos.DataSource = _turnos;
        grvTurnos.DataBind();

        if (!Page.IsPostBack)
        {
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proTurno _turno = MetodosTurno.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigo.Text = _turno.CodigoTurno;
        txtDescripcion.Text = _turno.Descripcion;
        txtHoraEntrada.Text = _turno.HoraEntrada.ToString(@"hh\:mm");
        txtHoraSalida.Text = _turno.HoraSalida.ToString(@"hh\:mm");
        txtHoras.Text = _turno.Horas.HasValue ? _turno.Horas.Value.ToString() : "";

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTurnos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTurnos.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProTurno.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigo.Text != "")
        {
            try
            {
                proTurno _turno = new proTurno
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTurno = txtCodigo.Text,
                    Descripcion = txtDescripcion.Text,
                    HoraEntrada = txtHoraEntrada.Text != "" ? TimeSpan.Parse(txtHoraEntrada.Text) : new TimeSpan(),
                    HoraSalida = txtHoraSalida.Text != "" ? TimeSpan.Parse(txtHoraSalida.Text) : new TimeSpan(),
                    Horas = txtHoras.Text != "" ? Int32.Parse(txtHoras.Text) : (int?)null
                };
                if (_turno.Id == 0)
                {
                    if (MetodosTurno.Insertar(_turno, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTurno.Actualizar(_turno, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
                grvTurnos.DataSource = _turnos;
                grvTurnos.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProTurno.Substring(2, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblError.Text = "Seleccione un registro para eliminar.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosProduccion.BuscarPorTurno(Int32.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosTurno.Borrar(Int32.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
                    grvTurnos.DataSource = _turnos;
                    grvTurnos.DataBind();
                }
                else
                {
                    lblError.Text = Recursos.ImposibleEliminar;
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigo.Text = "";
        txtDescripcion.Text = "";
        txtHoraEntrada.Text = "";
        txtHoraSalida.Text = "";
        txtHoras.Text = "";

        lblError.Text = "";
    }
}