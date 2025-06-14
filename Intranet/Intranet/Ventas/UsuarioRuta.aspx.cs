using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_UsuarioRuta : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asignar usuario a rutas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.VenUsuarioRuta.Substring(0, 1) == "1")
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
            lstUsuarios.DataSource = MetodosUsuario.ObtenerTodos(conZupla);
            lstUsuarios.DataTextField = "nombre";
            lstUsuarios.DataValueField = "username";
            lstUsuarios.DataBind();

            lstRutas.DataSource = MetodosRuta.ObtenerTodos(conZupla);
            lstRutas.DataTextField = "CodigoRuta";
            lstRutas.DataValueField = "CodigoRuta";
            lstRutas.DataBind();
        }
    }

    protected void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        lstRutas.SelectedIndex = -1;

        if (lstUsuarios.SelectedIndex >= 0)
        {
            List<venUsuarioRuta> _usurioRutas = MetodosUsuarioRuta.BuscarPorUsuario(lstUsuarios.SelectedValue, conZupla);

            foreach (ListItem _item in lstRutas.Items)
            {
                if (_usurioRutas.Any(usu => usu.CodigoRuta.Contains(_item.Value)))
                    _item.Selected = true;
            }
        }
    }

    protected void btnGuardarAsignacion_Click(object sender, EventArgs e)
    {
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.ProCausaParada.Substring(1, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}
    }

    protected void lstRutas_SelectedIndexChanged(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.VenUsuarioRuta.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }


        if (lstUsuarios.SelectedIndex >= 0)
        {
            try
            {
                MetodosUsuarioRuta.BorrarPorUserName(lstUsuarios.SelectedValue, conZupla);
                foreach (ListItem _item in lstRutas.Items)
                {
                    if (_item.Selected)
                        MetodosUsuarioRuta.Insertar(new venUsuarioRuta { UserName = lstUsuarios.SelectedValue, CodigoRuta = _item.Value, Usuario = User.Identity.Name.Split('\\').ElementAt(1) }, conZupla);
                }
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}