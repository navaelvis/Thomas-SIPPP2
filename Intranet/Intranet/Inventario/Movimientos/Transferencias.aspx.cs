using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Movimientos_Transferencias : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Transferencias entre almacenes" });
        if (User.Identity.IsAuthenticated)
        {
            //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            //if (_usuario != null && _usuario.ComProveedor.Substring(0, 1) == "1")
            //{
            //    ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
            //    ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            //}
            //else
            //{
            //    Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            //}
        }
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

            drpAlmacenOrigen.DataSource = _almacenes;
            drpAlmacenOrigen.DataTextField = "codigoAlmacen";
            drpAlmacenOrigen.DataValueField = "id";
            drpAlmacenOrigen.DataBind();
            drpAlmacenOrigen.Items.Insert(0, new ListItem { Text = "", Value = "0" });

            drpAlmacenDestino.DataSource = _almacenes;
            drpAlmacenDestino.DataTextField = "codigoAlmacen";
            drpAlmacenDestino.DataValueField = "id";
            drpAlmacenDestino.DataBind();
            drpAlmacenDestino.Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
    }

    protected void drpAlmacenOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void drpAlmacenDestino_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}