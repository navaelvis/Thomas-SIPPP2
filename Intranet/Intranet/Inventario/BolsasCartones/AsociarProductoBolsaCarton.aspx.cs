using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_BolsasCartones_AsociarProductoBolsaCarton : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asociar productos a bolsas y cartones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoCartonBolsa.Substring(0, 1) == "1")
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
            List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.IdTipoProveedor.HasValue && new int[] { 2, 4 }.Contains(art.IdTipoProveedor.Value)).ToList();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
            foreach (proProducto _producto in _productos)
            {
                lstProductos.Items.Add(new ListItem { Text = _producto.CodigoProducto, Value = _producto.Id.ToString() });
            }
            foreach (invArticulo _articulo in _articulos)
            {
                if (_articulo.IdTipoProveedor == 2)
                    lstCartones.Items.Add(new ListItem { Text = _articulo.CodigoArticulo, Value = _articulo.Id.ToString() });
                else if (_articulo.IdTipoProveedor == 4)
                    lstBolsas.Items.Add(new ListItem { Text = _articulo.CodigoArticulo, Value = _articulo.Id.ToString() });
            }

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("idProducto"),
                new DataColumn("producto"),
                new DataColumn("idCarton"),
                new DataColumn("carton"),
                new DataColumn("idBolsa"),
                new DataColumn("bolsa")
            });
            List<invProductoCartonBolsa> _productosConfigurados = MetodosProductoCartonBolsa.ObtenerTodos(conZupla);
            foreach (invProductoCartonBolsa _productoConfigurado in _productosConfigurados)
            {
                dt.Rows.Add(
                    _productoConfigurado.IdProducto,
                    _productos.Where(pro => pro.Id == _productoConfigurado.IdProducto).Select(pro => pro.CodigoProducto).Single(),
                    _productoConfigurado.IdCarton != 0 ? _productoConfigurado.IdCarton : 0,
                    _productoConfigurado.IdCarton != 0 ? _articulos.Where(art => art.Id == _productoConfigurado.IdCarton).Select(art => art.CodigoArticulo).Single() : "",
                    _productoConfigurado.IdBolsa != 0 ? _productoConfigurado.IdBolsa : 0,
                    _productoConfigurado.IdBolsa != 0 ? _articulos.Where(art => art.Id == _productoConfigurado.IdBolsa).Select(art => art.CodigoArticulo).Single() : "");

                lstProductos.Items.Remove(lstProductos.Items.FindByValue(_productoConfigurado.IdProducto.ToString()));
                lstCartones.Items.Remove(lstCartones.Items.FindByValue(_productoConfigurado.IdCarton.ToString()));
                lstBolsas.Items.Remove(lstBolsas.Items.FindByValue(_productoConfigurado.IdBolsa.ToString()));
            }
            grvProductoBolsaCarton.DataSource = dt;
            grvProductoBolsaCarton.DataBind();
        }
    }

    protected void btnProducto_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("idProducto"),
                new DataColumn("producto"),
                new DataColumn("idCarton"),
                new DataColumn("carton"),
                new DataColumn("idBolsa"),
                new DataColumn("bolsa")
            });
        //List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.IdTipoProveedor.HasValue && new int[] { 2, 4 }.Contains(art.IdTipoProveedor.Value)).ToList();
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        //List<invProductoCartonBolsa> _productosConfigurados = MetodosProductoCartonBolsa.ObtenerTodos(conZupla);
        foreach (GridViewRow _linea in grvProductoBolsaCarton.Rows)
        {
            if (((LinkButton)sender).ToolTip == ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip)
                continue;

            dt.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                    ((Label)_linea.Cells[1].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[1].Controls[1]).Text,
                    ((Label)_linea.Cells[2].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[2].Controls[1]).Text);
        }
        grvProductoBolsaCarton.DataSource = dt;
        grvProductoBolsaCarton.DataBind();
    }

    protected void lsts_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstProductos.SelectedIndex >= 0 &&
            lstCartones.SelectedIndex >= 0 &&
            lstBolsas.SelectedIndex >= 0)
        {
            ListItem _productoSeleccionado = lstProductos.SelectedItem;
            ListItem _cartonSeleccionado = lstCartones.SelectedItem;
            ListItem _bolsaSeleccionada = lstBolsas.SelectedItem;

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("idProducto"),
                new DataColumn("producto"),
                new DataColumn("idCarton"),
                new DataColumn("carton"),
                new DataColumn("idBolsa"),
                new DataColumn("bolsa")
            });
            foreach (GridViewRow _linea in grvProductoBolsaCarton.Rows)
            {
                dt.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                    ((Label)_linea.Cells[1].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[1].Controls[1]).Text,
                    ((Label)_linea.Cells[2].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[2].Controls[1]).Text);
            }
            dt.Rows.Add(
                _productoSeleccionado.Value,
                _productoSeleccionado.Text,
                _cartonSeleccionado.Value,
                _cartonSeleccionado.Text,
                _bolsaSeleccionada.Value,
                _bolsaSeleccionada.Text);

            grvProductoBolsaCarton.DataSource = dt;
            grvProductoBolsaCarton.DataBind();

            lstProductos.Items.Remove(_productoSeleccionado);
            lstCartones.Items.Remove(_cartonSeleccionado);
            lstBolsas.Items.Remove(_bolsaSeleccionada);
        }
        else
            modAgregarProducto.Show();
    }

    protected void btnGuardarCambios_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvProductoCartonBolsa.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            MetodosProductoCartonBolsa.BorrarTodos(conZupla);
            foreach (GridViewRow _linea in grvProductoBolsaCarton.Rows)
            {
                invProductoCartonBolsa _productoCartonBolsa = new invProductoCartonBolsa
                {
                    IdProducto = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip),
                    IdCarton = int.Parse(((Label)_linea.Cells[1].Controls[1]).ToolTip),
                    IdBolsa = int.Parse(((Label)_linea.Cells[2].Controls[1]).ToolTip)
                };
                MetodosProductoCartonBolsa.Insertar(_productoCartonBolsa, conZupla);
            }

            lblInfo.Text = "Registro insertado con éxito";
            lblInfo.ForeColor = Color.Green;
        }
        catch (Exception exp)
        {
            if (exp.Message.Contains("Duplicate"))
            {
                lblInfo.Text = exp.Message;
                lblInfo.ForeColor = Color.Red;
            }
            else
            {
                lblInfo.Text = exp.Message;
                lblInfo.ForeColor = Color.Red;
            }
        }
    }
}