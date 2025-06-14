using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_InventarioFisico_IniciarTomaDeInventarioFisico : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Iniciar proceso de toma física de inventario" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoMovimiento.Substring(0, 1) == "1")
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
            if (MetodosTeorico.BorrarTodosLosRegistros(conZupla))
            {
                List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);

                foreach (invExistencia _existencia in _existencias.OrderBy(exi => exi.Ubicacion))
                {
                    MetodosTeorico.Insertar(new invTeorico
                    {
                        IdProductoTeorico = _existencia.IdProducto,
                        CodigoDeUbicacionTeorico = _existencia.Ubicacion,
                        CantidadTeorico = _existencia.Cantidad,
                        CantidadFisico = 0,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    }, conZupla, false);
                }

                lblInfo.Text = "Listo. Puede continuar con el proceso.";
                lblInfo.ForeColor = Color.Green;
            }
            else
            {
                lblInfo.Text = "Hubo un error en proceso.";
                lblInfo.ForeColor = Color.Red;
            }
        }
    }
}