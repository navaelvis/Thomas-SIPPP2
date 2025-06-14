using Aplicacion.Inventario;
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
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_BolsasCartones_Requisicion_RequisicionPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dt = new DataTable();
    List<proProducto> _productos = new List<proProducto>();
    List<proMaquina> _maquinas = new List<proMaquina>();
    List<proMaquina> _maquinasEnPlanta = new List<proMaquina>();
    List<int> _idsProductosPlanta = new List<int>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Requisición de cartones y bolsas PP2" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvRequisicion.Substring(0, 1) == "1")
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

        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("idMovimientoCartones"),
            new DataColumn("idCarton"),
            new DataColumn("cartones"),
            new DataColumn("loteCartones"),
            new DataColumn("idMovimientoBolsas"),
            new DataColumn("idBolsa"),
            new DataColumn("bolsas"),
            new DataColumn("loteBolsas")
        });

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
            drpTurno.DataSource = MetodosTurno.ObtenerTodos(conZupla);
            drpTurno.DataTextField = "codigoTurno";
            drpTurno.DataValueField = "id";
            drpTurno.DataBind();
            drpTurno.Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
                
        lblInfo.Text = "";
    }

    private void CargarDatos()
    {
        btnGuardar.Enabled = true;
        if (txtFecha.Text == "" || drpTurno.SelectedIndex <= 0)
            return;

        invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 5, conZupla);
        List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
            MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
            new List<invRequisicionDetalle>();
        List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
        lblId.Text = _requisicion != null ? _requisicion.Id.ToString() : "";

        foreach (invProductoCartonBolsa _proCarBol in MetodosProductoCartonBolsa.ObtenerTodos(conZupla))
        {
            if (!_movimientos.Any(mov => mov.IdArticulo == _proCarBol.IdCarton || mov.IdArticulo == _proCarBol.IdBolsa))
                continue;

            List<invMovimiento> _movimientosCartonesProducto = _movimientos.Where(mov => mov.IdArticulo == _proCarBol.IdCarton).ToList();
            List<invMovimiento> _movimientosBolsasProducto = _movimientos.Where(mov => mov.IdArticulo == _proCarBol.IdBolsa).ToList();

            for (int _iteracion = 0; _iteracion < (_movimientosCartonesProducto.Count > _movimientosBolsasProducto.Count ? _movimientosCartonesProducto.Count : _movimientosBolsasProducto.Count); _iteracion++)
            {
                dt.Rows.Add(
                    _proCarBol.IdProducto,
                    _productos.Where(pro => pro.Id == _proCarBol.IdProducto).Single().CodigoProducto,
                    _iteracion < _movimientosCartonesProducto.Count ? _movimientosCartonesProducto[_iteracion].Id.ToString() : null,
                    _proCarBol.IdCarton,
                    _iteracion < _movimientosCartonesProducto.Count ? _movimientosCartonesProducto[_iteracion].Cantidad.ToString() : null,
                    _iteracion < _movimientosCartonesProducto.Count ? _lotes.Where(lot => lot.Id == _movimientosCartonesProducto[_iteracion].IdLote).First().NumeroLote : null,
                    _iteracion < _movimientosBolsasProducto.Count ? _movimientosBolsasProducto[_iteracion].Id.ToString() : null,
                    _proCarBol.IdBolsa,
                    _iteracion < _movimientosBolsasProducto.Count ? _movimientosBolsasProducto[_iteracion].Cantidad.ToString() : null,
                    _iteracion < _movimientosBolsasProducto.Count ? _lotes.Where(lot => lot.Id == _movimientosBolsasProducto[_iteracion].IdLote).First().NumeroLote : null
                    );
            }
        }
        grvRequisicion.DataSource = dt;
        grvRequisicion.DataBind();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvRequisicion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            List<DTOProductoCartonBolsa> _productosCartonBolsaNuevos = new List<DTOProductoCartonBolsa>();
            List<DTOProductoCartonBolsa> _productosCartonBolsa = new List<DTOProductoCartonBolsa>();
            
            foreach (GridViewRow _linea in grvRequisicion.Rows)
            {
                if (((Label)_linea.Cells[1].Controls[3]).ToolTip != "" ||
                    ((Label)_linea.Cells[3].Controls[3]).ToolTip != "")
                {
                    DTOProductoCartonBolsa _item = new DTOProductoCartonBolsa();
                    _item.IdProducto = int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue);
                    _item.idMovimientoCarton = ((Label)_linea.Cells[1].Controls[3]).Text != "" ? int.Parse(((Label)_linea.Cells[1].Controls[3]).Text) : 0;
                    _item.IdCarton = ((Label)_linea.Cells[1].Controls[3]).Text != "" ? int.Parse(((TextBox)_linea.Cells[1].Controls[1]).ToolTip) : 0;
                    _item.Cajas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0;
                    _item.LoteCajas = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : "";
                    _item.idMovimientoBolsa = ((Label)_linea.Cells[3].Controls[3]).Text != "" ? int.Parse(((Label)_linea.Cells[3].Controls[3]).Text) : 0;
                    _item.IdBolsa = ((Label)_linea.Cells[3].Controls[3]).Text != "" ? int.Parse(((TextBox)_linea.Cells[3].Controls[1]).ToolTip) : 0;
                    _item.Bolsas = ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0;
                    _item.LoteBolsas = ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : "";

                    _productosCartonBolsa.Add(_item);
                }
                if (((Label)_linea.Cells[1].Controls[3]).ToolTip == "" ||
                    ((Label)_linea.Cells[3].Controls[3]).ToolTip == "")
                {
                    _productosCartonBolsaNuevos.Add(new DTOProductoCartonBolsa
                    {
                        IdProducto = ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip) : int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue),
                        IdCarton = ((Label)_linea.Cells[1].Controls[3]).Text == "" ? int.Parse(((TextBox)_linea.Cells[1].Controls[1]).ToolTip) : 0,
                        Cajas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                        LoteCajas = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : "",
                        IdBolsa = ((Label)_linea.Cells[3].Controls[3]).Text == "" ? int.Parse(((TextBox)_linea.Cells[3].Controls[1]).ToolTip) : 0,
                        Bolsas = ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                        LoteBolsas = ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : ""
                    });
                }
            }
            ServicioInvMovimiento.GenerarRequisicionCartonesBolsas(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 5, _productosCartonBolsaNuevos, 5, User.Identity.Name.Split('\\').ElementAt(1), false);
            ServicioInvMovimiento.ActualizarRequisicionCartonesBolsasConLote(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 5, _productosCartonBolsa, 5, User.Identity.Name.Split('\\').ElementAt(1), false);

            lblInfo.Text = "Registro insertado con éxito.";
            lblInfo.ForeColor = Color.Green;
            btnGuardar.Enabled = false;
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

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void drpTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void btnProducto_Click(object sender, EventArgs e)
    {

    }

    protected void btnAgregarProducto_Click(object sender, EventArgs e)
    {
        if(grvRequisicion.Rows.Count > 0 &&
            ((DropDownList)grvRequisicion.Rows[grvRequisicion.Rows.Count - 1].Cells[0].Controls[3]).Visible && 
            ((DropDownList)grvRequisicion.Rows[grvRequisicion.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0)
            return;

        foreach (GridViewRow _linea in grvRequisicion.Rows)
        {
            dt.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvRequisicion.Rows[grvRequisicion.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvRequisicion.Rows[grvRequisicion.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((Label)_linea.Cells[1].Controls[3]).Text != "" ? ((Label)_linea.Cells[1].Controls[3]).Text : null,
                ((TextBox)_linea.Cells[1].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[1].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((Label)_linea.Cells[3].Controls[3]).Text != "" ? ((Label)_linea.Cells[3].Controls[3]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null
                );
        }
        dt.Rows.Add(null, null);

        grvRequisicion.DataSource = dt;
        grvRequisicion.DataBind();
    }

    protected void grvRequisicion_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 5).ToList();
        List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).Distinct().ToList();
        _idsProductosPlanta.AddRange(new int[] { 78, 79, 80 });

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip == "")
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = true;

                foreach (invProductoCartonBolsa _productoCartonBolsa in MetodosProductoCartonBolsa.BuscarPorIdsProductos(_idsProductosPlanta, conZupla))
                {
                    ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Add(
                        new ListItem
                        {
                            Text = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.CodigoProducto).First(),
                            Value = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.Id).First().ToString(),
                        });
                }
                ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, "Seleccione...");
            }
            else
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
            }
        }
    }

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _linea = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;
        if (((DropDownList)sender).SelectedIndex > 0)
        {
            List<int> _ids = new List<int>();
            _ids.Add(int.Parse(((DropDownList)sender).SelectedValue));
            invProductoCartonBolsa _productoCartonBolsa = MetodosProductoCartonBolsa.BuscarPorIdsProductos(_ids, conZupla).First();
            ((TextBox)_linea.Cells[1].Controls[1]).ToolTip = _productoCartonBolsa.IdCarton.ToString();
            ((TextBox)_linea.Cells[3].Controls[1]).ToolTip = _productoCartonBolsa.IdBolsa.ToString();
        }
        else
        {
            ((TextBox)_linea.Cells[1].Controls[1]).ToolTip = "";
            ((TextBox)_linea.Cells[3].Controls[1]).ToolTip = "";
        }
    }
}