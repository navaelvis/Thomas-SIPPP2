using Datos;
using Datos.Compras;
using Datos.Inventario;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.Compras;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Traza : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DateTime _fecha;
    private proMaquina _maquina;
    private proTurno _turno;
    private proProduccion _produccion;
    private DataTable _dtBolsas = new DataTable();
    private DataTable _dtCartones = new DataTable();
    private DataTable _dtMateriaPrima = new DataTable();
    private DataTable _dtBobinasUtilizadas = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Trazabilidad del Producto" });
        //if (User.Identity.IsAuthenticated)
        //{
        //    genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        //    if (_usuario != null && _usuario.pro.Substring(0, 1) == "1")
        //    {
        //        ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        //        ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
        //    }
        //    else
        //    {
        //        Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //    }
        //}
        //else
        //{
        //    Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //}

        _dtBolsas.Columns.AddRange(new DataColumn[] { new DataColumn("lote"), new DataColumn("ocReferencia"), new DataColumn("fechaDeCompra"), new DataColumn("fechaDeRecepcion") });
        _dtCartones.Columns.AddRange(new DataColumn[] { new DataColumn("lote"), new DataColumn("ocReferencia"), new DataColumn("fechaDeCompra"), new DataColumn("fechaDeRecepcion") });
        _dtMateriaPrima.Columns.AddRange(new DataColumn[] { new DataColumn("lote"), new DataColumn("ocReferencia"), new DataColumn("fechaDeCompra"), new DataColumn("fechaDeRecepcion") });
        _dtBobinasUtilizadas.Columns.AddRange(
                new DataColumn[]
                {
                    new DataColumn { ColumnName = "fechaDeBobina" },
                    new DataColumn { ColumnName = "numeroDeBobina" },
                    new DataColumn { ColumnName = "turnoDeBobina" },
                    new DataColumn { ColumnName = "operadorDeBobina" },
                    new DataColumn { ColumnName = "pesoDeCaja" }
                });

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            drpPlanta.DataSource = MetodosPlanta.ObtenerTodos(conZupla);
            drpPlanta.DataTextField = "nombre";
            drpPlanta.DataValueField = "id";
            drpPlanta.DataBind();
            drpPlanta.Items.Insert(0, "");

            _dtBolsas.Rows.Add("");
            _dtCartones.Rows.Add("");
            _dtMateriaPrima.Rows.Add("");
            _dtBobinasUtilizadas.Rows.Add("");

            grvBolsas.DataSource = _dtBolsas;
            grvCartones.DataSource = _dtCartones;
            grvMateriaPrima.DataSource = _dtMateriaPrima;
            grvBobinaUtilizada.DataSource = _dtBobinasUtilizadas;

            grvBolsas.DataBind();
            grvCartones.DataBind();
            grvMateriaPrima.DataBind();
            grvBobinaUtilizada.DataBind();
        }
    }

    protected void btnTrazar_Click(object sender, EventArgs e)
    {
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

        try
        {
            _fecha = new DateTime(2000 + int.Parse(txtSelloDeTrazabilidad.Text.Substring(4, 2)), int.Parse(txtSelloDeTrazabilidad.Text.Substring(2, 2)), int.Parse(txtSelloDeTrazabilidad.Text.Substring(0, 2)));
            if (drpPlanta.SelectedIndex == 1)
            {
                _maquina = _maquinas.First(maq => maq.Nombre.EndsWith("TF-1" + txtSelloDeTrazabilidad.Text.Substring(6, 2)));
                _turno = _turnos.First(tur => tur.CodigoTurno.EndsWith(drpTurnos.SelectedValue));

                _produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_fecha, 1, _maquina.Id, _turno.Id, conZupla);
            }
            else if (drpPlanta.SelectedIndex == 2)
            {
                int _numeroDeMaquina = int.Parse(txtSelloDeTrazabilidad.Text.Substring(6, 1));
                _maquina = _maquinas.First(maq => maq.Nombre.EndsWith("TF-1" + (_numeroDeMaquina >= 4 ? "2" : "5") + _numeroDeMaquina.ToString()));
                _turno = _turnos.First(tur => tur.CodigoTurno.EndsWith(txtSelloDeTrazabilidad.Text.Substring(7, 1)));

                _produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_fecha, 4, _maquina.Id, _turno.Id, conZupla);
            }
            else if (drpPlanta.SelectedIndex == 3)
            {
                _maquina = _maquinas.First(maq => maq.Nombre.EndsWith("L-0" + txtSelloDeTrazabilidad.Text.Substring(7, 1)));
                _turno = _turnos.First(tur => tur.CodigoTurno.EndsWith(txtSelloDeTrazabilidad.Text.Substring(6, 1)));

                _produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_fecha, 5, _maquina.Id, _turno.Id, conZupla);
            }

            lblInfo.Text = "";
            lblInfo.ForeColor = Color.Red;
        }
        catch
        {
            lblInfo.Text = @"Verifique el ""Sello de trazabilidad"" y vuelva a intentar.";
            lblInfo.ForeColor = Color.Red;
        }
        finally
        {
            LimpiarControles();
        }

        if (_produccion == null)
            return;

        lblFecha.Text = _produccion.Fecha.ToShortDateString();
        lblMaquina.Text = _maquina.Nombre;
        lblTurno.Text = _turno.CodigoTurno;
        lblProducto.Text = _productos.First(pro => pro.Id == _produccion.IdProducto.Value).CodigoProducto;
        lblTotalDeCajas.Text = string.Format("{0:n0}", _produccion.CajasBulto);

        if (_produccion.IdOperador.HasValue)
            lstOperadores.Items.Add(_trabajadores.First(tra => tra.id == _produccion.IdOperador.Value).Nombre);
        if (_produccion.IdOperador2.HasValue)
            lstOperadores.Items.Add(_trabajadores.First(tra => tra.id == _produccion.IdOperador2.Value).Nombre);
        if (_produccion.IdOperador3.HasValue)
            lstOperadores.Items.Add(_trabajadores.First(tra => tra.id == _produccion.IdOperador3.Value).Nombre);

        if (_produccion.IdPlanta == 1 || _produccion.IdPlanta == 4)
        {
            List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(new List<int> { _produccion.Id }, conZupla);
            _produccionEmpacadores.ForEach(proEmp => { lstAyudantesDeLinea.Items.Add(_trabajadores.First(tra => tra.id == proEmp.IdTrabajador).Nombre); });
        }
        else
        {
            foreach (proAyudanteDeLinea _ayudanteDeLinea in MetodosAyudanteDeLinea.BuscarPorIdProduccionTemporal(
                MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, conZupla).Id, conZupla)
                )
                lstAyudantesDeLinea.Items.Add(_ayudanteDeLinea.Empacador);
        }

        List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<invProductoCartonBolsa> _productosCartonBolsa = MetodosProductoCartonBolsa.ObtenerTodos(conZupla);
        List<invMovimiento> _movimientos = MetodosMovimiento.ObtenerTodos(conZupla).Where(mov => mov.IdTipoMovimiento == 7).ToList();
        List<invRequisicion> _requisiciones = MetodosRequisicion.ObtenerTodos(conZupla)
            .Where(req => req.Fecha <= _fecha)
            .Where(req => req.RequisicionDevolucion).OrderByDescending(req => req.Fecha).ThenByDescending(req => req.IdTurno)
            .Where(req => req.IdPlanta.ToString() == drpPlanta.SelectedValue).ToList();
        List<invRequisicionDetalle> _requisicionesDetalles = MetodosRequisicionDetalle.ObtenerTodos(conZupla);
        List<comRecepcion> _recepciones = MetodosRecepcion.ObtenerTodos(conZupla)
            .Where(rec => rec.Fecha <= _fecha).OrderByDescending(rec => rec.Fecha).ToList();
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.ObtenerTodos(conZupla);
        List<comOrdenCompraDetalle> _detallesDeOcs = MetodosOrdenCompraDetalle.ObtenerTodos(conZupla);

        #region buscar bobina utilizada
        List<proBobinaUtilizada> _bobinasUtilizadas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
            _produccion.Fecha,
            _produccion.IdMaquina,
            _produccion.IdTurno,
            conZupla);

        foreach (proBobinaUtilizada bobinaUtilizada in _bobinasUtilizadas)
            _dtBobinasUtilizadas.Rows.Add(
                bobinaUtilizada.FechaDeBobina.ToShortDateString(),
                bobinaUtilizada.NumeroBobina,
                _turnos.First(t => t.Id == bobinaUtilizada.IdTurnoDeBobina).CodigoTurno,
                _trabajadores.First(t => t.id == bobinaUtilizada.IdOperadorDeBobina).Nombre,
                bobinaUtilizada.PesoCaja
            );
        grvBobinaUtilizada.DataSource = _dtBobinasUtilizadas;
        grvBobinaUtilizada.DataBind();
        #endregion

        #region busca lote de bolsa
        int _idBolsa = _productosCartonBolsa.First(carBol => carBol.IdProducto == _produccion.IdProducto.Value).IdBolsa;
        BuscarLoteDeBolsaCarton(_idBolsa, grvBolsas, _dtBolsas,
            _lotes, _articulos, _productosCartonBolsa, _movimientos,
            _requisiciones, _requisicionesDetalles, _recepciones,
            _ocs, _detallesDeOcs);
        #endregion

        #region busca lote de carton
        int _idCarton = _productosCartonBolsa.First(carBol => carBol.IdProducto == _produccion.IdProducto.Value).IdCarton;
        BuscarLoteDeBolsaCarton(_idCarton, grvCartones, _dtCartones,
            _lotes, _articulos, _productosCartonBolsa, _movimientos,
            _requisiciones, _requisicionesDetalles, _recepciones,
            _ocs, _detallesDeOcs);
        #endregion

        #region busca lote de MP
        List<invArticuloTipoMateriaPrima> _articulosMP = MetodosArticuloTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invMateriaPrimaTipoMateriaPrima> _mpTipoMP = MetodosMateriaPrimaTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invMovimientoMateriaPrima> _movimientosMP = MetodosMovimientoMateriaPrima.ObtenerTodos(conZupla).Where(mov => mov.IdTipoMovimiento == 9).ToList();
        List<invRequisicionMateriaPrima> _requisicionesMP = MetodosRequisicionMateriaPrima.ObtenerTodos(conZupla)
            .Where(req => req.Fecha <= _fecha)
            .Where(req => req.RequisicionMateriaPrimaDevolucion).OrderByDescending(req => req.Fecha).ThenByDescending(req => req.IdTurno)
            .Where(req => req.IdPlanta.ToString() == drpPlanta.SelectedValue).ToList();
        List<invRequisicionMateriaPrimaDetalle> _requisicionesDetallesMP = MetodosRequisicionMateriaPrimaDetalle.ObtenerTodos(conZupla);
        List<invTipoMateriaPrima> _tiposMP = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);

        //int _idTipoMateriaPrima = _mpTipoMP.First(mpTipMP => mpTipMP.IdMateriaPrima == _produccion.IdProducto.Value).IdTipoMateriaPrima;
        //List<int> _idsMovimientosDeMP = _movimientosMP.Where(mov => _idTipoMateriaPrima == mov.IdTipoMateriaPrima).Select(mov => mov.Id).ToList();

        //List<invRequisicionMateriaPrimaDetalle> _detallesDeRequisicionDeMP = _requisicionesDetallesMP.Where(reqDet => _idsMovimientosDeMP.Contains(reqDet.IdMovimiento)).ToList();


        invRequisicionMateriaPrima _requisicion = _requisicionesMP.First();

        List<invRequisicionMateriaPrimaDetalle> _detallesDeRequisicionDeMP = _requisicionesDetallesMP.Where(req => req.IdRequisicionMateriaPrima == _requisicion.Id).ToList();
        List<invMovimientoMateriaPrima> _movimientosDeMPRequisicion = _movimientosMP.Where(mov => _detallesDeRequisicionDeMP.Any(det => det.IdMovimiento == mov.Id)).ToList();

        foreach (invMovimientoMateriaPrima _movimientoDeMP in _movimientosDeMPRequisicion)
        {
            int _idArticulo = _articulosMP.First(art => art.IdTipoMateriaPrima == _movimientoDeMP.IdTipoMateriaPrima).IdArticulo;
            string _numeroDeLote = _lotes.First(lot => lot.Id == _movimientoDeMP.IdLote).NumeroLote;
            int _numeroDeItem = _recepciones.First(rec => rec.NumeroDeLote == _numeroDeLote).NumeroItem;
            string _ocReferencia = "";
            DateTime? _fechaDeCompra = (DateTime?)null;
            DateTime? _fechaDeRecepcion = (DateTime?)null;

            List<int> _idsOcsConLote = _recepciones.Where(rec => rec.NumeroDeLote == _numeroDeLote).Select(rec => rec.IdOrdenCompra).ToList();
            List<comOrdenCompra> _ocsConLote = _ocs.Where(oc => _idsOcsConLote.Contains(oc.Id)).ToList();
            foreach (comOrdenCompra _oc in _ocsConLote)
            {
                List<comOrdenCompraDetalle> _detallesDeOcsConLote = _detallesDeOcs.Where(detOc => _oc.Id == detOc.IdOrdenCompra).ToList();
                
                if (_detallesDeOcsConLote.Any(det => det.IdArticulo == _idArticulo))
                {
                    _ocReferencia = _oc.NumeroOrdenCompra;
                    _fechaDeCompra = _oc.Fecha;
                    _fechaDeRecepcion = _recepciones.First(rec => rec.NumeroDeLote == _numeroDeLote).Fecha;

                    break;
                }
            }

            _dtMateriaPrima.Rows.Add(
                _numeroDeLote,
                _ocReferencia,
                _fechaDeCompra.HasValue ? _fechaDeCompra.Value.ToShortDateString() : "",
                _fechaDeRecepcion.HasValue ? _fechaDeRecepcion.Value.ToShortDateString() : ""
                );
        }

        grvMateriaPrima.DataSource = _dtMateriaPrima;
        grvMateriaPrima.DataBind();

        #endregion
    }

    private void LimpiarControles()
    {
        lblFecha.Text = lblMaquina.Text = lblTurno.Text = lblTotalDeCajas.Text = "";
        lstOperadores.Items.Clear();
        lstAyudantesDeLinea.Items.Clear();
    }

    protected void drpPlanta_SelectedIndexChanged(object sender, EventArgs e)
    {
        divTurnosDePS.Visible = drpPlanta.SelectedIndex == 1;
    }

    private void BuscarLoteDeBolsaCarton(int pIdBolsaCarton, GridView pGrvBolsaCarton, DataTable pDtBolsasCartones,
        List<invLote> pLotes, List<invArticulo> pArticulos, List<invProductoCartonBolsa> pProductosCartonBolsa, List<invMovimiento> pMovimientos,
        List<invRequisicion> pRequisiciones, List<invRequisicionDetalle> pRequisicionesDetalles, List<comRecepcion> pRecepciones,
        List<comOrdenCompra> pOcs, List<comOrdenCompraDetalle> pDetallesDeOcs)
    {
        List<int> _idsMovimientosDeArticulo =
            pMovimientos.Where(mov => pIdBolsaCarton == mov.IdArticulo).Select(mov => mov.Id).ToList();

        List<invRequisicionDetalle> _detallesDeRequisicionDeArticulo = pRequisicionesDetalles.Where(reqDet => _idsMovimientosDeArticulo.Contains(reqDet.IdMovimiento)).ToList();
        foreach (invRequisicion _requisicion in pRequisiciones)
        {
            if (_detallesDeRequisicionDeArticulo.Any(det => det.IdRequisicion == _requisicion.Id))
            {
                List<invRequisicionDetalle> _detallesDeRequisicion = _detallesDeRequisicionDeArticulo.Where(req => req.IdRequisicion == _requisicion.Id).ToList();
                invMovimiento _movimientoDeArticuloRequisicion = pMovimientos.FirstOrDefault(mov => _detallesDeRequisicion.Any(det => det.IdMovimiento == mov.Id) &&
                                                                pIdBolsaCarton == mov.IdArticulo);
                if (_movimientoDeArticuloRequisicion == null)
                    continue;

                string _numeroDeLote = pLotes.First(lot => lot.Id == _movimientoDeArticuloRequisicion.IdLote).NumeroLote;
                string _ocReferencia = "";
                DateTime? _fechaDeCompra = (DateTime?)null;
                DateTime? _fechaDeRecepcion = (DateTime?)null;

                List<int> _idsOcsConLote = pRecepciones.Where(rec => rec.NumeroDeLote == _numeroDeLote).Select(rec => rec.IdOrdenCompra).ToList();
                List<comOrdenCompra> _ocsConLote = pOcs.Where(oc => _idsOcsConLote.Contains(oc.Id)).ToList();
                foreach (comOrdenCompra _oc in _ocsConLote)
                {
                    int _numeroDeItem = pRecepciones.First(rec => rec.NumeroDeLote == _numeroDeLote).NumeroItem;
                    List<comOrdenCompraDetalle> _detallesDeOcsConLote = pDetallesDeOcs.Where(detOc => _oc.Id == detOc.IdOrdenCompra).ToList();
                    if (_detallesDeOcsConLote.Any(det => det.IdArticulo == pIdBolsaCarton))
                    {
                        _ocReferencia = _oc.NumeroOrdenCompra;
                        _fechaDeCompra = _oc.Fecha;
                        _fechaDeRecepcion = pRecepciones.Any(rec => rec.IdOrdenCompra == _oc.Id && rec.NumeroDeLote == _numeroDeLote) ? pRecepciones.First(rec => rec.IdOrdenCompra == _oc.Id && rec.NumeroDeLote == _numeroDeLote).Fecha : (DateTime?)null;

                        break;
                    }
                }

                pDtBolsasCartones.Rows.Add(
                    _numeroDeLote,
                    _ocReferencia,
                    _fechaDeCompra.HasValue ? _fechaDeCompra.Value.ToShortDateString() : "",
                    _fechaDeRecepcion.HasValue ? _fechaDeRecepcion.Value.ToShortDateString() : ""
                    );

                pGrvBolsaCarton.DataSource = pDtBolsasCartones;
                pGrvBolsaCarton.DataBind();

                break;
            }
        }
    }
}