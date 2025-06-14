using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Articulos_ImportarArticulos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    
    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Importar artículos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvArticulo.Substring(0, 1) == "1")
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
            
        }
    }

    protected void btnProcesarSysman_Click(object sender, EventArgs e)
    {
        File.Copy("C:\\inetpub\\wwwroot\\Intranet\\App_Data\\SysMan_V7.smn",
            "C:\\inetpub\\wwwroot\\Intranet\\App_Data\\temp.smn", true);

        DataTable dt = new DataTable { };
        OleDbConnection conSysman = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\inetpub\\wwwroot\\Intranet\\App_Data\\temp.smn");
        OleDbDataAdapter da = new OleDbDataAdapter("select * from materiales", conSysman);

        int i = 0;
        da.Fill(dt);

        File.Delete("C:\\inetpub\\wwwroot\\Intranet\\App_Data\\temp.smn");

        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        //List<invUnidadMedida> _unidadesMedida = MetodosUnidadMedida.ObtenerTodos(conZupla);

        //foreach (DataRow _material in conSysman.ObtenerMaterialesDesdeSysman().Rows)
        //{
        //    invArticulo _articulo = new invArticulo
        //    {
        //        Activo = true,
        //        CodigoArticulo = _material[0].ToString(),
        //        Descripcion = _material[1].ToString(),
        //        IdUnidadMedida = _unidadesMedida.Where(und => und.CodigoUnidadMedida == _material[2].ToString()).Select(und => und.Id).SingleOrDefault(),
        //        OrigenSysman = true,
        //        Usuario = User.Identity.Name.Split('\\').ElementAt(1),
        //        PrecioReferencia = decimal.Parse(_material[3].ToString())
        //    };
        //    if (!_articulos.Any(art => art.CodigoArticulo == _material[0].ToString()))
        //    {  
        //        MetodosArticulo.Insertar(_articulo, conZupla);
        //    }
        //    else
        //    {
        //        _articulo.Id = _articulos.Where(art => art.CodigoArticulo == _material[0].ToString()).Select(art => art.Id).Single();
        //        MetodosArticulo.Actualizar(_articulo, conZupla);
        //    }
        //}
        
    }
}