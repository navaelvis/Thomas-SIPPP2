using Datos;
using Datos.Inventario;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Transversal.Enums;

public partial class _Default : System.Web.UI.Page 
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);

        gvdetails.DataSource = _articulos;
        gvdetails.DataBind();
    }
}
