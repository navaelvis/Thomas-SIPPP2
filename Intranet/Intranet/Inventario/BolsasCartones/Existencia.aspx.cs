using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_BolsasCartones_Existencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Existencia de cartones y bolsas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvExistencia.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
        }

        CrearFormulario();
        CargarExistencia();
    }

    private void CargarExistencia()
    {
        //List<invAlmacen> _almacenes = MetodosAlmacen.BuscarPorTipoAlmacen(2, conZupla);
        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        List<invArticulo> _articulos = MetodosArticulo.BuscarPorTipoProveedor(2, conZupla);
        _articulos.AddRange(MetodosArticulo.BuscarPorTipoProveedor(4, conZupla));
        List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobadosParaArticulos(_articulos.Select(art => art.Id).ToList(), conZupla)
            .Where(mov => mov.Fecha <= DateTime.Parse(txtFecha.Text)).ToList();
        List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        List<invProductoCartonBolsa> _productosCartonBolsa = MetodosProductoCartonBolsa.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla).OrderByDescending(esp => esp.FechaVigencia).ToList();
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAbiertas(conZupla);
        List<comOrdenCompraDetalle> _detallesEnOcs = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);

        List<invExistenciaBolsaCarton> _existenciasBolsaCarton = MetodosExistenciaBolsaCarton.ObtenerTodos(conZupla);

        foreach (AjaxControlToolkit.TabPanel _tab in tabExistencia.Tabs)
        {
            if (!_movimientos.Any(mov => mov.IdAlmacen.ToString() == _tab.ToolTip))
            {
                _tab.Visible = false;
                continue;
            }

            decimal _totalCajas = 0;
            decimal _totalBolsas = 0;
            decimal _totalDisponibleSegunBolsas = 0;
            decimal _totalDisponible = 0;
            bool _nadaEnAlmacen = true;
            
            Table tblExistenciaAlmacen = (Table)_tab.Controls[0];
            for (int _linea = 1; _linea < tblExistenciaAlmacen.Rows.Count - 1; _linea++)
            {
                for (int _columna = 1; _columna < tblExistenciaAlmacen.Rows[_linea].Cells.Count - 1; _columna++)
                {
                    if (((AjaxControlToolkit.TabPanel)tblExistenciaAlmacen.Parent).ToolTip != "5")
                    {
                        if (_movimientos.Any(mov => mov.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[_columna].ToolTip &&
                                                    mov.IdAlmacen.ToString() == ((AjaxControlToolkit.TabPanel)tblExistenciaAlmacen.Parent).ToolTip))
                        {
                            decimal _cantidad = _movimientos.Where(mov => mov.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[_columna].ToolTip &&
                                                                                                                                mov.IdAlmacen.ToString() == ((AjaxControlToolkit.TabPanel)tblExistenciaAlmacen.Parent).ToolTip)
                                .Sum(mov => _tiposDeMovimientos.Where(tipMov => tipMov.Id == mov.IdTipoMovimiento).Select(tipMov => tipMov.EntradaSalida).Single() ? mov.Cantidad : mov.Cantidad * -1);
                            tblExistenciaAlmacen.Rows[_linea].Cells[_columna].Text = string.Format("{0:n0}", _cantidad);

                            if (_columna == 1)
                                _totalCajas += _cantidad;
                            else if (_columna == 2)
                                _totalBolsas += _cantidad;
                        }
                    }
                    else if (((AjaxControlToolkit.TabPanel)tblExistenciaAlmacen.Parent).ToolTip == "5")
                    {
                        if (_existenciasBolsaCarton.Any(exi => exi.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[_columna].ToolTip &&
                                                               exi.Ubicacion.StartsWith("A02")))
                        {
                            decimal _cantidad = _existenciasBolsaCarton
                                .Where(exi => exi.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[_columna].ToolTip &&
                                              exi.Ubicacion.StartsWith("A02"))
                                .Sum(exi => exi.Cantidad);

                            tblExistenciaAlmacen.Rows[_linea].Cells[_columna].Text = string.Format("{0:n0}", _cantidad);

                            if (_columna == 1)
                                _totalCajas += _cantidad;
                            else if (_columna == 2)
                                _totalBolsas += _cantidad;
                        }
                    }
                }
                if ((tblExistenciaAlmacen.Rows[_linea].Cells[1].Text == "" || tblExistenciaAlmacen.Rows[_linea].Cells[1].Text == "0") &&
                    (tblExistenciaAlmacen.Rows[_linea].Cells[2].Text == "" || tblExistenciaAlmacen.Rows[_linea].Cells[2].Text == "0"))
                {
                    tblExistenciaAlmacen.Rows[_linea].Visible = false;
                    continue;
                }
                else
                    _nadaEnAlmacen = false;

                decimal _cajas = 0;
                decimal _bolsas = 0;
                //decimal _totalSegunBolsas = 0;
                decimal.TryParse(tblExistenciaAlmacen.Rows[_linea].Cells[1].Text, out _cajas);
                decimal.TryParse(tblExistenciaAlmacen.Rows[_linea].Cells[2].Text, out _bolsas);

                if (_tab.HeaderText.Contains("PP2") && tblExistenciaAlmacen.Rows[_linea].Cells[0].Text != "Total")
                {
                    decimal _cajasKgBobina = _especificaciones.Where(esp => esp.IdProducto.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[0].ToolTip && esp.CajasKgBobina.HasValue)
                        .Select(esp => esp.CajasKgBobina.Value).FirstOrDefault();
                    decimal _disponibilidadSegunBobinas = _bolsas * _cajasKgBobina;
                    _totalDisponibleSegunBolsas += _disponibilidadSegunBobinas;

                    if (_cajas <= 0 || _disponibilidadSegunBobinas <= 0)
                    {
                        tblExistenciaAlmacen.Rows[_linea].Cells[3].Text = "0";
                        tblExistenciaAlmacen.Rows[_linea].Cells[4].Text = "0";
                    }
                    else
                    {
                        tblExistenciaAlmacen.Rows[_linea].Cells[3].Text = string.Format("{0:n0}", _disponibilidadSegunBobinas);
                        tblExistenciaAlmacen.Rows[_linea].Cells[4].Text = _cajas <= _disponibilidadSegunBobinas ? string.Format("{0:n0}", _cajas) : string.Format("{0:n0}", _disponibilidadSegunBobinas);
                    }
                }
                else
                {
                    decimal _estuchesCaja = _especificaciones.Where(esp => esp.IdProducto.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[0].ToolTip && esp.EstucheCaja.HasValue)
                        .Select(esp => esp.EstucheCaja.Value).FirstOrDefault();
                    if (_cajas <= 0 || _bolsas <= 0)
                    {
                        tblExistenciaAlmacen.Rows[_linea].Cells[3].Text = "0";
                        tblExistenciaAlmacen.Rows[_linea].Cells[4].Text = "0";
                    }
                    else if (_estuchesCaja > 0 && _bolsas / _estuchesCaja < _cajas)
                    {
                        tblExistenciaAlmacen.Rows[_linea].Cells[3].Text = string.Format("{0:n0}", _bolsas / _estuchesCaja);
                        tblExistenciaAlmacen.Rows[_linea].Cells[4].Text = string.Format("{0:n0}", _bolsas / _estuchesCaja);
                    }
                    else
                    {
                        tblExistenciaAlmacen.Rows[_linea].Cells[3].Text = string.Format("{0:n0}", _bolsas / _estuchesCaja);
                        tblExistenciaAlmacen.Rows[_linea].Cells[4].Text = string.Format("{0:n0}", _cajas);
                    }
                }

                _totalDisponible += tblExistenciaAlmacen.Rows[_linea].Cells[4].Text != "" ? decimal.Parse(tblExistenciaAlmacen.Rows[_linea].Cells[4].Text) : 0;
                //// ocs de carton
                string _ocsEnDetalleParaArticulo = "";
                _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[1].ToolTip).Select(det => det.IdOrdenCompra).Distinct().ToList()
                    .ForEach(det =>
                    {
                        _ocsEnDetalleParaArticulo += (_ocsEnDetalleParaArticulo != "" ? ";" : "") + _ocs.First(oc => oc.Id == det).NumeroOrdenCompra;
                    });
                tblExistenciaAlmacen.Rows[_linea].Cells[5].Text =
                    //_detallesEnOcs.Any(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[1].ToolTip) ?
                    _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[1].ToolTip && det.Cantidad - det.CantidadRecibida > 0).Sum(det => det.Cantidad - det.CantidadRecibida) > 0 ?
                    string.Format("{0:n0}", _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[1].ToolTip && det.Cantidad - det.CantidadRecibida > 0)
                                            .Sum(det => det.Cantidad - det.CantidadRecibida)) +
                    " (" + _ocsEnDetalleParaArticulo + ")" :
                    "";
                //// ocs de bolsa
                _ocsEnDetalleParaArticulo = "";
                _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[2].ToolTip).Select(det => det.IdOrdenCompra).Distinct().ToList()
                    .ForEach(det =>
                    {
                        _ocsEnDetalleParaArticulo += (_ocsEnDetalleParaArticulo != "" ? ";" : "") + _ocs.First(oc => oc.Id == det).NumeroOrdenCompra;
                    });
                tblExistenciaAlmacen.Rows[_linea].Cells[6].Text =
                    //_detallesEnOcs.Any(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[2].ToolTip) ?
                    _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[2].ToolTip && det.Cantidad - det.CantidadRecibida > 0).Sum(det => det.Cantidad - det.CantidadRecibida) > 0 ?
                    string.Format("{0:n0}", _detallesEnOcs.Where(det => det.IdArticulo.ToString() == tblExistenciaAlmacen.Rows[_linea].Cells[2].ToolTip && det.Cantidad - det.CantidadRecibida > 0)
                                            .Sum(det => det.Cantidad - det.CantidadRecibida)) +
                    " (" + _ocsEnDetalleParaArticulo + ")" :
                    "";
            }

            _tab.Visible = !_nadaEnAlmacen;

            tblExistenciaAlmacen.Rows[tblExistenciaAlmacen.Rows.Count - 1].Cells[1].Text = _totalCajas > 0 ? string.Format("{0:n0}", _totalCajas) : "";
            tblExistenciaAlmacen.Rows[tblExistenciaAlmacen.Rows.Count - 1].Cells[2].Text = _totalBolsas > 0 ? string.Format("{0:n0}", _totalBolsas) : "";
            tblExistenciaAlmacen.Rows[tblExistenciaAlmacen.Rows.Count - 1].Cells[3].Text = _totalDisponible > 0 ? string.Format("{0:n0}", _totalDisponibleSegunBolsas) : "";
            tblExistenciaAlmacen.Rows[tblExistenciaAlmacen.Rows.Count - 1].Cells[4].Text = _totalDisponible > 0 ? string.Format("{0:n0}", _totalDisponible) : "";
        }
    }

    private void CrearFormulario()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        //_productos = _productos.Where(pro => pro.Id == 61).ToList();
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        //foreach (invAlmacen _almacen in MetodosAlmacen.BuscarPorTipoAlmacen(2, conZupla))
        foreach (invAlmacen _almacen in MetodosAlmacen.ObtenerTodos(conZupla))
        {
            int _idPlanta = _almacen.CodigoAlmacen.Contains("PS") ? 1 : (_almacen.CodigoAlmacen.Contains("PP2") ? 5 : (_almacen.CodigoAlmacen.Contains("PP") ? 4 : 0));
            List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == _idPlanta).ToList();
            List<int> _idsProductosPlanta = _productos.Select(pro => pro.Id).ToList();
            //List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).Distinct().ToList();
            //// agrega los productos alegría
            //if (_idPlanta == 5)
            //    _idsProductosPlanta.AddRange(new int[] { 78, 79, 80 });

            AjaxControlToolkit.TabPanel _tabAlmacen = new AjaxControlToolkit.TabPanel { HeaderText = _almacen.CodigoAlmacen, ToolTip = _almacen.Id.ToString() };
            Table tblExistenciaAlmacen = new Table { CellSpacing = 0, HorizontalAlign = HorizontalAlign.Center, CellPadding = 0 };
            tblExistenciaAlmacen.Font.Size = new FontUnit(8);
            TableRow trEncabezdo = new TableRow { BackColor = Color.FromName("#8db4e3") };
            trEncabezdo.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Referencia", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Cartones", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _almacen.CodigoAlmacen.Contains("PP2") ? "Bobinas" : "Bolsas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Disp. según " + (_almacen.CodigoAlmacen.Contains("PP2") ? "bobinas" : "bolsas"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange },
                new TableCell { Text = "Disponibilidad", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange  },
                //new TableCell { Text = "Existencia de<br />producto terminado", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange  }
                new TableCell { Text = "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange, ColumnSpan = 2  }
            });
            //// encabezado para ocs en proceso
            Table _tblEncabezadoOcsEnProceso = new Table { CellSpacing = 0 };
            _tblEncabezadoOcsEnProceso.Rows.Add(new TableRow());
            _tblEncabezadoOcsEnProceso.Rows.Add(new TableRow());
            _tblEncabezadoOcsEnProceso.Rows[0].Cells.Add(new TableCell { Text = "OCs en proceso", HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange, ColumnSpan = 2 });
            _tblEncabezadoOcsEnProceso.Rows[1].Cells.Add(new TableCell { Text = "Cartones", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange, Width = new Unit(170) });
            _tblEncabezadoOcsEnProceso.Rows[1].Cells.Add(new TableCell { Text = "Bolsas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.Orange, Width = new Unit(170) });
            _tblEncabezadoOcsEnProceso.Rows[1].Cells[0].Style.Add("border-bottom-color", "orange");
            _tblEncabezadoOcsEnProceso.Rows[1].Cells[0].Style.Add("border-left-color", "orange");
            _tblEncabezadoOcsEnProceso.Rows[1].Cells[1].Style.Add("border-bottom-color", "orange");
            _tblEncabezadoOcsEnProceso.Rows[1].Cells[1].Style.Add("border-right-color", "blue");
            trEncabezdo.Cells[5].Controls.Add(_tblEncabezadoOcsEnProceso);
            tblExistenciaAlmacen.Rows.Add(trEncabezdo);

            bool _lineaSombreada = false;
            bool _alegria7Agregado = false;
            bool _alegria10Agregado = false;
            bool _alegria14Agregado = false;
            List<invProductoCartonBolsa> _productosCartonBolsa = MetodosProductoCartonBolsa.ObtenerTodos(conZupla);
            foreach (invProductoCartonBolsa _productoCartonBolsa in _productosCartonBolsa)
            {
                if (_productoCartonBolsa.IdProducto == 59 ||
                    _productoCartonBolsa.IdProducto == 60) // ||
                    //_productoCartonBolsa.IdProducto == 61)
                    continue;

                if (_idsProductosPlanta.Contains(_productoCartonBolsa.IdProducto) ||
                    new int[] { 59, 60, 61 }.Contains(_productoCartonBolsa.IdProducto))
                {
                    TableRow trProducto = new TableRow { BackColor = _lineaSombreada ? Color.FromName("#f1f1f1") : Color.Transparent };
                    _lineaSombreada = !_lineaSombreada;

                    trProducto.Cells.AddRange(new TableCell[]
                    {
                        new TableCell
                        {
                            Text = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.CodigoProducto).Single(),
                            ToolTip = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.Id.ToString()).Single(),
                            BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center
                        },
                        new TableCell { ToolTip = _productoCartonBolsa.IdProducto == 32 ? "31" : (_productoCartonBolsa.IdProducto == 33 ? "32" : _productoCartonBolsa.IdCarton.ToString()), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) },
                        new TableCell { ToolTip = _productoCartonBolsa.IdBolsa.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) },
                        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) },
                        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) },
                        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(170) },
                        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(170) }
                    });

                    tblExistenciaAlmacen.Rows.Add(trProducto);
                }
            }

            //// totales
            TableRow trTotales = new TableRow { BackColor = Color.FromName("#8db4e3") };
            trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, BackColor = Color.Orange  },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, BackColor = Color.Orange  },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, BackColor = Color.Orange  },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, BackColor = Color.Orange  }
            });
            tblExistenciaAlmacen.Rows.Add(trTotales);

            _tabAlmacen.Controls.Add(tblExistenciaAlmacen);
            tabExistencia.Tabs.Add(_tabAlmacen);
        }
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {

    }
}