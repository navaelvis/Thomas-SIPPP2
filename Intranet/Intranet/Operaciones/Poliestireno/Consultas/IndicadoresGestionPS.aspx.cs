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

public partial class Operaciones_Poliestireno_Consultas_IndicadoresGestionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Indicadores de gestión de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPS.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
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
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            txtFechaProgramadasAl.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAl.Text = hoy.AddDays(-1).ToShortDateString();

            CargarProduccion();
        }
    }

    private void CargarProduccion()
    {
        LimpiarTabla();

        if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
            return;

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = DateTime.Parse(txtFechaProgramadasAl.Text);
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelMes = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 1, conZupla);
        List<proProduccionFunparm> _produccionFunparmDelMes = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 1, conZupla);
        //List<proProduccion> _produccionDelMes = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla) :
        //                                                                          MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 1, conZupla);
        //List<proProduccionFunparm> _produccionFunparmDelMes = _inicioMes.Month < DateTime.Now.Month ? MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla) :
        //                                                                                        MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, DateTime.Parse(txtFechaProgramadasAl.Text), 1, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla);
        List<proProduccionBobinas> _produccionBobinasWelex1 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 3, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).ToList();
        List<proProduccionBobinas> _produccionBobinasWelex2 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 4, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).ToList();
        List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex1 = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinasWelex1.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex2 = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinasWelex2.Select(pro => pro.Id).ToList(), conZupla);

        if (_produccionDelMes.Count > 0 && _programaProduccion.Count > 0)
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
                        tcVasos.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                    case "TAPAS":
                        //tcTapas.Text = string.Format("{0:n0}", _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas));
                        tcTapas.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                    case "PITILLOS":
                        tcPitillos.Text = string.Format("{0:n0}", _totalFabricadas);
                        _totalKGRealJ600 += _totalKGReal;
                        break;
                    case "HELADERIA":
                        //tcHeladeria.Text = string.Format("{0:n0}", _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasBulto)
                        //                                                            - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas));
                        tcHeladeria.Text = string.Format("{0:n0}", _totalFabricadas);// - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasBulto));
                        _totalKGRealEstireno += _totalKGReal;
                        break;
                }
            }

            //// determina los dias hábiles del mes hasta hoy
            int _diasHabiles = 0;
            List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Parse(txtFechaProgramadasAl.Text)).ToList();
            //List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= new DateTime(2014, 1, 13)).ToList();
            for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAl.Text); i++)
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
            DateTime _unDiaAntesDeHoy = DateTime.Parse(txtFechaProgramadasAl.Text);
            int _semanaActual = 0;
            for (int i = 0; _inicioSemana.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAl.Text); i++)
            {
                if (_inicioSemana.AddDays(i).Month != DateTime.Parse(txtFechaProgramadasAl.Text).Month)
                    break;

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
                    if (_inicioSemana.AddDays(i).Day == 28 && _inicioSemana.AddDays(i).Month == 2)
                        break;
                    _semanaActual = _semanaActual < 5 ? _semanaActual + 1 : _semanaActual;
                }
            }
            
            int _sumaCajasSemana1 = _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value);
            int _sumaCajasSemana2 = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value);
            int _sumaCajasSemana3 = _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value);
            int _sumaCajasSemana4 = _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value);
            int _sumaCajasSemana5 = _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value);
            decimal _sumaCajasProgramadasAl = 0;
            int _diasHabilesTranscurridosSemanaActual = 0;
            DateTime _inicioDeSemana = DateTime.Parse(txtFechaProgramadasAl.Text).DayOfWeek == DayOfWeek.Sunday ?
                DateTime.Parse(txtFechaProgramadasAl.Text).AddDays(-6) :
                DateTime.Parse(txtFechaProgramadasAl.Text).AddDays((-1 * (int)DateTime.Parse(txtFechaProgramadasAl.Text).DayOfWeek) + 1);
            if(_inicioDeSemana.Month < DateTime.Parse(txtFechaProgramadasAl.Text).Month)
            {
                _inicioDeSemana = DateTime.Parse(txtFechaProgramadasAl.Text);
                _inicioDeSemana = new DateTime(_inicioDeSemana.Year, _inicioDeSemana.Month, 1);
            }
            for (int i = 0; _inicioDeSemana.AddDays(i) <= DateTime.Parse(txtFechaProgramadasAl.Text); i++)
            {
                if (_calendario.Any(cal => cal.Fecha == _inicioDeSemana.AddDays(i) && cal.Laborable == true))
                    _diasHabilesTranscurridosSemanaActual += 1;
                else if (!_calendario.Any(cal => cal.Fecha == _inicioDeSemana.AddDays(i)) && ((int)_inicioDeSemana.AddDays(i).DayOfWeek > 0 && (int)_inicioDeSemana.AddDays(i).DayOfWeek < 6))
                    _diasHabilesTranscurridosSemanaActual += 1;
            }
            if (_semanaActual == 5 && _diasSemana5 > 0)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + _sumaCajasSemana3 + _sumaCajasSemana4 + ((decimal)_sumaCajasSemana5 / (decimal)_diasSemana5 * (decimal)_diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 5)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + _sumaCajasSemana3 + _sumaCajasSemana4;
            else if (_semanaActual == 4)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + _sumaCajasSemana3 + ((decimal)_sumaCajasSemana4 / (decimal)_diasSemana4 * (decimal)_diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 3)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + _sumaCajasSemana2 + ((decimal)_sumaCajasSemana3 / (decimal)_diasSemana3 * (decimal)_diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 2)
                _sumaCajasProgramadasAl = _sumaCajasSemana1 + ((decimal)_sumaCajasSemana2 / (decimal)_diasSemana2 * (decimal)_diasHabilesTranscurridosSemanaActual);
            else if (_semanaActual == 1)
                _sumaCajasProgramadasAl = ((decimal)_sumaCajasSemana1 / (decimal)_diasSemana1 * (decimal)_diasHabilesTranscurridosSemanaActual);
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
            List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla).Where(aus => aus.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
            int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
            int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

            //// producción
            tcCajasProgramadasMes.Text = string.Format("{0:n0}", _totalProgramadoMes);
            //tcFechaProgramadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            tcCajasProgramadasAl.Text = string.Format("{0:n0}", _sumaCajasProgramadasAl);
            //tcFechaFabricadasAl.Text = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1) < DateTime.Now ? _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1).ToShortDateString() : DateTime.Parse(txtFechaProgramadasAl.Text).ToShortDateString();
            //////tcCajasFabricadasAl.Text = string.Format("{0:n0}", _totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas));
            //////tcEficacia.Text = string.Format("{0:p}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _sumaCajasProgramadasAl);
            //////tcSaldo.Text = string.Format("{0:n0}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) - _sumaCajasProgramadasAl);
            ////////tcEficacia.Text = string.Format("{0:p}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _totalProgramadoAl);
            ////////tcSaldo.Text = string.Format("{0:n0}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) - _totalProgramadoAl);
            //////tcPromedioCajasDia.Text = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
            tcCajasFabricadasAl.Text = string.Format("{0:n0}", _totalFabricadasAl);
            tcEficacia.Text = string.Format("{0:p}", _totalFabricadasAl / _sumaCajasProgramadasAl);
            tcSaldo.Text = string.Format("{0:n0}", _totalFabricadasAl - _sumaCajasProgramadasAl);
            tcPromedioCajasDia.Text = string.Format("{0:n2}", (_totalFabricadasAl + _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
            tcPromedioEmpacadoras.Text = string.Format("{0:n2}", ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count()));
            //var a = (_totalFabricadasAl - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles;
            //var b = _empacadorasDia / _prods.Count();
            tcPromedioCajasDiaEmpacadoras.Text = _produccionEmpacadores.Count > 0 ? string.Format("{0:n2}", ((_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles) /
                (_empacadorasDia.Count > 0 ? (decimal)(_empacadorasDia.Sum() / _empacadorasDia.Count()) : 1)) : "";
            //// desglose por producto
            //tcPorcantajeVasos.Text = tcVasos.Text != "" ? string.Format("{0:p}", int.Parse(tcVasos.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajeTapas.Text = tcTapas.Text != "" ? string.Format("{0:p}", int.Parse(tcTapas.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajePitillos.Text = tcPitillos.Text != "" ? string.Format("{0:p}", int.Parse(tcPitillos.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            //tcPorcentajeHeladeria.Text = tcHeladeria.Text != "" ? string.Format("{0:p}", int.Parse(tcHeladeria.Text.Replace(".", "")) / (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas))) : "0,00 %";
            tcPorcantajeVasos.Text = tcVasos.Text != "" ? string.Format("{0:p}", int.Parse(tcVasos.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajeTapas.Text = tcTapas.Text != "" ? string.Format("{0:p}", int.Parse(tcTapas.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajePitillos.Text = tcPitillos.Text != "" ? string.Format("{0:p}", int.Parse(tcPitillos.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPorcentajeHeladeria.Text = tcHeladeria.Text != "" ? string.Format("{0:p}", int.Parse(tcHeladeria.Text.Replace(".", "")) / _totalFabricadasAl) : "0,00 %";
            tcPlatos.Text = _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Count() > 0 ? string.Format("{0:n0}", _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas)) : "0"; ;
            tcT567.Text = _produccionFunparmDelMes.Where(pro => pro.IdProducto == 25).Count() > 0 ? string.Format("{0:n0}", _produccionFunparmDelMes.Where(pro => pro.IdProducto == 25).Sum(pro => pro.CajasProducidas)) : "0";
            //// rendimiento de laminadora
            tcBobinasBuenasWelex1.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n0}", _totalBobinasWelex1Al) : "";
            tcBobinasMalasWelex1.Text = _totalBobinasMalasWelex1Al > 0 ? string.Format("{0:n0}", _totalBobinasMalasWelex1Al) : "";
            tcKgProcesadosWelex1.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex1) : "";
            tcKgHoraWelex1.Text = _totalBobinasWelex1Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex1 / _totalHorasProduccionBobinasWelex1) : "";
            tcBobinasBuenasWelex2.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n0}", _totalBobinasWelex2Al) : "";
            tcBobinasMalasWelex2.Text = _totalBobinasMalasWelex2Al > 0 ? string.Format("{0:n0}", _totalBobinasMalasWelex2Al) : "";
            tcKgProcesadosWelex2.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n0}", _totalKGProcesadosWelex2) : "";
            tcKgHoraWelex2.Text = _totalBobinasWelex2Al > 0 ? string.Format("{0:n2}", _totalKGProcesadosWelex2 / _totalHorasProduccionBobinasWelex2) : "";
            //// materia prima
            tcEstireno.Text = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno) : "";
            tcPesoPromedioCajaKg.Text = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (decimal.Parse(tcHeladeria.Text) + decimal.Parse(tcVasos.Text) + decimal.Parse(tcTapas.Text) + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "";
            tcKgJ600.Text = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600) : "";
            tcPesoPromedioBultoKg.Text = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600 / (decimal.Parse(tcPitillos.Text))) : "";
            //// relación de ausencias
            tcAusenciasEmpacadoras.Text = _empacadoresAusentes > 0 ? _empacadoresAusentes.ToString() : "";
            tcAusenciasOperadores.Text = _operadoresAusentes > 0 ? _operadoresAusentes.ToString() : "";
        }
    }

    private void LimpiarTabla()
    {
        tcCajasProgramadasMes.Text = "";
        tcCajasProgramadasAl.Text = "";
        tcCajasFabricadasAl.Text = "";
        tcEficacia.Text = "";
        tcSaldo.Text = "";
        tcPromedioCajasDia.Text = "";
        tcPromedioCajasDiaEmpacadoras.Text = "";
        tcPromedioEmpacadoras.Text = "";
        tcVasos.Text = "";
        tcTapas.Text = "";
        tcPitillos.Text = "";
        tcHeladeria.Text = "";
        tcPlatos.Text = "";
        tcT567.Text = "";
        tcPorcantajeVasos.Text = "";
        tcPorcentajeTapas.Text = "";
        tcPorcentajePitillos.Text = "";
        tcPorcentajeHeladeria.Text = "";
        tcBobinasBuenasWelex1.Text = "";
        tcBobinasBuenasWelex2.Text = "";
        tcBobinasMalasWelex1.Text = "";
        tcBobinasMalasWelex2.Text = "";
        tcKgProcesadosWelex1.Text = "";
        tcKgProcesadosWelex2.Text = "";
        tcKgHoraWelex1.Text = "";
        tcKgHoraWelex2.Text = "";
        tcEstireno.Text = "";
        tcPesoPromedioCajaKg.Text = "";
        tcKgJ600.Text = "";
        tcPesoPromedioBultoKg.Text = "";
        tcAusenciasEmpacadoras.Text = "";
        tcAusenciasOperadores.Text = "";
    }

    protected void txtFechaProgramadasAl_TextChanged(object sender, EventArgs e)
    {
        txtFechaFabricadasAl.Text = txtFechaProgramadasAl.Text;

        CargarProduccion();
    }

    protected void txtFechaFabricadasAl_TextChanged(object sender, EventArgs e)
    {
        txtFechaProgramadasAl.Text = txtFechaFabricadasAl.Text;

        CargarProduccion();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime hoy = DateTime.Now;
        if (hoy.Month - 1 != drpMes.SelectedIndex || hoy.Year != int.Parse(txtAno.Text))
        {
            DateTime _finDeMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) - 1);
            txtFechaProgramadasAl.Text = _finDeMes.DayOfWeek == DayOfWeek.Sunday ? _finDeMes.AddDays(-1).ToShortDateString() : _finDeMes.ToShortDateString();
            txtFechaFabricadasAl.Text = txtFechaProgramadasAl.Text;
        }
        else 
        {
            txtFechaProgramadasAl.Text = hoy.AddDays(-1).ToShortDateString();
            txtFechaFabricadasAl.Text = txtFechaProgramadasAl.Text;
        }

        CargarProduccion();
    }
}