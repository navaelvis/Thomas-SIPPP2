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
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Home : Page
{
    #region Propiedades para indicadoes de operaciones
    private List<proProducto> _productos = new List<proProducto>();
    private List<proMaquina> _maquinas = new List<proMaquina>();
    private List<proCategoria> _categorias = new List<proCategoria>();
    private List<proProductoEspecificacion> _especificaciones = new List<proProductoEspecificacion>();
    private List<proProduccion> _produccionDelAno = new List<proProduccion>();
    private List<proProduccion> _produccionDelAnoAnterior = new List<proProduccion>();
    private List<proProduccionFunparm> _produccionFunparmDelAno = new List<proProduccionFunparm>();
    private List<proProduccionFunparm> _produccionFunparmDelAnoAnterior = new List<proProduccionFunparm>();
    private List<proProduccionEmpacador> _produccionEmpacadoresDelAno = new List<proProduccionEmpacador>();
    private List<proMaquinaProducto> _maquinasProducto = new List<proMaquinaProducto>();
    private List<proProgramaProduccionDiaria> _programaDiarioProduccionDelAno = new List<proProgramaProduccionDiaria>();
    private List<proCalendario> _calendario = new List<proCalendario>();
    private List<rrhhAusencia> _ausencias = new List<rrhhAusencia>();
    private List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
    private List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();
    private List<proProduccionBobinasDetalle> _produccionBobinasDetalle = new List<proProduccionBobinasDetalle>();
    private List<proPesoProm> _pesosProm = new List<proPesoProm>();
    private List<proPesoProm> _pesosPromAnoAnterior = new List<proPesoProm>();

    private decimal _totalResinaPS = 0;
    private decimal _totalResinaPP = 0;
    private decimal _totalProgramadasPITILLOAHoy = 0;
    private decimal _totalProgramadasPSAHoy = 0;
    private decimal _totalProgramadasPPAHoy = 0;
    private decimal _totalProgramadasPP2AHoy = 0;
    private decimal[] _totalKgProcesadoPITILLO = new decimal[13];
    private decimal[] _totalKgProcesadoPS = new decimal[13];
    private decimal[] _totalKgProcesadoPP = new decimal[13];
    private decimal[] _totalKgProcesadoPP2 = new decimal[13];
    private decimal[] _totalKgProcesadoPITILLOAnoAnterior = new decimal[13];
    private decimal[] _totalKgProcesadoPSAnoAnterior = new decimal[13];
    private decimal[] _totalKgProcesadoPPAnoAnterior = new decimal[13];
    private decimal[] _totalKgProcesadoPP2AnoAnterior = new decimal[13];
    private decimal[] _totalKgReferencialPITILLO = new decimal[13];
    private decimal[] _totalKgReferencialPS = new decimal[13];
    private decimal[] _totalKgReferencialPP = new decimal[13];
    private decimal[] _totalKgReferencialPP2 = new decimal[13];
    private decimal[] _totalKgReferencialPITILLOAnoAnterior = new decimal[13];
    private decimal[] _totalKgReferencialPSAnoAnterior = new decimal[13];
    private decimal[] _totalKgReferencialPPAnoAnterior = new decimal[13];
    private decimal[] _totalKgReferencialPP2AnoAnterior = new decimal[13];
    private decimal[] _totalCajasPITILLO = new decimal[13];
    private decimal[] _totalCajasPS = new decimal[13];
    private decimal[] _totalCajasPP = new decimal[13];
    private decimal[] _totalCajasPP2 = new decimal[13];
    private decimal[] _totalCajasPITILLOAnoAnterior = new decimal[13];
    private decimal[] _totalCajasPSAnoAnterior = new decimal[13];
    private decimal[] _totalCajasPPAnoAnterior = new decimal[13];
    private decimal[] _totalCajasPP2AnoAnterior = new decimal[13];
    private decimal[] _totalProgramadasPITILLO = new decimal[13];
    private decimal[] _totalProgramadasPS = new decimal[13];
    private decimal[] _totalProgramadasPP = new decimal[13];
    private decimal[] _totalProgramadasPP2 = new decimal[13];
    #endregion

    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DateTime _hoy = DateTime.Now;
    DateTime _fechaSeleccionada = new DateTime();
    DateTime _inicioMes = new DateTime();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)Master.FindControl("lblModulo")).Text = "Inicio";
        ((Panel)Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Intranet Zupla" });
        if (System.Environment.MachineName != "INSPIRON7786" && User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SGC.Substring(0, 1) == "1")
            {
                ((Label)Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)Master.FindControl("btnSesion")).Text = "Cerrar sesión";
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

        if(System.Environment.MachineName != "INSPIRON7786" &&
            (User.Identity.Name.Split('\\').ElementAt(1).Contains("pedraja") ||
            User.Identity.Name.Split('\\').ElementAt(1).Contains("nava") ||
            User.Identity.Name.ToLower().Split('\\').ElementAt(1).Contains("test")))
        {
            imaProcesoIntranetZupla.Visible = false;
            pnlDashboard.Visible = true;

            _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
            _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
            _productos = MetodosProducto.ObtenerTodos(conZupla);
            _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
            _categorias = MetodosCategoria.ObtenerTodos(conZupla);
            _maquinasProducto = MetodosMaquinaProducto.ObtenerTodos(conZupla);
            _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
            _produccionDelAno.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 1, conZupla));
            _produccionDelAno.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 4, conZupla));
            _produccionDelAno.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 5, conZupla));
            _produccionDelAnoAnterior.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada.AddYears(-1), 1, conZupla));
            _produccionDelAnoAnterior.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada.AddYears(-1), 4, conZupla));
            _produccionDelAnoAnterior.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada.AddYears(-1), 5, conZupla));
            _produccionFunparmDelAno.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 1, conZupla));
            _produccionFunparmDelAno.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 4, conZupla));
            _produccionFunparmDelAno.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year, 1, 1), _fechaSeleccionada, 5, conZupla));
            _produccionFunparmDelAnoAnterior.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada, 1, conZupla));
            _produccionFunparmDelAnoAnterior.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada, 4, conZupla));
            _produccionFunparmDelAnoAnterior.AddRange(MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(_hoy.Year - 1, 1, 1), _fechaSeleccionada, 5, conZupla));
            _produccionEmpacadoresDelAno = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionDelAno.Select(pro => pro.Id).ToList(), conZupla);
            _programaDiarioProduccionDelAno.AddRange(MetodosProgramaProduccionDiaria.BuscarPorAnoPlanta(_hoy.Year, 1, conZupla));
            _programaDiarioProduccionDelAno.AddRange(MetodosProgramaProduccionDiaria.BuscarPorAnoPlanta(_hoy.Year, 4, conZupla));
            _programaDiarioProduccionDelAno.AddRange(MetodosProgramaProduccionDiaria.BuscarPorAnoPlanta(_hoy.Year, 5, conZupla));
            _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= _fechaSeleccionada).ToList();
            _ausencias.AddRange(MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla).Where(aus => aus.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _ausencias.AddRange(MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 4, conZupla).Where(aus => aus.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _ausencias.AddRange(MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 5, conZupla).Where(aus => aus.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _produccionBobinas.AddRange(MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 3, conZupla).Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _produccionBobinas.AddRange(MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 4, conZupla).Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _produccionBobinas.AddRange(MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 5, conZupla).Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).ToList());
            _produccionBobinasDetalle.AddRange(MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinas.Select(pro => pro.Id).ToList(), conZupla));
            _pesosProm.AddRange(MetodosPesoProm.BuscarPorIdsProduccion(_produccionDelAno.Select(pro => pro.Id).ToList(), conZupla));
            _pesosProm.AddRange(MetodosPesoProm.BuscarPorIdsProduccionFunparm(_produccionFunparmDelAno.Select(pro => pro.Id).ToList(), conZupla));
            _pesosPromAnoAnterior.AddRange(MetodosPesoProm.BuscarPorIdsProduccion(_produccionDelAnoAnterior.Select(pro => pro.Id).ToList(), conZupla));
            _pesosPromAnoAnterior.AddRange(MetodosPesoProm.BuscarPorIdsProduccionFunparm(_produccionFunparmDelAnoAnterior.Select(pro => pro.Id).ToList(), conZupla));
            _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

            CargarDatos();
        }
        else
        {
            imaProcesoIntranetZupla.Visible = true;
            pnlDashboard.Visible = false;
        }
    }

    protected void imaProcesoIntranetZupla_Click(object sender, ImageMapEventArgs e)
    {
        switch (e.PostBackValue)
        {
            case "Materia prima":
                Response.Redirect("~/Inventario/MateriaPrima/Existencia.aspx");
                break;
            case "Insumos":
                Response.Redirect("~/Inventario/BolsasCartones/Existencia.aspx");
                break;
            case "Laminación":
                break;
            case "Bobinas":
                Response.Redirect("~/Inventario/Bobinas/Existencia.aspx");
                break;
            case "Plan de producción":
                break;
            case "Producción":
                break;
            case "Inventario":
                Response.Redirect("~/Operaciones/ExistenciaInventario.aspx");
                break;
            case "Despacho":
                Response.Redirect("~/Ventas/DespachoIndicadores.aspx");
                break;
            default: break;
        }
    }

    private void CargarDatos()
    {
        CargarProduccionPITILLO();
        CargarProduccionPS();
        CargarProduccionPP();
        CargarProduccionPP2();

        //// graficos
        GenerarGraficaProduccionPITILLO();
        GenerarGraficaProduccionPS();
        GenerarGraficaProduccionPP();
        GenerarGraficaProduccionPP2();
        GenerarGraficaProduccionTotal();
        GernerarGraficoKgTransformadosPITILLO();
        GernerarGraficoKgTransformadosPS();
        GernerarGraficoKgTransformadosPP();
        GernerarGraficoKgTransformadosPP2();
        GernerarGraficoKgTransformadosTotal();
        GernerarGraficoEficaciaTotal();
        GernerarGraficoAporteTotal();
        GernerarGraficoDiferencialPorcentualTotal();

        TotalizarTabla();
    }

    private void GernerarGraficoEficaciaTotal()
    {
        for (int i = 1; i <= _hoy.Month; i++)
        {
            if (i == DateTime.Now.AddDays(-1).Month)
            {
                var x = _totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i];
                var y = _totalProgramadasPITILLOAHoy + _totalProgramadasPSAHoy + _totalProgramadasPPAHoy + _totalProgramadasPP2AHoy;
                if (y > 0)
                    graEficaciaTotal.Series[0].Points.AddXY(
                        ((Mes)i).ToString(),
                        ((_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]) / (_totalProgramadasPITILLOAHoy + _totalProgramadasPSAHoy + _totalProgramadasPPAHoy + _totalProgramadasPP2AHoy) * 100));
            }
            else
            {
                var x = _totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i];
                var y = _totalProgramadasPITILLO[i] + _totalProgramadasPS[i] + _totalProgramadasPP[i] + _totalProgramadasPP2[i];
                if (y > 0)
                    graEficaciaTotal.Series[0].Points.AddXY(
                        ((Mes)i).ToString(),
                        ((_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]) / (_totalProgramadasPITILLO[i] + _totalProgramadasPS[i] + _totalProgramadasPP[i] + _totalProgramadasPP2[i]) * 100));
            }
        }
    }

    private void GernerarGraficoDiferencialPorcentualTotal()
    {
        for (int i = 1; i <= _hoy.Month; i++)
        {
            if (_totalKgReferencialPITILLO[i] + _totalKgReferencialPS[i] + _totalKgReferencialPP[i] + _totalKgReferencialPP2[i] > 0)
                graDiferenciaPorcentualTotal.Series[0].Points.AddXY(((Mes)i).ToString(),
                    ((_totalKgProcesadoPITILLO[i] + _totalKgProcesadoPS[i] + _totalKgProcesadoPP[i] + _totalKgProcesadoPP2[i]) /
                    (_totalKgReferencialPITILLO[i] + _totalKgReferencialPS[i] + _totalKgReferencialPP[i] + _totalKgReferencialPP2[i])) - 1);
        }
    }

    private void GernerarGraficoKgTransformadosPITILLO()
    {
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 1 && (new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 1 && (new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<DTOPesoPromDiario> _DtoPesoPromDiarioAnoAnterior = new List<DTOPesoPromDiario>();
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 1).ToList();
        List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            decimal _totalKGRealMes = 0;
            decimal _totalKGReferencialMes = 0;
            decimal _totalKGRealMesAnoAnterior = 0;
            decimal _totalKGReferencialMesAnoAnterior = 0;
            List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).ToList();
            List<proProduccion> _produccionDelMesAnoAnterior = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).ToList();

            #region Año anterior
            if (_produccionDelMesAnoAnterior.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMesAnoAnterior)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosPromAnoAnterior.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                    _DtoPesoPromDiarioAnoAnterior.Add(_dtoPesoProm);
                }

                decimal _totalFabricadasAlAnoAnterior = 0;
                decimal _totalKGRealJ600AnoAnterior = 0;
                decimal _totalPitillosPITILLOAnoAnterior = 0;

                foreach (proCategoria _categoria in _categorias.Where(cat => cat.CodigoCategoria == "PITILLOS"))
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMesAnoAnterior.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);

                        var _Dtos = _DtoPesoPromDiarioAnoAnterior.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMesAnoAnterior += _totalKgReal;
                        _totalKGReferencialMesAnoAnterior += _totalKgReferencia;
                    }

                    _totalFabricadasAlAnoAnterior += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "PITILLOS":
                            _totalPitillosPITILLOAnoAnterior = _totalFabricadas;
                            _totalKGRealJ600AnoAnterior += _totalKGReal;
                            break;
                    }
                }

                graKgTransformadoPITILLO.Series[0].Points.AddXY(((Mes)i).ToString(), _totalKGRealMesAnoAnterior);

                _totalKgProcesadoPITILLOAnoAnterior[i] = _totalKGRealMesAnoAnterior;
                _totalKgReferencialPITILLOAnoAnterior[i] = _totalKGReferencialMesAnoAnterior;
            }
            #endregion
            #region Año actual
            if (_produccionDelMes.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealJ600 = 0;
                decimal _totalPitillosPITILLO = 0;

                foreach (proCategoria _categoria in _categorias.Where(cat => cat.CodigoCategoria == "PITILLOS"))
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);

                        var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {

                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMes += _totalKgReal;
                        _totalKGReferencialMes += _totalKgReferencia;
                    }

                    _totalFabricadasAl += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "PITILLOS":
                            _totalPitillosPITILLO = _totalFabricadas;
                            _totalKGRealJ600 += _totalKGReal;
                            break;
                    }
                }

                graKgTransformadoPITILLO.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGRealMes);
                //graKgTransformadoPITILLO.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPITILLO[i] = _totalKGRealMes;
                _totalKgReferencialPITILLO[i] = _totalKGReferencialMes;
            }
            #endregion
        }

        graKgTransformadoPITILLO.Series[1].Name += " " + _hoy.Year.ToString();
        graKgTransformadoPITILLO.Series[0].Name += (_hoy.Year - 1).ToString();
    }

    private void GernerarGraficoKgTransformadosPS()
    {
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<proProduccionFunparm> _produccionFunparmDelAnoPlanta = _produccionFunparmDelAno.Where(pro => pro.IdPlanta == 1).ToList();
        List<proProduccionFunparm> _produccionFunparmDelAnoAnteriorPlanta = _produccionFunparmDelAnoAnterior.Where(pro => pro.IdPlanta == 1).ToList();
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<DTOPesoPromDiario> _DtoPesoPromDiarioAnoAnterior = new List<DTOPesoPromDiario>();
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 1).ToList();
        List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            decimal _totalKGRealMes = 0;
            decimal _totalKGReferencialMes = 0;
            decimal _totalKGRealMesAnoAnterior = 0;
            decimal _totalKGReferencialMesAnoAnterior = 0;
            List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).ToList();
            List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).ToList();
            List<proProduccion> _produccionDelMesAnoAnterior = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).ToList();
            List<proProduccionFunparm> _produccionFunparmDelMesAnoAnterior = _produccionFunparmDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).ToList();

            #region Año anterior
            if (_produccionDelMesAnoAnterior.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMesAnoAnterior)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosPromAnoAnterior.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                    _DtoPesoPromDiarioAnoAnterior.Add(_dtoPesoProm);
                }
                foreach (proProduccionFunparm _pro in _produccionFunparmDelMesAnoAnterior)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasProducidas;

                    List<proPesoProm> _pesosPromPlanta = _pesosPromAnoAnterior.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                    _DtoPesoPromDiarioAnoAnterior.Add(_dtoPesoProm);
                }

                decimal _totalFabricadasAlAnoAnterior = 0;
                decimal _totalKGRealEstirenoAnoAnterior = 0;
                decimal _totalKGRealJ600AnoAnterior = 0;
                decimal _totalVasosPSAnoAnterior = 0;
                decimal _totalTapasPSAnoAnterior = 0;
                decimal _totalPitillosPSAnoAnterior = 0;
                decimal _totalHeladeriaPSAnoAnterior = 0;

                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMesAnoAnterior.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiarioAnoAnterior.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMesAnoAnterior += _totalKgReal;
                        _totalKGReferencialMesAnoAnterior += _totalKgReferencia;
                    }

                    _totalFabricadasAlAnoAnterior += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "VASOS":
                            _totalVasosPSAnoAnterior = _totalFabricadas;
                            _totalKGRealEstirenoAnoAnterior += _totalKGReal;
                            break;
                        case "TAPAS":
                            _totalTapasPSAnoAnterior = _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalKGRealEstirenoAnoAnterior += _totalKGReal;
                            break;
                        case "PITILLOS":
                            _totalPitillosPSAnoAnterior = _totalFabricadas;
                            _totalKGRealJ600AnoAnterior += _totalKGReal;
                            break;
                        case "HELADERIA":
                            _totalHeladeriaPSAnoAnterior = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto.Value)).Sum(pro => pro.CajasBulto)
                                                                                        - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalKGRealEstirenoAnoAnterior += _totalKGReal;
                            break;
                    }
                }

                graKgTransformadoPS.Series[0].Points.AddXY(((Mes)i).ToString(), _totalKGRealMesAnoAnterior);
                //graKgTransformadoPS.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPSAnoAnterior[i] = _totalKGRealMesAnoAnterior;
                _totalKgReferencialPSAnoAnterior[i] = _totalKGReferencialMesAnoAnterior;
            }
            #endregion
            #region Año actual
            if (_produccionDelMes.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                    List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealEstireno = 0;
                decimal _totalKGRealJ600 = 0;
                decimal _totalVasosPS = 0;
                decimal _totalTapasPS = 0;
                decimal _totalPitillosPS = 0;
                decimal _totalHeladeriaPS = 0;

                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {

                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMes += _totalKgReal;
                        _totalKGReferencialMes += _totalKgReferencia;
                    }

                    _totalFabricadasAl += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "VASOS":
                            _totalVasosPS = _totalFabricadas;
                            _totalKGRealEstireno += _totalKGReal;
                            break;
                        case "TAPAS":
                            _totalTapasPS = _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalKGRealEstireno += _totalKGReal;
                            break;
                        case "PITILLOS":
                            _totalPitillosPS = _totalFabricadas;
                            _totalKGRealJ600 += _totalKGReal;
                            break;
                        case "HELADERIA":
                            _totalHeladeriaPS = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto.Value)).Sum(pro => pro.CajasBulto)
                                                                                        - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalKGRealEstireno += _totalKGReal;
                            break;
                    }
                }

                graKgTransformadoPS.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGRealMes);
                //graKgTransformadoPS.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPS[i] = _totalKGRealMes;
                _totalKgReferencialPS[i] = _totalKGReferencialMes;
            }
            #endregion
        }

        graKgTransformadoPS.Series[0].Name += (_hoy.Year - 1).ToString();
        graKgTransformadoPS.Series[1].Name += " " + _hoy.Year.ToString();
    }

    private void GernerarGraficoKgTransformadosPP()
    {
        //// busca la producción del ano /////
        DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 4).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 4).ToList();
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<DTOPesoPromDiario> _DtoPesoPromDiarioAnoAnterior = new List<DTOPesoPromDiario>();
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 4).ToList();
        List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            decimal _totalKGRealMes = 0;
            decimal _totalKGReferencialMes = 0;
            decimal _totalKGRealMesAnoAnterior = 0;
            decimal _totalKGReferencialMesAnoAnterior = 0;
            List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).ToList();
            List<proProduccion> _produccionDelMesAnoAnterior = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).ToList();

            #region Año anterior
            if (_produccionDelMesAnoAnterior.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMesAnoAnterior)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosPromAnoAnterior.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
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

                    _DtoPesoPromDiarioAnoAnterior.Add(_dtoPesoProm);
                }

                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealTransformado = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiarioAnoAnterior.GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMesAnoAnterior += _totalKgReal;
                        _totalKGReferencialMesAnoAnterior += _totalKgReferencia;
                    }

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

                graKgTransformadoPP.Series[0].Points.AddXY(((Mes)i).ToString(), _totalKGRealMesAnoAnterior);
                //graKgTransformadoPP.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPPAnoAnterior[i] = _totalKGRealMesAnoAnterior;
                _totalKgReferencialPPAnoAnterior[i] = _totalKGReferencialMesAnoAnterior;
            }
            #endregion
            #region Año actual
            if (_produccionDelMes.Count() > 0)// && _programaProduccionDelMes.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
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

                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealTransformado = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMes += _totalKgReal;
                        _totalKGReferencialMes += _totalKgReferencia;
                    }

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

                graKgTransformadoPP.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGRealMes);
                //graKgTransformadoPP.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPP[i] = _totalKGRealMes;
                _totalKgReferencialPP[i] = _totalKGReferencialMes;
            }
            #endregion
        }

        graKgTransformadoPP.Series[1].Name += " " + _hoy.Year.ToString();
        graKgTransformadoPP.Series[0].Name += (_hoy.Year - 1).ToString();
    }

    private void GernerarGraficoKgTransformadosPP2()
    {
        //// busca la producción del mes /////
        DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
        DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 5).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 5).ToList();
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<DTOPesoPromDiario> _DtoPesoPromDiarioAnoAnterior = new List<DTOPesoPromDiario>();
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 5).ToList();
        List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            decimal _totalKGRealMes = 0;
            decimal _totalKGReferencialMes = 0;
            decimal _totalKGRealMesAnoAnterior = 0;
            decimal _totalKGReferencialMesAnoAnterior = 0;
            List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).ToList();
            List<proProduccion> _produccionDelMesAnoAnterior = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).ToList();

            #region Año anterior
            if (_produccionDelMesAnoAnterior.Count > 0)// && _programaProduccionDiara.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMesAnoAnterior)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosPromAnoAnterior.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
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

                    _DtoPesoPromDiarioAnoAnterior.Add(_dtoPesoProm);
                }

                decimal _totalFabricadasAl = _produccionDelMesAnoAnterior.Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).Sum(pro => pro.CajasBulto);
                decimal _totalKGRealTransformado = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMesAnoAnterior.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiarioAnoAnterior.GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year - 1).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMesAnoAnterior += _totalKgReal;
                        _totalKGReferencialMesAnoAnterior += _totalKgReferencia;
                    }

                    _totalKGRealTransformado += _totalKGReal;
                }

                graKgTransformadoPP2.Series[0].Points.AddXY(((Mes)i).ToString(), _totalKGRealMesAnoAnterior);
                //graKgTransformadoPP2.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPP2AnoAnterior[i] = _totalKGRealMesAnoAnterior;
                _totalKgReferencialPP2AnoAnterior[i] = _totalKGReferencialMesAnoAnterior;
            }
            #endregion
            #region Año actual
            if (_produccionDelMes.Count > 0)// && _programaProduccionDiara.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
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

                decimal _totalFabricadasAl = _produccionDelMes.Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).Sum(pro => pro.CajasBulto);
                decimal _totalKGRealTransformado = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);

                        var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id && pes.Fecha.Month == i && pes.Fecha.Year == _hoy.Year).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;

                        _totalKGRealMes += _totalKgReal;
                        _totalKGReferencialMes += _totalKgReferencia;
                    }

                    _totalKGRealTransformado += _totalKGReal;
                }

                graKgTransformadoPP2.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGRealMes);
                //graKgTransformadoPP2.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKGReferencialMes);

                _totalKgProcesadoPP2[i] = _totalKGRealMes;
                _totalKgReferencialPP2[i] = _totalKGReferencialMes;
            }
            #endregion
        }

        graKgTransformadoPP2.Series[1].Name += " " + _hoy.Year.ToString();
        graKgTransformadoPP2.Series[0].Name += (_hoy.Year - 1).ToString();
    }

    private void GernerarGraficoKgTransformadosTotal()
    {
        for (int i = 1; i <= _hoy.Month; i++)
        {
            graKgTransformadoTotal.Series[1].Points.AddXY(((Mes)i).ToString(), _totalKgProcesadoPITILLO[i] + _totalKgProcesadoPS[i] + _totalKgProcesadoPP[i] + _totalKgProcesadoPP2[i]);
            graKgTransformadoTotal.Series[0].Points.AddXY(((Mes)i).ToString(), _totalKgProcesadoPITILLOAnoAnterior[i] + _totalKgProcesadoPSAnoAnterior[i] + _totalKgProcesadoPPAnoAnterior[i] + _totalKgProcesadoPP2AnoAnterior[i]);
        }

        graKgTransformadoTotal.Series[1].Name += " " + _hoy.Year.ToString();
        graKgTransformadoTotal.Series[0].Name += (_hoy.Year - 1).ToString();
    }

    private void GernerarGraficoAporteTotal()
    {
        for (int i = 1; i <= _hoy.Month; i++)
        {
            if (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i] > 0)
                graAporteTotal.Series[1].Points.AddXY(((Mes)i).ToString(), _totalCajasPS[i] /
                    (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]));
            if (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i] > 0)
                graAporteTotal.Series[2].Points.AddXY(((Mes)i).ToString(), _totalCajasPP[i] /
                    (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]));
            if (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i] > 0)
                graAporteTotal.Series[3].Points.AddXY(((Mes)i).ToString(), _totalCajasPP2[i] /
                    (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]));
            if (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i] > 0)
                graAporteTotal.Series[0].Points.AddXY(((Mes)i).ToString(), _totalCajasPITILLO[i] /
                    (_totalCajasPITILLO[i] + _totalCajasPS[i] + _totalCajasPP[i] + _totalCajasPP2[i]));
        }
    }

    private void GenerarGraficaProduccionPITILLO()
    {
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value)).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value)).ToList();
        //List<proProgramaProduccionMensual> _programaProduccionDelAnoPlanta = _programaProduccionDelAno.Where(pro => pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto)).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelAnoPlanta = _programaDiarioProduccionDelAno
            .Where(pro => pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto)).ToList();

        //List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 1).ToList();
        //List<proProgramaProduccionMensual> _programaProduccionDelAnoPlanta = _programaProduccionDelAno.Where(pro => pro.IdPlanta == 1).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            //int _cajasProgramadas = _programaProduccionDelAnoPlanta.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
            //    (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
            //    (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
            //    (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
            //    (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
            int _cajasProgramadas = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            _totalProgramadasPITILLO[i] = _cajasProgramadas;
            //_totalProgramadasPITILLO[i] = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            _totalCajasPITILLO[i] = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto);
            _totalCajasPITILLOAnoAnterior[i] = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto);
            graPITILLO.Series[2].Points.AddXY(((Mes)i).ToString(), _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas));
            graPITILLO.Series[1].Points.AddXY(((Mes)i).ToString(), _totalCajasPITILLO[i]);
            graPITILLO.Series[0].Points.AddXY(((Mes)i).ToString(), _totalCajasPITILLOAnoAnterior[i]);

            graFabricadasPITILLO.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto));
            graFabricadasPITILLO.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto));
        }
        graFabricadasPITILLO.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

        graPITILLO.Series[1].Name += " " + _hoy.Year.ToString();
        graPITILLO.Series[0].Name += (_hoy.Year - 1).ToString();

        graFabricadasPITILLO.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasPITILLO.Series[0].Name += (_hoy.Year - 1).ToString();

        List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //List<proProgramaProduccionMensual> _programaProduccionDelMesPlanta = _programaProduccionDelAnoPlanta.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMes = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //// genera las gráficas por máquina
        foreach (proMaquina _maquina in _maquinas)
        {
            //if (!_programaProduccionDelMesPlanta.Any(pro => pro.IdMaquina == _maquina.Id && pro.Mes == _hoy.Month && pro.Ano == _hoy.Year) &&
            if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year) &&
                !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year))
                continue;
            //bool a = _programaProduccionDelMesPlanta.Any(pro => pro.IdMaquina == _maquina.Id && pro.Mes == _hoy.Month && pro.Ano == _hoy.Year);
            //bool b = _produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year);

            AjaxControlToolkit.TabPanel tabMaquina = new AjaxControlToolkit.TabPanel { HeaderText = _maquina.Nombre };

            Chart graMaquinaPITILLO = new Chart { ID = _maquina.Nombre, Width = new Unit(1000) };
            //graMaquinaPP.Titles.Add(new System.Web.UI.DataVisualization.Charting.Title { Alignment = ContentAlignment.TopLeft, Name = _maquina.Nombre, Text = _maquina.Nombre });
            //raMaquinaPP.Titles[0].Font = new Font(FontFamily.GenericSansSerif, 20);
            graMaquinaPITILLO.Legends.Add(new Legend { Name = "Leyenda", Title = _maquina.Nombre, Alignment = StringAlignment.Center });
            graMaquinaPITILLO.Legends[0].TitleFont = new Font(FontFamily.GenericSansSerif, 14);
            graMaquinaPITILLO.ChartAreas.Add(new ChartArea { Name = "" });
            graMaquinaPITILLO.Series.Add(new Series { Name = "Producido", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPITILLO.Series.Add(new Series { Name = "Planificado", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPITILLO.Series.Add(new Series { Name = "% Eficacia", ChartType = SeriesChartType.Line, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}", YAxisType = AxisType.Secondary, BorderWidth = 4 });
            DataPointCustomProperties dpCustomProp = new DataPointCustomProperties(graMaquinaPITILLO.Series[2], true);
            dpCustomProp.IsValueShownAsLabel = false;
            dpCustomProp.IsVisibleInLegend = false;
            graMaquinaPITILLO.Series[2].EmptyPointStyle = dpCustomProp;
            graMaquinaPITILLO.ChartAreas[0].AxisX.LabelAutoFitMaxFontSize = 8;
            graMaquinaPITILLO.ChartAreas[0].AxisX.Interval = 1;
            graMaquinaPITILLO.ChartAreas[0].AxisY.Minimum = 0;
            graMaquinaPITILLO.ChartAreas[0].AxisY.Maximum = 1000;
            graMaquinaPITILLO.ChartAreas[0].AxisY.Interval = 250;
            graMaquinaPITILLO.ChartAreas[0].AxisY2.Minimum = -400;
            graMaquinaPITILLO.ChartAreas[0].AxisY2.Maximum = 200;
            graMaquinaPITILLO.ChartAreas[0].AxisY2.Interval = 100;
            graMaquinaPITILLO.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

            //// determina las cajas programadas hasta hoy segun promedio diario por semana
            int _semana = 1;
            DateTime _inicioMes = new DateTime(_hoy.Year, _hoy.Month, 1);
            DateTime _inicioSemana = _inicioMes;
            int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
            ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
            DateTime _unDiaAntesDeHoy = new DateTime(_hoy.Year, _hoy.Month, 1) < DateTime.Now ?
                new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month)) : DateTime.Now.AddDays(-1);
            DateTime? _dia1Semana1 = (DateTime?)null;
            DateTime? _dia1Semana2 = (DateTime?)null;
            DateTime? _dia1Semana3 = (DateTime?)null;
            DateTime? _dia1Semana4 = (DateTime?)null;
            DateTime? _dia1Semana5 = (DateTime?)null;
            for (int i = 0; _inicioMes.AddDays(i) <= _unDiaAntesDeHoy; i++)
            {
                DateTime _diaPorEvaluar = _inicioMes.AddDays(i);
                if (i == 0 &&
                    (_diaPorEvaluar.DayOfWeek >= DayOfWeek.Monday ||
                     _diaPorEvaluar.DayOfWeek <= DayOfWeek.Friday))
                {
                    _dia1Semana1 = _diaPorEvaluar;
                }
                else if (i >= 3 && _diaPorEvaluar.DayOfWeek == DayOfWeek.Monday)
                {
                    switch (_semana)
                    {
                        case 1:
                            _dia1Semana2 = _diaPorEvaluar;
                            break;
                        case 2:
                            _dia1Semana3 = _diaPorEvaluar;
                            break;
                        case 3:
                            _dia1Semana4 = _diaPorEvaluar;
                            break;
                        case 4:
                            _dia1Semana5 = _diaPorEvaluar;
                            break;
                    }
                    _semana++;
                }
                if (_diaPorEvaluar.DayOfWeek == DayOfWeek.Saturday)
                {
                    if (i > 0)
                    {
                        _semana++;
                        continue;
                    }
                }
                if (_diaPorEvaluar.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                //if (_semana == 1 && _diasSemana1 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1;
                //}
                //else if (_semana == 2 && _diasSemana2 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2;
                //}
                //else if (_semana == 3 && _diasSemana3 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3;
                //}
                //else if (_semana == 4 && _diasSemana4 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4;
                //}
                //else if (_semana == 5 && _diasSemana5 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5;
                //}

                graMaquinaPITILLO.Series[0].Points.AddXY(
                    (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha) ?
                    _produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) :
                    0);
                graMaquinaPITILLO.Series[1].Points.AddXY(
                    (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    //_totalProgramadoHoy[i]);
                    _programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha) ?
                    _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) :
                    0);
                //// si no hay programado y producido no agrega punto
                if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) == 0)
                    graMaquinaPITILLO.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 100);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) == 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPITILLO.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 0);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPITILLO.Series[2].Points.AddXY(
                        (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                        (decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) /
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) * 100);
                else
                    graMaquinaPITILLO.Series[2].Points.Add(new DataPoint { IsEmpty = true });
            }

            tabMaquina.Controls.Add(graMaquinaPITILLO);
            tabGraficasProduccionPITILLO.Tabs.Add(tabMaquina);
        }
    }

    private void GenerarGraficaProduccionPS()
    {
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
        List<proProduccionFunparm> _produccionFunparmDelAnoPlanta = _produccionFunparmDelAno.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
        List<proProduccionFunparm> _produccionFunparmDelAnoAnteriorPlanta = _produccionFunparmDelAnoAnterior.Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelAnoPlanta = _programaDiarioProduccionDelAno
            .Where(pro => pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            //int _cajasProgramadas = _programaProduccionDelAnoPlanta.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
            //    (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
            //    (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
            //    (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
            //    (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
            int _cajasProgramadas = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            _totalProgramadasPS[i] = _cajasProgramadas;
            _totalCajasPS[i] = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto);
            _totalCajasPS[i] += _produccionFunparmDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasProducidas);
            _totalCajasPSAnoAnterior[i] = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto);
            _totalCajasPSAnoAnterior[i] += _produccionFunparmDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasProducidas);
            graPS.Series[2].Points.AddXY(((Mes)i).ToString(), _cajasProgramadas);
            graPS.Series[1].Points.AddXY(((Mes)i).ToString(), _totalCajasPS[i]);
            graPS.Series[0].Points.AddXY(((Mes)i).ToString(), _totalCajasPSAnoAnterior[i]);

            graFabricadasPS.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto) +
                                                                        _produccionFunparmDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasProducidas));
            graFabricadasPS.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto) +
                                                                        _produccionFunparmDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasProducidas));
        }

        graPS.Series[0].Name += (_hoy.Year - 1).ToString();
        graPS.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasPS.Series[0].Name += (_hoy.Year - 1).ToString();
        graFabricadasPS.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasPS.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

        List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //List<proProgramaProduccionMensual> _programaProduccionDelMesPlanta = _programaProduccionDelAnoPlanta.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMes = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //// genera las gráficas por máquina
        foreach (proMaquina _maquina in _maquinas)
        {
            if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year) &&
                !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year))
                continue;

            AjaxControlToolkit.TabPanel tabMaquina = new AjaxControlToolkit.TabPanel { HeaderText = _maquina.Nombre };

            Chart graMaquinaPS = new Chart { ID = _maquina.Nombre, Width = new Unit(500) };
            //graMaquinaPP.Titles.Add(new System.Web.UI.DataVisualization.Charting.Title { Alignment = ContentAlignment.TopLeft, Name = _maquina.Nombre, Text = _maquina.Nombre });
            //graMaquinaPP.Titles[0].Font = new Font(FontFamily.GenericSansSerif, 20);
            graMaquinaPS.Legends.Add(new Legend { Name = "Leyenda", Title = _maquina.Nombre, TitleAlignment = StringAlignment.Near, Docking = Docking.Bottom });
            graMaquinaPS.Legends[0].TitleFont = new Font(FontFamily.GenericSansSerif, 14);
            graMaquinaPS.ChartAreas.Add(new ChartArea { Name = "" });
            graMaquinaPS.Series.Add(new Series { Name = "Producido", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPS.Series.Add(new Series { Name = "Planificado", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPS.Series.Add(new Series { Name = "% Eficacia", ChartType = SeriesChartType.Line, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}", YAxisType = AxisType.Secondary, BorderWidth = 4 });
            DataPointCustomProperties dpCustomProp = new DataPointCustomProperties(graMaquinaPS.Series[2], true);
            dpCustomProp.IsValueShownAsLabel = false;
            dpCustomProp.IsVisibleInLegend = false;
            graMaquinaPS.Series[2].EmptyPointStyle = dpCustomProp;
            graMaquinaPS.ChartAreas[0].AxisX.LabelAutoFitMaxFontSize = 8;
            graMaquinaPS.ChartAreas[0].AxisX.Interval = 1;
            graMaquinaPS.ChartAreas[0].AxisY.Minimum = 0;
            graMaquinaPS.ChartAreas[0].AxisY.Maximum = 200;
            graMaquinaPS.ChartAreas[0].AxisY.Interval = 50;
            graMaquinaPS.ChartAreas[0].AxisY2.Minimum = -400;
            graMaquinaPS.ChartAreas[0].AxisY2.Maximum = 200;
            graMaquinaPS.ChartAreas[0].AxisY2.Interval = 100;
            graMaquinaPS.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

            //// determina las cajas programadas hasta hoy segun promedio diario por semana
            int _semana = 1;
            DateTime _inicioMes = new DateTime(_hoy.Year, _hoy.Month, 1);
            DateTime _inicioSemana = _inicioMes;
            int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
            ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
            DateTime _unDiaAntesDeHoy = new DateTime(_hoy.Year, _hoy.Month, 1) < DateTime.Now ?
                new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month)) : DateTime.Now.AddDays(-1);
            DateTime? _dia1Semana1 = (DateTime?)null;
            DateTime? _dia1Semana2 = (DateTime?)null;
            DateTime? _dia1Semana3 = (DateTime?)null;
            DateTime? _dia1Semana4 = (DateTime?)null;
            DateTime? _dia1Semana5 = (DateTime?)null;
            for (int i = 0; _inicioMes.AddDays(i) <= _unDiaAntesDeHoy; i++)
            {
                DateTime _diaPorEvaluar = _inicioMes.AddDays(i);
                if (i == 0 &&
                    (_diaPorEvaluar.DayOfWeek >= DayOfWeek.Monday ||
                     _diaPorEvaluar.DayOfWeek <= DayOfWeek.Friday))
                {
                    _dia1Semana1 = _diaPorEvaluar;
                }
                else if (i >= 3 && _diaPorEvaluar.DayOfWeek == DayOfWeek.Monday)
                {
                    switch (_semana)
                    {
                        case 1:
                            _dia1Semana2 = _diaPorEvaluar;
                            break;
                        case 2:
                            _dia1Semana3 = _diaPorEvaluar;
                            break;
                        case 3:
                            _dia1Semana4 = _diaPorEvaluar;
                            break;
                        case 4:
                            _dia1Semana5 = _diaPorEvaluar;
                            break;
                    }
                    _semana++;
                }
                if (_diaPorEvaluar.DayOfWeek == DayOfWeek.Saturday)
                {
                    if (i > 0)
                    {
                        _semana++;
                        continue;
                    }
                }
                if (_diaPorEvaluar.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                //if (_semana == 1 && _diasSemana1 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1;
                //}
                //else if (_semana == 2 && _diasSemana2 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2;
                //}
                //else if (_semana == 3 && _diasSemana3 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3;
                //}
                //else if (_semana == 4 && _diasSemana4 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4;
                //}
                //else if (_semana == 5 && _diasSemana5 > 0)
                //{
                //    _totalProgramadoHoy[i] = _programaProduccionDelMesPlanta.Where(pro => pro.IdMaquina == _maquina.Id && pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5;
                //}

                graMaquinaPS.Series[0].Points.AddXY(
                    (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    (_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha) ?
                    _produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) :
                    0) +
                    (_produccionFunparmDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha) ?
                    _produccionFunparmDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasProducidas) :
                    0));
                graMaquinaPS.Series[1].Points.AddXY(
                    (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha) ?
                    _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) :
                    0);
                //// si no hay programado y producido no agrega punto
                if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) == 0)
                    graMaquinaPS.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 100);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) == 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPS.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 0);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPS.Series[2].Points.AddXY(
                        (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                        (decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _inicioSemana.AddDays(i) == pro.Fecha).Sum(pro => pro.CajasBulto) /
                        (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _diaPorEvaluar == pro.Fecha).Sum(pro => pro.Cajas) * 100);
                else
                    graMaquinaPS.Series[2].Points.Add(new DataPoint { IsEmpty = true });
            }

            tabMaquina.Controls.Add(graMaquinaPS);
            tabGraficasProduccionPS.Tabs.Add(tabMaquina);
        }
    }

    private void GenerarGraficaProduccionPP()
    {
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 4).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 4).ToList();
        //List<proProgramaProduccionMensual> _programaProduccionDelAnoPlanta = _programaProduccionDelAno.Where(pro => pro.IdPlanta == 4).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelAnoPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.IdPlanta == 4).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            //int _cajasProgramadas = _programaProduccionDelAnoPlanta.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
            //    (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
            //    (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
            //    (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
            //    (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
            int _cajasProgramadas = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            _totalCajasPP[i] = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto);
            _totalCajasPPAnoAnterior[i] = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto);
            _totalProgramadasPP[i] = _cajasProgramadas;
            graPP.Series[2].Points.AddXY(((Mes)i).ToString(), _cajasProgramadas);
            graPP.Series[1].Points.AddXY(((Mes)i).ToString(), _totalCajasPP[i]);
            graPP.Series[0].Points.AddXY(((Mes)i).ToString(), _totalCajasPPAnoAnterior[i]);

            graFabricadasPP.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto));
            graFabricadasPP.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto));
        }
        graFabricadasPP.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

        graFabricadasPP.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasPP.Series[0].Name += (_hoy.Year - 1).ToString();

        graPP.Series[1].Name += " " + _hoy.Year.ToString();
        graPP.Series[0].Name += (_hoy.Year - 1).ToString();

        List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMes = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //// genera las gráficas por máquina
        foreach (proMaquina _maquina in _maquinas)
        {
            if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year) &&
                !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year))
                continue;

            AjaxControlToolkit.TabPanel tabMaquina = new AjaxControlToolkit.TabPanel { HeaderText = _maquina.Nombre };

            Chart graMaquinaPP = new Chart { ID = _maquina.Nombre, Width = new Unit(500) };
            //graMaquinaPP.Titles.Add(new System.Web.UI.DataVisualization.Charting.Title { Alignment = ContentAlignment.TopLeft, Name = _maquina.Nombre, Text = _maquina.Nombre });
            //graMaquinaPP.Titles[0].Font = new Font(FontFamily.GenericSansSerif, 20);
            graMaquinaPP.Legends.Add(new Legend { Name = "Leyenda", Title = _maquina.Nombre, TitleAlignment = StringAlignment.Near, Docking = Docking.Bottom });
            graMaquinaPP.Legends[0].TitleFont = new Font(FontFamily.GenericSansSerif, 14);
            graMaquinaPP.ChartAreas.Add(new ChartArea { Name = "" });
            graMaquinaPP.Series.Add(new Series { Name = "Producido", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPP.Series.Add(new Series { Name = "Planificado", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPP.Series.Add(new Series { Name = "% Eficacia", ChartType = SeriesChartType.Line, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}", YAxisType = AxisType.Secondary, BorderWidth = 4 });
            graMaquinaPP.ChartAreas[0].AxisX.LabelAutoFitMaxFontSize = 8;
            graMaquinaPP.ChartAreas[0].AxisX.Interval = 1;
            graMaquinaPP.ChartAreas[0].AxisY.Minimum = 0;
            graMaquinaPP.ChartAreas[0].AxisY.Maximum = 400;
            graMaquinaPP.ChartAreas[0].AxisY.Interval = 100;
            graMaquinaPP.ChartAreas[0].AxisY2.Minimum = -400;
            graMaquinaPP.ChartAreas[0].AxisY2.Maximum = 200;
            graMaquinaPP.ChartAreas[0].AxisY2.Interval = 100;
            graMaquinaPP.ChartAreas[0].AxisX.MajorGrid.Enabled = false;


            for (int i = 1; i <= 31; i++)
            {

                DateTime _fechAEvaluar = new DateTime();
                try
                {
                    _fechAEvaluar = new DateTime(_hoy.Year, _hoy.Month, i);
                }
                catch { continue; }

                if (_fechAEvaluar > DateTime.Now.AddDays(-1))
                    break;

                if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) &&
                    !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha))
                    continue;

                graMaquinaPP.Series[0].Points.AddXY(
                    i.ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) ?
                    _produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) :
                    0);
                graMaquinaPP.Series[1].Points.AddXY(
                    i.ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) ?
                    _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) :
                    0);
                //// si no hay programado y producido no agrega punto
                if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) == 0)
                    graMaquinaPP.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 100);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) == 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPP.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 0);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPP.Series[2].Points.AddXY(
                        (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                        (decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) /
                        (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) * 100);
                else
                    graMaquinaPP.Series[2].Points.Add(new DataPoint { IsEmpty = true });
            }
            tabMaquina.Controls.Add(graMaquinaPP);
            tabGraficasProduccionPP.Tabs.Add(tabMaquina);
        }
    }

    private void GenerarGraficaProduccionPP2()
    {
        List<proProduccion> _produccionDelAnoPlanta = _produccionDelAno.Where(pro => pro.IdPlanta == 5).ToList();
        List<proProduccion> _produccionDelAnoAnteriorPlanta = _produccionDelAnoAnterior.Where(pro => pro.IdPlanta == 5).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelAnoPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.IdPlanta == 5).ToList();

        for (int i = 1; i <= _hoy.Month; i++)
        {
            _totalCajasPP2[i] = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto);
            _totalCajasPP2AnoAnterior[i] = _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto);
            _totalProgramadasPP2[i] = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            graPP2.Series[2].Points.AddXY(((Mes)i).ToString(), _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas));
            graPP2.Series[1].Points.AddXY(((Mes)i).ToString(), _totalCajasPP2[i]);
            graPP2.Series[0].Points.AddXY(((Mes)i).ToString(), _totalCajasPP2AnoAnterior[i]);

            graFabricadasPP2.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto));
            graFabricadasPP2.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnteriorPlanta.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto));
        }
        graFabricadasPP2.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

        graFabricadasPP2.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasPP2.Series[0].Name += (_hoy.Year - 1).ToString();

        graPP2.Series[1].Name += " " + _hoy.Year.ToString();
        graPP2.Series[0].Name += (_hoy.Year - 1).ToString();

        List<proProduccion> _produccionDelMes = _produccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMes = _programaDiarioProduccionDelAnoPlanta.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year).OrderBy(pro => pro.Fecha).ToList();
        //// genera las gráficas por máquina
        foreach (proMaquina _maquina in _maquinas)
        {
            if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year) &&
                !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year))
                continue;

            AjaxControlToolkit.TabPanel tabMaquina = new AjaxControlToolkit.TabPanel { HeaderText = _maquina.Nombre };

            Chart graMaquinaPP2 = new Chart { ID = _maquina.Nombre, Width = new Unit(500) };

            graMaquinaPP2.Legends.Add(new Legend { Name = "Leyenda", Title = _maquina.Nombre, TitleAlignment = StringAlignment.Near, Docking = Docking.Bottom });
            graMaquinaPP2.Legends[0].TitleFont = new Font(FontFamily.GenericSansSerif, 14);
            graMaquinaPP2.ChartAreas.Add(new ChartArea { Name = _maquina.Nombre });
            graMaquinaPP2.Series.Add(new Series { Name = "Producido", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPP2.Series.Add(new Series { Name = "Planificado", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}" });
            graMaquinaPP2.Series.Add(new Series { Name = "% Eficacia", ChartType = SeriesChartType.Line, IsValueShownAsLabel = true, XValueType = ChartValueType.String, LabelFormat = "{0:n0}", YAxisType = AxisType.Secondary, BorderWidth = 4 });
            graMaquinaPP2.ChartAreas[0].AxisX.LabelAutoFitMaxFontSize = 8;
            graMaquinaPP2.ChartAreas[0].AxisX.Interval = 1;
            graMaquinaPP2.ChartAreas[0].AxisY.Minimum = 0;
            graMaquinaPP2.ChartAreas[0].AxisY.Maximum = 3000;
            graMaquinaPP2.ChartAreas[0].AxisY.Interval = 500;
            graMaquinaPP2.ChartAreas[0].AxisY2.Minimum = -400;
            graMaquinaPP2.ChartAreas[0].AxisY2.Maximum = 200;
            graMaquinaPP2.ChartAreas[0].AxisY2.Interval = 100;
            graMaquinaPP2.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

            for (int i = 1; i <= 31; i++)
            {
                DateTime _fechAEvaluar = new DateTime();
                try
                {
                    _fechAEvaluar = new DateTime(_hoy.Year, _hoy.Month, i);
                }
                catch { continue; }

                if (_fechAEvaluar > DateTime.Now.AddDays(-1))
                    break;

                if (!_programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) &&
                    !_produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha))
                    continue;

                var _produccionDia = _produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto);
                var _programaDia = _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas);
                graMaquinaPP2.Series[0].Points.AddXY(
                    i.ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _produccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) ?
                    _produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) :
                    0);
                graMaquinaPP2.Series[1].Points.AddXY(
                    i.ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                    _programaDiarioProduccionDelMes.Any(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha) ?
                    _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) :
                    0);
                //// si no hay programado y producido no agrega punto
                if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) == 0)
                    graMaquinaPP2.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 100);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) == 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPP2.Series[2].Points.AddXY((i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(), 0);
                else if ((decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) > 0 &&
                    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0)
                    graMaquinaPP2.Series[2].Points.AddXY(
                        (i + 1).ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                        (decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) /
                        (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) * 100);
                else
                    graMaquinaPP2.Series[2].Points.Add(new DataPoint { IsEmpty = true });
                //graMaquinaPP2.Series[2].Points.AddXY(
                //    i.ToString() + "-" + ((Mes)(_hoy.Month)).ToString(),
                //    _programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) > 0 ?
                //    (decimal)_produccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.CajasBulto) /
                //    (decimal)_programaDiarioProduccionDelMes.Where(pro => pro.IdMaquina == _maquina.Id && _fechAEvaluar == pro.Fecha).Sum(pro => pro.Cajas) * 100 :
                //    100);
            }
            tabMaquina.Controls.Add(graMaquinaPP2);
            tabGraficasProduccionPP2.Tabs.Add(tabMaquina);
        }
    }

    private void GenerarGraficaProduccionTotal()
    {
        for (int i = 1; i <= _hoy.Month; i++)
        {
            //int _cajasProgramadas = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year && pro.IdPlanta == 1).Sum(pro =>
            //    (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
            //    (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
            //    (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
            //    (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
            //    (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
            int _cajasProgramadas = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            //int _cajasProgramadasSemana1 = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0));
            //int _cajasProgramadasSemana2 = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0));
            //int _cajasProgramadasSemana3 = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0));
            //int _cajasProgramadasSemana4 = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0));
            //int _cajasProgramadasSemana5 = _programaProduccionDelAno.Where(pro => pro.Mes == i && pro.Ano == _hoy.Year).Sum(pro =>
            //    (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0));
            var x = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.Cajas);
            graTotal.Series[2].Points.AddXY(((Mes)i).ToString(), _cajasProgramadas);
            graTotal.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAno.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto));
            graTotal.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnterior.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto));

            graFabricadasTotal.Series[1].Points.AddXY(((Mes)i).ToString(), _produccionDelAno.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year).Sum(pro => pro.CajasBulto));
            graFabricadasTotal.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionDelAnoAnterior.Where(pro => pro.Fecha.Month == i && pro.Fecha.Year == _hoy.Year - 1).Sum(pro => pro.CajasBulto));
        }

        graFabricadasTotal.Series[1].Name += " " + _hoy.Year.ToString();
        graFabricadasTotal.Series[0].Name += (_hoy.Year - 1).ToString();

        graTotal.Series[1].Name += " " + _hoy.Year.ToString();
        graTotal.Series[0].Name += (_hoy.Year - 1).ToString();
    }

    private void TotalizarTabla()
    {
        decimal _totalProgramadoPITILLO = 0; decimal _totalProgramadoPS = 0; decimal _totalProgramadoPP = 0; decimal _totalProgramadoPP2 = 0;
        decimal _totalFabricadoPITILLO = 0; decimal _totalFabricadoPS = 0; decimal _totalFabricadoPP = 0; decimal _totalFabricadoPP2 = 0;
        decimal _totalCajasDiaPITILLO = 0; decimal _totalCajasDiaPS = 0; decimal _totalCajasDiaPP = 0; decimal _totalCajasDiaPP2 = 0;
        decimal _totalKGProcesadosPITILLO = 0; decimal _totalKGProcesadosPS = 0; decimal _totalKGProcesadosPP = 0; decimal _totalKGProcesadosPP2 = 0;
        decimal _totalCajasHoraPITILLO = 0; decimal _totalCajasHoraPS = 0; decimal _totalCajasHoraPP = 0; decimal _totalCajasHoraPP2 = 0;

        decimal.TryParse(((LinkButton)tblResumen.Rows[1].Cells[1].Controls[0]).Text.Replace(".", ""), out _totalProgramadoPITILLO);
        decimal.TryParse(((LinkButton)tblResumen.Rows[1].Cells[2].Controls[0]).Text.Replace(".", ""), out _totalProgramadoPS);
        decimal.TryParse(((LinkButton)tblResumen.Rows[1].Cells[3].Controls[0]).Text.Replace(".", ""), out _totalProgramadoPP);
        decimal.TryParse(((LinkButton)tblResumen.Rows[1].Cells[4].Controls[0]).Text.Replace(".", ""), out _totalProgramadoPP2);

        decimal.TryParse(((LinkButton)tblResumen.Rows[2].Cells[1].Controls[0]).Text.Replace(".", ""), out _totalFabricadoPITILLO);
        decimal.TryParse(((LinkButton)tblResumen.Rows[2].Cells[2].Controls[0]).Text.Replace(".", ""), out _totalFabricadoPS);
        decimal.TryParse(((LinkButton)tblResumen.Rows[2].Cells[3].Controls[0]).Text.Replace(".", ""), out _totalFabricadoPP);
        decimal.TryParse(((LinkButton)tblResumen.Rows[2].Cells[4].Controls[0]).Text.Replace(".", ""), out _totalFabricadoPP2);

        decimal.TryParse(((Label)tblResumen.Rows[3].Cells[1].Controls[0]).Text.Replace(".", ""), out _totalCajasDiaPITILLO);
        decimal.TryParse(((Label)tblResumen.Rows[3].Cells[2].Controls[0]).Text.Replace(".", ""), out _totalCajasDiaPS);
        decimal.TryParse(((Label)tblResumen.Rows[3].Cells[3].Controls[0]).Text.Replace(".", ""), out _totalCajasDiaPP);
        decimal.TryParse(((Label)tblResumen.Rows[3].Cells[4].Controls[0]).Text.Replace(".", ""), out _totalCajasDiaPP2);

        decimal.TryParse(((LinkButton)tblResumen.Rows[5].Cells[1].Controls[0]).Text.Replace(".", ""), out _totalKGProcesadosPITILLO);
        decimal.TryParse(((LinkButton)tblResumen.Rows[5].Cells[2].Controls[0]).Text.Replace(".", ""), out _totalKGProcesadosPS);
        decimal.TryParse(((LinkButton)tblResumen.Rows[5].Cells[3].Controls[0]).Text.Replace(".", ""), out _totalKGProcesadosPP);
        decimal.TryParse(((LinkButton)tblResumen.Rows[5].Cells[4].Controls[0]).Text.Replace(".", ""), out _totalKGProcesadosPP2);

        decimal.TryParse(((Label)tblResumen.Rows[9].Cells[1].Controls[0]).Text.Replace(".", ""), out _totalCajasHoraPITILLO);
        decimal.TryParse(((Label)tblResumen.Rows[9].Cells[2].Controls[0]).Text.Replace(".", ""), out _totalCajasHoraPS);
        decimal.TryParse(((Label)tblResumen.Rows[9].Cells[3].Controls[0]).Text.Replace(".", ""), out _totalCajasHoraPP);
        decimal.TryParse(((Label)tblResumen.Rows[9].Cells[4].Controls[0]).Text.Replace(".", ""), out _totalCajasHoraPP2);

        ((LinkButton)tblResumen.Rows[1].Cells[5].Controls[0]).Text = string.Format("{0:n0}", _totalProgramadoPITILLO + _totalProgramadoPS + _totalProgramadoPP + _totalProgramadoPP2);
        ((LinkButton)tblResumen.Rows[2].Cells[5].Controls[0]).Text = string.Format("{0:n0}", _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2);
        tblResumen.Rows[3].Cells[5].Text = string.Format("{0:n2}", _totalCajasDiaPITILLO + _totalCajasDiaPS + _totalCajasDiaPP + _totalCajasDiaPP2);
        ((LinkButton)tblResumen.Rows[5].Cells[5].Controls[0]).Text = string.Format("{0:n2}", _totalKGProcesadosPITILLO + _totalKGProcesadosPS + _totalKGProcesadosPP + _totalKGProcesadosPP2);
        btnDiferenciaPorcentualTotal.Text = _totalKgReferencialPITILLO[_hoy.Month] + _totalKgReferencialPS[_hoy.Month] + _totalKgReferencialPP[_hoy.Month] + _totalKgReferencialPP2[_hoy.Month] > 0 ?
            string.Format("{0:p}",
            (_totalKgProcesadoPITILLO[_hoy.Month] + _totalKgProcesadoPS[_hoy.Month] + _totalKgProcesadoPP[_hoy.Month] + _totalKgProcesadoPP2[_hoy.Month]) /
            (_totalKgReferencialPITILLO[_hoy.Month] + _totalKgReferencialPS[_hoy.Month] + _totalKgReferencialPP[_hoy.Month] + _totalKgReferencialPP2[_hoy.Month]) - 1) : "";
        lblPesoPromedioCajaKgTotal.Text = _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2 > 0 ?
            string.Format("{0:n2}", (_totalKGProcesadosPITILLO + _totalKGProcesadosPS + _totalKGProcesadosPP + _totalKGProcesadosPP2) / (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2)) : "";
        tblResumen.Rows[9].Cells[5].Text = string.Format("{0:n2}", _totalCajasHoraPITILLO + _totalCajasHoraPS + _totalCajasHoraPP + _totalCajasHoraPP2);

        //// celda de eficacia
        tcEficaciaTotalPITILLO.Text = _totalProgramadoPITILLO > 0 && _totalProgramadasPITILLOAHoy > 0 ?
            string.Format("{0:p}", (_totalFabricadoPITILLO) / (_hoy.Month == DateTime.Now.Month ? _totalProgramadasPITILLOAHoy : _totalProgramadoPITILLO)) :
            "";
        tcEficaciaTotalPS.Text = _totalProgramadoPS > 0 && _totalProgramadasPSAHoy > 0 ?
            string.Format("{0:p}", (_totalFabricadoPS) / (_hoy.Month == DateTime.Now.Month ? _totalProgramadasPSAHoy : _totalProgramadoPS)) :
            "";
        tcEficaciaTotalPP.Text = _totalProgramadoPP > 0 ?
            string.Format("{0:p}", (_totalFabricadoPP) / (_hoy.Month == DateTime.Now.Month ? _totalProgramadasPPAHoy : _totalProgramadoPP)) :
            "";
        tcEficaciaTotalPP2.Text = _totalProgramadoPP2 > 0 ?
            string.Format("{0:p}", (_totalFabricadoPP2) / (_hoy.Month == DateTime.Now.Month ? _totalProgramadasPP2AHoy : _totalProgramadoPP2)) :
            "";
        btnEficaciaTotal.Text = (_hoy.Month == DateTime.Now.Month ?
             _totalProgramadasPITILLOAHoy + _totalProgramadasPSAHoy + _totalProgramadasPPAHoy + _totalProgramadasPP2AHoy :
             _totalProgramadoPITILLO + _totalProgramadoPS + _totalProgramadoPP + _totalProgramadoPP2) > 0 ?
            string.Format("{0:p}",
                (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2) /
                (_hoy.Month == DateTime.Now.Month ?
                _totalProgramadasPITILLOAHoy + _totalProgramadasPSAHoy + _totalProgramadasPPAHoy + _totalProgramadasPP2AHoy :
                _totalProgramadoPITILLO + _totalProgramadoPS + _totalProgramadoPP + _totalProgramadoPP2)) : "";
        //// aporte por planta
        tblResumen.Rows[11].Cells[1].Text = _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2 > 0 ?
            string.Format("{0:p}",
                (_totalFabricadoPITILLO) /
                (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2)) : "";
        tblResumen.Rows[11].Cells[2].Text = _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2 > 0 ?
            string.Format("{0:p}",
            (_totalFabricadoPS) /
            (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2)) : "";
        tblResumen.Rows[11].Cells[3].Text = _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2 > 0 ?
            string.Format("{0:p}",
            (_totalFabricadoPP) /
            (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2)) : "";
        tblResumen.Rows[11].Cells[4].Text = _totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2 > 0 ?
            string.Format("{0:p}",
            (_totalFabricadoPP2) /
            (_totalFabricadoPITILLO + _totalFabricadoPS + _totalFabricadoPP + _totalFabricadoPP2)) : "";
        //// resina PS
        tcResinaPS.Text = string.Format("{0:n2}", _totalResinaPS);
        //// resina PP
        tcResinaPP.Text = string.Format("{0:n2}", _totalResinaPP);
    }

    private void CargarProduccionPITILLO()
    {
        LimpiarTablaPITILLO();

        //if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
        //    return;

        string _cajasProgramadasMesPITILLO = "";
        string _cajasFabricadasMesPITILLO = "";
        string _promedioCajasDiaPITILLO = "";
        string _promedioCajasDiaEmpacadorPITILLO = "";
        string _kgTransformadosPITILLO = "";
        string _diferenciaPorcentualPITILLO = "";
        string _pesoPromedioCajaKgPITILLO = "";
        string _cajaHoraPITILLO = "";
        string _resinaPITILLO = "";

        ServicioProProduccion.CargarProduccionPITILLO(_fechaSeleccionada, _inicioMes, _produccionDelAno,
            _programaDiarioProduccionDelAno, _produccionEmpacadoresDelAno, _maquinas,
            _maquinasProducto, _pesosProm, _especificaciones, _calendario, _categorias, _productos,
            _ausencias, _trabajadores, ref _totalProgramadasPITILLOAHoy, ref _totalResinaPP,
            ref _cajasProgramadasMesPITILLO, ref _cajasFabricadasMesPITILLO, ref _promedioCajasDiaPITILLO,
            ref _promedioCajasDiaEmpacadorPITILLO, ref _kgTransformadosPITILLO, ref _diferenciaPorcentualPITILLO,
            ref _pesoPromedioCajaKgPITILLO, ref _cajaHoraPITILLO, ref _resinaPITILLO);

        btnCajasProgramadasMesPITILLO.Text = _cajasProgramadasMesPITILLO;
        btnCajasFabricadasMesPITILLO.Text = _cajasFabricadasMesPITILLO;
        lblPromedioCajasDiaPITILLO.Text = _promedioCajasDiaPITILLO;
        lblPromedioCajasDiaEmpacadorPITILLO.Text = _promedioCajasDiaEmpacadorPITILLO;
        ////// materia prima
        btnKgTransformadosPITILLO.Text = _kgTransformadosPITILLO;
        lblDiferenciaPorcentualPITILLO.Text = _diferenciaPorcentualPITILLO;
        lblPesoPromedioCajaKgPITILLO.Text = _pesoPromedioCajaKgPITILLO;
        ////// relación de ausencias
        lblCajaHoraPITILLO.Text = _cajaHoraPITILLO;
        tcResinaPPPITILLO.Text = _resinaPITILLO;
    }

    private void CargarProduccionPS()
    {
        LimpiarTablaPS();

        //if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
        //    return;

        string _cajasProgramadasMesPS = "";
        string _cajasFabricadasMesPS = "";
        string _promedioCajasDiaPS = "";
        string _promedioCajasDiaEmpacadorPS = "";
        string _kgTransformadosPS = "";
        string _diferenciaPorcentualPS = "";
        string _pesoPromedioCajaKgPS = "";
        string _cajaHoraPS = "";
        string _resinaPSPS = "";

        //// busca la producción del mes /////
        ServicioProProduccion.CargarProduccionDePS(_fechaSeleccionada, _inicioMes, _produccionDelAno, _produccionFunparmDelAno, _programaDiarioProduccionDelAno, _produccionEmpacadoresDelAno,
            _maquinas, _maquinasProducto, _productos, _categorias, _produccionBobinas, _produccionBobinasDetalle, _pesosProm,
            _especificaciones, _calendario, _ausencias, _trabajadores,
            ref _totalProgramadasPSAHoy, ref _totalResinaPS,
            ref _cajasProgramadasMesPS, ref _cajasFabricadasMesPS, ref _promedioCajasDiaPS, ref _promedioCajasDiaEmpacadorPS,
            ref _kgTransformadosPS, ref _diferenciaPorcentualPS, ref _pesoPromedioCajaKgPS,
            ref _cajaHoraPS, ref _resinaPSPS);

        btnCajasProgramadasMesPS.Text = _cajasProgramadasMesPS;
        btnCajasFabricadasMesPS.Text = _cajasFabricadasMesPS;
        lblPromedioCajasDiaPS.Text = _promedioCajasDiaPS;
        lblPromedioCajasDiaEmpacadorPS.Text = _promedioCajasDiaEmpacadorPS;
        ////// materia prima
        btnKgTransformadosPS.Text = _kgTransformadosPS;
        lblDiferenciaPorcentualPS.Text = _diferenciaPorcentualPS;
        //lblPesoPromedioCajaKgPS.Text = (_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPS + _totalVasosPS + _totalTapasPS + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "");
        lblPesoPromedioCajaKgPS.Text = _pesoPromedioCajaKgPS;
        ////// relación de ausencias
        //lblCajaHoraPS.Text = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / //_diasHabiles /
        //    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
        lblCajaHoraPS.Text = _cajaHoraPS;
        tcResinaPSPS.Text = _resinaPSPS;
    }

    private void CargarProduccionPP()
    {
        LimpiarTablaPP();

        //if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
        //    return;

        string _cajasProgramadasMesPP = ""; string _cajasFabricadasMesPP = ""; string _promedioCajasDiaPP = ""; string _promedioCajasDiaEmpacadorPP = "";
        string _kgTransformadosPP = ""; string _diferenciaPorcentualPP = ""; string _pesoPromedioCajaKgPP = "";
        string _cajaHoraPP = ""; string _resinaPPPP = "";

        ServicioProProduccion.CargarProduccionDePP(_fechaSeleccionada, _inicioMes, _produccionDelAno, _produccionFunparmDelAno, _programaDiarioProduccionDelAno, _produccionEmpacadoresDelAno,
            _maquinas, _maquinasProducto, _productos, _categorias, _produccionBobinas, _produccionBobinasDetalle, _pesosProm,
            _especificaciones, _calendario, _ausencias, _trabajadores,
            ref _totalProgramadasPPAHoy, ref _totalResinaPP,
            ref _cajasProgramadasMesPP, ref _cajasFabricadasMesPP, ref _promedioCajasDiaPP, ref _promedioCajasDiaEmpacadorPP,
            ref _kgTransformadosPP, ref _diferenciaPorcentualPP, ref _pesoPromedioCajaKgPP,
            ref _cajaHoraPP, ref _resinaPPPP
            );

        //// producción
        btnCajasProgramadasMesPP.Text = _cajasProgramadasMesPP;
        btnCajasFabricadasMesPP.Text = _cajasFabricadasMesPP;
        lblPromedioCajasDiaPP.Text = _promedioCajasDiaPP;
        lblPromedioCajasDiaEmpacadorPP.Text = _promedioCajasDiaEmpacadorPP;
        //// materia prima
        btnKgTransformadosPP.Text = _kgTransformadosPP;
        lblDiferenciaPorcentualPP.Text = _diferenciaPorcentualPP;
        lblPesoPromedioCajaKgPP.Text = _pesoPromedioCajaKgPP;
        //// relación de ausencias
        lblCajaHoraPP.Text = _cajaHoraPP;
        tcResinaPPPP.Text = _resinaPPPP;
    }

    private void CargarProduccionPP2()
    {
        LimpiarTablaPP2();

        //if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) > DateTime.Now)
        //    return;

        string _cajasProgramadasMesPP2 = "";
        string _cajasFabricadasMesPP2 = "";
        string _promedioCajasDiaPP2 = "";
        string _kgTransformadosPP2 = "";
        string _diferenciaPorcentualPP2 = "";
        string _pesoPromedioCajaKgPP2 = "";
        string _cajaHoraPP2 = "";
        string _resinaPPPP2 = "";

        ServicioProProduccion.CargarProduccionDePP2(_fechaSeleccionada, _inicioMes, _produccionDelAno, _produccionFunparmDelAno, _programaDiarioProduccionDelAno, _produccionEmpacadoresDelAno,
            _maquinas, _maquinasProducto, _productos, _categorias,
            _especificaciones, _calendario, _ausencias, _trabajadores,
            ref _totalProgramadasPP2AHoy, ref _totalResinaPP,
            ref _cajasProgramadasMesPP2, ref _cajasFabricadasMesPP2, ref _promedioCajasDiaPP2, ref _kgTransformadosPP2, ref _diferenciaPorcentualPP2, ref _pesoPromedioCajaKgPP2,
            ref _cajaHoraPP2, ref _resinaPPPP2);

        btnCajasProgramadasMesPP2.Text = _cajasProgramadasMesPP2;
        btnCajasFabricadasMesPP2.Text = _cajasFabricadasMesPP2;
        lblPromedioCajasDiaPP2.Text = _promedioCajasDiaPP2;// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
                                                           //// materia prima
        btnKgTransformadosPP2.Text = _kgTransformadosPP2;
        lblDiferenciaPorcentualPP2.Text = _diferenciaPorcentualPP2;
        lblPesoPromedioCajaKgPP2.Text = _pesoPromedioCajaKgPP2;
        //// relación de ausencias
        lblCajaHoraPP2.Text = _cajaHoraPP2;
        tcResinaPPPP2.Text = _resinaPPPP2;
    }

    private void LimpiarTablaPITILLO()
    {
        btnCajasProgramadasMesPITILLO.Text = "";
        btnCajasFabricadasMesPITILLO.Text = "";
        lblPromedioCajasDiaPITILLO.Text = "";
        lblPromedioCajasDiaEmpacadorPITILLO.Text = "";
        btnKgTransformadosPITILLO.Text = "";
        lblPesoPromedioCajaKgPITILLO.Text = "";
        lblCajaHoraPITILLO.Text = "";
    }

    private void LimpiarTablaPS()
    {
        btnCajasProgramadasMesPS.Text = "";
        btnCajasFabricadasMesPS.Text = "";
        //tcEficaciaPS.Text = "";
        //tcSaldoPS.Text = "";
        lblPromedioCajasDiaPS.Text = "";
        lblPromedioCajasDiaEmpacadorPS.Text = "";
        //tcPromedioEmpacadorasPS.Text = "";
        //tcVasosPS.Text = "";
        //tcTapasPS.Text = "";
        //tcPitillosPS.Text = "";
        //tcHeladeriaPS.Text = "";
        //tcPlatosPS.Text = "";
        //tcT567PS.Text = "";
        //tcPorcantajeVasosPS.Text = "";
        //tcPorcentajeTapasPS.Text = "";
        //tcPorcentajePitillosPS.Text = "";
        //tcPorcentajeHeladeriaPS.Text = "";
        //tcBobinasBuenasWelex1PS.Text = "";
        //tcBobinasBuenasWelex2PS.Text = "";
        //tcBobinasMalasWelex1PS.Text = "";
        //tcBobinasMalasWelex2PS.Text = "";
        //tcKgProcesadosWelex1PS.Text = "";
        //tcKgProcesadosWelex2PS.Text = "";
        //tcKgHoraWelex1PS.Text = "";
        //tcKgHoraWelex2PS.Text = "";
        btnKgTransformadosPS.Text = "";
        lblPesoPromedioCajaKgPS.Text = "";
        lblCajaHoraPS.Text = "";
        //tcPesoPromedioBultoKgPS.Text = "";
        //tcAusenciasEmpacadorasPS.Text = "";
        //tcAusenciasOperadoresPS.Text = "";
    }

    private void LimpiarTablaPP()
    {
        btnCajasProgramadasMesPP.Text = "";
        btnCajasFabricadasMesPP.Text = "";
        lblPromedioCajasDiaPP.Text = "";
        lblPromedioCajasDiaEmpacadorPP.Text = "";
        btnKgTransformadosPP.Text = "";
        lblPesoPromedioCajaKgPP.Text = "";
        lblCajaHoraPP.Text = "";
        //tcCajasProgramadasMesPP.Text = "";
        //tcCajasProgramadasAlPP.Text = "";
        //tcCajasFabricadasAlPP.Text = "";
        //tcEficaciaPP.Text = "";
        //tcSaldoPP.Text = "";
        //tcPromedioCajasDiaPP.Text = "";
        //tcPromedioCajasDiaEmpacadorasPP.Text = "";
        //tcPromedioEmpacadorasPP.Text = "";
        //tcBobinasBuenasPP.Text = "";
        //tcKgProcesadosPP.Text = "";
        //tcVelocidadPromedioEstrusoraLaminadoraPP.Text = "";
        //tcTiempoFabricacionPromedioBobinaPP.Text = "";
        //tcKgHoraPP.Text = "";
        //tcKGTransformadoPP.Text = "";
        //tcPesoPromedioCajaKgPP.Text = "";
        //tcAusenciasEmpacadorasPP.Text = "";
        //tcAusenciasOperadoresPP.Text = "";
    }

    private void LimpiarTablaPP2()
    {
        btnCajasProgramadasMesPP2.Text = "";
        btnCajasFabricadasMesPP2.Text = "";
        lblPromedioCajasDiaPP2.Text = "";
        lblPromedioCajasDiaEmpacadorPP2.Text = "";
        btnKgTransformadosPP2.Text = "";
        lblPesoPromedioCajaKgPP2.Text = "";
        lblCajaHoraPP2.Text = "";
        //tcCajasProgramadasMesPP2.Text = "";
        //tcCajasProgramadasAlPP2.Text = "";
        //tcCajasFabricadasAlPP2.Text = "";
        //tcEficaciaPP2.Text = "";
        //tcSaldoPP2.Text = "";
        //tcPromedioCajasDiaPP2.Text = "";
        //for (int i = tblParticipacionPorProductoPP2.Rows.Count - 1; i > 0; i--)
        //{
        //    tblParticipacionPorProductoPP2.Rows.RemoveAt(i);
        //}
        //tcKGTransformadoPP2.Text = "";
        //tcPesoPromedioCajaKgPP2.Text = "";
        //tcAusenciasEmpacadorasPP2.Text = "";
        //tcAusenciasOperadoresPP2.Text = "";
    }

    //private void CargarProduccionPITILLO()
    //{
    //    LimpiarTablaPITILLO();

    //    if (new DateTime(_hoy.Year, _hoy.Month, 1) > DateTime.Now)
    //        return;

    //    //// busca la producción del mes /////
    //    DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
    //    DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
    //    List<proProduccion> _produccionDelMes = _produccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value)).ToList();
    //    List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
    //    //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year && pro.IdPlanta == 1 && (new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month &&
    //        pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && (new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    //List<proProduccionBobinas> _produccionBobinasWelex1 = _produccionBobinas.Where(pro => pro.IdLaminadora == 3).ToList();
    //    //List<proProduccionBobinas> _produccionBobinasWelex2 = _produccionBobinas.Where(pro => pro.IdLaminadora == 4).ToList();
    //    //List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex1 = _produccionBobinasDetalle.Where(proDet => _produccionBobinasWelex1.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();
    //    //List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex2 = _produccionBobinasDetalle.Where(proDet => _produccionBobinasWelex2.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();
    //    List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 1).ToList();
    //    List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

    //    if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
    //    {
    //        int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

    //        //// revisa los pesos promedio
    //        foreach (proProduccion _pro in _produccionDelMes)
    //        {
    //            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
    //            _dtoPesoProm.IdProduccion = _pro.Id;
    //            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
    //            _dtoPesoProm.Fecha = _pro.Fecha;
    //            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

    //            List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
    //            foreach (proPesoProm _peso in _pesosPromPlanta)
    //            {
    //                decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                    decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                               .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
    //                                               .Last().ToString()) :
    //                    0;
    //                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje1.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje2.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje3.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje4.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje5.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje6.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje7.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje8.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje9.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje10.Value - _pesoCajaBolsa, 2); }
    //            }

    //            _DtoPesoPromDiario.Add(_dtoPesoProm);
    //        }

    //        decimal _totalProgramadoMes = 0;
    //        decimal _totalProgramadoAl = 0;
    //        decimal _totalFabricadasAl = 0;
    //        decimal _totalKGRealJ600 = 0;
    //        decimal _totalKGReferencialJ600 = 0;
    //        decimal _totalPitillosPITILLO = 0;
    //        //decimal _totalBobinasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Count();
    //        //decimal _totalBobinasMalasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => !pro.Peso.HasValue).Count();
    //        //decimal _totalKGProcesadosWelex1 = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
    //        //decimal _totalHorasProduccionBobinasWelex1 = (decimal)_produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue)
    //        //                                                                                     .Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //decimal _totalBobinasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Count();
    //        //decimal _totalBobinasMalasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => !pro.Peso.HasValue).Count();
    //        //decimal _totalKGProcesadosWelex2 = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
    //        //var a = _produccionBobinasDetalleWelex2.Where(pro => new int[] { 10, 15 }.Contains(pro.IdProducto.Value) && new int[] { 3, 6 }.Contains(pro.NumeroBobina.Value)).Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours });
    //        //var temp = a.Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour == 0 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //decimal _totalHorasProduccionBobinasWelex2 = (decimal)_produccionBobinasDetalleWelex2.Sum(pro => pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //var x1 = _produccionBobinasDetalleWelex2.Where(proDet => _produccionBobinasWelex2.Where(pro => pro.IdTurno == 4 && pro.Fecha.Day == 12).Select(pro => pro.Id).Contains(proDet.IdProduccionBobina) && proDet.Peso.HasValue)
    //        //    //.Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours })
    //        //    //.ToList();
    //        //                                        .Sum(pro => pro.Peso.Value);
    //        foreach (proCategoria _categoria in _categorias)
    //        {
    //            decimal _totalProgramado = 0;
    //            decimal _totalFabricadas = 0;
    //            decimal _totalKGReal = 0;
    //            decimal _totalKGReferencia = 0;

    //            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

    //            foreach (proProducto _producto in _productosEnCategoria.Where(pro => new int[] { 32, 33, 62 }.Contains(pro.Id)))
    //            {
    //                List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

    //                decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).Sum(pro => pro.Cajas) : 0;
    //                decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);
    //                decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
    //                decimal _eficaciaProducto = _cajasProgramadas > 0 ? Math.Round(_cajasFabricadas / _cajasProgramadas, 2) : 1;

    //                var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
    //                decimal _totalPeso = 0;
    //                int _cantidadPesos = 0;
    //                decimal _totalFecha = 0;
    //                int _cajasFabricadasFecha = 0;
    //                foreach (var _dto in _Dtos)
    //                {
    //                    _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
    //                    _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
    //                    _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
    //                    _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
    //                }
    //                decimal _totalKgReal = _totalFecha;
    //                decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
    //                                                                                               .OrderBy(esp => esp.FechaVigencia)
    //                                                                                               .Select(esp => esp.KgCaja.Value.ToString()).Last());

    //                _totalProgramado += _cajasProgramadas;
    //                _totalFabricadas += _cajasFabricadas;
    //                _totalKGReal += _totalKgReal;
    //                _totalKGReferencia += _totalKgReferencia;
    //            }

    //            _totalProgramadoMes += _totalProgramado;
    //            _totalFabricadasAl += _totalFabricadas;
    //            switch (_categoria.CodigoCategoria)
    //            {
    //                case "PITILLOS":
    //                    _totalPitillosPITILLO = _totalFabricadas;
    //                    _totalKGRealJ600 += _totalKGReal;
    //                    _totalKGReferencialJ600 += _totalKGReferencia;
    //                    break;
    //            }
    //        }

    //        //// determina los dias hábiles del mes hasta hoy
    //        int _diasHabiles = 0;
    //        List<proCalendario> _calendarioPlanta = _calendario.Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
    //        for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
    //        {
    //            if (_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
    //                _diasHabiles += 1;
    //            else if (!_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
    //                _diasHabiles += 1;
    //        }

    //        //// determina las cajas programadas hasta hoy segun promedio diario por semana
    //        int _diasHabilesSemana = 0;
    //        int _semana = 1;
    //        DateTime _inicioSemana = _inicioMes;
    //        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
    //        ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
    //        for (int i = 0; _inicioSemana.AddDays(i) <= _fechaSeleccionada && _inicioSemana.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
    //        {
    //            DateTime _diaPorEvaluar = _inicioSemana.AddDays(i);
    //            if (_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar && cal.Laborable == true))
    //                _diasHabilesSemana += 1;
    //            else if (!_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar) && ((int)_diaPorEvaluar.DayOfWeek > 0 && (int)_diaPorEvaluar.DayOfWeek < 6))
    //                _diasHabilesSemana += 1;

    //            //if ((int)_diaPorEvaluar.DayOfWeek == 6 && _diasHabilesSemana > 0)
    //            //{
    //            //    if (_semana == 1 && _diasSemana1 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
    //            //    else if (_semana == 2 && _diasSemana2 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
    //            //    else if (_semana == 3 && _diasSemana3 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
    //            //    else if (_semana == 4 && _diasSemana4 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
    //            //    else if (_semana == 5 && _diasSemana5 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
    //            //}
    //            //else if (_diaPorEvaluar.Date == DateTime.Now.AddDays(-1).Date)
    //            //{
    //            //    if (_semana == 1 && _diasSemana1 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
    //            //    else if (_semana == 2 && _diasSemana2 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
    //            //    else if (_semana == 3 && _diasSemana3 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
    //            //    else if (_semana == 4 && _diasSemana4 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
    //            //    else if (_semana == 5 && _diasSemana5 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
    //            //}
    //            _totalProgramadoAl = _programaDiarioProduccionDelMesPlanta.Where(pro => pro.Fecha <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);

    //            if ((int)_diaPorEvaluar.DayOfWeek == 6)
    //            {
    //                if (!(i == 0 && _inicioSemana.Day == 1))
    //                    _semana += 1;
    //                _inicioSemana = _inicioSemana.AddDays(i + 2);
    //                i = -1;
    //                _diasHabilesSemana = 0;
    //            }
    //        }
    //        _totalProgramadasPITILLOAHoy = _totalProgramadoAl;

    //        //// determina el promedio diario de empacadoras
    //        List<proProduccionEmpacador> _produccionEmpacadoresPlanta = _produccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
    //        List<int> _empacadorasDia = new List<int>();
    //        var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
    //        foreach (var _prod in _prods)
    //        {
    //            List<proProduccionEmpacador> _prodsEmpacadores = _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).ToList();
    //            _empacadorasDia.Add(_prodsEmpacadores.Select(prodEmp => prodEmp.IdTrabajador).Distinct().Count());
    //        }

    //        //// determina la relación de ausencias
    //        List<rrhhAusencia> _ausenciasPlanta = _ausencias.Where(aus => aus.IdPlanta == 1).ToList();
    //        int _empacadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
    //        int _operadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

    //        //// producción
    //        btnCajasProgramadasMesPITILLO.Text = string.Format("{0:n0}", _totalProgramadoMes);
    //        btnCajasFabricadasMesPITILLO.Text = string.Format("{0:n0}", _totalFabricadasAl);
    //        lblPromedioCajasDiaPITILLO.Text = string.Format("{0:n2}", (_totalFabricadasAl) / _diasHabiles);
    //        lblPromedioCajasDiaEmpacadorPITILLO.Text = (decimal)_diasHabiles > 0 && (decimal)_empacadorasDia.Sum() > 0 && (decimal)_empacadorasDia.Count() > 0 ? string.Format("{0:n2}", ((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count())) : "";
    //        ////// materia prima
    //        btnKgTransformadosPITILLO.Text = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600) : "";
    //        lblDiferenciaPorcentualPITILLO.Text = _totalKGReferencialJ600 > 0 ?
    //            string.Format("{0:p}",
    //                ((_totalKGRealJ600) / (_totalKGReferencialJ600)) - 1) :
    //            "";
    //        //string.Format("{0:p} / {1:p}",
    //        //    ((_totalKGRealEstireno) / (_totalKGReferencialEstireno)) - 1,
    //        //    ((_totalKGRealJ600) / (_totalKGReferencialJ600)) - 1) :
    //        //"";
    //        lblPesoPromedioCajaKgPITILLO.Text = //(_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPITILLO + _totalVasosPITILLO + _totalTapasPITILLO + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "") +
    //                                            //" / " +
    //            (_totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600 / (_totalPitillosPITILLO)) : "");
    //        ////// relación de ausencias
    //        lblCajaHoraPITILLO.Text = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
    //            ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
    //        tcResinaPPPITILLO.Text = string.Format("{0:n2}", _totalKGRealJ600);

    //        _totalResinaPP += _totalKGRealJ600;
    //    }
    //}

    //private void LimpiarTablaPITILLO()
    //{
    //    btnCajasProgramadasMesPITILLO.Text = "";
    //    btnCajasFabricadasMesPITILLO.Text = "";
    //    lblPromedioCajasDiaPITILLO.Text = "";
    //    lblPromedioCajasDiaEmpacadorPITILLO.Text = "";
    //    btnKgTransformadosPITILLO.Text = "";
    //    lblPesoPromedioCajaKgPITILLO.Text = "";
    //    lblCajaHoraPITILLO.Text = "";
    //}

    //private void CargarProduccionPS()
    //{
    //    LimpiarTablaPS();

    //    if (new DateTime(_hoy.Year, _hoy.Month, 1) > DateTime.Now)
    //        return;

    //    //// busca la producción del mes /////
    //    DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
    //    DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
    //    List<proProduccion> _produccionDelMes = _produccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
    //    List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
    //    //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month &&
    //        pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    //List<proProduccionBobinas> _produccionBobinasWelex1 = _produccionBobinas.Where(pro => pro.IdLaminadora == 3).ToList();
    //    //List<proProduccionBobinas> _produccionBobinasWelex2 = _produccionBobinas.Where(pro => pro.IdLaminadora == 4).ToList();
    //    //List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex1 = _produccionBobinasDetalle.Where(proDet => _produccionBobinasWelex1.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();
    //    //List<proProduccionBobinasDetalle> _produccionBobinasDetalleWelex2 = _produccionBobinasDetalle.Where(proDet => _produccionBobinasWelex2.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();
    //    List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 1).ToList();
    //    List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

    //    if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
    //    {
    //        decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
    //        decimal _cajasFabricadasDelMes = _produccionDelMes.Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas);
    //        int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

    //        //// revisa los pesos promedio
    //        foreach (proProduccion _pro in _produccionDelMes)
    //        {
    //            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
    //            _dtoPesoProm.IdProduccion = _pro.Id;
    //            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
    //            _dtoPesoProm.Fecha = _pro.Fecha;
    //            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

    //            List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
    //            foreach (proPesoProm _peso in _pesosPromPlanta)
    //            {
    //                decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                    decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                               .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
    //                                               .Last().ToString()) :
    //                    0;
    //                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje1.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje2.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje3.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje4.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje5.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje6.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje7.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje8.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje9.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje10.Value - _pesoCajaBolsa, 2); }
    //            }

    //            _DtoPesoPromDiario.Add(_dtoPesoProm);
    //        }
    //        foreach (proProduccionFunparm _pro in _produccionFunparmDelMes)
    //        {
    //            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
    //            _dtoPesoProm.IdProduccion = _pro.Id;
    //            _dtoPesoProm.IdProducto = _pro.IdProducto;
    //            _dtoPesoProm.Fecha = _pro.Fecha;
    //            _dtoPesoProm.CajasFabricadas = _pro.CajasProducidas;

    //            List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
    //            foreach (proPesoProm _peso in _pesosPromPlanta)
    //            {
    //                decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                    decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                               .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
    //                                               .Last().ToString()) :
    //                    0;
    //                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje1.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje2.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje3.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje4.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje5.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje6.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje7.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje8.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje9.Value - _pesoCajaBolsa, 2); }
    //                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje10.Value - _pesoCajaBolsa, 2); }
    //            }

    //            _DtoPesoPromDiario.Add(_dtoPesoProm);
    //        }

    //        decimal _totalProgramadoAl = 0;
    //        decimal _totalFabricadasAl = 0;
    //        decimal _totalKGRealEstireno = 0;
    //        decimal _totalKGReferencialEstireno = 0;
    //        decimal _totalVasosPS = 0;
    //        decimal _totalTapasPS = 0;
    //        decimal _totalHeladeriaPS = 0;
    //        //decimal _totalBobinasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Count();
    //        //decimal _totalBobinasMalasWelex1Al = _produccionBobinasDetalleWelex1.Where(pro => !pro.Peso.HasValue).Count();
    //        //decimal _totalKGProcesadosWelex1 = _produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
    //        //decimal _totalHorasProduccionBobinasWelex1 = (decimal)_produccionBobinasDetalleWelex1.Where(pro => pro.Peso.HasValue)
    //        //                                                                                     .Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //decimal _totalBobinasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Count();
    //        //decimal _totalBobinasMalasWelex2Al = _produccionBobinasDetalleWelex2.Where(pro => !pro.Peso.HasValue).Count();
    //        //decimal _totalKGProcesadosWelex2 = _produccionBobinasDetalleWelex2.Where(pro => pro.Peso.HasValue).Sum(pro => pro.Peso.Value);
    //        //var a = _produccionBobinasDetalleWelex2.Where(pro => new int[] { 10, 15 }.Contains(pro.IdProducto.Value) && new int[] { 3, 6 }.Contains(pro.NumeroBobina.Value)).Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours });
    //        //var temp = a.Sum(pro => pro.Peso.HasValue && pro.HoraFin.Value.Hour == 0 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //decimal _totalHorasProduccionBobinasWelex2 = (decimal)_produccionBobinasDetalleWelex2.Sum(pro => pro.HoraFin.Value.Hour <= 2 && pro.HoraInicio.Value.Hour > 21 ?
    //        //                                                                                                 pro.HoraFin.Value.AddDays(1).Subtract(pro.HoraInicio.Value).TotalHours :
    //        //                                                                                                 pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours);
    //        //var x1 = _produccionBobinasDetalleWelex2.Where(proDet => _produccionBobinasWelex2.Where(pro => pro.IdTurno == 4 && pro.Fecha.Day == 12).Select(pro => pro.Id).Contains(proDet.IdProduccionBobina) && proDet.Peso.HasValue)
    //        //    //.Select(pro => new { Peso = pro.Peso, HoraInicio = pro.HoraInicio, HoraFin = pro.HoraFin, Dif = pro.HoraFin.Value.Subtract(pro.HoraInicio.Value).TotalHours })
    //        //    //.ToList();
    //        //                                        .Sum(pro => pro.Peso.Value);
    //        foreach (proCategoria _categoria in _categorias)
    //        {
    //            decimal _totalProgramado = 0;
    //            decimal _totalFabricadas = 0;
    //            decimal _totalKGReal = 0;
    //            decimal _totalKGReferencia = 0;

    //            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();


    //            foreach (proProducto _producto in _productosEnCategoria.Where(pro => !(new int[] { 32, 33, 62 }.Contains(pro.Id))))
    //            {
    //                List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

    //                decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
    //                decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
    //                decimal _eficaciaProducto = _cajasProgramadas > 0 ? Math.Round(_cajasFabricadas / _cajasProgramadas, 2) : 1;

    //                var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
    //                decimal _totalPeso = 0;
    //                int _cantidadPesos = 0;
    //                decimal _totalFecha = 0;
    //                int _cajasFabricadasFecha = 0;
    //                foreach (var _dto in _Dtos)
    //                {
    //                    _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
    //                    _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
    //                    _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
    //                    _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
    //                }
    //                decimal _totalKgReal = _totalFecha;
    //                decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
    //                                                                                               .OrderBy(esp => esp.FechaVigencia)
    //                                                                                               .Select(esp => esp.KgCaja.Value.ToString()).Last());

    //                _totalProgramado += _cajasProgramadas;
    //                _totalFabricadas += _cajasFabricadas;
    //                _totalKGReal += _totalKgReal;
    //                _totalKGReferencia += _totalKgReferencia;
    //            }

    //            //_totalProgramadoMes += _totalProgramado;
    //            _totalFabricadasAl += _totalFabricadas;
    //            switch (_categoria.CodigoCategoria)
    //            {
    //                case "VASOS":
    //                    _totalVasosPS = _totalFabricadas;
    //                    _totalKGRealEstireno += _totalKGReal;
    //                    _totalKGReferencialEstireno += _totalKGReferencia;
    //                    break;
    //                case "TAPAS":
    //                    //_totalTapasPS = _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
    //                    _totalTapasPS = _totalFabricadas;
    //                    _totalKGRealEstireno += _totalKGReal;
    //                    _totalKGReferencialEstireno += _totalKGReferencia;
    //                    break;
    //                case "HELADERIA":
    //                    //_totalHeladeriaPS = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasBulto)
    //                    //                                                            - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
    //                    _totalHeladeriaPS = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto.Value)).Sum(pro => pro.CajasBulto);
    //                    _totalKGRealEstireno += _totalKGReal;
    //                    _totalKGReferencialEstireno += _totalKGReferencia;
    //                    break;
    //            }
    //        }

    //        //// determina los dias hábiles del mes hasta hoy
    //        int _diasHabiles = 0;
    //        List<proCalendario> _calendarioPlanta = _calendario.Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
    //        for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
    //        {
    //            if (_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
    //                _diasHabiles += 1;
    //            else if (!_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
    //                _diasHabiles += 1;
    //        }

    //        //// determina las cajas programadas hasta hoy segun promedio diario por semana
    //        int _diasHabilesSemana = 0;
    //        int _semana = 1;
    //        DateTime _inicioSemana = _inicioMes;
    //        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
    //        ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
    //        for (int i = 0; _inicioSemana.AddDays(i) <= _fechaSeleccionada && _inicioSemana.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
    //        {
    //            DateTime _diaPorEvaluar = _inicioSemana.AddDays(i);
    //            if (_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar && cal.Laborable == true))
    //                _diasHabilesSemana += 1;
    //            else if (!_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar) && ((int)_diaPorEvaluar.DayOfWeek > 0 && (int)_diaPorEvaluar.DayOfWeek < 6))
    //                _diasHabilesSemana += 1;

    //            //if ((int)_diaPorEvaluar.DayOfWeek == 6 && _diasHabilesSemana > 0)
    //            //{
    //            //    var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
    //            //    if (_semana == 1 && _diasSemana1 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
    //            //    else if (_semana == 2 && _diasSemana2 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
    //            //    else if (_semana == 3 && _diasSemana3 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
    //            //    else if (_semana == 4 && _diasSemana4 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
    //            //    else if (_semana == 5 && _diasSemana5 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
    //            //}
    //            //else if (_diaPorEvaluar.Date == DateTime.Now.AddDays(-1).Date)
    //            //{
    //            //    var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
    //            //    if (_semana == 1 && _diasSemana1 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
    //            //    else if (_semana == 2 && _diasSemana2 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
    //            //    else if (_semana == 3 && _diasSemana3 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
    //            //    else if (_semana == 4 && _diasSemana4 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
    //            //    else if (_semana == 5 && _diasSemana5 > 0)
    //            //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
    //            //}
    //            _totalProgramadoAl = _programaDiarioProduccionDelMesPlanta.Where(pro => pro.Fecha <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);

    //            if ((int)_diaPorEvaluar.DayOfWeek == 6)
    //            {
    //                if (!(i == 0 && _inicioSemana.Day == 1))
    //                    _semana += 1;
    //                _inicioSemana = _inicioSemana.AddDays(i + 2);
    //                i = -1;
    //                _diasHabilesSemana = 0;
    //            }
    //        }
    //        _totalProgramadasPSAHoy = _totalProgramadoAl;

    //        //// determina el promedio diario de empacadoras
    //        List<proProduccionEmpacador> _produccionEmpacadoresPlanta = _produccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
    //        List<int> _empacadorasDia = new List<int>();
    //        var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
    //        foreach (var _prod in _prods)
    //        {
    //            List<proProduccionEmpacador> _prodsEmpacadores = _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).ToList();
    //            _empacadorasDia.Add(_prodsEmpacadores.Select(prodEmp => prodEmp.IdTrabajador).Distinct().Count());
    //        }

    //        //// determina la relación de ausencias
    //        List<rrhhAusencia> _ausenciasPlanta = _ausencias.Where(aus => aus.IdPlanta == 1).ToList();
    //        int _empacadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
    //        int _operadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

    //        //// producción
    //        btnCajasProgramadasMesPS.Text = string.Format("{0:n0}", _cajasProgramadas);
    //        //btnCajasFabricadasMesPS.Text = string.Format("{0:n0}", _totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas));
    //        //lblPromedioCajasDiaPS.Text = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
    //        btnCajasFabricadasMesPS.Text = string.Format("{0:n0}", _cajasFabricadasDelMes);
    //        lblPromedioCajasDiaPS.Text = string.Format("{0:n2}", _cajasFabricadasDelMes / _diasHabiles);
    //        lblPromedioCajasDiaEmpacadorPS.Text = string.Format("{0:n2}", ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count()));
    //        ////// materia prima
    //        btnKgTransformadosPS.Text = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno) : "";
    //        lblDiferenciaPorcentualPS.Text = _totalKGReferencialEstireno > 0 ?
    //            string.Format("{0:p}",
    //                ((_totalKGRealEstireno) / (_totalKGReferencialEstireno)) - 1) :
    //            "";
    //        //lblPesoPromedioCajaKgPS.Text = (_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPS + _totalVasosPS + _totalTapasPS + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "");
    //        lblPesoPromedioCajaKgPS.Text = (_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPS + _totalVasosPS + _totalTapasPS)) : "");
    //        ////// relación de ausencias
    //        //lblCajaHoraPS.Text = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / //_diasHabiles /
    //        //    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
    //        lblCajaHoraPS.Text = string.Format("{0:n2}", (_cajasFabricadasDelMes) / //_diasHabiles /
    //            ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
    //        tcResinaPSPS.Text = string.Format("{0:n2}", _totalKGRealEstireno);

    //        _totalResinaPS += _totalKGRealEstireno;
    //    }
    //}

    //private void LimpiarTablaPS()
    //{
    //    btnCajasProgramadasMesPS.Text = "";
    //    btnCajasFabricadasMesPS.Text = "";
    //    //tcEficaciaPS.Text = "";
    //    //tcSaldoPS.Text = "";
    //    lblPromedioCajasDiaPS.Text = "";
    //    lblPromedioCajasDiaEmpacadorPS.Text = "";
    //    //tcPromedioEmpacadorasPS.Text = "";
    //    //tcVasosPS.Text = "";
    //    //tcTapasPS.Text = "";
    //    //tcPitillosPS.Text = "";
    //    //tcHeladeriaPS.Text = "";
    //    //tcPlatosPS.Text = "";
    //    //tcT567PS.Text = "";
    //    //tcPorcantajeVasosPS.Text = "";
    //    //tcPorcentajeTapasPS.Text = "";
    //    //tcPorcentajePitillosPS.Text = "";
    //    //tcPorcentajeHeladeriaPS.Text = "";
    //    //tcBobinasBuenasWelex1PS.Text = "";
    //    //tcBobinasBuenasWelex2PS.Text = "";
    //    //tcBobinasMalasWelex1PS.Text = "";
    //    //tcBobinasMalasWelex2PS.Text = "";
    //    //tcKgProcesadosWelex1PS.Text = "";
    //    //tcKgProcesadosWelex2PS.Text = "";
    //    //tcKgHoraWelex1PS.Text = "";
    //    //tcKgHoraWelex2PS.Text = "";
    //    btnKgTransformadosPS.Text = "";
    //    lblPesoPromedioCajaKgPS.Text = "";
    //    lblCajaHoraPS.Text = "";
    //    //tcPesoPromedioBultoKgPS.Text = "";
    //    //tcAusenciasEmpacadorasPS.Text = "";
    //    //tcAusenciasOperadoresPS.Text = "";
    //}

    //private void CargarProduccionPP()
    //{
    //    LimpiarTablaPP();

    //    if (new DateTime(_hoy.Year, _hoy.Month, 1) > DateTime.Now)
    //        return;

    //    //// busca la producción del mes /////
    //    DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
    //    DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
    //    List<proProduccion> _produccionDelMes = _produccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 4).ToList();
    //    List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 4).ToList();
    //    List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
    //    //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year && pro.IdPlanta == 4).ToList();
    //    List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month &&
    //        pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 4 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 4).ToList();
    //    List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();
    //    List<proProgramaProduccionDiaria> _programaProduccionDiara = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 4).ToList();
    //    List<proProduccionBobinas> _produccionBobinasPlanta = _produccionBobinas.Where(pro => pro.IdLaminadora == 5).ToList();
    //    List<proProduccionBobinasDetalle> _produccionBobinasDetallePlanta = _produccionBobinasDetalle.Where(proDet => _produccionBobinasPlanta.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();

    //    if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
    //    {
    //        decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
    //        decimal _cajasFabricadasDelMes = _produccionDelMes.Sum(pro => pro.CajasBulto);
    //        int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

    //        //// revisa los pesos promedio
    //        foreach (proProduccion _pro in _produccionDelMes)
    //        {
    //            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
    //            _dtoPesoProm.IdProduccion = _pro.Id;
    //            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
    //            _dtoPesoProm.Fecha = _pro.Fecha;
    //            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

    //            List<proPesoProm> _pesosPromPlanta = _pesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
    //            foreach (proPesoProm _peso in _pesosPromPlanta)
    //            {
    //                decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                        decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                                   .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
    //                                                   .Last().ToString()) :
    //                        0;
    //                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje1.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje2.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje3.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje4.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje5.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje6.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje7.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje8.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje9.Value - _pesoCajaBolsa; }
    //                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje10.Value - _pesoCajaBolsa; }
    //            }

    //            _DtoPesoPromDiario.Add(_dtoPesoProm);
    //        }

    //        decimal _totalProgramadoMes = 0;
    //        decimal _totalProgramadoAl = 0;
    //        decimal _totalFabricadasAl = 0;
    //        decimal _totalKGRealTransformado = 0;
    //        decimal _totalKGReferencialTransformado = 0;
    //        decimal _totalBobinasAl = _produccionBobinasDetallePlanta.Count();
    //        decimal _totalKGProcesados = _produccionBobinasDetallePlanta.Where(pro => pro.Ancho.HasValue && pro.Diametro.HasValue)
    //                                                              .Sum(pro => ServicioProLaminacion.CalcularPesoBobinaPP(pro.Diametro.Value, pro.Ancho.Value));
    //        foreach (proCategoria _categoria in _categorias)
    //        {
    //            decimal _totalProgramado = 0;
    //            decimal _totalFabricadas = 0;
    //            decimal _totalKGReal = 0;
    //            decimal _totalKGReferencia = 0;

    //            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

    //            foreach (proProducto _producto in _productosEnCategoria)
    //            {
    //                List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

    //                decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
    //                decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
    //                decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

    //                var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
    //                decimal _totalPeso = 0;
    //                int _cantidadPesos = 0;
    //                decimal _totalFecha = 0;
    //                int _cajasFabricadasFecha = 0;
    //                foreach (var _dto in _Dtos)
    //                {
    //                    _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
    //                    _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
    //                    _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
    //                    _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
    //                }
    //                decimal _totalKgReal = _totalFecha;
    //                decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
    //                                                                                               .OrderBy(esp => esp.FechaVigencia)
    //                                                                                               .Select(esp => esp.KgCaja.Value.ToString()).Last());
    //                _totalProgramado += _cajasProgramadas;
    //                _totalFabricadas += _cajasFabricadas;
    //                _totalKGReal += _totalKgReal;
    //                _totalKGReferencia += _totalKgReferencia;
    //            }

    //            _totalProgramadoMes += _totalProgramado;
    //            _totalFabricadasAl += _totalFabricadas;
    //            _totalKGRealTransformado += _totalKGReal;
    //            _totalKGReferencialTransformado += _totalKGReferencia;
    //            //switch (_categoria.CodigoCategoria)
    //            //{
    //            //    case "VASOS":
    //            //        tcVasos.Text = string.Format("{0:n0}", _totalFabricadas);
    //            //        break;
    //            //    case "TAPAS":
    //            //        tcTapas.Text = string.Format("{0:n0}", _totalFabricadas - _produccionFunparm.Sum(pro => pro.CajasProducidas));
    //            //        break;
    //            //    case "PITILLOS":
    //            //        tcPitillos.Text = string.Format("{0:n0}", _totalFabricadas);
    //            //        break;
    //            //    case "HELADERÍA":
    //            //        tcHeladeria.Text = string.Format("{0:n0}", _totalFabricadas);
    //            //        break;
    //            //}
    //        }

    //        //// determina los dias hábiles del mes hasta hoy
    //        int _diasHabiles = 0;
    //        List<proCalendario> _calendarioPlanta = _calendario.Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
    //        for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
    //        {
    //            if (_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
    //                _diasHabiles += 1;
    //            else if (!_calendarioPlanta.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
    //                _diasHabiles += 1;
    //        }
    //        //for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= _fechaSeleccionada; i++)
    //        //{
    //        //    if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
    //        //        _diasHabiles += 1;
    //        //    else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
    //        //        _diasHabiles += 1;
    //        //}

    //        _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date && pro.Fecha.Date <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);
    //        _totalProgramadasPPAHoy = _totalProgramadoAl;

    //        //// determina el promedio diario de empacadoras
    //        List<proProduccionEmpacador> _produccionEmpacadoresPlanta = _produccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
    //        int _empacadorasDia = 0;
    //        var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
    //        foreach (var _prod in _prods)
    //        {
    //            _empacadorasDia += _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
    //        }

    //        //// determina la velocidad promédio de fabricación de bobina
    //        decimal _totalFechas = 0;
    //        decimal _totalPromedios = 0;
    //        decimal _totalHorasDeTrabajo = 0;
    //        var _idsProduccionBobinasPorFecha = _produccionBobinasPlanta.GroupBy(pro => pro.Fecha);
    //        foreach (var _fecha in _idsProduccionBobinasPorFecha)
    //        {
    //            decimal _totalVelocidadFecha = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) && pro.VelocidadPromedio.HasValue)
    //                                                                    .Sum(pro => pro.VelocidadPromedio.Value);
    //            decimal _totalBobinas = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina)).Count();

    //            _totalFechas += 1;
    //            if (_totalVelocidadFecha > 0 && _totalBobinas > 0)
    //                _totalPromedios += _totalVelocidadFecha / _totalBobinas;
    //            var _horasProduccion = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) &&
    //                                                                          pro.HoraInicio.HasValue && pro.HoraFin.HasValue)
    //                                                            .GroupBy(pro => pro.HoraInicio.Value.ToString("HH:mm") + "-" + pro.HoraFin.Value.ToString("HH:mm")).ToList();

    //            foreach (var _grupo in _horasProduccion)
    //            {
    //                DateTime _horaInicio = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(0, 2)), int.Parse(_grupo.Key.Substring(3, 2)), 0);
    //                DateTime _horaFin = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(6, 2)), int.Parse(_grupo.Key.Substring(9, 2)), 0);
    //                _totalHorasDeTrabajo += _horaFin.Hour <= 3 && _horaInicio.Hour > 21 ?
    //                                        (decimal)_horaFin.AddDays(1).Subtract(_horaInicio).TotalHours :
    //                                        (decimal)_horaFin.Subtract(_horaInicio).TotalHours;
    //            }
    //        }

    //        //// determina la relación de ausencias
    //        List<rrhhAusencia> _ausenciasPlanta = _ausencias.Where(aus => aus.IdPlanta == 4).ToList();
    //        int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
    //        int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

    //        _totalProgramadoMes = _totalProgramadoMes == 0 ? _programaProduccionDiara.Sum(pro => pro.Cajas) : _totalProgramadoMes;

    //        //// producción
    //        btnCajasProgramadasMesPP.Text = string.Format("{0:n0}", _cajasProgramadas);
    //        btnCajasFabricadasMesPP.Text = string.Format("{0:n0}", _cajasFabricadasDelMes);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
    //        lblPromedioCajasDiaPP.Text = string.Format("{0:n2}", (_cajasFabricadasDelMes / _diasHabiles));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
    //        lblPromedioCajasDiaEmpacadorPP.Text = string.Format("{0:n2}", (((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / // - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles) /
    //                                                                     ((decimal)_empacadorasDia / (decimal)_prods.Count())));
    //        //// materia prima
    //        btnKgTransformadosPP.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
    //        lblDiferenciaPorcentualPP.Text = _totalKGReferencialTransformado > 0 ?
    //            string.Format("{0:p}", ((_totalKGRealTransformado) / (_totalKGReferencialTransformado)) - 1) :
    //            "";
    //        lblPesoPromedioCajaKgPP.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (decimal.Parse(btnCajasFabricadasMesPP.Text))) : "";
    //        //// relación de ausencias
    //        lblCajaHoraPP.Text = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
    //            ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
    //        tcResinaPPPP.Text = string.Format("{0:n2}", _totalKGRealTransformado);

    //        _totalResinaPP += _totalKGRealTransformado;
    //    }
    //}

    //private void LimpiarTablaPP()
    //{
    //    btnCajasProgramadasMesPP.Text = "";
    //    btnCajasFabricadasMesPP.Text = "";
    //    lblPromedioCajasDiaPP.Text = "";
    //    lblPromedioCajasDiaEmpacadorPP.Text = "";
    //    btnKgTransformadosPP.Text = "";
    //    lblPesoPromedioCajaKgPP.Text = "";
    //    lblCajaHoraPP.Text = "";
    //    //tcCajasProgramadasMesPP.Text = "";
    //    //tcCajasProgramadasAlPP.Text = "";
    //    //tcCajasFabricadasAlPP.Text = "";
    //    //tcEficaciaPP.Text = "";
    //    //tcSaldoPP.Text = "";
    //    //tcPromedioCajasDiaPP.Text = "";
    //    //tcPromedioCajasDiaEmpacadorasPP.Text = "";
    //    //tcPromedioEmpacadorasPP.Text = "";
    //    //tcBobinasBuenasPP.Text = "";
    //    //tcKgProcesadosPP.Text = "";
    //    //tcVelocidadPromedioEstrusoraLaminadoraPP.Text = "";
    //    //tcTiempoFabricacionPromedioBobinaPP.Text = "";
    //    //tcKgHoraPP.Text = "";
    //    //tcKGTransformadoPP.Text = "";
    //    //tcPesoPromedioCajaKgPP.Text = "";
    //    //tcAusenciasEmpacadorasPP.Text = "";
    //    //tcAusenciasOperadoresPP.Text = "";
    //}

    //private void CargarProduccionPP2()
    //{
    //    LimpiarTablaPP2();

    //    if (new DateTime(_hoy.Year, _hoy.Month, 1) > DateTime.Now)
    //        return;

    //    //// busca la producción del mes /////
    //    DateTime _fechaSeleccionada = new DateTime(_hoy.Year, _hoy.Month, DateTime.DaysInMonth(_hoy.Year, _hoy.Month));
    //    DateTime _inicioMes = new DateTime(_fechaSeleccionada.Year, _fechaSeleccionada.Month, 1);
    //    List<proProduccion> _produccionDelMes = _produccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 5).ToList();
    //    List<proProduccionFunparm> _produccionFunparmDelMes = _produccionFunparmDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 5).ToList();
    //    List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
    //    //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == _hoy.Month && pro.Ano == _hoy.Year && pro.IdPlanta == 5).ToList();
    //    List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month &&
    //        pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
    //    List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 5).ToList();
    //    List<proMaquinaProducto> _maquinasProductoPlanta = _maquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();
    //    List<proProgramaProduccionDiaria> _programaProduccionDiara = _programaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == _hoy.Month && pro.Fecha.Year == _hoy.Year && pro.IdPlanta == 5).ToList();

    //    if (_produccionDelMes.Count > 0 && _programaProduccionDiara.Count > 0)
    //    {
    //        int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
    //        int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

    //        //// revisa los pesos promedio
    //        foreach (proProduccion _pro in _produccionDelMes)
    //        {
    //            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
    //            _dtoPesoProm.IdProduccion = _pro.Id;
    //            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
    //            _dtoPesoProm.Fecha = _pro.Fecha;
    //            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

    //            List<proPesoProm> _pesosProm = new List<proPesoProm>();
    //            decimal k = (decimal)0.001;

    //            if (new DateTime(_hoy.Year, _hoy.Month, 1) < DateTime.Parse("01/02/2016"))
    //                _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
    //            else
    //                _pesosProm = MetodosPesoPromEstuche.BuscarPorProduccion(_pro.Id, conZupla)
    //                    .Select(pro => new proPesoProm
    //                    {
    //                        Id = pro.Id,
    //                        IdProduccion = pro.IdProduccion,
    //                        FechaCreacion = pro.FechaCreacion,
    //                        FechaModificacion = pro.FechaModificacion,
    //                        Funparm = pro.Funparm,
    //                        Pesaje1 = pro.Pesaje1 * k,
    //                        Pesaje2 = pro.Pesaje2 * k,
    //                        Pesaje3 = pro.Pesaje3 * k,
    //                        Pesaje4 = pro.Pesaje4 * k,
    //                        Pesaje5 = pro.Pesaje5 * k,
    //                        Pesaje6 = pro.Pesaje6 * k,
    //                        Pesaje7 = pro.Pesaje7 * k,
    //                        Pesaje8 = pro.Pesaje8 * k,
    //                        Pesaje9 = pro.Pesaje9 * k,
    //                        Pesaje10 = pro.Pesaje10 * k
    //                    }).ToList();

    //            foreach (proPesoProm _peso in _pesosProm)
    //            {
    //                //// si la fecha es mayor al 01/02/2016 se utiliza la cantidad de estuches por caja de lo contrario se deja en 1 
    //                decimal _estuchesPorCaja = 1;
    //                if (new DateTime(_hoy.Year, _hoy.Month, 1) >= DateTime.Parse("01/02/2016"))
    //                    _estuchesPorCaja = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                           decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                                      .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.EstucheCaja)
    //                                                      .Last().ToString()) :
    //                           1;
    //                //// si la fecha es menor al 01/02/2016 se utiliza el peso del carton mas la bolsa de lo contrario se deja en cero 
    //                decimal _pesoCajaBolsa = 0;
    //                if (new DateTime(_hoy.Year, _hoy.Month, 1) < DateTime.Parse("01/02/2016"))
    //                    _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
    //                           decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
    //                                                      .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
    //                                                      .Last().ToString()) :
    //                           0;

    //                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje1.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje2.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje3.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje4.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje5.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje6.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje7.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje8.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje9.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje10.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
    //            }

    //            _DtoPesoPromDiario.Add(_dtoPesoProm);
    //        }

    //        decimal _totalProgramadoMes = 0;
    //        decimal _totalProgramadoAl = 0;
    //        decimal _totalFabricadasAl = _produccionDelMes.Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date).Sum(pro => pro.CajasBulto);
    //        decimal _totalKGRealTransformado = 0;
    //        decimal _totalKGReferencialTransformado = 0;
    //        foreach (proCategoria _categoria in _categorias)
    //        {
    //            decimal _totalProgramado = 0;
    //            decimal _totalFabricadas = 0;
    //            decimal _totalKGReal = 0;
    //            decimal _totalKGReferencia = 0;

    //            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

    //            foreach (proProducto _producto in _productosEnCategoria)
    //            {
    //                List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

    //                decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
    //                decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
    //                decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
    //                decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

    //                var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
    //                decimal _totalPeso = 0;
    //                int _cantidadPesos = 0;
    //                decimal _totalFecha = 0;
    //                int _cajasFabricadasFecha = 0;
    //                foreach (var _dto in _Dtos)
    //                {
    //                    _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
    //                    _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
    //                    _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
    //                    _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
    //                }
    //                decimal _totalKgReal = _totalFecha;
    //                decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
    //                                                                                               .OrderBy(esp => esp.FechaVigencia)
    //                                                                                               .Select(esp => esp.KgCaja.Value.ToString()).Last());
    //                _totalProgramado += _cajasProgramadas;
    //                _totalFabricadas += _cajasFabricadas;
    //                _totalKGReal += _totalKgReal;
    //                _totalKGReferencia += _totalKgReferencia;
    //            }

    //            _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
    //            _totalKGRealTransformado += _totalKGReal;
    //            _totalKGReferencialTransformado += _totalKGReferencia;
    //        }

    //        //// determina los dias hábiles del mes hasta hoy
    //        int _diasHabiles = 0;
    //        for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= _fechaSeleccionada; i++)
    //        {
    //            if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
    //                _diasHabiles += 1;
    //            else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
    //                _diasHabiles += 1;
    //        }
    //        _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= _fechaSeleccionada.Date && pro.Fecha.Date <= DateTime.Now.AddDays(-1)).Sum(pro => pro.Cajas);
    //        _totalProgramadasPP2AHoy = _totalProgramadoAl;

    //        //// determina el promedio diario de empacadoras
    //        List<proProduccionEmpacador> _produccionEmpacadoresPlanta = _produccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
    //        int _empacadorasDia = 0;
    //        var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
    //        foreach (var _prod in _prods)
    //        {
    //            _empacadorasDia += _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
    //        }

    //        //// determina la relación de ausencias
    //        List<rrhhAusencia> _ausenciasPlanta = _ausencias.Where(aus => aus.IdPlanta == 5).ToList();
    //        int _empacadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
    //        int _operadoresAusentes = _ausenciasPlanta.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

    //        //// producción
    //        btnCajasProgramadasMesPP2.Text = string.Format("{0:n0}", _totalProgramadoMes);
    //        btnCajasFabricadasMesPP2.Text = string.Format("{0:n0}", _totalFabricadasAl);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
    //        lblPromedioCajasDiaPP2.Text = string.Format("{0:n2}", (_totalFabricadasAl / _diasHabiles));// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
    //        //// materia prima
    //        btnKgTransformadosPP2.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
    //        lblDiferenciaPorcentualPP2.Text = _totalKGReferencialTransformado > 0 ?
    //            string.Format("{0:p}", (_totalKGRealTransformado / _totalKGReferencialTransformado) - 1) : "";
    //        lblPesoPromedioCajaKgPP2.Text = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (_totalFabricadasAl)) : "";
    //        ////// relación de ausencias
    //        lblCajaHoraPP2.Text = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
    //            ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
    //        tcResinaPPPP2.Text = string.Format("{0:n2}", _totalKGRealTransformado);

    //        _totalResinaPP += _totalKGRealTransformado;
    //    }
    //}

    //private void LimpiarTablaPP2()
    //{
    //    btnCajasProgramadasMesPP2.Text = "";
    //    btnCajasFabricadasMesPP2.Text = "";
    //    lblPromedioCajasDiaPP2.Text = "";
    //    lblPromedioCajasDiaEmpacadorPP2.Text = "";
    //    btnKgTransformadosPP2.Text = "";
    //    lblPesoPromedioCajaKgPP2.Text = "";
    //    lblCajaHoraPP2.Text = "";
    //    //tcCajasProgramadasMesPP2.Text = "";
    //    //tcCajasProgramadasAlPP2.Text = "";
    //    //tcCajasFabricadasAlPP2.Text = "";
    //    //tcEficaciaPP2.Text = "";
    //    //tcSaldoPP2.Text = "";
    //    //tcPromedioCajasDiaPP2.Text = "";
    //    //for (int i = tblParticipacionPorProductoPP2.Rows.Count - 1; i > 0; i--)
    //    //{
    //    //    tblParticipacionPorProductoPP2.Rows.RemoveAt(i);
    //    //}
    //    //tcKGTransformadoPP2.Text = "";
    //    //tcPesoPromedioCajaKgPP2.Text = "";
    //    //tcAusenciasEmpacadorasPP2.Text = "";
    //    //tcAusenciasOperadoresPP2.Text = "";
    //}
}