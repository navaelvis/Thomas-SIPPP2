using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_Reportes_ExistenciaPorAlmacenPorProductoPorLote : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private static List<invLote> _lotes = new List<invLote>();
    public static List<invLote> Lotes
    {
        get { return _lotes; }
        set { _lotes = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de existencias por almacén" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvMovimiento.Substring(0, 1) == "1")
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
            drpAlmacenes.DataSource = MetodosAlmacen.ObtenerTodos(conZupla);
            drpAlmacenes.DataTextField = "codigoAlmacen";
            drpAlmacenes.DataValueField = "id";
            drpAlmacenes.DataBind();
            drpAlmacenes.Items.Insert(0, new ListItem("Todos", "0"));

            drpArticulos.DataSource = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
            drpArticulos.DataTextField = "codigoTipoMateriaPrima";
            drpArticulos.DataValueField = "id";
            drpArticulos.DataBind();
            drpArticulos.Items.Insert(0, new ListItem("Todos", "0"));

            txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        _lotes = MetodosLote.ObtenerTodos(conZupla);
    }

    [ScriptMethod()]
    [WebMethod]
    public static List<string> BuscarCoincidenciaDeNumeroDeLote(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        _resultado.AddRange(Lotes.Where(lot => lot.NumeroLote.ToLower().Contains(prefixText.ToLower())).Select(lot => lot.NumeroLote));

        return _resultado;
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        //List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        //List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobados(conZupla);
        List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        List<invTipoMateriaPrima> _tiposDeMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invMovimientoMateriaPrima> _movimientosMateriaPrima = MetodosMovimientoMateriaPrima.BuscarAprobados(conZupla);

        ////// aplica los parámetros
        //if(lstAlmacenes.Items.Count > 0)
        //    _almacenes = _almacenes.Where(alm => lstAlmacenes.Items.FindByValue(alm.Id.ToString()) != null).ToList();
        //if(lstArticulos.Items.Count > 0)
        //    _articulos = _articulos.Where(art => lstArticulos.Items.FindByValue(art.Id.ToString()) != null).ToList();
        //if(txtFecha.Text != "")
        //    _movimientos = _movimientos.Where(mov => mov.Fecha <= DateTime.Parse(txtFecha.Text)).ToList();

        //// aplica los parámetros
        if (txtNumeroDeLote.Text != "")
        {
            invLote _lote = MetodosLote.BuscarPorNumero(txtNumeroDeLote.Text, conZupla);
            _movimientosMateriaPrima = _movimientosMateriaPrima.Where(mov => mov.IdLote == _lote.Id).ToList();
        }
        if (lstAlmacenes.Items.Count > 0)
            _almacenes = _almacenes.Where(alm => lstAlmacenes.Items.FindByValue(alm.Id.ToString()) != null).ToList();
        if (lstArticulos.Items.Count > 0)
            _tiposDeMateriaPrima = _tiposDeMateriaPrima.Where(art => lstArticulos.Items.FindByValue(art.Id.ToString()) != null).ToList();
        if (txtFecha.Text != "")
            _movimientosMateriaPrima = _movimientosMateriaPrima.Where(mov => mov.Fecha <= DateTime.Parse(txtFecha.Text)).ToList();

        GenerarReporte(_almacenes.Where(alm => _movimientosMateriaPrima.Select(mov => mov.IdAlmacen).Contains(alm.Id)).ToList(), _tiposDeMateriaPrima, _movimientosMateriaPrima, _tiposDeMovimientos);
    }

    //private void GenerarReporte(List<invAlmacen> _almacenes, List<invArticulo> _articulos, List<invMovimiento> _movimientos, List<invTipoMovimiento> _tiposDeMovimientos)
    //{
    //    foreach (invAlmacen _almacen in _almacenes)
    //    {
    //        Label lblAlmacen = new Label { Text = _almacen.CodigoAlmacen };
    //        lblAlmacen.Font.Size = new FontUnit(12, UnitType.Pixel);
    //        lblAlmacen.Font.Bold = true;
            
    //        Table tblExistenciaEnAlmacen = new Table { CellPadding = 0 };
    //        tblExistenciaEnAlmacen.Font.Size = new FontUnit(12, UnitType.Pixel);
    //        tblExistenciaEnAlmacen.Style.Add("border-top-style", "double");
    //        tblExistenciaEnAlmacen.Style.Add("border-bottom-style", "double");
    //        TableRow trEncabezado = new TableRow { };
    //        trEncabezado.Cells.AddRange(new TableCell[]
    //        {
    //            new TableCell { Text = "Artículo", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200) },
    //            new TableCell { Text = "Descripción", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(600) },
    //            new TableCell { Text = "Cantidad", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
    //            //new TableCell { Text = "Costo unitario", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
    //            //new TableCell { Text = "Costo ext.", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) }
    //        });
    //        tblExistenciaEnAlmacen.Rows.Add(trEncabezado);

    //        foreach (invArticulo _articulo in _articulos)
    //        {
    //            decimal _cantidadActual = 0;
    //            _movimientos.ForEach(mov =>
    //            {
    //                if (mov.IdArticulo == _articulo.Id && mov.IdAlmacen == _almacen.Id)
    //                {
    //                    _cantidadActual += mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1);
    //                }
    //            });
    //            if (_cantidadActual == 0)
    //                continue;
    //            else
    //            {
    //                decimal _ultimoCostoUnitario = _movimientos.Where(mov => mov.IdArticulo == _articulo.Id).OrderByDescending(mov => mov.Fecha).First().CostoUnitario;
    //                TableRow trArticulo = new TableRow { };
    //                trArticulo.Cells.AddRange(new TableCell[]
    //                {
    //                    new TableCell { Text = _articulo.CodigoArticulo, HorizontalAlign = HorizontalAlign.Left },
    //                    new TableCell { Text = _articulo.Descripcion, HorizontalAlign = HorizontalAlign.Left },
    //                    new TableCell { Text = string.Format("{0:n2}", _cantidadActual), HorizontalAlign = HorizontalAlign.Right },
    //                    //new TableCell { Text = string.Format("{0:n2}", _ultimoCostoUnitario), HorizontalAlign = HorizontalAlign.Right },
    //                    //new TableCell { Text = string.Format("{0:n2}", _cantidadActual * _ultimoCostoUnitario), HorizontalAlign = HorizontalAlign.Right },
    //                });
    //                tblExistenciaEnAlmacen.Rows.Add(trArticulo);
    //            }
    //        }

    //        Control ContentPlaceHolder1 = Page.Form.FindControl("ContentPlaceHolder1");
    //        ContentPlaceHolder1.Controls.Add(lblAlmacen);
    //        ContentPlaceHolder1.Controls.Add(tblExistenciaEnAlmacen);
    //    }
    //}

    private void GenerarReporte(List<invAlmacen> _almacenes, List<invTipoMateriaPrima> _tiposDeMateriaPrima, List<invMovimientoMateriaPrima> _movimientosMateriaPrima, List<invTipoMovimiento> _tiposDeMovimientos)
    {
        foreach (invAlmacen _almacen in _almacenes)
        {
            Label lblAlmacen = new Label { Text = _almacen.CodigoAlmacen };
            lblAlmacen.Font.Size = new FontUnit(12, UnitType.Pixel);
            lblAlmacen.Font.Bold = true;

            Table tblExistenciaEnAlmacen = new Table { CellPadding = 0 };
            tblExistenciaEnAlmacen.Font.Size = new FontUnit(12, UnitType.Pixel);
            tblExistenciaEnAlmacen.Style.Add("border-top-style", "double");
            tblExistenciaEnAlmacen.Style.Add("border-bottom-style", "double");
            TableRow trEncabezado = new TableRow { };
            trEncabezado.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Artículo", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200) },
                new TableCell { Text = "Descripción", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(600) },
                new TableCell { Text = "Cantidad", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                //new TableCell { Text = "Costo unitario", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                //new TableCell { Text = "Costo ext.", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) }
            });
            tblExistenciaEnAlmacen.Rows.Add(trEncabezado);

            foreach (invTipoMateriaPrima _articulo in _tiposDeMateriaPrima)
            {
                decimal _cantidadActual = 0;
                _movimientosMateriaPrima.ForEach(mov =>
                {
                    if (mov.IdTipoMateriaPrima == _articulo.Id && mov.IdAlmacen == _almacen.Id)
                    {
                        _cantidadActual += mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1);
                    }
                });
                if (_cantidadActual == 0)
                    continue;
                else
                {
                    double _ultimoCostoUnitario = _movimientosMateriaPrima.Where(mov => mov.IdTipoMateriaPrima == _articulo.Id).OrderByDescending(mov => mov.Fecha).First().CostoUnitario;
                    TableRow trArticulo = new TableRow { };
                    trArticulo.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = _articulo.CodigoTipoMateriaPrima, HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = _articulo.Descripcion, HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = string.Format("{0:n2}", _cantidadActual), HorizontalAlign = HorizontalAlign.Right },
                        //new TableCell { Text = string.Format("{0:n2}", _ultimoCostoUnitario), HorizontalAlign = HorizontalAlign.Right },
                        //new TableCell { Text = string.Format("{0:n2}", _cantidadActual * _ultimoCostoUnitario), HorizontalAlign = HorizontalAlign.Right },
                    });
                    tblExistenciaEnAlmacen.Rows.Add(trArticulo);
                }
            }

            Control ContentPlaceHolder1 = Page.Form.FindControl("ContentPlaceHolder1");
            ContentPlaceHolder1.Controls.Add(lblAlmacen);
            ContentPlaceHolder1.Controls.Add(tblExistenciaEnAlmacen);
        }
    }

    protected void drpAlmacenes_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacenes.SelectedIndex == 0)
            lstAlmacenes.Items.Clear();
        else if (drpAlmacenes.SelectedIndex > 0)
        {
            bool _itemAgregado = false;
            ListItem _itemSeleccionado = drpAlmacenes.SelectedItem;
            foreach (ListItem _item in lstAlmacenes.Items)
            {
                if (_item.Text.CompareTo(_itemSeleccionado.Text) > 0)
                {
                    lstAlmacenes.Items.Insert(lstAlmacenes.Items.IndexOf(_item), _itemSeleccionado);
                    _itemAgregado = true;
                    break;
                }
            }
            if(!_itemAgregado)
                lstAlmacenes.Items.Add(_itemSeleccionado);

            lstAlmacenes.SelectedIndex = -1;
            drpAlmacenes.Items.Remove(_itemSeleccionado);
            drpAlmacenes.SelectedIndex = -1;
        }
    }

    protected void lstAlmacenes_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstAlmacenes.SelectedIndex >= 0)
        {
            bool _itemAgregado = false;
            ListItem _itemSeleccionado = lstAlmacenes.SelectedItem;
            foreach (ListItem _item in drpAlmacenes.Items)
            {
                if (drpAlmacenes.Items.IndexOf(_item) == 0)
                    continue;
                if (_item.Text.CompareTo(_itemSeleccionado.Text) > 0)
                {
                    drpAlmacenes.Items.Insert(drpAlmacenes.Items.IndexOf(_item), _itemSeleccionado);
                    _itemAgregado = true;
                    break;
                }
            }
            if (!_itemAgregado)
                drpAlmacenes.Items.Add(_itemSeleccionado);

            drpAlmacenes.SelectedIndex = -1;
            lstAlmacenes.Items.Remove(_itemSeleccionado);
            lstAlmacenes.SelectedIndex = -1;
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
}