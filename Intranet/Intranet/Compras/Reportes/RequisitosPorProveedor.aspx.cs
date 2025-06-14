using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Reportes_RequisitosPorProveedor : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluación de proveedor" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComProveedor.Substring(0, 1) == "1")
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

        CargarPlantilla();
        CargarDatos();

        if (!Page.IsPostBack)
        {
            
        }
    }

    private void CargarDatos()
    {
        List<comProveedorRequisito> _requisitosPorProveedor = MetodosProveedorRequisito.ObtenerTodos(conZupla);
        for (int i = 1; i < tblReporte.Rows.Count; i++)
        {
            if (i % 2 != 0)
                tblReporte.Rows[i].BackColor = Color.LightGray;

            for (int j = 1; j < tblReporte.Rows[i].Cells.Count; j++)
            {
                if (_requisitosPorProveedor.Any(reqPro => reqPro.IdProveedor.ToString() == tblReporte.Rows[i].Cells[0].ToolTip &&
                                                          reqPro.IdRequisito.ToString() == tblReporte.Rows[0].Cells[j].ToolTip &&
                                                          reqPro.Entregado))
                {
                    tblReporte.Rows[i].Cells[j].Text = "Sí";
                }
                else
                {
                    tblReporte.Rows[i].Cells[j].Text = "";
                }
            }
        }
    }

    private void CargarPlantilla()
    {
        List<comRequisito> _requisitos = MetodosRequisito.ObtenerTodos(conZupla);

        TableRow trRequisitos = new TableRow {  };
        trRequisitos.Cells.Add(new TableCell {  });
        foreach (comRequisito _requisito in _requisitos)
        {
            trRequisitos.Cells.Add(new TableCell { Text = _requisito.NombreRequisito, ToolTip = _requisito.Id.ToString(), BackColor = Color.FromName("#00b0f0"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
        }
        tblReporte.Rows.Add(trRequisitos);

        bool _lineaSombreada = false;
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerActivos(conZupla).OrderBy(pro => pro.NombreProveedor).ToList();
        foreach (comProveedor _proveedor in _proveedores)
        {
            TableRow trProveedor = new TableRow { BackColor = _lineaSombreada ? Color.Transparent : Color.Transparent };
            trProveedor.Cells.Add(new TableCell { Text = _proveedor.NombreProveedor, ToolTip = _proveedor.Id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });

            foreach (comRequisito _requisito in _requisitos)
            {
                trProveedor.Cells.Add(new TableCell { Text = "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
            }
            tblReporte.Rows.Add(trProveedor);
            _lineaSombreada = !_lineaSombreada;
        }
    }
}