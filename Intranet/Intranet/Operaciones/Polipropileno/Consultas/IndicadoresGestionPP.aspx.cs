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

public partial class Operaciones_Poliestireno_Consultas_IndicadoresGestionPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Indicadores de gestión de PP" });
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
        else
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
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaSeleccionada.AddDays((-1 * _fechaSeleccionada.Day) + 1), _fechaSeleccionada, 4, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla);
        List<proProgramaProduccionDiaria> _programaProduccionDiara = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla);
        List<proProduccionBobinas> _produccionBobinas = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 5, conZupla).Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).ToList();
        List<proProduccionBobinasDetalle> _produccionBobinasDetalle = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinas.Select(pro => pro.Id).ToList(), conZupla);

        if (_produccion.Count() > 0)// && _programaProduccion.Count > 0)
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
            decimal _totalKGTransformadosLaminacion = _produccionBobinasDetalle.Where(pro => pro.Ancho.HasValue && pro.Diametro.HasValue)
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
                    proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto == _producto.Id).FirstOrDefault();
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
                    decimal _totalKgReferencia = _cajasFabricadas * (!_produccion.Any(p => p.IdProducto == _producto.Id) ? 0 : decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                   .OrderBy(esp => esp.FechaVigencia)
                                                                                                   .Select(esp => esp.KgCaja.Value.ToString()).Last()));

                    _totalProgramado += _cajasProgramadas;
                    _totalFabricadas += _cajasFabricadas;
                    _totalKGReal += _totalKgReal;
                    _totalKGReferencia += _totalKgReferencia;

                }

                _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
                _totalFabricadasAl += _totalFabricadas;
                _totalKGRealTransformado += _totalKGReal;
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

            _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).Sum(pro => pro.Cajas);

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

                if (_totalBobinas == 0)
                    continue;

                _totalFechas += 1;
                _totalPromedios += _totalVelocidadFecha / _totalBobinas;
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
            List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla).Where(aus => aus.Fecha.Date <= DateTime.Parse(txtFechaProgramadasAl.Text).Date).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
            int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
            int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

            //// producción
            tcCajasProgramadasMes.Text = string.Format("{0:n0}", _totalProgramadoMes);
            tcCajasProgramadasAl.Text = string.Format("{0:n0}", _totalProgramadoAl);
            tcCajasFabricadasAl.Text = string.Format("{0:n0}", _totalFabricadasAl);
            tcEficacia.Text = _totalProgramadoAl > 0 ? string.Format("{0:p}", (_totalFabricadasAl / _totalProgramadoAl)) : "";
            tcSaldo.Text = string.Format("{0:n0}", (_totalFabricadasAl - _totalProgramadoAl));
            tcPromedioCajasDia.Text = string.Format("{0:n2}", (_totalFabricadasAl / _diasHabiles));
            tcPromedioEmpacadoras.Text = string.Format("{0:n2}", ((decimal)_empacadorasDia / (decimal)_prods.Count()));
            var a = (_totalFabricadasAl / _diasHabiles);
            var b = _empacadorasDia / _prods.Count();
            tcPromedioCajasDiaEmpacadoras.Text = string.Format("{0:n2}", (((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / 
                                                                         ((decimal)_empacadorasDia / (decimal)_prods.Count())));
            //// desglose por producto
            
            //// laminación
            tcBobinasBuenas.Text = _totalBobinasAl > 0 ? string.Format("{0:n0}", _totalBobinasAl) : "";
            tcKgTransformadosLaminacion.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalKGTransformadosLaminacion) : "";
            tcVelocidadPromedioEstrusoraLaminadora.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalPromedios / _totalFechas) : "";
            tcTiempoFabricacionPromedioBobina.Text = _totalBobinasAl > 0 ? string.Format("{0:h\\:mm}", TimeSpan.FromHours((double)(_totalHorasDeTrabajo / _totalBobinasAl))) : "";
            tcKgHora.Text = _totalBobinasAl > 0 ? string.Format("{0:n2}", _totalKGTransformadosLaminacion / _totalHorasDeTrabajo) : "";
            //// materia prima
            tcKGTransformado.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
            tcPesoPromedioCajaKg.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (decimal.Parse(tcCajasFabricadasAl.Text))) : "";
            //// relación de ausencias
            tcAusenciasEmpacadoras.Text = _empacadoresAusentes > 0 ? _empacadoresAusentes.ToString() : "";
            tcAusenciasOperadores.Text = _operadoresAusentes > 0 ? _operadoresAusentes.ToString() : "";
        }
        else
        {
            //// producción
            tcCajasProgramadasMes.Text = "";
            tcCajasProgramadasAl.Text = "";
            tcCajasFabricadasAl.Text = "";
            tcEficacia.Text = "";
            tcSaldo.Text = "";
            tcPromedioCajasDia.Text = "";
            tcPromedioEmpacadoras.Text = "";
            
            tcPromedioCajasDiaEmpacadoras.Text = "";
            //// laminación
            tcBobinasBuenas.Text = "";
            tcKgTransformadosLaminacion.Text = "";
            tcVelocidadPromedioEstrusoraLaminadora.Text = "";
            tcTiempoFabricacionPromedioBobina.Text = "";
            tcKgHora.Text = "";
            //// materia prima
            tcKGTransformado.Text = "";
            tcPesoPromedioCajaKg.Text = "";
            //// relación de ausencias
            tcAusenciasEmpacadoras.Text = "";
            tcAusenciasOperadores.Text = "";
        }
    }

    private void LimpiarTabla()
    {
        //tcCajasProgramadasMes.Text = "";
        //tcCajasProgramadasAl.Text = "";
        //tcCajasFabricadasAl.Text = "";
        //tcEficacia.Text = "";
        //tcSaldo.Text = "";
        //tcPromedioCajasDia.Text = "";
        //tcPromedioCajasDiaEmpacadoras.Text = "";
        //tcPromedioEmpacadoras.Text = "";
        //tcBobinasBuenas.Text = "";
        //tcKgTransformadosLaminacion.Text = "";
        //tcVelocidadPromedioEstrusoraLaminadora.Text = "";
        //tcTiempoFabricacionPromedioBobina.Text = "";
        //tcKgHora.Text = "";
        //tcKGTransformado.Text = "";
        //tcPesoPromedioCajaKg.Text = "";
        //tcAusenciasEmpacadoras.Text = "";
        //tcAusenciasOperadores.Text = "";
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
            txtFechaProgramadasAl.Text = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) - 1).ToShortDateString();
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