using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Articulos_Articulos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private List<invArticulo> _articulos = new List<invArticulo>();
    private List<comTipoProveedor> _tiposProveedor = new List<comTipoProveedor>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de artículos" });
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

        _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList();
        _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);
        
        foreach (comTipoProveedor _tipo in _tiposProveedor)
        {
            CheckBox chkTipoProveedor = new CheckBox { ID = "chk" + _tipo.CodigoTipoProveedor, ToolTip = _tipo.Id.ToString(), Text = _tipo.CodigoTipoProveedor, AutoPostBack = true };
            if (!Page.IsPostBack)
                chkTipoProveedor.Checked = true;

            //chkTipoProveedor.CheckedChanged += chkTipoProveedor_CheckedChanged;
            //divTiposProveedor.Controls.Add(chkTipoProveedor);
            tblFiltroTipoProveedor.Rows[0].Cells[0].Controls.Add(chkTipoProveedor);
            //divTiposProveedor.Controls.Add(new LiteralControl { Text = "<br />" });
            tblFiltroTipoProveedor.Rows[0].Cells[0].Controls.Add(new LiteralControl { Text = "<br />" });
        }

        if (!Page.IsPostBack)
        {
            txtMultiplpicadorDePrecio.Text = "1";

            CargarArticulos();

            drpUnidadMedida.DataSource = MetodosUnidadMedida.ObtenerTodos(conZupla);
            drpUnidadMedida.DataTextField = "codigoUnidadMedida";
            drpUnidadMedida.DataValueField = "id";
            drpUnidadMedida.DataBind();
            drpUnidadMedida.Items.Insert(0, "");

            drpTipoProveedor.DataSource = MetodosTipoProveedor.ObtenerTodos(conZupla);
            drpTipoProveedor.DataTextField = "codigoTipoProveedor";
            drpTipoProveedor.DataValueField = "id";
            drpTipoProveedor.DataBind();
            drpTipoProveedor.Items.Insert(0, "");
        }
    }

    private void CargarArticulos()
    {
        DataTable dtArticulos = new DataTable();
        dtArticulos.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("codigoArticulo"),
                new DataColumn("descripcion"),
                new DataColumn("tipoProveedor")
            });
        foreach (invArticulo _articulo in _articulos)
        {
            if (_tiposProveedor.Any(tip => tip.Id == _articulo.IdTipoProveedor))
                dtArticulos.Rows.Add(_articulo.Id, _articulo.CodigoArticulo, _articulo.Descripcion, _tiposProveedor.Where(tip => tip.Id == _articulo.IdTipoProveedor).Select(tip => tip.CodigoTipoProveedor).FirstOrDefault());
        }
        grvArticulos.DataSource = dtArticulos;
        grvArticulos.DataBind();
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invArticulo _articulo = MetodosArticulo.Buscar(int.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoArticulo.Text = _articulo.CodigoArticulo;
        txtDescripcion.Text = _articulo.Descripcion;
        txtPrecioRef.Text = _articulo.PrecioReferencia.HasValue ? string.Format("{0:c}", _articulo.PrecioReferencia.Value) : "";
        chkActivo.Checked = _articulo.Activo;
        chkExcento.Checked = _articulo.Excento;
        txtMultiplpicadorDePrecio.Text = string.Format("{0:n2}", _articulo.MultiplicadorDePrecio);
        drpUnidadMedida.SelectedIndex = _articulo.IdUnidadMedida.HasValue ? drpUnidadMedida.Items.IndexOf(drpUnidadMedida.Items.FindByValue(_articulo.IdUnidadMedida.Value.ToString())) : -1;
        drpTipoProveedor.SelectedIndex = _articulo.IdTipoProveedor.HasValue ? drpTipoProveedor.Items.IndexOf(drpTipoProveedor.Items.FindByValue(_articulo.IdTipoProveedor.Value.ToString())) : -1;

        //// carga los codigos de articulos de los proveedores
        DataTable dtProveedores = new DataTable();
        dtProveedores.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idProveedor"),
            new DataColumn("codigoProveedor")
        });
        List<comArticuloProveedor> _proveedores = MetodosArticuloProveedor.BuscarPorIdArticulo(_articulo.Id, conZupla);
        foreach (comArticuloProveedor _proveedor in _proveedores)
        {
            dtProveedores.Rows.Add(_proveedor.IdProveedor,
                                   _proveedor.CodigoProveedor);
        }
        grvProveedores.DataSource = dtProveedores;
        grvProveedores.DataBind();
        List<comProveedor> _provs = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (GridViewRow _proveedor in grvProveedores.Rows)
        {
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataSource = _provs;
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataTextField = "nombreProveedor";
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataValueField = "id";
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataBind();
            ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.Insert(0, "");

            ((DropDownList)_proveedor.Cells[0].Controls[1]).SelectedIndex =
                ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.IndexOf(
                    ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.FindByValue(((Label)_proveedor.Cells[0].Controls[3]).ToolTip));
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvArticulo.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoArticulo.Text != "")
        {
            try
            {
                invArticulo _articulo = new invArticulo
                {
                    Id = lblId.Text != "" ? int.Parse(lblId.Text) : 0,
                    CodigoArticulo = txtCodigoArticulo.Text,
                    Descripcion = txtDescripcion.Text.Replace("'", "''"),
                    PrecioReferencia = txtPrecioRef.Text != "" ? decimal.Parse(txtPrecioRef.Text.Replace("Bs. F. ", "")) : (decimal?)null,
                    IdUnidadMedida = drpUnidadMedida.SelectedIndex > 0 ? int.Parse(drpUnidadMedida.SelectedValue) : (int?)null,
                    IdTipoProveedor = drpTipoProveedor.SelectedIndex > 0 ? int.Parse(drpTipoProveedor.SelectedValue) : (int?)null,
                    Activo = chkActivo.Checked,
                    Excento = chkExcento.Checked,
                    MultiplicadorDePrecio = decimal.Parse(txtMultiplpicadorDePrecio.Text),
                    OrigenSysman = false,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_articulo.Id == 0)
                {
                    if (MetodosArticulo.Insertar(_articulo, conZupla))
                    {
                        int idArticulo = MetodosArticulo.BuscarPorCodigo(_articulo.CodigoArticulo, conZupla).Id;
                        //// guarda los códigos de los proveedores
                        foreach (GridViewRow _proveedor in grvProveedores.Rows)
                        {
                            comArticuloProveedor _articuloProveedor = new comArticuloProveedor
                            {
                                IdArticulo = idArticulo,
                                IdProveedor = int.Parse(((DropDownList)_proveedor.Cells[0].Controls[1]).SelectedValue),
                                CodigoProveedor = ((TextBox)_proveedor.Cells[1].Controls[1]).Text
                            };
                            MetodosArticuloProveedor.Insertar(_articuloProveedor, conZupla);
                        }

                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosArticulo.Actualizar(_articulo, conZupla))
                    {
                        MetodosArticuloProveedor.BorrarPorIdArticulo(_articulo.Id, conZupla);
                        //// guarda los códigos de los proveedores
                        foreach (GridViewRow _proveedor in grvProveedores.Rows)
                        {
                            comArticuloProveedor _articuloProveedor = new comArticuloProveedor
                            {
                                IdArticulo = _articulo.Id,
                                IdProveedor = int.Parse(((DropDownList)_proveedor.Cells[0].Controls[1]).SelectedValue),
                                CodigoProveedor = ((TextBox)_proveedor.Cells[1].Controls[1]).Text
                            };
                            MetodosArticuloProveedor.Insertar(_articuloProveedor, conZupla);
                        }

                        lblInfo.Text = "Registro actualizado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList();
                List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);

                foreach (Control _ctrl in tblFiltroTipoProveedor.Rows[0].Cells[0].Controls)
                {
                    if (_ctrl is CheckBox && !((CheckBox)_ctrl).Checked)
                    {
                        _tiposProveedor.Remove(_tiposProveedor.Find(tip => tip.Id.ToString() == ((CheckBox)_ctrl).ToolTip));
                    }
                }

                DataTable dtArticulos = new DataTable();
                dtArticulos.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("id"),
                    new DataColumn("codigoArticulo"),
                    new DataColumn("descripcion"),
                    new DataColumn("tipoProveedor")
                });
                foreach (invArticulo _art in _articulos)
                {
                    if (_tiposProveedor.Any(tip => tip.Id == _articulo.IdTipoProveedor))
                        dtArticulos.Rows.Add(_art.Id, _art.CodigoArticulo, _art.Descripcion, _tiposProveedor.Where(tip => tip.Id == _art.IdTipoProveedor).Select(tip => tip.CodigoTipoProveedor).FirstOrDefault());
                }
                grvArticulos.DataSource = dtArticulos;
                grvArticulos.DataBind();
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }

        CargarArticulos();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvArticulos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvArticulos.SelectedIndex = fila.RowIndex;
                grvArticulos.SelectedRow.Focus();
            }
        }
    }

    protected void btnAgregarCodigoProveedor_Click(object sender, EventArgs e)
    {
        DataTable dtProveedores = new DataTable();
        dtProveedores.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idProveedor"),
            new DataColumn("codigoProveedor")
        });
        foreach (GridViewRow _proveedor in grvProveedores.Rows)
        {
            dtProveedores.Rows.Add(((Label)_proveedor.Cells[0].Controls[3]).ToolTip,
                                   ((TextBox)_proveedor.Cells[1].Controls[1]).Text);
        }
        dtProveedores.Rows.Add("", "");
        grvProveedores.DataSource = dtProveedores;
        grvProveedores.DataBind();
        int? _idGrupoProveedor = MetodosTipoProveedor.Buscar(int.Parse(drpTipoProveedor.SelectedValue), conZupla).IdGrupoProveedor;
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla).ToList();
        List<comProveedorTipoProveedor> _tipoProveedores = _idGrupoProveedor.HasValue ? MetodosProveedorTipoProveedor.BuscarPorIdGrupoProveedor(_idGrupoProveedor.Value, conZupla) : null;
        foreach (GridViewRow _proveedor in grvProveedores.Rows)
        {
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataSource = _tipoProveedores != null ? _proveedores.Where(pro => _tipoProveedores.Any(tip => tip.IdProveedor == pro.Id)).OrderBy(pro => pro.NombreProveedor).ToList() : _proveedores.OrderBy(pro => pro.NombreProveedor).ToList();
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataTextField = "nombreProveedor";
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataValueField = "id";
            ((DropDownList)_proveedor.Cells[0].Controls[1]).DataBind();
            ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.Insert(0, "");

            ((DropDownList)_proveedor.Cells[0].Controls[1]).SelectedIndex =
                ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.IndexOf(
                    ((DropDownList)_proveedor.Cells[0].Controls[1]).Items.FindByValue(((Label)_proveedor.Cells[0].Controls[3]).ToolTip));
        }
    }

    protected void drpId_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataControlFieldCell tc = (DataControlFieldCell)((Control)sender).Parent;
        if (((DropDownList)sender).SelectedIndex > 0)
            ((Label)tc.Controls[3]).ToolTip = ((DropDownList)sender).SelectedValue;
        else
            ((Label)tc.Controls[3]).ToolTip = "";
    }

    protected void grvProveedores_RowCreated(object sender, GridViewRowEventArgs e)
    {

    }

    protected void drpTipoProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        grvProveedores.DataSource = null;
        grvProveedores.DataBind();
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        lblInfo.Text = "";
        txtCodigoArticulo.Text = "";
        txtDescripcion.Text = "";
        txtPrecioRef.Text = "";
        chkActivo.Checked = false;
        chkExcento.Checked = false;
        drpUnidadMedida.SelectedIndex = 0;
        drpTipoProveedor.SelectedIndex = 0;
        grvProveedores.DataSource = null;
        grvProveedores.DataBind();
    }

    protected void btnAplicarFiltro_Click(object sender, EventArgs e)
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList();
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);

        foreach (Control _ctrl in tblFiltroTipoProveedor.Rows[0].Cells[0].Controls)
        {
            if (_ctrl is CheckBox && !((CheckBox)_ctrl).Checked)
            {
                _tiposProveedor.Remove(_tiposProveedor.Find(tip => tip.Id.ToString() == ((CheckBox)_ctrl).ToolTip));
            }
        }

        DataTable dtArticulos = new DataTable();
        dtArticulos.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("codigoArticulo"),
                new DataColumn("descripcion"),
                new DataColumn("tipoProveedor")
            });
        foreach (invArticulo _articulo in _articulos)
        {
            if (_tiposProveedor.Any(tip => tip.Id == _articulo.IdTipoProveedor))
                dtArticulos.Rows.Add(_articulo.Id, _articulo.CodigoArticulo, _articulo.Descripcion, _tiposProveedor.Where(tip => tip.Id == _articulo.IdTipoProveedor).Select(tip => tip.CodigoTipoProveedor).FirstOrDefault());
        }
        grvArticulos.DataSource = dtArticulos;
        grvArticulos.DataBind();
    }
}