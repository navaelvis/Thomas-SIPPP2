using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_ProduccionMensualPorProductoPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen mensual de producción de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPP.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\ftorrealba" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (System.Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            txtFecha.Text = hoy.AddDays(-1).ToShortDateString();
            CargarProduccion();
        }
    }

    private void CargarProduccion()
    {
        Dictionary<string, DTOResumenCategoria> dicResumen = new Dictionary<string, DTOResumenCategoria>();

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);

        //// busca la producción del mes /////
        DateTime _inicioMes = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFecha.Text), 4, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla);
        List<proProgramaProduccionDiaria> _programaProduccionDiaria = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla)
            .Where(pro => pro.Fecha <= DateTime.Parse(txtFecha.Text)).ToList();

        //// revisa los pesos promedio
        foreach (proProduccion _pro in _produccion)
        {
            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
            _dtoPesoProm.IdProduccion = _pro.Id;
            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
            _dtoPesoProm.Fecha = _pro.Fecha;
            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

            List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
            foreach (proPesoProm _peso in _pesosProm)
            {
                decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                    decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                   .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value).Last().ToString()) :
                    0;
                //decimal _pesoCajaBolsa = _productos.Any(pro => pro.Id == _pro.IdProducto && pro.KgCajaBolsa.HasValue) ? decimal.Parse(_productos.Where(pro => pro.Id == _pro.IdProducto).Select(pro => pro.KgCajaBolsa).Single().Value.ToString()) : 0;
                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje1.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje2.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje3.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje4.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje5.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje6.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje7.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje8.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje9.Value - _pesoCajaBolsa, 2); }
                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje10.Value - _pesoCajaBolsa, 2); }
            }

            _DtoPesoPromDiario.Add(_dtoPesoProm);
        }

        foreach (proCategoria _categoria in _categorias)
        {
            decimal _totalProgramado = 0;
            decimal _totalFabricadas = 0;
            decimal _totalKGReal = 0;
            decimal _totalKGReferencia = 0;

            List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
            List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();
            var productosConProgramaEnCategoria = _programaProduccion.Select(prg => prg.IdProducto)
                                                                     .Distinct()
                                                                     .Count(prg => _productosEnCategoria.Select(p => p.Id).Contains(prg));
	        var productosConProduccionEnCategoria = _produccion.Where(p => p.IdProducto.HasValue && p.CajasBulto > 0).Select(p => p.IdProducto.Value).Distinct().Count(p => _productosEnCategoria.Any(p1 => p1.Id == p));

            TableCell tcCategoria = new TableCell { Text = _categoria.CodigoCategoria, VerticalAlign = VerticalAlign.Middle, HorizontalAlign = HorizontalAlign.Center, RowSpan = productosConProgramaEnCategoria, BorderWidth = new Unit(1), BorderColor = Color.Black };

            bool categoriaAgregada = false;

            foreach (proProducto _producto in _productosEnCategoria)
            {

                decimal _cajasFabricadas = _produccion.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);
                if (_cajasFabricadas == 0)
                    continue;

                proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto == _producto.Id).FirstOrDefault();
                
                decimal _cajasProgramadas = _programaProduccionDiaria.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha <= DateTime.Parse(txtFecha.Text)).Sum(pro => pro.Cajas);
                
                decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

                var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                decimal _totalPeso = 0;
                int _cantidadPesos = 0;
                decimal _totalFecha = 0;
                int _cajasFabricadasFecha = 0;
                foreach (var _dto in _Dtos)
                {
                    _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
                    _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
                    _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                    _totalFecha += _cantidadPesos > 0 ? Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha : 0;
                }
                decimal _totalKgReal = _totalFecha;
                decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id && DateTime.Parse(txtFecha.Text) >= esp.FechaVigencia).OrderByDescending(esp => esp.FechaVigencia)
                                                                                                   .Select(esp => esp.KgCaja.Value.ToString()).FirstOrDefault());
                //decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_producto.KgCaja.Value.ToString());

                //// tblProductos
                TableRow trProducto = new TableRow();
                //// tcProducto
                TableCell tcReferencia = new TableCell { Text = _producto.CodigoProducto, Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black };
                //if (_productosEnCategoria.IndexOf(_producto) == 0)
                //    trProducto.Cells.Add(tcCategoria);
                if (!categoriaAgregada)
                {
                    trProducto.Cells.Add(tcCategoria);
                    categoriaAgregada = !categoriaAgregada;
                }
                trProducto.Cells.Add(tcReferencia);
                //// tcCajasProgramadas
                TableCell tcCajasProgramadas = new TableCell { Text = (_cajasProgramadas > 0 || _cajasFabricadas > 0) ? string.Format("{0:n0}", _cajasProgramadas) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcCajasProgramadas);
                //// tcCajasFabricadas
                TableCell tcCajasFabricadas = new TableCell { Text = (_cajasProgramadas > 0 || _cajasFabricadas > 0) ? string.Format("{0:n0}", _cajasFabricadas) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcCajasFabricadas);
                //// tcDiferencia
                TableCell tcDiferencia = new TableCell { Text = (_cajasProgramadas > 0 || _cajasFabricadas > 0) ? string.Format("{0:n0}", _diferencia) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcDiferencia);
                //// tcEficaciaProducto
                TableCell tcEficaciaProducto = new TableCell { Text = _cajasProgramadas > 0 ? string.Format("{0:p}", _eficaciaProducto) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcEficaciaProducto);
                //// tcTotalKgReal
                TableCell tcTotalKgReal = new TableCell { Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", Math.Round(_totalKgReal, 2)) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcTotalKgReal);
                //// tcTotalKgRef
                TableCell tcTotalKgRef = new TableCell { Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", Math.Round(_totalKgReferencia, 2)) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcTotalKgRef);
                //// tcDiferenciaKg
                TableCell tcDiferenciaKg = new TableCell { Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", (_totalKgReal - _totalKgReferencia)) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcDiferenciaKg);
                ////// tcBsfExceso
                //TableCell tcBsFExceso = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                //trProducto.Cells.Add(tcBsFExceso);
                //// tcPromRefNominalCaja
                double _kgCaja = _especificaciones.Where(esp => esp.IdProducto == _producto.Id && DateTime.Parse(txtFecha.Text) >= esp.FechaVigencia).OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja.Value)
                                                   .First();
                TableCell tcPromRefNominalCaja = new TableCell { Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", _kgCaja) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcPromRefNominalCaja);
                //// tcRangoRefCaja
                var _diferenciaPorcentual = _especificaciones.Where(esp => esp.IdProducto == _producto.Id && DateTime.Parse(txtFecha.Text) >= esp.FechaVigencia).OrderByDescending(esp => esp.FechaVigencia).FirstOrDefault();
                TableCell tcRangoRefCaja = new TableCell { Text = _cajasFabricadas > 0 && _diferenciaPorcentual != null ? string.Format("{0:n2}", Math.Round((decimal)_kgCaja * (100 - _diferenciaPorcentual.DiferenciaPorcentual) / 100, 2, MidpointRounding.ToEven)) + " - " + string.Format("{0:n2}", (decimal)_kgCaja * (100 + _diferenciaPorcentual.DiferenciaPorcentual) / 100) : "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcRangoRefCaja);
                //// tcPesoRealPromCaja
                TableCell tcPesoRealPromCaja = new TableCell
                {
                    Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", _totalKgReal / _cajasFabricadas) : "",
                    Wrap = false,
                    BorderWidth = new Unit(1),
                    BorderColor = Color.Black,
                    HorizontalAlign = HorizontalAlign.Center,
                    ForeColor = _cajasFabricadas > 0 &&
                                ((decimal)(_totalKgReal / _cajasFabricadas) < Math.Round((decimal)_kgCaja * (100 - _diferenciaPorcentual.DiferenciaPorcentual) / 100, 2, MidpointRounding.ToEven) ||
                                (decimal)(_totalKgReal / _cajasFabricadas) > (decimal)_kgCaja * (100 + _diferenciaPorcentual.DiferenciaPorcentual) / 100) ?
                                Color.Red : Color.Black
                };
                trProducto.Cells.Add(tcPesoRealPromCaja);

                if (_maquinasProducto.Any(maq => maq.IdProducto == _producto.Id))
                    tblProductos.Rows.Add(trProducto);

                ////// tblCaracteristicas
                //TableCell tcPesoRef = new TableCell { ID = "tcPesoRef" + _producto.CodigoProducto, Text = string.Format("{0:f2}", _producto.KgCaja), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableCell tcPesoRefEstuche = new TableCell { ID = "tcPesoRefEstuche" + _producto.CodigoProducto, Text = string.Format("{0:f1}", _producto.GrEstuche), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableCell tcPesoCajaBolsa = new TableCell { ID = "tcPesoCajaBolsa" + _producto.CodigoProducto, Text = _producto.KgCajaBolsa.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableCell tcProductosEstuche = new TableCell { ID = "tcProductosEstuche" + _producto.CodigoProducto, Text = _producto.ProductoEstuche.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableCell tcEstuchesCaja = new TableCell { ID = "tcEstuchesCaja" + _producto.CodigoProducto, Text = _producto.EstucheCaja.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableCell tcProductosCaja = new TableCell { ID = "tcProductosCaja" + _producto.CodigoProducto, Text = (_producto.ProductoEstuche * _producto.EstucheCaja).ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                //TableRow trCaracteristicas = new TableRow();
                //trCaracteristicas.Cells.AddRange(new TableCell[] { tcPesoRef, tcPesoRefEstuche, tcPesoCajaBolsa, tcProductosEstuche, tcEstuchesCaja, tcProductosCaja });
                //tblCaracteristicas.Rows.Add(trCaracteristicas);

                _totalProgramado += _cajasProgramadas;
                _totalFabricadas += _cajasFabricadas;
                _totalKGReal += _totalKgReal;
                _totalKGReferencia += _totalKgReferencia;
            }

            if (_productosEnCategoria.Count == 0)
                continue;
            TableRow tr1 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
            tr1.Cells.AddRange(new TableCell[] { new TableCell { Text = "Total " + _categoria.CodigoCategoria, Height = new Unit(10), ColumnSpan = 2 },
                                                 new TableCell { Text = string.Format("{0:n0}", _totalProgramado), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = string.Format("{0:n0}", _totalFabricadas), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = string.Format("{0:n0}", _totalFabricadas - _totalProgramado), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = _totalProgramado > 0 ? string.Format("{0:p}", _totalFabricadas / _totalProgramado) : "0", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = string.Format("{0:n2}", _totalKGReal), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = string.Format("{0:n2}", _totalKGReferencia), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { Text = string.Format("{0:n2}", _totalKGReal - _totalKGReferencia), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                 new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }});
            tblProductos.Rows.Add(tr1);

            if (dicResumen.ContainsKey(_categoria.CodigoCategoria))
            {
                var categoria = dicResumen[_categoria.CodigoCategoria];
                categoria.Programadas += _totalProgramado;
                categoria.Fabricadas += _totalFabricadas;
                categoria.Diferencias += _totalFabricadas - _totalProgramado;
                categoria.Eficacia += _totalProgramado > 0 ? _totalFabricadas / _totalProgramado : 0;
                categoria.KgEntregados += _totalKGReal;
                categoria.PesoPromedioReal += _totalFabricadas > 0 ? _totalKGReal / _totalFabricadas : 0;
                categoria.KgReferencia += _totalKGReferencia;
                categoria.PesoPromedioReferencia += _totalFabricadas > 0 ? _totalKGReferencia / _totalFabricadas : 0;
                categoria.DiferenciaKg += _totalKGReal - _totalKGReferencia;
                categoria.DiferenciaPorcentual += _totalKGReferencia > 0 ? (_totalKGReal - _totalKGReferencia) / _totalKGReferencia : 0;
            }
            else
            {
                DTOResumenCategoria categoria = new DTOResumenCategoria
                {
                    Programadas = _totalProgramado,
                    Fabricadas = _totalFabricadas,
                    Diferencias = _totalFabricadas - _totalProgramado,
                    Eficacia = _totalProgramado > 0 ? _totalFabricadas / _totalProgramado : 0,
                    KgEntregados = _totalKGReal,
                    PesoPromedioReal = _totalFabricadas > 0 ? _totalKGReal / _totalFabricadas : 0,
                    KgReferencia = _totalKGReferencia,
                    PesoPromedioReferencia = _totalFabricadas > 0 ? _totalKGReferencia / _totalFabricadas : 0,
                    DiferenciaKg = _totalKGReal - _totalKGReferencia,
                    DiferenciaPorcentual = _totalKGReferencia > 0 ? (_totalKGReal - _totalKGReferencia) / _totalKGReferencia : 0
                };

                dicResumen.Add(_categoria.CodigoCategoria, categoria);

            }
        }

        decimal totalProgramado = 0;
        decimal totalFabricadas = 0;

        foreach (var categoria in dicResumen)
        {
            totalProgramado += categoria.Value.Programadas;
            totalFabricadas += categoria.Value.Fabricadas;

            TableRow trMateriaPrima = new TableRow { BorderWidth = new Unit(1) };
            trMateriaPrima.Cells.AddRange(new TableCell[] { new TableCell { Text = categoria.Key, Height = new Unit(10), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = string.Format("{0:n0}", categoria.Value.Programadas), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = string.Format("{0:n0}", categoria.Value.Fabricadas), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = string.Format("{0:n0}", categoria.Value.Diferencias), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.Eficacia != 0 ? string.Format("{0:p}", categoria.Value.Eficacia) : "0", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.KgEntregados > 0 ? string.Format("{0:n2}", categoria.Value.KgEntregados) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.PesoPromedioReal != 0 ? string.Format("{0:n2}", categoria.Value.PesoPromedioReal) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.KgEntregados > 0 ? string.Format("{0:n2}", categoria.Value.KgReferencia) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.PesoPromedioReferencia != 0 ? string.Format("{0:n2}", categoria.Value.PesoPromedioReferencia) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.KgEntregados > 0 ? string.Format("{0:n2}", categoria.Value.DiferenciaKg) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                              new TableCell { Text = categoria.Value.DiferenciaPorcentual != 0 ? string.Format("{0:p}", categoria.Value.DiferenciaPorcentual) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });
            tblMateriaPrima.Rows.Add(trMateriaPrima);
        }

        TableRow trTotalMateriaPrima = new TableRow { BorderWidth = new Unit(1), BackColor = Color.FromName("#00b0f0") };
        trTotalMateriaPrima.Cells.AddRange(new TableCell[] { new TableCell { Text = "TOTAL", Height = new Unit(10), HorizontalAlign = HorizontalAlign.Center },
                                                             new TableCell { Text = string.Format("{0:n0}", totalProgramado), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                             new TableCell { Text = string.Format("{0:n0}", totalFabricadas), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                             new TableCell { Text = string.Format("{0:n0}", (totalFabricadas) - (totalProgramado)), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                             new TableCell { Text = totalProgramado > 0 ? string.Format("{0:p}", (totalFabricadas) / (totalProgramado)) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
        tblMateriaPrima.Rows.Add(trTotalMateriaPrima);
    }

    private void CalcularDiasHabilesPorSemana(DateTime pInicioMes, ref int _diasSemama1, ref int _diasSemama2, ref int _diasSemama3, ref int _diasSemama4, ref int _diasSemama5)
    {
        //DateTime _ultimoMes = DateTime.Now;
        DateTime _ultimoMes = pInicioMes.AddDays(DateTime.DaysInMonth(pInicioMes.Year, pInicioMes.Month) - 1);
        if (pInicioMes.DayOfWeek <= DayOfWeek.Monday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
            _diasSemama1 = 5;
        else
            _diasSemama1 = 6 - (int)pInicioMes.DayOfWeek;
        if (_ultimoMes.DayOfWeek < DayOfWeek.Monday)
            _diasSemama5 = 0;
        else if (_ultimoMes.DayOfWeek > DayOfWeek.Friday)
            _diasSemama5 = 5;
        else
            _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
        if (pInicioMes.DayOfWeek == DayOfWeek.Sunday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
        {
            if (_ultimoMes.Day >= 30)
            {
                _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
            }
            else
                _diasSemama5 = 0;
        }

        DateTime _ultSemana1 = pInicioMes.DayOfWeek == DayOfWeek.Saturday ? pInicioMes.AddDays(2 + _diasSemama1 - 1) : pInicioMes.AddDays(_diasSemama1 - 1);
        DateTime _ultSemana2 = _ultSemana1.AddDays(2 + _diasSemama2);
        DateTime _ultSemana3 = _ultSemana2.AddDays(2 + _diasSemama3);
        DateTime _ultSemana4 = _ultSemana3.AddDays(2 + _diasSemama4);
        DateTime _ultSemana5 = _ultSemana4.AddDays(2 + _diasSemama5);
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).OrderByDescending(cal => cal.Fecha).ToList();
        foreach (proCalendario _cal in _calendario)
        {
            if (pInicioMes.Month == _cal.Fecha.Month)
            {
                if (_ultSemana1.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama1 -= 1;
                }
                else if (_ultSemana2.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama2 -= 1;
                }
                else if (_ultSemana3.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama3 -= 1;
                }
                else if (_ultSemana4.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama4 -= 1;
                }
                else if (_ultSemana5.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama5 -= 1;
                }
            }
        }
    }

    private void TotalizarResumen()
    {

    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        DateTime _fechaHasta = DateTime.Parse(txtFecha.Text);
        txtAno.Text = _fechaHasta.Year.ToString();
        drpMes.SelectedIndex = drpMes.Items.IndexOf(drpMes.Items.FindByText(((Mes)_fechaHasta.Month + 100).ToString()));

        CargarProduccion();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFecha.Text = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)).ToShortDateString();
        CargarProduccion();
    }
}

public class DTOResumenCategoria
{
    public decimal Programadas { get; set; }
    public decimal Fabricadas { get; set; }
    public decimal Diferencias { get; set; }
    public decimal Eficacia { get; set; }
    public decimal KgEntregados { get; set; }
    public decimal PesoPromedioReal { get; set; }
    public decimal KgReferencia { get; set; }
    public decimal PesoPromedioReferencia { get; set; }
    public decimal DiferenciaKg { get; set; }
    public decimal DiferenciaPorcentual { get; set; }
}