using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Reportes_IndicadoresAnualesPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de indicadores anuales de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPS.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            for (int _ano = 2014; _ano <= hoy.Year; _ano++)
            {
                drpAno.Items.Add(new ListItem { Text = _ano.ToString(), Value = _ano.ToString() });
            }
            drpAno.SelectedIndex = drpAno.Items.Count - 1;
            drpMes.SelectedIndex = hoy.Month - 2;

            CargarDatos(new DateTime(Int16.Parse(drpAno.Text), Int16.Parse(drpMes.SelectedValue), DateTime.DaysInMonth(Int16.Parse(drpAno.Text), Int16.Parse(drpMes.SelectedValue))));
        }

        tblIndicadoresAnuales.ToolTip = hoy.Month == 1 ? (hoy.Year - 1).ToString() : hoy.Year.ToString();
    }

    private void RegistrarHHDisponibleMes(int pMes)
    {
        TextBox txtHHDisponibleMes = (TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[3]).Rows[7].Cells[pMes].Controls[0];

        decimal _hhDisponiblesMes = 0;
        if (decimal.TryParse(txtHHDisponibleMes.Text, out _hhDisponiblesMes) && _hhDisponiblesMes > 0)
        {
            if (txtHHDisponibleMes.ToolTip == "")
                MetodosHHDisponible.Insertar(new proHHDisponible { Ano = int.Parse(tblIndicadoresAnuales.ToolTip), Mes = pMes, IdPlanta = 1, HorasHombre = _hhDisponiblesMes, Usuario = User.Identity.Name.Split('\\').ElementAt(1) }, conZupla);
            else
                MetodosHHDisponible.Actualizar(new proHHDisponible { Id = int.Parse(txtHHDisponibleMes.ToolTip), Ano = int.Parse(tblIndicadoresAnuales.ToolTip), Mes = pMes, IdPlanta = 1, HorasHombre = _hhDisponiblesMes, Usuario = User.Identity.Name.Split('\\').ElementAt(1) }, conZupla);
        }
    }

    private void CargarDatos(DateTime pFecha)
    {
        decimal _sumaProgramado = 0;
        decimal _sumaFabricado = 0;
        decimal _sumaCajasDiaEmpacadoras = 0;
        decimal _sumaHHDisponibles = 0;
        decimal _sumaAusenciasSinVacaciones = 0;
        decimal _sumaHorasPermisoPerPostNatal = 0;
        decimal _sumaKgPSProcesados = 0;
        decimal _sumaKgJ600Transformados = 0;
        decimal _sumaKgJ600Procesados = 0;
        decimal _sumaDiasHabiles = 0;
        decimal _meses = 0;
        decimal _sumaDesperdicios = 0;
        decimal _sumaKGTransformadosLaminacion = 0;
        decimal _sumaKGUtilizable = 0;

        List<proHHDisponible> _horasHombreDisponiblePorAno = MetodosHHDisponible.BuscarPorAnoPlanta(pFecha.Year, 1, conZupla);
        List<proProduccionTemporal> _produccionesTemporal = MetodosProduccionTemporal.BuscarPorAnoPlanta(pFecha.Year, 1, conZupla);
        List<proProduccion> _produccionesDelAno = MetodosProduccion.BuscarPorAno(pFecha.Year, conZupla).Where(pro => pro.IdPlanta == 1).ToList();

        if (_produccionesDelAno.Count == 0)
            return;

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
        List<proProduccionFunparm> _produccionFunparmDeAno = MetodosProduccionFunparm.BuscarPorAnoPlanta(pFecha.Year, 1, conZupla);
        List<proProduccionEmpacador> _produccionDelAnoPorEmpacador = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionesDelAno.Select(pro => pro.Id).ToList(), conZupla);
        List<proProgramaProduccionMensual> _programaDelAno = MetodosProgramaProduccionMensual.BuscarPorAno(pFecha.Year, 1, conZupla);
        List<rrhhAusencia> _ausenciasDelAno = MetodosAusencia.BuscarPorAnoPlanta(pFecha.Year, 1, conZupla);
        List<proDesperdicio> _desperdicios = MetodosDesperdicio.BuscarPorAnoLaminadora(pFecha.Year, 3, conZupla);
        List<proProduccionBobinas> _produccionBobinas = MetodosProduccionBobinas.BuscarPorAnoLaminadora(pFecha.Year, 3, conZupla);
        List<proProduccionBobinasDetalle> _produccionBobinasDetalle = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinas.Select(pro => pro.Id).ToList(), conZupla);

        for (int _mes = 1; _mes <= 12; _mes++)
        {
            if (pFecha.Year < DateTime.Now.Year)
            { }
            else if (_mes > pFecha.Month && _mes != 1)
            {
                tblIndicadoresAnuales.Rows[1].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[2].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[3].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[4].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[5].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[6].Cells[_mes].Text = "";
                ((TextBox)tblIndicadoresAnuales.Rows[7].Cells[_mes].Controls[0]).Text = "";
                ((TextBox)tblIndicadoresAnuales.Rows[7].Cells[_mes].Controls[0]).ToolTip = "";
                tblIndicadoresAnuales.Rows[8].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[9].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[10].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[11].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[12].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[13].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[14].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[15].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[16].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[17].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[18].Cells[_mes].Text = "";
                tblIndicadoresAnuales.Rows[19].Cells[_mes].Text = "";
                continue;
            }

            _meses += 1;
            DateTime _mesAno = new DateTime(pFecha.Year, _mes, 1);
            List<proProduccion> _produccionDelMes = _produccionesDelAno.Where(pro => pro.Fecha.Month == _mes).ToList();
            if (_produccionDelMes.Count > 0)
            {
                List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDeAno.Where(pro => pro.Fecha.Month == _mes).ToList();
                List<proProduccionEmpacador> _produccionDelMesPorEmpacador = _produccionDelAnoPorEmpacador.Where(proEmp => _produccionesDelAno.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
                List<proProgramaProduccionMensual> _programaDelMes = _programaDelAno.Where(pro => pro.Mes == _mes).ToList();
                List<rrhhAusencia> _ausencias = _ausenciasDelAno.Where(aus => aus.Fecha.Month == _mes).ToList();
                List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
                List<proDesperdicio> _desperdiciosDelMes = _desperdicios.Where(des => des.Fecha.Month == _mes).ToList();
                List<proProduccionBobinas> _produccionBobinasDelMes = _produccionBobinas.Where(lam => lam.Fecha.Month == _mes).ToList();
                List<proProduccionBobinasDetalle> _produccionBobinasDetalleDelMes = _produccionBobinasDetalle.Where(pro => _produccionBobinasDelMes.Select(lam => lam.Id).Contains(pro.IdProduccionBobina)).ToList();
                //List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_mesAno.Month, _mesAno.Year, 1, conZupla);

                decimal _Programado = _programaDelMes.Sum(pro => (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
                                                                (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
                                                                (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
                                                                (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
                                                                (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
                decimal _Fabricado = _produccionDelMes.Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas);
                decimal _AusenciasSinVacaciones = _ausencias.Where(aus => aus.IdTipoAusencia != 4).Sum(aus => 8);//aus.IdTurno == 1 ? 9 : (aus.IdTurno == 3 ? 8 : (aus.IdTurno == 4 ? 7 : 0)));
                decimal _HorasPermisoPerPostNatal = _ausencias.Where(aus => aus.IdTipoAusencia == 3).Sum(aus => 8);//aus.IdTurno == 1 ? 9 : (aus.IdTurno == 3 ? 8 : (aus.IdTurno == 4 ? 7 : 0)));
                decimal _sumaEmpacadores = 0;
                //decimal _sumaFechas = _produccionDelMes.Where(pro => pro.Fecha.DayOfWeek != DayOfWeek.Saturday && pro.Fecha.DayOfWeek != DayOfWeek.Sunday).GroupBy(pro => pro.Fecha).Count();
                _produccionDelMes.GroupBy(pro => pro.Fecha).ToList().ForEach(pro =>
                {
                    _sumaEmpacadores += _produccionDelMesPorEmpacador.Where(proEmp => pro.Select(prod => prod.Id).Contains(proEmp.IdProduccion)).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                });
                int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
                DateTime _inicioMes = new DateTime(pFecha.Year, _mes, 1);
                ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
                decimal _sumaFechas = _diasSemana1 + _diasSemana2 + _diasSemana3 + _diasSemana4 + _diasSemana5;
                _sumaDiasHabiles += _sumaFechas;
                decimal _promedioEmpacadoresPorDia = _sumaEmpacadores / _sumaFechas;
                decimal _promedioCajasDiaEmpacadoras = _sumaFechas > 0 && _promedioEmpacadoresPorDia > 0 ? (_produccionDelMes.Sum(pro => pro.CajasBulto) / _sumaFechas) /
                    _promedioEmpacadoresPorDia : 0;
                decimal _totalDesperdicios = _desperdiciosDelMes.Sum(des => des.Peso);
                decimal _totalKGTransformadosLaminacion = _produccionBobinasDetalleDelMes.Sum(pro => pro.Peso.HasValue ? pro.Peso.Value : 0);

                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
                    foreach (proPesoProm _peso in _pesosProm)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
                        //decimal _pesoCajaBolsa = _productos.Any(pro => pro.Id == _pro.IdProducto && pro.KgCajaBolsa.HasValue) ? 
                        //decimal.Parse(_productos.Where(pro => pro.Id == _pro.IdProducto).Select(pro => pro.KgCajaBolsa).Single().Value.ToString()) : 0;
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
                foreach (proProduccionFunparm _pro in _produccionFunparmDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasProducidas;

                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorProduccionFunparm(_pro.Id, conZupla);
                    foreach (proPesoProm _peso in _pesosProm)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
                        //decimal _pesoCajaBolsa = _productos.Any(pro => pro.Id == _pro.IdProducto && pro.KgCajaBolsa.HasValue) ? 
                        //decimal.Parse(_productos.Where(pro => pro.Id == _pro.IdProducto).Select(pro => pro.KgCajaBolsa).Single().Value.ToString()) : 0;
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

                decimal _totalEntregadoPS = 0;
                decimal _totalEntregadoJ600 = 0;
                decimal _totalKGUtilizables = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalKGReal = 0;
                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        var _especificacionesParaElProducto = _especificaciones
                            .Where(esp => esp.IdProducto == _producto.Id && esp.FechaVigencia <= new DateTime(_mesAno.Year, _mesAno.Month, DateTime.DaysInMonth(_mesAno.Year, _mesAno.Month)))
                            .OrderByDescending(esp => esp.FechaVigencia);

                        //proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto == _producto.Id).FirstOrDefault();
                        //decimal _cajasProgramadas = _programa != null ?
                        //                            ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                        //                            (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                        //                            (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                        //                            (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                        //                            (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                        //                            0;
                        //decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                        //decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                        //decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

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
                        _totalKGReal += _totalFecha;
                        if (_mes == 5)
                        {

                        }

                        //// suma el utilizable de la bobina según producto
                        _totalKGUtilizables += _especificacionesParaElProducto.Count() > 0 ?
                            _produccionBobinasDetalleDelMes.Where(lamDet => lamDet.IdProducto == _producto.Id)
                            .Sum(lamDet =>
                                lamDet.Peso
                                *
                                _especificacionesParaElProducto.First().AprovechamientoDeBobina / 100
                                ).Value :
                                0;
                    }
                    _totalEntregadoPS += new string[] { "VASOS", "HELADERIA", "TAPAS" }.Contains(_categoria.CodigoCategoria) ? _totalKGReal : 0;
                    _totalEntregadoJ600 += new string[] { "PITILLOS" }.Contains(_categoria.CodigoCategoria) ? _totalKGReal : 0;
                }

                List<proProduccionTemporal> _produccionesTemporalDelMes = _produccionesTemporal.Where(pro => pro.Fecha.Month == _mes).ToList();

                tblIndicadoresAnuales.Rows[1].Cells[_mes].Text = string.Format("{0:n0}", _Programado);
                tblIndicadoresAnuales.Rows[2].Cells[_mes].Text = string.Format("{0:n0}", _Fabricado);
                tblIndicadoresAnuales.Rows[3].Cells[_mes].Text = _Programado > 0 ? string.Format("{0:p}", _Fabricado /
                    _Programado) : "";
                tblIndicadoresAnuales.Rows[4].Cells[_mes].Text = string.Format("{0:n0}", _Fabricado -
                                                                                         _Programado);
                tblIndicadoresAnuales.Rows[5].Cells[_mes].Text = string.Format("{0:n2}", _produccionDelMes.Sum(pro => pro.CajasBulto) / _produccionDelMes.Where(pro => pro.Fecha.DayOfWeek != DayOfWeek.Saturday && pro.Fecha.DayOfWeek != DayOfWeek.Sunday).GroupBy(pro => pro.Fecha).Count());
                tblIndicadoresAnuales.Rows[6].Cells[_mes].Text = string.Format("{0:n2}", _promedioCajasDiaEmpacadoras);
                tblIndicadoresAnuales.Rows[6].Visible = false;
                ((TextBox)tblIndicadoresAnuales.Rows[7].Cells[_mes].Controls[0]).Text = _horasHombreDisponiblePorAno.Any(hh => hh.Mes == _mes) ?
                    string.Format("{0:n0}", _horasHombreDisponiblePorAno.Where(hh => hh.Mes == _mes).Select(hh => hh.HorasHombre).First()) :
                    "";
                ((TextBox)tblIndicadoresAnuales.Rows[7].Cells[_mes].Controls[0]).ToolTip = _horasHombreDisponiblePorAno.Any(hh => hh.Mes == _mes) ?
                    _horasHombreDisponiblePorAno.Where(hh => hh.Mes == _mes).Select(hh => hh.Id).First().ToString() :
                    "";
                tblIndicadoresAnuales.Rows[8].Cells[_mes].Text = string.Format("{0:n0}", _AusenciasSinVacaciones);
                tblIndicadoresAnuales.Rows[9].Cells[_mes].Text = _horasHombreDisponiblePorAno.Any(hh => hh.Mes == _mes) ?
                    string.Format("{0:p}", _AusenciasSinVacaciones / _horasHombreDisponiblePorAno.Where(hh => hh.Mes == _mes).Select(hh => hh.HorasHombre).First()) :
                    "";
                tblIndicadoresAnuales.Rows[10].Cells[_mes].Text = string.Format("{0:n0}", _HorasPermisoPerPostNatal);
                tblIndicadoresAnuales.Rows[10].Visible = false;
                tblIndicadoresAnuales.Rows[11].Cells[_mes].Text = string.Format("{0:n2}", _totalDesperdicios);
                tblIndicadoresAnuales.Rows[12].Cells[_mes].Text = _totalDesperdicios > 0 ? string.Format("{0:p}", _totalKGTransformadosLaminacion / (_totalKGTransformadosLaminacion + _totalDesperdicios)) : "";
                tblIndicadoresAnuales.Rows[13].Cells[_mes].Text = string.Format("{0:n2}", _totalKGUtilizables);
                tblIndicadoresAnuales.Rows[14].Cells[_mes].Text = string.Format("{0:n2}", _totalEntregadoPS);
                tblIndicadoresAnuales.Rows[15].Cells[_mes].Text = _totalEntregadoPS > 0 ? string.Format("{0:p}", _totalKGUtilizables / _totalEntregadoPS) : "";
                tblIndicadoresAnuales.Rows[16].Cells[_mes].Text = string.Format("{0:n2}", _produccionesTemporal.Where(pro => pro.Fecha.Month == _mes).Sum(pro => pro.SacosDeJ600) * 25);
                tblIndicadoresAnuales.Rows[17].Cells[_mes].Text = string.Format("{0:n2}", _totalEntregadoJ600);
                tblIndicadoresAnuales.Rows[18].Cells[_mes].Text = _totalEntregadoJ600 > 0 ? string.Format("{0:p}", _totalEntregadoJ600 / (_produccionesTemporalDelMes.Sum(pro => pro.SacosDeJ600) * 25)) : "";
                tblIndicadoresAnuales.Rows[19].Cells[_mes].Text = string.Format("{0:n0}", _sumaFechas);

                _sumaProgramado += _Programado;
                _sumaFabricado += _Fabricado;
                _sumaCajasDiaEmpacadoras += _promedioCajasDiaEmpacadoras;
                //_sumaHHDisponibles += _HHDisponibles;
                _sumaHHDisponibles += _horasHombreDisponiblePorAno.Any(hh => hh.Mes == _mes) ?
                    _horasHombreDisponiblePorAno.Where(hh => hh.Mes == _mes).Select(hh => hh.HorasHombre).First() :
                    0;
                _sumaAusenciasSinVacaciones += _AusenciasSinVacaciones;
                _sumaHorasPermisoPerPostNatal += _HorasPermisoPerPostNatal;
                _sumaKgPSProcesados += _totalEntregadoPS;
                _sumaKgJ600Procesados += (decimal)_produccionesTemporal.Where(pro => pro.Fecha.Month == _mes).Sum(pro => pro.SacosDeJ600) * 25;
                _sumaKgJ600Transformados += _totalEntregadoJ600;
                _sumaDesperdicios += _totalDesperdicios;
                _sumaKGTransformadosLaminacion = _totalKGTransformadosLaminacion;
                _sumaKGUtilizable += _totalKGUtilizables;
            }
            else
            {
                for (int _linea = 1; _linea < tblIndicadoresAnuales.Rows.Count - 2; _linea++)
                {
                    tblIndicadoresAnuales.Rows[_linea].Cells[_mes].Text = "";
                }
            }
        }

        tblIndicadoresAnuales.Rows[1].Cells[13].Text = string.Format("{0:n0}", _sumaProgramado);
        tblIndicadoresAnuales.Rows[2].Cells[13].Text = string.Format("{0:n0}", _sumaFabricado);
        tblIndicadoresAnuales.Rows[3].Cells[13].Text = _sumaProgramado > 0 ? string.Format("{0:p}", _sumaFabricado / _sumaProgramado) : "";
        tblIndicadoresAnuales.Rows[4].Cells[13].Text = string.Format("{0:n0}", _sumaFabricado - _sumaProgramado);
        tblIndicadoresAnuales.Rows[5].Cells[13].Text = string.Format("{0:n2}", _sumaFabricado / _sumaDiasHabiles);
        tblIndicadoresAnuales.Rows[6].Cells[13].Text = string.Format("{0:n2}", _sumaCajasDiaEmpacadoras / _meses);
        tblIndicadoresAnuales.Rows[7].Cells[13].Text = _sumaHHDisponibles > 0 ? string.Format("{0:n0}", _sumaHHDisponibles) : "";
        tblIndicadoresAnuales.Rows[8].Cells[13].Text = string.Format("{0:n0}", _sumaAusenciasSinVacaciones);
        tblIndicadoresAnuales.Rows[9].Cells[13].Text = _sumaHHDisponibles > 0 ? string.Format("{0:p}", _sumaAusenciasSinVacaciones / _sumaHHDisponibles) : "";
        tblIndicadoresAnuales.Rows[10].Cells[13].Text = string.Format("{0:n0}", _sumaHorasPermisoPerPostNatal);
        tblIndicadoresAnuales.Rows[11].Cells[13].Text = string.Format("{0:n2}", _sumaDesperdicios);
        tblIndicadoresAnuales.Rows[12].Cells[13].Text = _sumaKGTransformadosLaminacion > 0 || _sumaDesperdicios > 0 ? string.Format("{0:p}", _sumaKGTransformadosLaminacion / (_sumaKGTransformadosLaminacion + _sumaDesperdicios)) : "";
        tblIndicadoresAnuales.Rows[13].Cells[13].Text = string.Format("{0:n2}", _sumaKGUtilizable);
        tblIndicadoresAnuales.Rows[14].Cells[13].Text = string.Format("{0:n2}", _sumaKgPSProcesados);
        tblIndicadoresAnuales.Rows[15].Cells[13].Text = string.Format("{0:p}", _sumaKGUtilizable / _sumaKgPSProcesados);
        tblIndicadoresAnuales.Rows[16].Cells[13].Text = string.Format("{0:n2}", _sumaKgJ600Procesados);
        tblIndicadoresAnuales.Rows[17].Cells[13].Text = string.Format("{0:n2}", _sumaKgJ600Transformados);
        tblIndicadoresAnuales.Rows[18].Cells[13].Text = _sumaKgJ600Procesados > 0 ? string.Format("{0:p}", _sumaKgJ600Transformados / _sumaKgJ600Procesados) : "";
        tblIndicadoresAnuales.Rows[19].Cells[13].Text = string.Format("{0:n0}", _sumaDiasHabiles);
    }

    protected void txtHHDisponibles_TextChanged(object sender, EventArgs e)
    {
        int _indiceDeColumna = tblIndicadoresAnuales.Rows[7].Cells.GetCellIndex((TableCell)((Control)sender).Parent);
        CalcularPorcentajeAusentismo(_indiceDeColumna);
        CalcularHHDisponiblesAnual();
        CalcularAusentismoAnual();

        RegistrarHHDisponibleMes(_indiceDeColumna);
    }

    private void CalcularHHDisponiblesAnual()
    {
        decimal _sumaHHDisponibles = 0;
        for (int _mes = 1; _mes <= 12; _mes++)
        {
            decimal _hhDisponiblesMes = 0;
            if (decimal.TryParse(((TextBox)tblIndicadoresAnuales.Rows[7].Cells[_mes].Controls[0]).Text, out _hhDisponiblesMes))
            {
                _sumaHHDisponibles += _hhDisponiblesMes;
            }
        }

        tblIndicadoresAnuales.Rows[7].Cells[13].Text = string.Format("{0:n0}", _sumaHHDisponibles);
    }

    private void CalcularAusentismoAnual()
    {
        //decimal _meses = 0;
        //decimal _sumaAusentismo = 0;
        //for (int _mes = 1; _mes <= 12; _mes++)
        //{
        //    decimal _ausentismoMes = 0;
        //    if (decimal.TryParse(tblIndicadoresAnuales.Rows[9].Cells[_mes].Text.Replace(" %", "").Replace(",", "."), out _ausentismoMes))
        //    {
        //        _meses += 1;
        //        _sumaAusentismo += _ausentismoMes;
        //    }
        //}
        decimal _hhDisponbles = 0;
        decimal _horasAusencia = 0;

        decimal.TryParse(tblIndicadoresAnuales.Rows[7].Cells[13].Text.Replace(".", ""), out _hhDisponbles);
        decimal.TryParse(tblIndicadoresAnuales.Rows[8].Cells[13].Text.Replace(".", ""), out _horasAusencia);

        tblIndicadoresAnuales.Rows[9].Cells[13].Text = _hhDisponbles > 0 ? string.Format("{0:p}", _horasAusencia / _hhDisponbles) : "";
    }

    private void CalcularPorcentajeAusentismo(int pIndiceDeColumna)
    {
        decimal _hhDisponibles = 0;
        decimal _horasAusencias = 0;

        decimal.TryParse(((TextBox)tblIndicadoresAnuales.Rows[7].Cells[pIndiceDeColumna].Controls[0]).Text, out _hhDisponibles);
        decimal.TryParse(tblIndicadoresAnuales.Rows[8].Cells[pIndiceDeColumna].Text, out _horasAusencias);

        tblIndicadoresAnuales.Rows[9].Cells[pIndiceDeColumna].Text = _hhDisponibles > 0 ? string.Format("{0:p}", _horasAusencias / _hhDisponibles) : "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[1].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[1].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(1);
            CalcularPorcentajeAusentismo(1);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[2].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[2].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(2);
            CalcularPorcentajeAusentismo(2);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[3].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[3].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(3);
            CalcularPorcentajeAusentismo(3);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[4].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[4].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(4);
            CalcularPorcentajeAusentismo(4);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[5].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[5].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(5);
            CalcularPorcentajeAusentismo(5);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[6].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[6].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(6);
            CalcularPorcentajeAusentismo(6);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[7].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[7].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(7);
            CalcularPorcentajeAusentismo(7);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[8].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[8].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(8);
            CalcularPorcentajeAusentismo(8);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[9].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[9].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(9);
            CalcularPorcentajeAusentismo(9);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[10].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[10].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(10);
            CalcularPorcentajeAusentismo(10);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[11].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[11].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(11);
            CalcularPorcentajeAusentismo(11);
        }
        if (((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[12].Controls[0]).Text != "" ||
            ((TextBox)((Table)Page.Form.Controls[10].Controls[3].Controls[0].Controls[1]).Rows[7].Cells[12].Controls[0]).ToolTip != "")
        {
            RegistrarHHDisponibleMes(12);
            CalcularPorcentajeAusentismo(12);
        }

        CalcularHHDisponiblesAnual();
        CalcularAusentismoAnual();
    }

    protected void drpAno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos(new DateTime(Int16.Parse(drpAno.Text), Int16.Parse(drpMes.SelectedValue), DateTime.DaysInMonth(Int16.Parse(drpAno.Text), Int16.Parse(drpMes.SelectedValue))));
        //CargarDatos(new DateTime(int.Parse(drpAno.SelectedValue), 12, 31));
    }
}