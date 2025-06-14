using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Plantas_Roles : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de roles" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProRoles.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            // carga los roles y plantas en cache
            List<proRol> _roles = MetodosRol.ObtenerTodos(conZupla);
            Session.Add("roles", _roles);
            List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
            Session.Add("plantas", _plantas);

            grvRoles.DataSource = _roles;
            grvRoles.DataBind();

            DataTable dt = conZupla.ObtenerTrabajadores();
            DataView dv = new DataView(dt);
            dv.Sort = "nombre asc";
            grvTrabajadores.DataSource = dv;
            grvTrabajadores.DataBind();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proRol _rol = MetodosRol.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtNombre.Text = _rol.Nombre;
        txtDescripcion.Text = _rol.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvRoles.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvRoles.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ProRoles.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombre.Text != "")
        {
            try
            {
                proRol _rol = new proRol
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_rol.Id == 0)
                {
                    if (MetodosRol.Insertar(_rol, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosRol.Actualizar(_rol, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proRol> _roles = MetodosRol.ObtenerTodos(conZupla);
                Session.Add("roles", _roles);

                grvRoles.DataSource = _roles;
                grvRoles.DataBind();

                DataTable dt = conZupla.ObtenerTrabajadores();
                DataView dv = new DataView(dt);
                dv.Sort = "nombre asc";
                grvTrabajadores.DataSource = dv;
                grvTrabajadores.DataBind();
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
        if (_usuario != null && _usuario.ProRoles.Substring(2, 1) != "1")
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
                if (MetodosRol.Borrar(Int32.Parse(lblId.Text), conZupla))
                {
                    lblError.Text = "Registro eliminado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                }

                List<proRol> _roles = MetodosRol.ObtenerTodos(conZupla);
                grvRoles.DataSource = _roles;
                grvRoles.DataBind();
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
        txtNombre.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }

    protected void grvTrabajadores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex >= 0)
        {
            List<proRol> _roles = (List<proRol>)Session["roles"];
            //BulletedList lstRoles = (BulletedList)e.Row.Cells[2].Controls[7];
            //foreach (proRol rol in _roles)
            //    lstRoles.Items.Add(new ListItem(rol.Nombre, rol.Id.ToString()));
            Label lbl = (Label)(e.Row.Cells[2].Controls[1]);
            DropDownList drp = (DropDownList)(e.Row.Cells[2].Controls[3]);
            drp.DataSource = _roles;
            drp.DataTextField = "nombre";
            drp.DataValueField = "id";
            drp.DataBind();
            drp.Items.Insert(0, new ListItem("Seleccione..."));
            if (lbl.Text != "")
                drp.SelectedIndex = drp.Items.IndexOf(drp.Items.FindByValue(lbl.Text));

            List<proPlanta> _plantas = (List<proPlanta>)Session["plantas"];
            Label lblIdPlanta = (Label)(e.Row.Cells[3].Controls[1]);
            DropDownList drpPlanta = (DropDownList)(e.Row.Cells[3].Controls[3]);
            drpPlanta.DataSource = _plantas;
            drpPlanta.DataTextField = "nombre";
            drpPlanta.DataValueField = "id";
            drpPlanta.DataBind();
            drpPlanta.Items.Insert(0, new ListItem("Seleccione..."));
            if (lblIdPlanta.Text != "")
                drpPlanta.SelectedIndex = drpPlanta.Items.IndexOf(drpPlanta.Items.FindByValue(lblIdPlanta.Text));
        }
    }

    protected void btnGuardarAsignacion_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow fila in grvTrabajadores.Rows)
        {
            //// actualiza el rol
            DropDownList drp = (DropDownList)(fila.Cells[2].Controls[3]);
            if (drp.SelectedIndex > 0)
            {
                MetodosRol.AsignarRol(Int32.Parse(((Label)(fila.Cells[0].Controls[1])).Text), Int32.Parse(drp.SelectedValue), conZupla);
            }

            //// actualiza el id de la planta
            DropDownList drpPlanta = (DropDownList)(fila.Cells[3].Controls[3]);
            if (drpPlanta.SelectedIndex > 0)
            {
                MetodosTrabajador.AsignarPlanta(Int32.Parse(((Label)(fila.Cells[0].Controls[1])).Text), Int32.Parse(drpPlanta.SelectedValue), conZupla);
            }
        }
    }

    //protected void lstRoles_Click(object sender, BulletedListEventArgs e)
    //{
    //    ((Label)(((Control)sender).Parent.Controls[1])).Text = ((BulletedList)sender).Items[e.Index].Value;
    //    ((TextBox)(((Control)sender).Parent.Controls[3])).Text = ((BulletedList)sender).Items[e.Index].Text;
    //}
}