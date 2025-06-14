using Aplicacion.Compras;
using Aplicacion.Inventario;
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
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_RecibirOrdenCompra : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Recibir Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRecepcion.Substring(0, 1) == "1")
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
            DateTime _hoy = DateTime.Now;
            txtFecha.Text = _hoy.ToShortDateString();

            drpAlmacen.DataSource = MetodosAlmacen.ObtenerTodos(conZupla);
            drpAlmacen.DataTextField = "codigoAlmacen";
            drpAlmacen.DataValueField = "id";
            drpAlmacen.DataBind();
        }
    }

    protected void btnBuscarDetalle_Click(object sender, EventArgs e)
    {
        LimipiarControles();

        string _numeroOrdenCompra = txtNumeroOrdenCompra.Text;

        comOrdenCompra _ordenCompra = MetodosOrdenCompra.BuscarAprobadaPorNumeroOrdenCompra(_numeroOrdenCompra, conZupla);

        if (_ordenCompra == null || _ordenCompra.Cerrada || _ordenCompra.Cancelada)
        {
            lblInfo.Text = "No se encontró alguna orden de compra aprobada con el número especificado.";
            lblInfo.ForeColor = Color.Orange;
            return;
        }
        else
            chkRecibirTodo.Visible = true;

        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla).OrderBy(oc => oc.NumeroItem).ToList();
        pnlDetalle.ToolTip = _ordenCompra.Id.ToString();
        List<comRecepcion> _detallesRecibidos = MetodosRecepcion.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        DataTable dtDetalles = new DataTable();
        dtDetalles.Columns.AddRange(new DataColumn[]
        {
            new DataColumn { ColumnName = "numeroItem" },
            new DataColumn { ColumnName = "idTipoProveedor" },
            new DataColumn { ColumnName = "idArticulo" },
            new DataColumn { ColumnName = "articulo" },
            new DataColumn { ColumnName = "cantidad" },
            new DataColumn { ColumnName = "cantidadRecibida" },
            new DataColumn { ColumnName = "pendiente" },
            new DataColumn { ColumnName = "cantidadARecibir" }
        });

        List<int> _idsTiposProveedorQueHayEnLosArticulosARecibir = new List<int>();
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<invArticuloTipoMateriaPrima> _articulosTipoMateriaPrima = MetodosArticuloTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invUnidadMedida> _unidadesMedida = MetodosUnidadMedida.ObtenerTodos(conZupla);
        foreach (comOrdenCompraDetalle _detalle in _detalles)
        {
            decimal _solicitado = _articulosTipoMateriaPrima.Any(artTipo => artTipo.IdArticulo == _detalle.IdArticulo) ?
                    (_unidadesMedida.Where(uni => uni.Id == _articulos.Where(art => art.Id == _detalle.IdArticulo).Single().IdUnidadMedida).Single().CodigoUnidadMedida.Contains("T/M") ? (_detalle.Cantidad * 1000) : _detalle.Cantidad) :
                    _detalle.Cantidad;
            //decimal _recibido = _articulosTipoMateriaPrima.Any(artTipo => artTipo.IdArticulo == _detalle.IdArticulo) ?
            //        (_unidadesMedida.Where(uni => uni.Id == _articulos.Where(art => art.Id == _detalle.IdArticulo).Single().IdUnidadMedida).Single().CodigoUnidadMedida.Contains("T/M") ?
            //            (_detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad * 1000) : 0) :
            //            _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad) : 0) :
            //        _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad) : 0;
            decimal _recibido = _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad) : 0;
            decimal _pendiente = _solicitado - _recibido;

            dtDetalles.Rows.Add(
                _detalle.NumeroItem,
                _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.IdTipoProveedor.Value).SingleOrDefault(),
                _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.Id).Single(),
                _articulosTipoMateriaPrima.Any(artTipo => artTipo.IdArticulo == _detalle.IdArticulo) ?
                    (_tiposMateriaPrima.Where(tip => tip.Id == _articulosTipoMateriaPrima.Where(artTipo => artTipo.IdArticulo == _detalle.IdArticulo).Single().IdTipoMateriaPrima).Single().CodigoTipoMateriaPrima) :
                    (_articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.CodigoArticulo).Single()),
                    _solicitado > 0 ? _solicitado.ToString() : "",
                    _recibido > 0 ? _recibido.ToString() : "",
                    _pendiente > 0 ? _pendiente.ToString() : ""

                //_articulosTipoMateriaPrima.Any(artTipo => artTipo.IdArticulo == _detalle.IdArticulo) ?
                //    (_unidadesMedida.Where(uni => uni.Id == _articulos.Where(art => art.Id == _detalle.IdArticulo).Single().IdUnidadMedida).Single().CodigoUnidadMedida.Contains("T/M") ? (_detalle.Cantidad * 1000) : _detalle.Cantidad) :
                //    _detalle.Cantidad,
                //_articulosTipoMateriaPrima.Any(artTipo => artTipo.IdArticulo == _detalle.IdArticulo) ?
                //    (_unidadesMedida.Where(uni => uni.Id == _articulos.Where(art => art.Id == _detalle.IdArticulo).Single().IdUnidadMedida).Single().CodigoUnidadMedida.Contains("T/M") ?
                //        (_detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad * 1000).ToString() : "") :
                //        _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad).ToString() : "") :
                //    _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad).ToString() : "",

                //_detalle.Cantidad - (_detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ?
                //                     _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad) :
                //                     0),
                //""
                );
            _idsTiposProveedorQueHayEnLosArticulosARecibir.Add(_articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.IdTipoProveedor.Value).FirstOrDefault());
        }
        grvDetalleOrdenCompra.DataSource = dtDetalles;
        grvDetalleOrdenCompra.DataBind();

        List<comAspectoTipoProveedor> _aspectosTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);
        List<int> _idsAspectosAUtilizarEnLaEvaluacion = _aspectosTipoProveedor
            .Where(asp => _idsTiposProveedorQueHayEnLosArticulosARecibir.Contains(asp.IdTipoProveedor))
            .Select(asp => asp.IdAspecto)
            .ToList();

        foreach (DataControlField _columna in grvDetalleOrdenCompra.Columns)
        {
            if (_columna.AccessibleHeaderText != "")
            {
                if (!_idsAspectosAUtilizarEnLaEvaluacion.Contains(int.Parse(_columna.AccessibleHeaderText)))
                    _columna.Visible = false;
                else
                    _columna.Visible = true;
            }
        }

        foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
        {
            for (int _columnaParaEvaluacion = 7; _columnaParaEvaluacion < _linea.Cells.Count; _columnaParaEvaluacion++)
            {
                if (!((DropDownList)_linea.Cells[_columnaParaEvaluacion].Controls[1]).ToolTip.Split('-').Contains(((TextBox)_linea.Cells[5].Controls[1]).ToolTip))
                    ((DropDownList)_linea.Cells[_columnaParaEvaluacion].Controls[1]).Visible = false;
            }
        }

        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        if (_evaluaciones.Count > 0)
        {
            foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
            {
                for (int _columnaDeEvaluacion = 7; _columnaDeEvaluacion < _linea.Cells.Count; _columnaDeEvaluacion++)
                {
                    ((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).SelectedIndex =
                        _evaluaciones.Any(eva => eva.NumeroItem.ToString() == _linea.Cells[0].Text &&
                                                 eva.IdAspecto.ToString() == grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText) ?
                        (((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).Items.IndexOf(
                            ((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).Items.FindByValue(_evaluaciones.Where(eva => eva.NumeroItem.ToString() == _linea.Cells[0].Text &&
                                                                                                                                        eva.IdAspecto.ToString() == grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText)
                                                                                                                          .Select(eva => eva.Calificacion)
                                                                                                                          .Single().ToString()))) :
                        -1;
                }
            }
        }
    }

    private void CrearColumnasDeParaEvaluacion()
    {
        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla).Where(asp => asp.Id != 1).ToList();
        List<comAspectoTipoProveedor> _aspectosGrupoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla).Where(aspTip => aspTip.IdAspecto != 1).ToList();
        foreach (comAspecto _aspecto in _aspectos)
        {
            string _nombreDeColumna = _aspecto.CodigoAspecto;
            string _idsTiposProveedorQueAplican = "";
            foreach (comAspectoTipoProveedor _asp in _aspectosGrupoProveedor.Where(aspTip => aspTip.IdAspecto == _aspecto.Id))
            {
                _idsTiposProveedorQueAplican += _asp.IdTipoProveedor + "-";
            }
            _idsTiposProveedorQueAplican = _idsTiposProveedorQueAplican.Trim('-');
            TemplateField colAspecto = new TemplateField { };
            colAspecto.ItemTemplate = new ColumnaParaEvaluarArticuloRecibido(_nombreDeColumna.Replace(" ", ""), _idsTiposProveedorQueAplican);
            colAspecto.HeaderText = char.ToUpper(_nombreDeColumna[0]) + _nombreDeColumna.Substring(1);
            colAspecto.AccessibleHeaderText = _aspecto.Id.ToString();
            colAspecto.HeaderStyle.Width = new Unit(90);
            colAspecto.HeaderStyle.Font.Size = new FontUnit(5);
            colAspecto.HeaderStyle.BackColor = Color.FromArgb(217, 108, 0);
            //colAspecto.ItemStyle.BackColor = Color.FromName("#cccccc");

            grvDetalleOrdenCompra.Columns.Add(colAspecto);
        }
    }

    private void LimipiarControles()
    {
        chkRecibirTodo.Visible = false;
        chkRecibirTodo.Checked = false;
        grvDetalleOrdenCompra.DataSource = null;
        grvDetalleOrdenCompra.DataBind();
        pnlDetalle.ToolTip = "";
        lblInfo.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComRecepcion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = Color.Red;
            return;
        }


        string _idOrdenCompra = pnlDetalle.ToolTip;
        bool _listaParaCerrar = true;
        bool _recibioAlgunArticulo = false;
        DateTime _hoy = DateTime.Parse(txtFecha.Text);
        List<invArticuloTipoMateriaPrima> _articulosTipoMateriaPrima = MetodosArticuloTipoMateriaPrima.ObtenerTodos(conZupla);
        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(int.Parse(_idOrdenCompra), conZupla);

        if (_articulosTipoMateriaPrima.Any(x => _detalles.Select(det => det.IdArticulo).Contains(x.IdArticulo)) && _usuario != null && _usuario.InvMateriaPrimaRecepcion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = Color.Red;
            return;
        }

        foreach (GridViewRow _articulo in grvDetalleOrdenCompra.Rows)
        {
            decimal _cantidadPendiente = 0; decimal _cantidadRecibida = 0;
            decimal.TryParse(_articulo.Cells[4].Text, out _cantidadPendiente);
            decimal.TryParse(((TextBox)_articulo.Cells[5].Controls[1]).Text, out _cantidadRecibida);
            if (_cantidadPendiente > _cantidadRecibida)
                _listaParaCerrar = false;
            if (_cantidadRecibida <= 0)
                continue;
            string _codigoRecepcion = DateTime.Now.ToString("yyyyMMddHHmmssff");

            comRecepcion _recepcion = new comRecepcion
            {
                IdOrdenCompra = int.Parse(_idOrdenCompra),
                NumeroItem = int.Parse(_articulo.Cells[0].Text),
                CodigoArticulo = ((Label)_articulo.Cells[1].Controls[1]).Text,
                Cantidad = _cantidadRecibida,
                NumeroDeLote = ((TextBox)_articulo.Cells[6].Controls[1]).Text,
                Fecha = _hoy,
                CodigoRecepcion = _codigoRecepcion,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };
            try
            {
                var x1 = !_articulosTipoMateriaPrima.Any(x => x.IdArticulo == int.Parse(((Label)_articulo.Cells[1].Controls[1]).ToolTip));
                conZupla.IniciarTransaccionZupla();
                if (MetodosRecepcion.Insertar(_recepcion, conZupla, true))
                {
                    comOrdenCompraDetalle _detalle = _detalles.Where(det => det.IdOrdenCompra == _recepcion.IdOrdenCompra &&
                                                                            det.NumeroItem == _recepcion.NumeroItem)
                                                              .First();

                    //// actualiza la cantidad recibida para el numeroItem en el detalle de la OC
                    ServicioComCompra.RecibirItem(_detalle,
                        _recepcion.Cantidad, true);

                    //// si no existe numero de lote para este articulo lo crea
                    if (_recepcion.NumeroDeLote != "" && !ServicioInvLote.ExisteNumeroLote(_recepcion.NumeroDeLote))
                    {
                        ServicioInvLote.CrearLote(_recepcion.NumeroDeLote, User.Identity.Name.Split('\\').ElementAt(1));
                    }

                    //// registra las evaluaciones
                    for (int _columnaDeEvaluacion = 7; _columnaDeEvaluacion < _articulo.Cells.Count; _columnaDeEvaluacion++)
                    {
                        if (((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).Enabled &&
                            ((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).SelectedIndex > 0)
                        {
                            ServicioComCompra.GenerarEvaluacion(int.Parse(grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText),
                                int.Parse(((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).SelectedValue),
                                _recepcion, true);
                        }
                    }

                    //// crea el movimiento de inventario
                    if (!_articulosTipoMateriaPrima.Any(x => x.IdArticulo == int.Parse(((Label)_articulo.Cells[1].Controls[1]).ToolTip)))
                        ServicioInvMovimiento.GenerarMovimientoAprobadoDeEntradaPorCompra(int.Parse(drpAlmacen.SelectedValue), int.Parse(((Label)_articulo.Cells[1].Controls[1]).ToolTip),
                            _recepcion, _detalle.PrecioUnitario, "", true);
                    else
                        ServicioInvMateriaPrima.GenerarMovimientoMateriaPrimaAprobadoDeEntradaPorCompra(int.Parse(drpAlmacen.SelectedValue), _articulosTipoMateriaPrima.Where(x => x.IdArticulo == int.Parse(((Label)_articulo.Cells[1].Controls[1]).ToolTip)).First().IdTipoMateriaPrima,
                            _recepcion, _detalle.PrecioUnitario, "", true);


                    conZupla.CerrarTrasaccionZupla();

                    lblInfo.Text = "Registro ingresado con éxito.";
                    lblInfo.ForeColor = Color.Green;

                    btnBuscarDetalle_Click(btnBuscar, e);

                    _recibioAlgunArticulo = true;
                }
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

        if (_recibioAlgunArticulo && _listaParaCerrar)
        {
            MetodosOrdenCompra.Cerrar(_idOrdenCompra, "recibida", User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        }
    }

    protected void drpHeader_SelectedIndexChanged(object sender, EventArgs e)
    {
        int _indiceSeleccionado = ((DropDownList)sender).SelectedIndex;
        int _columnaSeleccionada = ((GridViewRow)((DropDownList)sender).Parent.Parent).Cells.GetCellIndex(((DataControlFieldHeaderCell)((DropDownList)sender).Parent));

        foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
        {
            ((DropDownList)_linea.Cells[_columnaSeleccionada].Controls[1]).SelectedIndex = _indiceSeleccionado;
        }
    }
}

class ColumnaParaEvaluarArticuloRecibido : ITemplate
{
    private string _idsTiposProveedorQueAplican = "";

    public ColumnaParaEvaluarArticuloRecibido(string pNombreDeColumna)
    {

    }

    public ColumnaParaEvaluarArticuloRecibido(string pNombreDeColumna, string pIdsTiposProveedorQueAplican)
    {
        _idsTiposProveedorQueAplican = pIdsTiposProveedorQueAplican;
    }

    public void InstantiateIn(Control container)
    {
        DropDownList drpCalificacion = new DropDownList { Enabled = false, BorderStyle = BorderStyle.None };
        drpCalificacion.ToolTip = _idsTiposProveedorQueAplican != "" ? _idsTiposProveedorQueAplican.ToString() : "";
        //drpCalificacion.Font.Size = new FontUnit(3);
        drpCalificacion.Items.AddRange(new ListItem[]
        {
            new ListItem(""),
            new ListItem("EXCELENTE", "5"),
            new ListItem("MUY BUENO", "4"),
            new ListItem("BUENO", "3"),
            new ListItem("REGULAR", "2"),
            new ListItem("DEFICIENTE", "1")
        });

        container.Controls.Add(drpCalificacion);
    }
}