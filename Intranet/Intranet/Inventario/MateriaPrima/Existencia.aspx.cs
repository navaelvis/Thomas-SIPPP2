using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_Existencia : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Existencia de materia prima" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvExistencia.Substring(0, 1) == "1")
            {
                ((Label)Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)Master.FindControl("btnSesion")).Text = "Cerrar sesión";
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
            txtFecha.Text = DateTime.Now.ToShortDateString();
        }

        CrearFormulario();
        CargarExistencia();
    }

    private void CargarExistencia()
    {
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invArticuloTipoMateriaPrima> _articulosTipoMateriaPrima = MetodosArticuloTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invMovimientoMateriaPrima> _movimientosMateriaPrima = MetodosMovimientoMateriaPrima.BuscarAprobadosParaArticulos(_tiposMateriaPrima.Select(art => art.Id).ToList(), conZupla)
            .Where(mov => mov.Fecha <= DateTime.Parse(txtFecha.Text)).ToList();
        //List<invMovimientoMateriaPrima> _movimientosMateriaPrima = MetodosMovimientoMateriaPrima.BuscarAprobadosParaArticulos(_tiposMateriaPrima.Select(art => art.Id).ToList(), conZupla)
        //    .Where(mov => mov.Fecha < new DateTime(2015, 3, 1)).ToList();
        List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        //linea para depurar: _movimientosMateriaPrima = _movimientosMateriaPrima.Where(mov => mov.IdAlmacen == 8).ToList();
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla).OrderByDescending(esp => esp.FechaVigencia).ToList();
        List<DTOTipoMateriaPrimaExistencia> _tipoMateriaPrimaExistenciaTotal = new List<DTOTipoMateriaPrimaExistencia>();

        decimal[] _totalAlmacen = new decimal[10];
        for (int _linea = 1; _linea < tblResumen.Rows.Count; _linea++)
        //for (int _linea = tblResumen.Rows.Count - 1; _linea >= 0; _linea--)
        {
            if(tblResumen.Rows[_linea].Cells[0].ToolTip == "11")
            {

            }

            decimal _totalTipoMateriaPrima = 0;
            for (int _columna = 1; _columna < tblResumen.Rows[_linea].Cells.Count; _columna++)
            //for (int _columna = tblResumen.Rows[_linea].Cells.Count - 2; _columna >= 1; _columna--)
            {
                //if (!_movimientosMateriaPrima.Any(mov => mov.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[_columna].ToolTip))
                //{
                //    if (_linea == 0)
                //        tblResumen.Rows[_linea].Cells.RemoveAt(_columna);
                //    else
                //        tblResumen.Rows[_linea].Cells[_columna].Visible = false;

                //    continue;
                //}

                if (_movimientosMateriaPrima.Any(mov => mov.IdTipoMateriaPrima.ToString() == tblResumen.Rows[_linea].Cells[0].ToolTip &&
                                                        mov.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[_columna].ToolTip))
                {
                    decimal _Kg = _movimientosMateriaPrima.Where(mov => mov.IdTipoMateriaPrima.ToString() == tblResumen.Rows[_linea].Cells[0].ToolTip &&
                                                                        mov.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[_columna].ToolTip)
                        .Sum(mov => _tiposDeMovimientos.Where(tipMov => tipMov.Id == mov.IdTipoMovimiento).Select(tipMov => tipMov.EntradaSalida).Single() ? mov.Cantidad : mov.Cantidad * -1);

                    tblResumen.Rows[_linea].Cells[_columna].Text = _Kg != 0 ? string.Format("{0:n2}", _Kg) : "";

                    _totalAlmacen[_columna - 1] += _Kg;
                    _totalTipoMateriaPrima += _Kg;

                    if (_Kg > 0)
                    {
                        DTOTipoMateriaPrimaExistencia _existencia = _tipoMateriaPrimaExistenciaTotal.FirstOrDefault(exi => exi.IdTipoMateriaPrima.ToString() == tblResumen.Rows[_linea].Cells[0].ToolTip);
                        if (_existencia != null)
                        {
                            _existencia.Existencia += _Kg;
                        }
                        else
                            _tipoMateriaPrimaExistenciaTotal.Add(new DTOTipoMateriaPrimaExistencia
                            {
                                IdTipoMateriaPrima = int.Parse(tblResumen.Rows[_linea].Cells[0].ToolTip),
                                CodigoTipoMateriaPrima = tblResumen.Rows[_linea].Cells[0].Text,
                                Existencia = _Kg
                            });
                    }
                }
                else
                    tblResumen.Rows[_linea].Cells[_columna].Text = "";

                tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[_columna].Text = _totalAlmacen[_columna - 1] != 0 ? string.Format("{0:n2}", _totalAlmacen[_columna - 1]) : "";
            }
            tblResumen.Rows[_linea].Cells[tblResumen.Rows[_linea].Cells.Count - 1].Text = _totalTipoMateriaPrima != 0 ? string.Format("{0:n2}", _totalTipoMateriaPrima) : "";
        }

        decimal _totalPorAlmacen = 0;
        for (int i = 0; i < 10; i++)
        {
            _totalPorAlmacen += _totalAlmacen[i];
        }

        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[tblResumen.Rows[tblResumen.Rows.Count - 1].Cells.Count - 1].Text =
            _totalPorAlmacen != 0 ?
            string.Format("{0:n2}", _totalPorAlmacen) : "";

        /*tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[tblResumen.Rows[tblResumen.Rows.Count - 1].Cells.Count - 1].Text =
            _totalAlmacen[0] + _totalAlmacen[1] + _totalAlmacen[2] + _totalAlmacen[3] != 0 ?
            string.Format("{0:n0}", _totalAlmacen[0] + _totalAlmacen[1] + _totalAlmacen[2] + _totalAlmacen[3]) : "";*/
    }

    private void CrearFormulario()
    {
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invArticuloTipoMateriaPrima> _articulosTipoMateriaPrima = MetodosArticuloTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invAlmacen> _almacenes = MetodosAlmacen.BuscarPorTipoAlmacen(1, conZupla);
        //List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

        TableRow trEncabezdo = new TableRow { BackColor = Color.FromName("#8db4e3") };
        trEncabezdo.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Referencia", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
        foreach (invAlmacen _almacen in _almacenes)
        {
            trEncabezdo.Cells.Add(
                new TableCell
                {
                    Text = _almacen.CodigoAlmacen,
                    ToolTip = _almacen.Id.ToString(),
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Center,
                    Wrap = false
                });
        }
        trEncabezdo.Cells.Add(
                    new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) });
        tblResumen.Rows.Add(trEncabezdo);

        bool _lineaSombreada = false;
        foreach (invTipoMateriaPrima _tipo in MetodosTipoMateriaPrima.ObtenerTodos(conZupla))
        {
            TableRow trProducto = new TableRow { BackColor = _lineaSombreada ? Color.FromName("#f1f1f1") : Color.Transparent };
            _lineaSombreada = !_lineaSombreada;
            trProducto.Cells.AddRange(new TableCell[]
                {
                    new TableCell
                    {
                        Text = _tipo.Descripcion,
                        ToolTip = _tipo.Id.ToString(),
                        BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Left
                    },
                });
            foreach (invAlmacen _almacen in _almacenes)
            {
                trProducto.Cells.Add(
                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) });
            }
            trProducto.Cells.Add(
                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(100) });
            tblResumen.Rows.Add(trProducto);
        }

        //// totales
        TableRow trTotales = new TableRow { BackColor = Color.FromName("#8db4e3") };
        trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }
            });
        foreach (invAlmacen _almacen in _almacenes)
        {
            trTotales.Cells.Add(
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right });
        }
        tblResumen.Rows.Add(trTotales);
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {

    }
}