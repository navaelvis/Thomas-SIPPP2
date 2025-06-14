using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_TableroIndicadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Indicadores de gestión de plantas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.TableroIndicadores.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            txtFechaProgramadasAlPS.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPS.Text = hoy.AddDays(-1).ToShortDateString();

            txtFechaProgramadasAlPP.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPP.Text = hoy.AddDays(-1).ToShortDateString();

            txtFechaProgramadasAlPP2.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPP2.Text = hoy.AddDays(-1).ToShortDateString();

            CargarTodasProduccion();
        }
    }

    private void CargarProduccionPS()
    {
        LimpiarTablaPS();

        if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
            return;

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = DateTime.Parse(txtFechaProgramadasAlPS.Text);
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelMes = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 1, conZupla);
        List<proProduccionFunparm> _produccionFunparmDelMes = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 1, conZupla);
        //List<proProduccion> _produccionDelMes = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla) :
        //                                                                          MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 1, conZupla);
        //List<proProduccionFunparm> _produccionFunparmDelMes = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla) :
        //                                                                                        MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 1, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla);
        List<proProduccionBobinas> _produccionBobinasWelex1 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 3, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPS.Text).Date).ToList();
        List<proProduccionBobinas> _produccionBobinasWelex2 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 4, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPS.Text).Date).ToList();
        List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex1 = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinasWelex1.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex2 = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinasWelex2.Select(pro => pro.Id).ToList(), conZupla);

        if (_produccionDelMes.Count() > 0 && _programaProduccion.Count > 0)
        {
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
                    decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                        decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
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
                    decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                        decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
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

            decimal _totalProgramadoMes = 0;
            decimal _totalFabricadasAl = 0;
            decimal _totalKGRealEstireno = 0;
            decimal _totalKGRealJ600 = 0;
            decimal _totalBobinasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Count();
            decimal _totalBobinasMalasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => !pro.Peso.HasValue).Count();
            decimal _totalKGProcesadosWelex1 = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
            decimal _totalHorasProduccionBobinasWelex1 = (decimal)_produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue)
                                                                                                 .Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
                                                                                                             pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
                                                                                                             pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
            decimal _totalBobinasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Count();
            decimal _totalBobinasMalasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => !pro.Peso.HasValue).Count();
            decimal _totalKGProcesadosWelex2 = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
            var a = _produccionBobinasDetalleWelex2.Where(pro => new int[] { 10, 15 }.Contains(pro.IdProducto.Value) && new int[] { 3, 6 }.Contains(pro.NumeroBobina.Value)).Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours });
            var temp = a.Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour == 0 && pro.HoraInicio.Value.Hour > 21 ?
                                                                                                             pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
                                                                                                             pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
            decimal _totalHorasProduccionBobinasWelex2 = (decimal)_produccionBobinasDetalleWelex2.Sum(pro => pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
                                                                                                             pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
                                                                                                             pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
            var x1 = _produccionBobinasDetalleWelex2.Where(proDet => _produccionBobinasWelex2.Where(pro => pro.IdTurno == 4 && pro.Fecha.Day == 12).Select(pro => pro.Id).Contains(proDet.IdProduccionBobina) && proDet.Peso.HasValue)
                //.Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours })
                //.ToList();
                                                    .Sum(pro => pro.Peso.Value);
            foreach (proCategoria _categoria in _categorias)
            {
                decimal _totalProgramado = 0;
                decimal _totalFabricadas = 0;
                decimal _totalKGReal = 0;
                decimal _totalKGReferencia = 0;

                List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
                List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
                var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                foreach (proProducto _producto in _productosEnCategoria)
                {
                    proProgramaProduccionMensual _programa = _programaProduccion.FirstOrDefault(prog => prog.IdProducto == _producto.Id);
                    decimal _cajasProgramadas = _programa != null ?
                                                ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                                                (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                                                (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                                                (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                                                (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                                                0;
                    decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                    decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                    decimal _eficaciaProducto = _cajasProgramadas > 0 ? Math.Round(_cajasFabricadas / _cajasProgramadas, 2) : 1;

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
                        _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                    }
                    decimal _totalKgReal = _totalFecha;
                    decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                   .OrderBy(esp => esp.FechaVigencia)
                                                                                                   .Select(esp => esp.KgCaja.Value.ToString()).Last());
                    //decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_producto.KgCaja.Value.ToString());

                    _totalProgramado += _cajasProgramadas;
                    _totalFabricadas += _cajasFabricadas;
                    _totalKGReal += _totalKgReal;
                    _totalKGReferencia += _totalKgReferencia;
                }

                _totalProgramadoMes += _totalProgramado;
                _totalFabricadasAl += _totalFabricadas;
                switch (_categoria.CodigoCategoria)
                {
                    case "VASOS":
                        tcVasosPS.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                    case "TAPAS":
                        //tcTapasPS.Text = string.Format("{0:n0}", _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas));
                        tcTapasPS.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                    case "PITILLOS":
                        tcPitillosPS.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealJ600 += _totalKGReal;
                        break;
                    case "HELADERIA":
                        //tcHeladeriaPS.Text = string.Format("{0:n0}", _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasBulto)
                        //                                                            - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas));
                        tcHeladeriaPS.Text = string.Format("{0:n0}", _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto.Value)).Sum(pro => pro.CajasBulto));
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                }
            }

            //// determina los dias hábiles del mes hasta hoy
            int _diasHabiles = 0;
            List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Parse(txtFechaProgramadasAlPS.Text)).ToList();
            //List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= new DateTime(2014, 1, 13)).ToList();
            for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAlPS.Text); i++)
            {
                if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
                    _diasHabiles += 1;
                else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
                    _diasHabiles += 1;
            }

            #region determina las cajas programadas hasta hoy segun promedio diario por semana
            DateTime _inicioSemana = _inicioMes;
            int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 5;
            ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
            DateTime _unDiaAntesDeHoy = DateTime.Parse(txtFechaProgramadasAlPS.Text);
            int _semanaActual = 0;
            for (int i = 0; _inicioSemana.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAlPS.Text); i++)
            {
                if (i == 0)
                {
                    if (_inicioSemana.AddDays(i).DayOfWeek == DayOfWeek.Saturday)
                    {
                        _semanaActual += 1;
                        i += 1;
                        continue;
                    }
                    else if (_inicioSemana.AddDays(i).DayOfWeek >= DayOfWeek.Sunday)
                    {
                        _semanaActual += 1;
                        continue;
                    }
                }
                else if (i > 1 && _inicioSemana.AddDays(i).DayOfWeek == DayOfWeek.Sunday)
                {
                    _semanaActual += 1;
                }
            }

            int _sumaCajasSemana1 = _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value);
            int _sumaCajasSemana2 = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value);
            int _sumaCajasSemana3 = _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value);
            int _sumaCajasSemana4 = _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value);
            int _sumaCajasSemana5 = _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value);
            int _sumaCajasProgramadasAl = 0;
            int _diasHabilesTranscurridosSemanaActual = 0;
            DateTime _inicioDeSemana = DateTime.Parse(txtFechaProgramadasAlPS.Text).AddDays((-1 * (int)DateTime.Parse(txtFechaProgramadasAlPS.Text).DayOfWeek) + 1);
            for (int i = 0; _inicioDeSemana.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAlPS.Text); i++)
            {
                if (_calendario.Any(cal => cal.Fecha == _inicioDeSemana.AddDays(i) && cal.Laborable == true))
                    _diasHabilesTranscurridosSemanaActual += 1;
                else if (!_calendario.Any(cal => cal.Fecha == _inicioDeSemana.AddDays(i)) && ((int)_inicioDeSemana.AddDays(i).DayOfWeek > 0 && (int)_inicioDeSemana.AddDays(i).DayOfWeek < 6))
                    _diasHabilesTranscurridosSemanaActual += 1;
            }
            if (_semanaActual == 5)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + _sumaCajasSemana3 + _sumaCajasSemana4 + (_sumaCajasSemana5 / _diasSemana5 * _diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 4)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + _sumaCajasSemana3 + (_sumaCajasSemana4 / _diasSemana4 * _diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 3)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + (_sumaCajasSemana3 / _diasSemana3 * _diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 2)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + (_sumaCajasSemana2 / _diasSemana2 * _diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 1)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 / _diasSemana1 * _diasHabilesTranscurridosSemanaActual;
            #endregion

            //// determina el promedio diario de empacadoras
            List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionDelMes.Select(pro => pro.Id).ToList(), conZupla);
            List<int> _empacadorasDia = new List<int>();
            var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
            foreach (var _prod in _prods)
            {
                List<proProduccionEmpacador> _prodsEmpacadores = _produccionEmpacadores.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).ToList();
                _empacadorasDia.Add(_prodsEmpacadores.Select(prodEmp => prodEmp.IdTrabajador).Distinct().Count());
            }

            //// determina la relación de ausencias
            List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla).Where(aus => aus.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPS.Text).Date).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
            int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
            int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

            //// producción
            tcCajasProgramadasMesPS.Text = string.Format("{0:n0}", _totalProgramadoMes);
            //tcFechaProgramadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            tcCajasProgramadasAlPS.Text = string.Format("{0:n0}", _sumaCajasProgramadasAl);
            //tcFechaFabricadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            tcCajasFabricadasAlPS.Text = string.Format("{0:n0}", _totalFabricadasAl);
            tcEficaciaPS.Text = string.Format("{0:p}", _totalFabricadasAl / _sumaCajasProgramadasAl);
            tcSaldoPS.Text = string.Format("{0:n0}", _totalFabricadasAl - _sumaCajasProgramadasAl);
            tcPromedioCajasDiaPS.Text = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
            tcPromedioEmpacadorasPS.Text = string.Format("{0:n2}", ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count()));
            //var a = (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles;
            //var b = _empacadorasDia / _prods.Count();
            tcPromedioCajasDiaEmpacadorasPS.Text = string.Format("{0:n2}", ((_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles) /
                (_empacadorasDia.Count > 0 ? (decimal)(_empacadorasDia.Sum() / _empacadorasDia.Count()) : 1));
            //// desglose por producto
            tcPorcantajeVasosPS.Text = tcVasosPS.Text != "" ? string.Format("{0:p}", int.Parse(tcVasosPS.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajeTapasPS.Text = tcTapasPS.Text != "" ? string.Format("{0:p}", int.Parse(tcTapasPS.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajePitillosPS.Text = tcPitillosPS.Text != "" ? string.Format("{0:p}", int.Parse(tcPitillosPS.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajeHeladeriaPS.Text = tcHeladeriaPS.Text != "" ? string.Format("{0:p}", int.Parse(tcHeladeriaPS.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPlatosPS.Text = _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Count() > 0 ? string.Format("{0:n0}", _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas)) : "0"; ;
            tcT567PS.Text = _produccionFunparmDelMes.Where(pro => pro.IdProducto == 25).Count() > 0 ? string.Format("{0:n0}", _produccionFunparmDelMes.Where(pro => pro.IdProducto == 25).Sum(pro => pro.CajasProducidas)) : "0";
            //// rendimiento de laminadora
            tcBobinasBuenasWelex1PS.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n0}", _totalBobinasWelex1Al) : "";
            tcBobinasMalasWelex1PS.Text = _totalBobinasMalasWelex1Al > 0 ? string.Format("{0:n0}", _totalBobinasMalasWelex1Al) : "";
            tcKgProcesadosWelex1PS.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex1) : "";
            tcKgHoraWelex1PS.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex1 / _totalHorasProduccionBobinasWelex1) : "";
            tcBobinasBuenasWelex2PS.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n0}", _totalBobinasWelex2Al) : "";
            tcBobinasMalasWelex2PS.Text = _totalBobinasMalasWelex2Al > 0 ? string.Format("{0:n0}", _totalBobinasMalasWelex2Al) : "";
            tcKgProcesadosWelex2PS.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n0}", _totalKGProcesadosWelex2) : "";
            tcKgHoraWelex2PS.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex2 / _totalHorasProduccionBobinasWelex2) : "";
            //// materia prima
            tcEstirenoPS.Text = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno) : "";
            tcPesoPromedioCajaKgPS.Text = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (decimal.Parse(tcHeladeriaPS.Text) + decimal.Parse(tcVasosPS.Text) + decimal.Parse(tcTapasPS.Text) + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "";
            tcKgJ600PS.Text = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600) : "";
            tcPesoPromedioBultoKgPS.Text = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600 / (decimal.Parse(tcPitillosPS.Text))) : "";
            //// relación de ausencias
            tcAusenciasEmpacadorasPS.Text = _empacadoresAusentes > 0 ? _empacadoresAusentes.ToString() : "";
            tcAusenciasOperadoresPS.Text = _operadoresAusentes > 0 ? _operadoresAusentes.ToString() : "";
        }
    }

    private void LimpiarTablaPS()
    {
        tcCajasProgramadasMesPS.Text = "";
        tcCajasProgramadasAlPS.Text = "";
        tcCajasFabricadasAlPS.Text = "";
        tcEficaciaPS.Text = "";
        tcSaldoPS.Text = "";
        tcPromedioCajasDiaPS.Text = "";
        tcPromedioCajasDiaEmpacadorasPS.Text = "";
        tcPromedioEmpacadorasPS.Text = "";
        tcVasosPS.Text = "";
        tcTapasPS.Text = "";
        tcPitillosPS.Text = "";
        tcHeladeriaPS.Text = "";
        tcPlatosPS.Text = "";
        tcT567PS.Text = "";
        tcPorcantajeVasosPS.Text = "";
        tcPorcentajeTapasPS.Text = "";
        tcPorcentajePitillosPS.Text = "";
        tcPorcentajeHeladeriaPS.Text = "";
        tcBobinasBuenasWelex1PS.Text = "";
        tcBobinasBuenasWelex2PS.Text = "";
        tcBobinasMalasWelex1PS.Text = "";
        tcBobinasMalasWelex2PS.Text = "";
        tcKgProcesadosWelex1PS.Text = "";
        tcKgProcesadosWelex2PS.Text = "";
        tcKgHoraWelex1PS.Text = "";
        tcKgHoraWelex2PS.Text = "";
        tcEstirenoPS.Text = "";
        tcPesoPromedioCajaKgPS.Text = "";
        tcKgJ600PS.Text = "";
        tcPesoPromedioBultoKgPS.Text = "";
        tcAusenciasEmpacadorasPS.Text = "";
        tcAusenciasOperadoresPS.Text = "";
    }

    private void CargarProduccionPP()
    {
        LimpiarTablaPP();

        if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
            return;

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = DateTime.Parse(txtFechaProgramadasAlPP.Text);
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 4, conZupla);
        //List<proProduccion> _produccion = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 4, conZupla) :
        //                                                                          MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 4, conZupla);
        //List<proProduccionFunparm> _produccionFunparm = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 4, conZupla) :
        //                                                                                        MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 4, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla);
        List<proProgramaProduccionDiaria> _programaProduccionDiara = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla);
        List<proProduccionBobinas> _produccionBobinas = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 5, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPP.Text).Date).ToList();
        List<proProduccionBobinasDetalle> _produccionBobinasDetalle = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinas.Select(pro => pro.Id).ToList(), conZupla);

        if (_produccion.Count() > 0 && _programaProduccion.Count > 0)
        {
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
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
                    //decimal _pesoCajaBolsa = _productos.Any(pro => pro.Id == _pro.IdProducto && pro.KgCajaBolsa.HasValue) ? 
                    //decimal.Parse(_productos.Where(pro => pro.Id == _pro.IdProducto).Select(pro => pro.KgCajaBolsa).Single().Value.ToString()) : 0;
                    if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje1.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje2.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje3.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje4.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje5.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje6.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje7.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje8.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje9.Value - _pesoCajaBolsa; }
                    if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje10.Value - _pesoCajaBolsa; }
                }

                _DtoPesoPromDiario.Add(_dtoPesoProm);
            }

            decimal _totalProgramadoMes = 0;
            decimal _totalProgramadoAl = 0;
            decimal _totalFabricadasAl = 0;
            decimal _totalKGRealTransformado = 0;
            decimal _totalBobinasAl = _produccionBobinasDetalle.Count();
            decimal _totalKGProcesados = _produccionBobinasDetalle.Where(pro => pro.Ancho.HasValue && pro.Diametro.HasValue)
                                                                  .Sum(pro => ServicioProLaminacion.CalcularPesoBobinaPP(pro.Diametro.Value, pro.Ancho.Value));
            foreach (proCategoria _categoria in _categorias)
            {
                decimal _totalProgramado = 0;
                decimal _totalFabricadas = 0;
                decimal _totalKGReal = 0;
                decimal _totalKGReferencia = 0;

                List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
                List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
                var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                foreach (proProducto _producto in _productosEnCategoria)
                {
                    proProgramaProduccionMensual _programa = _programaProduccion.FirstOrDefault(prog => prog.IdProducto == _producto.Id);
                    decimal _cajasProgramadas = _programa != null ?
                                                ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                                                (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                                                (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                                                (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                                                (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                                                0;
                    decimal _cajasFabricadas = _produccion.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                    decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                    decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

                    var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
                    decimal _totalPeso = 0;
                    int _cantidadPesos = 0;
                    decimal _totalFecha = 0;
                    int _cajasFabricadasFecha = 0;
                    foreach (var _dto in _Dtos)
                    {
                        _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
                        _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
                        _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                        _totalFecha += _cantidadPesos > 0 ? (_totalPeso / _cantidadPesos * _cajasFabricadasFecha) : 0;
                    }
                    decimal _totalKgReal = _totalFecha;
                    decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                   .OrderBy(esp => esp.FechaVigencia)
                                                                                                   .Select(esp => esp.KgCaja.Value.ToString()).Last());
                    //decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_producto.KgCaja.Value.ToString());

                    _totalProgramado += _cajasProgramadas;
                    _totalFabricadas += _cajasFabricadas;
                    _totalKGReal += _totalKgReal;
                    _totalKGReferencia += _totalKgReferencia;
                }

                //_totalProgramadoMes += _totalProgramado;
                _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
                _totalFabricadasAl += _totalFabricadas;
                _totalKGRealTransformado += _totalKGReal;
                //switch (_categoria.CodigoCategoria)
                //{
                //    case "VASOS":
                //        tcVasos.Text = string.Format("{0:n0}", _totalFabricadas);
                //        break;
                //    case "TAPAS":
                //        tcTapas.Text = string.Format("{0:n0}", _totalFabricadas - _produccionFunparm.Sum(pro => pro.CajasProducidas));
                //        break;
                //    case "PITILLOS":
                //        tcPitillos.Text = string.Format("{0:n0}", _totalFabricadas);
                //        break;
                //    case "HELADERÍA":
                //        tcHeladeria.Text = string.Format("{0:n0}", _totalFabricadas);
                //        break;
                //}
            }

            //// determina los dias hábiles del mes hasta hoy
            int _diasHabiles = 0;
            List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Parse(txtFechaProgramadasAlPP.Text)).ToList();
            //List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= new DateTime(2014, 1, 13)).ToList();
            for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAlPP.Text); i++)
            {
                if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
                    _diasHabiles += 1;
                else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
                    _diasHabiles += 1;
            }

            ////// determina las cajas programadas hasta hoy segun promedio diario por semana
            //int _diasHabilesSemana = 0;
            //int _semana = 1;
            //DateTime _inicioSemana = _inicioMes;
            //int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
            //CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
            //DateTime _unDiaAntesDeHoy = DateTime.Parse(txtFechaProgramadasAl.Text);
            //for (int i = 0; _inicioSemana.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAl.Text); i++)
            //{
            //    DateTime _diaPorEvaluar = _inicioSemana.AddDays(i);
            //    if (_calendario.Any(cal => cal.Fecha == _inicioSemana.AddDays(i) && cal.Laborable == true))
            //        _diasHabilesSemana += 1;
            //    else if (!_calendario.Any(cal => cal.Fecha == _inicioSemana.AddDays(i)) && ((int)_inicioSemana.AddDays(i).DayOfWeek > 0 && (int)_inicioSemana.AddDays(i).DayOfWeek < 6))
            //        _diasHabilesSemana += 1;

            //    if ((int)_inicioSemana.AddDays(i).DayOfWeek == 6 && _diasHabilesSemana > 0)
            //    {
            //        var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
            //        if (_semana == 1 && _diasSemana1 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
            //        else if (_semana == 2 && _diasSemana2 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
            //        else if (_semana == 3 && _diasSemana3 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
            //        else if (_semana == 4 && _diasSemana4 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
            //        else if (_semana == 5 && _diasSemana5 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
            //    }
            //    else if (_inicioSemana.AddDays(i).Date == DateTime.Parse(txtFechaProgramadasAl.Text).Date)
            //    {
            //        var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
            //        if (_semana == 1 && _diasSemana1 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
            //        else if (_semana == 2 && _diasSemana2 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
            //        else if (_semana == 3 && _diasSemana3 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
            //        else if (_semana == 4 && _diasSemana4 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
            //        else if (_semana == 5 && _diasSemana5 > 0)
            //            _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
            //    }

            //    if ((int)_inicioSemana.AddDays(i).DayOfWeek == 6)
            //    {
            //        if (!(i == 0 && _inicioSemana.Day == 1))
            //            _semana += 1;
            //        _inicioSemana = _inicioSemana.AddDays(i + 2);
            //        i = -1;
            //        _diasHabilesSemana = 0;
            //    }
            //}
            _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPP.Text).Date).Sum(pro => pro.Cajas);

            //// determina el promedio diario de empacadoras
            List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccion.Select(pro => pro.Id).ToList(), conZupla);
            int _empacadorasDia = 0;
            var _prods = _produccion.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
            foreach (var _prod in _prods)
            {
                _empacadorasDia += _produccionEmpacadores.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
            }

            //// determina la velocidad promédio de fabricación de bobina
            decimal _totalFechas = 0;
            decimal _totalPromedios = 0;
            decimal _totalHorasDeTrabajo = 0;
            //decimal _totalBobinasProducidas = 0;
            var _idsProduccionBobinasPorFecha = _produccionBobinas.GroupBy(pro => pro.Fecha);
            foreach (var _fecha in _idsProduccionBobinasPorFecha)
            {
                decimal _totalVelocidadFecha = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) && pro.VelocidadPromedio.HasValue)
                                                                        .Sum(pro => pro.VelocidadPromedio.Value);
                decimal _totalBobinas = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina)).Count();

                _totalFechas += 1;
                if(_totalBobinas > 0)
                    _totalPromedios += _totalVelocidadFecha / _totalBobinas ;
                var _horasProduccion = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) &&
                                                                              pro.HoraInicio.HasValue && pro.HoraFin.HasValue)
                                                                .GroupBy(pro => pro.HoraInicio.Value.ToString("HH:mm") + "-" + pro.HoraFin.Value.ToString("HH:mm")).ToList();

                foreach (var _grupo in _horasProduccion)
                {
                    DateTime _horaInicio = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(0, 2)), int.Parse(_grupo.Key.Substring(3, 2)), 0);
                    DateTime _horaFin = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(6, 2)), int.Parse(_grupo.Key.Substring(9, 2)), 0);
                    _totalHorasDeTrabajo += _horaFin.Hour <= 3 && _horaInicio.Hour > 21 ?
                                            (decimal)_horaFin.AddDays(1).Subtract(_horaInicio).TotalHours :
                                            (decimal)_horaFin.Subtract(_horaInicio).TotalHours;
                }

            }

            //// determina la relación de ausencias
            List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla).Where(aus => aus.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPP.Text).Date).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
            int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
            int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

            //// producción
            tcCajasProgramadasMesPP.Text = string.Format("{0:n0}", _totalProgramadoMes);
            //tcFechaProgramadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            tcCajasProgramadasAlPP.Text = string.Format("{0:n0}", _totalProgramadoAl);
            //tcFechaFabricadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            tcCajasFabricadasAlPP.Text = string.Format("{0:n0}", _totalFabricadasAl);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
            tcEficaciaPP.Text = _totalProgramadoAl > 0 ? string.Format("{0:p}", (_totalFabricadasAl / _totalProgramadoAl)) : "";// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _totalProgramadoAl);
            tcSaldoPP.Text = string.Format("{0:n0}", (_totalFabricadasAl - _totalProgramadoAl));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) - _totalProgramadoAl);
            tcPromedioCajasDiaPP.Text = string.Format("{0:n2}", (_totalFabricadasAl / _diasHabiles));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
            tcPromedioEmpacadorasPP.Text = string.Format("{0:n2}", ((decimal)_empacadorasDia / (decimal)_prods.Count()));
            var a = (_totalFabricadasAl / _diasHabiles);// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles;
            var b = _empacadorasDia / _prods.Count();
            tcPromedioCajasDiaEmpacadorasPP.Text = string.Format("{0:n2}", (((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / // - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles) /
                                                                         ((decimal)_empacadorasDia / (decimal)_prods.Count())));
            //// desglose por producto
            //tcPorcantajeVasos.Text = tcVasos.Text != "" ? string.Format("{0:p}", int.Parse(tcVasos.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajeTapas.Text = tcTapas.Text != "" ? string.Format("{0:p}", int.Parse(tcTapas.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajePitillos.Text = tcPitillos.Text != "" ? string.Format("{0:p}", int.Parse(tcPitillos.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajeHeladeria.Text = tcHeladeria.Text != "" ? string.Format("{0:p}", int.Parse(tcHeladeria.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPlatos.Text = "0";
            //tcT567.Text = _produccionFunparm.Where(pro => pro.IdProducto == 25).Count() > 0 ? string.Format("{0:n0}", _produccionFunparm.Where(pro => pro.IdProducto == 25).Sum(pro => pro.CajasProducidas)) : "0";
            //// laminación
            tcBobinasBuenasPP.Text = _totalBobinasAl > 0 ? string.Format("{0:n0}", _totalBobinasAl) : "";
            tcKgProcesadosPP.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalKGProcesados) : "";
            tcVelocidadPromedioEstrusoraLaminadoraPP.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalPromedios / _totalFechas) : "";
            tcTiempoFabricacionPromedioBobinaPP.Text = _totalBobinasAl > 0 ? string.Format("{0:h\\:mm}", TimeSpan.FromHours((double)(_totalHorasDeTrabajo / _totalBobinasAl))) : "";
            tcKgHoraPP.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalKGProcesados / _totalHorasDeTrabajo) : "";
            //// materia prima
            tcKGTransformadoPP.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
            tcPesoPromedioCajaKgPP.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (decimal.Parse(tcCajasFabricadasAlPP.Text))) : "";
            //// relación de ausencias
            tcAusenciasEmpacadorasPP.Text = _empacadoresAusentes > 0 ? _empacadoresAusentes.ToString() : "";
            tcAusenciasOperadoresPP.Text = _operadoresAusentes > 0 ? _operadoresAusentes.ToString() : "";
        }
    }

    private void LimpiarTablaPP()
    {
        tcCajasProgramadasMesPP.Text = "";
        tcCajasProgramadasAlPP.Text = "";
        tcCajasFabricadasAlPP.Text = "";
        tcEficaciaPP.Text = "";
        tcSaldoPP.Text = "";
        tcPromedioCajasDiaPP.Text = "";
        tcPromedioCajasDiaEmpacadorasPP.Text = "";
        tcPromedioEmpacadorasPP.Text = "";
        tcBobinasBuenasPP.Text = "";
        tcKgProcesadosPP.Text = "";
        tcVelocidadPromedioEstrusoraLaminadoraPP.Text = "";
        tcTiempoFabricacionPromedioBobinaPP.Text = "";
        tcKgHoraPP.Text = "";
        tcKGTransformadoPP.Text = "";
        tcPesoPromedioCajaKgPP.Text = "";
        tcAusenciasEmpacadorasPP.Text = "";
        tcAusenciasOperadoresPP.Text = "";
    }

    private void CargarProduccionPP2()
    {
        LimpiarTablaPP2();

        if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
            return;

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = DateTime.Parse(txtFechaProgramadasAlPP2.Text);
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 5, conZupla);
        //List<proProduccion> _produccion = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 5, conZupla) :
        //                                                                          MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 5, conZupla);
        //List<proProduccionFunparm> _produccionFunparm = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 4, conZupla) :
        //                                                                                        MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 4, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 5, conZupla);
        List<proProgramaProduccionDiaria> _programaProduccionDiara = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 5, conZupla);

        if (_produccion.Count > 0 && _programaProduccionDiara.Count > 0)
        {
            //// revisa los pesos promedio
            foreach (proProduccion _pro in _produccion)
            {
                DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                _dtoPesoProm.IdProduccion = _pro.Id;
                _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                _dtoPesoProm.Fecha = _pro.Fecha;
                _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                List<proPesoProm> _pesosProm = new List<proPesoProm>();
                decimal k = (decimal)0.001;

                if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) < DateTime.Parse("01/02/2016"))
                    _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
                else
                    _pesosProm = MetodosPesoPromEstuche.BuscarPorProduccion(_pro.Id, conZupla)
                        .Select(pro => new proPesoProm
                        {
                            Id = pro.Id,
                            IdProduccion = pro.IdProduccion,
                            FechaCreacion = pro.FechaCreacion,
                            FechaModificacion = pro.FechaModificacion,
                            Funparm = pro.Funparm,
                            Pesaje1 = pro.Pesaje1 * k,
                            Pesaje2 = pro.Pesaje2 * k,
                            Pesaje3 = pro.Pesaje3 * k,
                            Pesaje4 = pro.Pesaje4 * k,
                            Pesaje5 = pro.Pesaje5 * k,
                            Pesaje6 = pro.Pesaje6 * k,
                            Pesaje7 = pro.Pesaje7 * k,
                            Pesaje8 = pro.Pesaje8 * k,
                            Pesaje9 = pro.Pesaje9 * k,
                            Pesaje10 = pro.Pesaje10 * k
                        }).ToList();

                foreach (proPesoProm _peso in _pesosProm)
                {
                    //// si la fecha es mayor al 01/02/2016 se utiliza la cantidad de estuches por caja de lo contrario se deja en 1 
                    decimal _estuchesPorCaja = 1;
                    if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) >= DateTime.Parse("01/02/2016"))
                        _estuchesPorCaja = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                               decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                          .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.EstucheCaja)
                                                          .Last().ToString()) :
                               1;
                    //// si la fecha es menor al 01/02/2016 se utiliza el peso del carton mas la bolsa de lo contrario se deja en cero 
                    decimal _pesoCajaBolsa = 0;
                    if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) < DateTime.Parse("01/02/2016"))
                        _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                               decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                          .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                          .Last().ToString()) :
                               0;

                    if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje1.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje2.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje3.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje4.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje5.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje6.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje7.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje8.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje9.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje10.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                }

                _DtoPesoPromDiario.Add(_dtoPesoProm);
            }

            decimal _totalProgramadoMes = 0;
            decimal _totalProgramadoAl = 0;
            decimal _totalFabricadasAl = _produccion.Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaFabricadasAlPP2.Text).Date).Sum(pro => pro.CajasBulto);
            decimal _totalKGRealTransformado = 0;
            foreach (proCategoria _categoria in _categorias)
            {
                decimal _totalProgramado = 0;
                decimal _totalFabricadas = 0;
                decimal _totalKGReal = 0;
                decimal _totalKGReferencia = 0;

                List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
                List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
                var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                foreach (proProducto _producto in _productosEnCategoria)
                {
                    proProgramaProduccionMensual _programa = _programaProduccion.FirstOrDefault(prog => prog.IdProducto == _producto.Id);
                    decimal _cajasProgramadas = _programa != null ?
                                                ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                                                (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                                                (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                                                (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                                                (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                                                0;
                    decimal _cajasFabricadas = _produccion.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                    decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                    decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

                    var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
                    decimal _totalPeso = 0;
                    int _cantidadPesos = 0;
                    decimal _totalFecha = 0;
                    int _cajasFabricadasFecha = 0;
                    foreach (var _dto in _Dtos)
                    {
                        _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
                        _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
                        _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                        _totalFecha += _cantidadPesos > 0 ? (_totalPeso / _cantidadPesos * _cajasFabricadasFecha) : 0;
                    }
                    decimal _totalKgReal = _totalFecha;
                    decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                   .OrderBy(esp => esp.FechaVigencia)
                                                                                                   .Select(esp => esp.KgCaja.Value.ToString()).Last());
                    //decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_producto.KgCaja.Value.ToString());

                    _totalProgramado += _cajasProgramadas;
                    _totalFabricadas += _cajasFabricadas;
                    _totalKGReal += _totalKgReal;
                    _totalKGReferencia += _totalKgReferencia;
                }

                //_totalProgramadoMes += _totalProgramado;
                _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
                //_totalFabricadasAl += _totalFabricadas;
                _totalKGRealTransformado += _totalKGReal;
            }

            //// determina los dias hábiles del mes hasta hoy
            int _diasHabiles = 0;
            List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Parse(txtFechaProgramadasAlPP2.Text)).ToList();
            for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAlPP2.Text); i++)
            {
                if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
                    _diasHabiles += 1;
                else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
                    _diasHabiles += 1;
            }
            _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPP2.Text).Date).Sum(pro => pro.Cajas);

            //// determina el promedio diario de empacadoras
            List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccion.Select(pro => pro.Id).ToList(), conZupla);
            int _empacadorasDia = 0;
            var _prods = _produccion.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
            foreach (var _prod in _prods)
            {
                _empacadorasDia += _produccionEmpacadores.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
            }

            //// determina la relación de ausencias
            List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 5, conZupla).Where(aus => aus.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAlPP2.Text).Date).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
            int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
            int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

            //// producción
            tcCajasProgramadasMesPP2.Text = string.Format("{0:n0}", _totalProgramadoMes);
            tcCajasProgramadasAlPP2.Text = string.Format("{0:n0}", _totalProgramadoAl);
            tcCajasFabricadasAlPP2.Text = string.Format("{0:n0}", _totalFabricadasAl);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
            tcEficaciaPP2.Text = string.Format("{0:p}", (_totalFabricadasAl / _totalProgramadoAl));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _totalProgramadoAl);
            tcSaldoPP2.Text = string.Format("{0:n0}", (_totalFabricadasAl - _totalProgramadoAl));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) - _totalProgramadoAl);
            tcPromedioCajasDiaPP2.Text = string.Format("{0:n0}", (_totalFabricadasAl / _diasHabiles));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
            //// desglose por producto
            foreach (var _producto in _produccion.OrderBy(pro => pro.IdProducto).GroupBy(pro => pro.IdProducto))
            {
                TableRow tr = new TableRow { };
                tr.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _productos.Where(pro => pro.Id == _producto.Key).Select(pro => pro.Descripcion).Single(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = _producto.Sum(pro => pro.CajasBulto) > 0 ? string.Format("{0:n0}", _producto.Sum(pro => pro.CajasBulto)) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });

                tblParticipacionPorProductoPP2.Rows.Add(tr);
            }
            //// materia prima
            tcKGTransformadoPP2.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
            tcPesoPromedioCajaKgPP2.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (decimal.Parse(tcCajasFabricadasAlPP2.Text))) : "";
            //// relación de ausencias
            tcAusenciasEmpacadorasPP2.Text = _empacadoresAusentes > 0 ? _empacadoresAusentes.ToString() : "";
            tcAusenciasOperadoresPP2.Text = _operadoresAusentes > 0 ? _operadoresAusentes.ToString() : "";
        }
    }

    private void LimpiarTablaPP2()
    {
        tcCajasProgramadasMesPP2.Text = "";
        tcCajasProgramadasAlPP2.Text = "";
        tcCajasFabricadasAlPP2.Text = "";
        tcEficaciaPP2.Text = "";
        tcSaldoPP2.Text = "";
        tcPromedioCajasDiaPP2.Text = "";
        for (int i = tblParticipacionPorProductoPP2.Rows.Count - 1; i > 0; i--)
        {
            tblParticipacionPorProductoPP2.Rows.RemoveAt(i);
        }
        tcKGTransformadoPP2.Text = "";
        tcPesoPromedioCajaKgPP2.Text = "";
        tcAusenciasEmpacadorasPP2.Text = "";
        tcAusenciasOperadoresPP2.Text = "";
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

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime hoy = DateTime.Now;
        if (hoy.Month - 1 != drpMes.SelectedIndex || hoy.Year != int.Parse(txtAno.Text))
        {
            //// PS
            txtFechaProgramadasAlPS.Text = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) - 1).ToShortDateString();
            txtFechaFabricadasAlPS.Text = txtFechaProgramadasAlPS.Text;

            //// PP
            txtFechaProgramadasAlPP.Text = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) - 1).ToShortDateString();
            txtFechaFabricadasAlPP.Text = txtFechaProgramadasAlPP.Text;

            //// PP2
            txtFechaProgramadasAlPP2.Text = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) - 1).ToShortDateString();
            txtFechaFabricadasAlPP2.Text = txtFechaProgramadasAlPP2.Text;
        }
        else
        {
            //// PS
            txtFechaProgramadasAlPS.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPS.Text = txtFechaProgramadasAlPS.Text;

            //// PP
            txtFechaProgramadasAlPP.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPP.Text = txtFechaProgramadasAlPP.Text;

            //// PP2
            txtFechaProgramadasAlPP2.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAlPP2.Text = txtFechaProgramadasAlPP2.Text;
        }

        CargarTodasProduccion();
    }

    protected void txtFechaProgramadasAlPS_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaProgramadasAlPS.Text);

        CargarTodasProduccion();
    }

    protected void txtFechaFabricadasAlPS_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaFabricadasAlPS.Text);

        CargarTodasProduccion();
    }

    protected void txtFechaProgramadasAlPP_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaProgramadasAlPP.Text);

        CargarTodasProduccion();
    }

    protected void txtFechaFabricadasAlPP_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaFabricadasAlPP.Text);

        CargarTodasProduccion();
    }

    protected void txtFechaProgramadasAlPP2_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaProgramadasAlPP2.Text);

        CargarTodasProduccion();
    }

    protected void txtFechaFabricadasAlPP2_TextChanged(object sender, EventArgs e)
    {
        IgualarLasFechasEnIndicadores(txtFechaFabricadasAlPP2.Text);

        CargarTodasProduccion();
    }

    private void IgualarLasFechasEnIndicadores(string pFecha)
    {
        txtFechaFabricadasAlPS.Text = pFecha;
        txtFechaFabricadasAlPP.Text = pFecha;
        txtFechaFabricadasAlPP2.Text = pFecha;

        txtFechaProgramadasAlPS.Text = pFecha;
        txtFechaProgramadasAlPP.Text = pFecha;
        txtFechaProgramadasAlPP2.Text = pFecha;
    }

    private void CargarTodasProduccion()
    {
        CargarProduccionPS();
        CargarProduccionPP();
        CargarProduccionPP2();
    }
}