using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Plantas_ArticulosPlantas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Producción";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asociar artículos a plantas" });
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
            grvPlantas.DataSource = MetodosPlanta.ObtenerTodos(conZupla);
            grvPlantas.DataBind();

            drpArticulos.DataSource = MetodosArticulo.ObtenerTodos(conZupla);
            drpArticulos.DataTextField = "codigoArticulo";
            drpArticulos.DataValueField = "id";
            drpArticulos.DataBind();
            drpArticulos.Items.Insert(0, new ListItem("Seleccione...", "0"));
        }
    }

    protected void drpArticulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpArticulos.SelectedIndex == 0)
            lstArticulos.Items.Clear();
        else if (drpArticulos.SelectedIndex > 0)
        {
            bool _itemAgregado = false;
            ListItem _itemSeleccionado = drpArticulos.SelectedItem;
            foreach (ListItem _item in lstArticulos.Items)
            {
                if (_item.Text.CompareTo(_itemSeleccionado.Text) > 0)
                {
                    lstArticulos.Items.Insert(lstArticulos.Items.IndexOf(_item), _itemSeleccionado);
                    _itemAgregado = true;
                    break;
                }
            }
            if (!_itemAgregado)
                lstArticulos.Items.Add(_itemSeleccionado);

            lstArticulos.SelectedIndex = -1;
            drpArticulos.Items.Remove(_itemSeleccionado);
            drpArticulos.SelectedIndex = -1;
        }
    }
    
    protected void lstArticulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstArticulos.SelectedIndex >= 0)
        {
            bool _itemAgregado = false;
            ListItem _itemSeleccionado = lstArticulos.SelectedItem;
            foreach (ListItem _item in drpArticulos.Items)
            {
                if (drpArticulos.Items.IndexOf(_item) == 0)
                    continue;
                if (_item.Text.CompareTo(_itemSeleccionado.Text) > 0)
                {
                    drpArticulos.Items.Insert(drpArticulos.Items.IndexOf(_item), _itemSeleccionado);
                    _itemAgregado = true;
                    break;
                }
            }
            if (!_itemAgregado)
                drpArticulos.Items.Add(_itemSeleccionado);

            drpArticulos.SelectedIndex = -1;
            lstArticulos.Items.Remove(_itemSeleccionado);
            lstArticulos.SelectedIndex = -1;
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {

    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvPlantas.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvPlantas.SelectedIndex = fila.RowIndex;
                grvPlantas.SelectedRow.Focus();

                lblPlanta.Text = fila.Cells[1].Text;
            }
        }
    }
}