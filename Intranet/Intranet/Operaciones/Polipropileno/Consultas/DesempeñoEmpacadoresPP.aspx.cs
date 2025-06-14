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
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_DesempeñoEmpacadoresPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen desempeño de empacadores PP" });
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
            //CargarProduccion();
        }

        //CargarMaquinas();
        CargarProduccion();
    }

    private void CargarProduccion()
    {
        DateTime _inicioMes = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        if (_inicioMes.DayOfWeek == DayOfWeek.Saturday)
            _inicioMes = _inicioMes.AddDays(2);
        else if (_inicioMes.DayOfWeek == DayOfWeek.Sunday)
            _inicioMes = _inicioMes.AddDays(1);

        DataTable _empacadoresSinFiltrar = conZupla.ObtenerTrabajadores();
        List<DataRow> _empacadoresAFiltrar = new List<DataRow>();
        foreach (DataRow _linea in _empacadoresSinFiltrar.Rows)
        {
            //if (_linea["id"].ToString() != "2136")
            //    continue;

            if (_linea["fechaDesactivacion"] != null && _linea["fechaDesactivacion"].ToString() != "")
            {
                DateTime _ultimoDiaMesDesactivacion = DateTime.Parse(_linea["fechaDesactivacion"].ToString());
                _ultimoDiaMesDesactivacion = new DateTime(_ultimoDiaMesDesactivacion.Year, _ultimoDiaMesDesactivacion.Month, DateTime.DaysInMonth(_ultimoDiaMesDesactivacion.Year, _ultimoDiaMesDesactivacion.Month));

                if (_ultimoDiaMesDesactivacion >= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
                {

                }
                else
                    _empacadoresAFiltrar.Add(_linea);
            }
        }
        foreach (DataRow _linea in _empacadoresAFiltrar)
            _empacadoresSinFiltrar.Rows.Remove(_linea);
        
        DataView _empacadores = new DataView(_empacadoresSinFiltrar);
        _empacadores.RowFilter = "idRol = 1 and idPlanta = 4";
        //_empacadores.RowFilter = "id = 2085";
        List<int> _idsEmpacadores = new List<int>();
        for (int i = 0; i < _empacadores.Count; i++)
        {
            _idsEmpacadores.Add(int.Parse(_empacadores[i]["id"].ToString()));
        }

        List<proProduccion> _produccionesPlantaPS = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla);
        List<proProduccion> _produccionesPlantaPP = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 4, conZupla);
        List<proProduccion> _produccionesPlantaPP2 = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 5, conZupla);
        List<proProduccion> _producciones = new List<proProduccion>();
        _producciones.AddRange(_produccionesPlantaPP);
        _producciones.AddRange(_produccionesPlantaPS.Where(pro => MetodosProduccionEmpacador.BuscarPorIdsEmpacadores(_idsEmpacadores, conZupla).Select(proEmp => proEmp.IdProduccion).Contains(pro.Id)).ToList());
        _producciones.AddRange(_produccionesPlantaPP2.Where(pro => MetodosProduccionEmpacador.BuscarPorIdsEmpacadores(_idsEmpacadores, conZupla).Select(proEmp => proEmp.IdProduccion).Contains(pro.Id)).ToList());
        if (_producciones.Count == 0)
            return;
        List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(_producciones.Select(pro => pro.IdMaquina).ToList(), conZupla);

        try
        {
            for (int i = 0; i < _empacadores.Count; i++)
            {
                DateTime _dia1Semana2 = _inicioMes.AddDays(8 - (int)_inicioMes.DayOfWeek);
                DateTime _dia1Semana3 = _inicioMes.AddDays(15 - (int)_inicioMes.DayOfWeek);
                DateTime _dia1Semana4 = _inicioMes.AddDays(22 - (int)_inicioMes.DayOfWeek);
                DateTime _dia1Semana5 = _inicioMes.AddDays(29 - (int)_inicioMes.DayOfWeek);
                List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Laborable == false && cal.Fecha.Year == _inicioMes.Year && cal.Fecha.Month == _inicioMes.Month).ToList();

                //// busca la producción por semana para el empacador actual ////////////////
                //// semana 1
                decimal _eficienciaEmpacadorSemana1 = 0;
                decimal _eficienciaEmpacadorSemana2 = 0;
                decimal _eficienciaEmpacadorSemana3 = 0;
                decimal _eficienciaEmpacadorSemana4 = 0;
                decimal _eficienciaEmpacadorSemana5 = 0;
                List<proProduccion> _prods = _producciones.Where(pro => pro.Fecha >= _inicioMes && pro.Fecha <= _inicioMes.AddDays(6 - (int)_inicioMes.DayOfWeek)).ToList();
                if (_prods.Count > 0)
                {
                    _eficienciaEmpacadorSemana1 = CalcularEficienciaPorEmpacador(_prods, _maquinaProductos, Int32.Parse(_empacadores[i]["id"].ToString()), _calendario);
                    //_eficienciaEmpacadorSemana1 = CalcularEficienciaPorEmpacador(_prods, _inicioMes, _inicioMes.AddDays(4), Int32.Parse(_empacadores[i]["id"].ToString()));
                }

                //// semana 2 
                _prods = _producciones.Where(pro => pro.Fecha >= _dia1Semana2 && pro.Fecha <= _dia1Semana2.AddDays(4)).ToList();
                if (_prods.Count > 0)
                {
                    _eficienciaEmpacadorSemana2 = CalcularEficienciaPorEmpacador(_prods, _maquinaProductos, Int32.Parse(_empacadores[i]["id"].ToString()), _calendario);
                    //_eficienciaEmpacadorSemana2 = CalcularEficienciaPorEmpacador(_prods, _dia1Semana2, _dia1Semana2.AddDays(4), Int32.Parse(_empacadores[i]["id"].ToString()));
                }

                //// semana 3
                _prods = _producciones.Where(pro => pro.Fecha >= _dia1Semana3 && pro.Fecha <= _dia1Semana3.AddDays(4)).ToList();
                if (_prods.Count > 0)
                {
                    _eficienciaEmpacadorSemana3 = CalcularEficienciaPorEmpacador(_prods, _maquinaProductos, Int32.Parse(_empacadores[i]["id"].ToString()), _calendario);
                    //_eficienciaEmpacadorSemana3 = CalcularEficienciaPorEmpacador(_prods, _dia1Semana3, _dia1Semana3.AddDays(4), Int32.Parse(_empacadores[i]["id"].ToString()));
                }

                //// semana 4
                _prods = _producciones.Where(pro => pro.Fecha >= _dia1Semana4 && pro.Fecha <= _dia1Semana4.AddDays(4)).ToList();
                if (_prods.Count > 0)
                {
                    _eficienciaEmpacadorSemana4 = CalcularEficienciaPorEmpacador(_prods, _maquinaProductos, Int32.Parse(_empacadores[i]["id"].ToString()), _calendario);
                    //_eficienciaEmpacadorSemana4 = CalcularEficienciaPorEmpacador(_prods, _dia1Semana4, _dia1Semana4.AddDays(4), Int32.Parse(_empacadores[i]["id"].ToString()));
                }

                //// semana 5
                _prods = _dia1Semana5.Month == _inicioMes.Month ? _producciones.Where(pro => pro.Fecha >= _dia1Semana5 && pro.Fecha <= _dia1Semana5.AddDays(4)).ToList() : new List<proProduccion>();
                if (_prods.Count > 0)
                {
                    _eficienciaEmpacadorSemana5 = CalcularEficienciaPorEmpacador(_prods, _maquinaProductos, Int32.Parse(_empacadores[i]["id"].ToString()), _calendario);
                    //_eficienciaEmpacadorSemana5 = CalcularEficienciaPorEmpacador(_prods, _dia1Semana5, _dia1Semana5.AddDays(4), Int32.Parse(_empacadores[i]["id"].ToString()));
                }
                /////////////////////////////////////////////////////////////////////////////
                TableRow trEmpacador = new TableRow();
                TableCell tcSemana1 = new TableCell { Text = _eficienciaEmpacadorSemana1 > 0 ? string.Format("{0:p}", _eficienciaEmpacadorSemana1) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) };
                LinkButton btnSemana1 = new LinkButton { Text = tcSemana1.Text, CommandArgument = _inicioMes.ToShortDateString(), ToolTip = _empacadores[i]["id"].ToString(), ID = _empacadores[i]["id"].ToString() + _inicioMes.ToShortDateString() };
                btnSemana1.Click += btnSemana_Click;
                //updSemanaEmpacador.Triggers.Add(new AsyncPostBackTrigger { ControlID = btnSemana1.ID, EventName = "Click" });
                btnSemana1.Font.Underline = false;
                tcSemana1.Controls.Add(btnSemana1);
                TableCell tcSemana2 = new TableCell { Text = _eficienciaEmpacadorSemana2 > 0 ? string.Format("{0:p}", _eficienciaEmpacadorSemana2) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) };
                LinkButton btnSemana2 = new LinkButton { Text = tcSemana2.Text, CommandArgument = _dia1Semana2.ToShortDateString(), ToolTip = _empacadores[i]["id"].ToString(), ID = _empacadores[i]["id"].ToString() + _dia1Semana2.ToShortDateString() };
                btnSemana2.Click += btnSemana_Click;
                //updSemanaEmpacador.Triggers.Add(new AsyncPostBackTrigger { ControlID = btnSemana2.ID, EventName = "Click" });
                btnSemana2.Font.Underline = false;
                tcSemana2.Controls.Add(btnSemana2);
                TableCell tcSemana3 = new TableCell { Text = _eficienciaEmpacadorSemana3 > 0 ? string.Format("{0:p}", _eficienciaEmpacadorSemana3) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) };
                LinkButton btnSemana3 = new LinkButton { Text = tcSemana3.Text, CommandArgument = _dia1Semana3.ToShortDateString(), ToolTip = _empacadores[i]["id"].ToString(), ID = _empacadores[i]["id"].ToString() + _dia1Semana3.ToShortDateString() };
                btnSemana3.Click += btnSemana_Click;
                //updSemanaEmpacador.Triggers.Add(new AsyncPostBackTrigger { ControlID = btnSemana3.ID, EventName = "Click" });
                btnSemana3.Font.Underline = false;
                tcSemana3.Controls.Add(btnSemana3);

                TableCell tcSemana4 = new TableCell { Text = _eficienciaEmpacadorSemana4 > 0 ? string.Format("{0:p}", _eficienciaEmpacadorSemana4) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) };
                LinkButton btnSemana4 = new LinkButton { Text = tcSemana4.Text, CommandArgument = _dia1Semana4.ToShortDateString(), ToolTip = _empacadores[i]["id"].ToString(), ID = _empacadores[i]["id"].ToString() + _dia1Semana4.ToShortDateString() };
                btnSemana4.Click += btnSemana_Click;
                //updSemanaEmpacador.Triggers.Add(new AsyncPostBackTrigger { ControlID = btnSemana4.ID, EventName = "Click" });
                btnSemana4.Font.Underline = false;
                tcSemana4.Controls.Add(btnSemana4);
                TableCell tcSemana5 = new TableCell { Text = _eficienciaEmpacadorSemana5 > 0 ? string.Format("{0:p}", _eficienciaEmpacadorSemana5) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) };
                LinkButton btnSemana5 = new LinkButton { Text = tcSemana5.Text, CommandArgument = _dia1Semana5.ToShortDateString(), ToolTip = _empacadores[i]["id"].ToString(), ID = _empacadores[i]["id"].ToString() + _dia1Semana5.ToShortDateString() };
                btnSemana5.Click += btnSemana_Click;
                //updSemanaEmpacador.Triggers.Add(new AsyncPostBackTrigger { ControlID = btnSemana5.ID, EventName = "Click" });
                btnSemana5.Font.Underline = false;
                tcSemana5.Controls.Add(btnSemana5);

                decimal _semanas = ServicioProCalendario.CalcularSemanasTrabajadas(txtAno.Text, drpMes.SelectedIndex + 1);
                //decimal _eficienciaEmpacadorMes = (_eficienciaEmpacadorSemana1 +
                //                                              _eficienciaEmpacadorSemana2 +
                //                                              _eficienciaEmpacadorSemana3 +
                //                                              _eficienciaEmpacadorSemana4 +
                //                                              _eficienciaEmpacadorSemana5) /
                //                                              (_dia1Semana5.Month == _dia1Semana4.Month ? 5 : 4);
                decimal _eficienciaEmpacadorMes = (_eficienciaEmpacadorSemana1 +
                                                              _eficienciaEmpacadorSemana2 +
                                                              _eficienciaEmpacadorSemana3 +
                                                              _eficienciaEmpacadorSemana4 +
                                                              _eficienciaEmpacadorSemana5) /
                                                              _semanas;
                trEmpacador.Cells.AddRange(new TableCell[] { new TableCell { Text = _empacadores[i]["nombre"].ToString(), BorderWidth = new Unit(1) },
                                                             tcSemana1,
                                                             tcSemana2,
                                                             tcSemana3,
                                                             tcSemana4,
                                                             tcSemana5,
                                                             new TableCell { Text = _eficienciaEmpacadorMes > 0 ? string.Format("{0:p}", _eficienciaEmpacadorMes) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80) },
                                                             new TableCell { BorderWidth = new Unit(1) } });
                tblEmpacadores.Rows.Add(trEmpacador);

                if (_eficienciaEmpacadorMes > 0)
                {
                    try
                    {
                        MetodosEficaciaMensualEmpacador.Insertar(new proEficaciaMensualEmpacador { IdTrabajador = int.Parse(_empacadores[i]["id"].ToString()), Mes = _inicioMes.Month, Ano = _inicioMes.Year, Eficacia = _eficienciaEmpacadorMes, Usuario = User.Identity.Name.Split('\\').ElementAt(1) }, conZupla);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("Duplicate"))
                            MetodosEficaciaMensualEmpacador.Actualizar(new proEficaciaMensualEmpacador { IdTrabajador = int.Parse(_empacadores[i]["id"].ToString()), Mes = _inicioMes.Month, Ano = _inicioMes.Year, Eficacia = _eficienciaEmpacadorMes, Usuario = User.Identity.Name.Split('\\').ElementAt(1) }, conZupla);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = Color.Red;
        }

        EscribirObservaciones();
        for (int _columna = 1; _columna < tblEmpacadores.Rows[1].Cells.Count - 1; _columna++)
        {
            if (((LinkButton)tblEmpacadores.Rows[1].Cells[_columna].Controls[0]).ToolTip == "true")
                OrdenarEmpacadores(int.Parse(((LinkButton)tblEmpacadores.Rows[1].Cells[_columna].Controls[0]).CommandArgument));
        }
    }

    void btnSemana_Click(object sender, EventArgs e)
    {
        //CargarProduccion();
        int _diasRestantes = 0;
        DateTime _dia1Semana = DateTime.Parse(((LinkButton)sender).CommandArgument);
        //_diasRestantes = 5 - (int)_dia1Semana.DayOfWeek;
        for (int _dia = 1; _dia1Semana.AddDays(_dia).DayOfWeek <= DayOfWeek.Friday; _dia++)
        {
            if (_dia1Semana.AddDays(_dia).Month == _dia1Semana.Month)
                _diasRestantes = _dia;
            else
                break;
        }
        List<proProduccion> _produccionesPlantaPS = MetodosProduccion.BuscarPorRangoFechaPlanta(_dia1Semana, _dia1Semana.AddDays(_diasRestantes), 1, conZupla).OrderBy(pro => pro.Fecha).ToList();
        List<proProduccion> _produccionesPlantaPP = MetodosProduccion.BuscarPorRangoFechaPlanta(_dia1Semana, _dia1Semana.AddDays(_diasRestantes), 4, conZupla).OrderBy(pro => pro.Fecha).ToList();
        List<proProduccion> _produccionesPlantaPP2 = MetodosProduccion.BuscarPorRangoFechaPlanta(_dia1Semana, _dia1Semana.AddDays(_diasRestantes), 5, conZupla).OrderBy(pro => pro.Fecha).ToList();
        List<proProduccion> _producciones = new List<proProduccion>();// MetodosProduccion.BuscarPorRangoFechaPlanta(_dia1Semana, _dia1Semana.AddDays(_diasRestantes), 4, conZupla).OrderBy(pro => pro.Fecha).ToList();
        _producciones.AddRange(_produccionesPlantaPP);
        _producciones.AddRange(_produccionesPlantaPS.Where(pro => MetodosProduccionEmpacador.BuscarPorIdsEmpacadores(new List<int>() { int.Parse(((LinkButton)sender).ToolTip) }, conZupla).Select(proEmp => proEmp.IdProduccion).Contains(pro.Id)).ToList());
        _producciones.AddRange(_produccionesPlantaPP2.Where(pro => MetodosProduccionEmpacador.BuscarPorIdsEmpacadores(new List<int>() { int.Parse(((LinkButton)sender).ToolTip) }, conZupla).Select(proEmp => proEmp.IdProduccion).Contains(pro.Id)).ToList());

        List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionEmpacador> _produccionesEmpacador = _produccionEmpacadores.Where(pro => pro.IdTrabajador.ToString() == ((LinkButton)sender).ToolTip).ToList();

        _producciones = _producciones.Where(pro => _produccionesEmpacador.Select(proEmp => proEmp.IdProduccion).ToList().Contains(pro.Id)).ToList();
        List<string> _idsProductosMaquina = _producciones.Select(pro => pro.IdProducto.ToString() + "_" + pro.IdMaquina.ToString() + "_" + pro.IdTurno.ToString()).OrderBy(ids => ids).Distinct().ToList();
        //List<int> _idsProductos = _producciones.Select(pro => pro.IdProducto).OrderBy(ids => ids).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proMaquinaProducto> _productosMaquina = MetodosMaquinaProducto.BuscarPorIdsMaquina(_producciones.Select(pro => pro.IdMaquina).ToList(), conZupla);
        List<proProduccionSemanal> _produccionesSemanal = MetodosProduccionSemanal.BuscarPorRangoFechaPlanta(_dia1Semana, _dia1Semana.AddDays(_diasRestantes), 4, conZupla).Where(proSem => _producciones.Select(pro => pro.IdMaquina).ToList().Contains(proSem.IdMaquina)).ToList();
        List<proProduccionSemanalEmpacador> _produccionesSemanalEmpacador = MetodosProduccionSemanalEmpacador.BuscarPorIdsProduccionSemanal(_produccionesSemanal.Select(pro => pro.Id).ToList(), conZupla);

        //// crea la línea de los productos
        TableRow trProducto = new TableRow { BackColor = Color.FromArgb(0, 176, 240) };
        trProducto.Cells.Add(new TableCell { Text = "Producto", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) });
        //// crea la línea de los estimados
        TableRow trEstimados = new TableRow { BackColor = Color.FromArgb(219, 238, 243) };
        trEstimados.Cells.Add(new TableCell { Text = "Cajas/Dia/Empacador", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) });
        //// crea las celdas con los productos y los estimados
        foreach(string _idProducto in _idsProductosMaquina)
        {
            TableCell tcProducto = new TableCell { Text = _productos.Where(pro => pro.Id.ToString() == _idProducto.Split('_').ElementAt(0)).Select(pro => pro.CodigoProducto).Single(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
            trProducto.Cells.Add(tcProducto);

            TableCell tcEstimado = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
            decimal _estimado = 0;
            if (_produccionesSemanalEmpacador.Count > 0)
            {

                _estimado = _produccionesSemanalEmpacador.Where(proSemEmp => _produccionesSemanal.Where(pro => pro.IdProducto.ToString() == _idProducto.Split('_').ElementAt(0) &&
                                                                                                               pro.IdMaquina.ToString() == _idProducto.Split('_').ElementAt(1))
                                                                                                 .Select(pro => pro.Id).Contains(proSemEmp.IdProduccionSemanal) &&
                                                                             proSemEmp.IdEmpacador.ToString() == ((LinkButton)sender).ToolTip)
                                                         .Select(proSemEmp => proSemEmp.CajasProgramadas).Single();
            }
            else
            {
                if (_idProducto.Split('_').ElementAt(2) == "1")
                    _estimado = _productosMaquina.Where(pro => pro.IdProducto.ToString() == _idProducto.Split('_').ElementAt(0) &&
                                                               pro.IdMaquina.ToString() == _idProducto.Split('_').ElementAt(1))
                                                 .Select(pro => pro.CapacidadT1)
                                                 .Single();
                else if (_idProducto.Split('_').ElementAt(2) == "3")
                    _estimado = _productosMaquina.Where(pro => pro.IdProducto.ToString() == _idProducto.Split('_').ElementAt(0) &&
                                                               pro.IdMaquina.ToString() == _idProducto.Split('_').ElementAt(1))
                                                 .Select(pro => pro.CapacidadT2)
                                                 .Single();
                else if (_idProducto.Split('_').ElementAt(2) == "4")
                    _estimado = _productosMaquina.Where(pro => pro.IdProducto.ToString() == _idProducto.Split('_').ElementAt(0) &&
                                                               pro.IdMaquina.ToString() == _idProducto.Split('_').ElementAt(1))
                                                 .Select(pro => pro.CapacidadT3)
                                                 .Single();
            }
            tcEstimado.Text = _estimado.ToString();
            trEstimados.Cells.Add(tcEstimado);
        }
        trProducto.Cells.AddRange(new TableCell[] { new TableCell { Text = "Total día", HorizontalAlign = HorizontalAlign.Center, RowSpan = 2, BorderWidth = new Unit(1) },
                                                    new TableCell { Text = "Eficacia", HorizontalAlign = HorizontalAlign.Center, RowSpan = 2, BorderWidth = new Unit(1) } });

        tblSemanaEmpacador.Rows.AddRange(new TableRow[] { trProducto,
                                                          trEstimados });

        DataTable dtProduccion = new DataTable();
        dtProduccion.Columns.Add("dia");
        for (int i = 1; i <= _idsProductosMaquina.Count; i++)
        {
            dtProduccion.Columns.Add(i.ToString());
        }

        DataTable dtEmpacadoresProduccion = new DataTable();
        dtEmpacadoresProduccion.Columns.Add("dia");
        for (int i = 1; i <= _idsProductosMaquina.Count; i++)
        {
            dtEmpacadoresProduccion.Columns.Add(i.ToString());
        }

        DataTable dtCiclosMinProduccion = new DataTable();
        dtCiclosMinProduccion.Columns.Add("dia");
        for (int i = 1; i <= _idsProductosMaquina.Count; i++)
        {
            dtCiclosMinProduccion.Columns.Add(i.ToString());
        }

        List<DateTime> _diasProduccion = _producciones.Select(pro => pro.Fecha).Distinct().ToList();

        foreach (DateTime _dia in _diasProduccion)
        {
            object[] _parametros = new object[_idsProductosMaquina.Count + 1];
            _parametros[0] = _dia.Day + "-" + (Mes)_dia.Month;
            for (int i = 1; i <= _idsProductosMaquina.Count; i++)
            {
                decimal? _cajasEmpacador = _produccionesEmpacador.Where(proEmp => proEmp.IdProduccion == _producciones.Where(pro => pro.IdProducto.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(0) &&
                                                                                                                                    pro.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1) &&
                                                                                                                                    pro.IdTurno.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(2) &&
                                                                                                                                    pro.Fecha.Day == _dia.Day)
                                                                                                                      .Select(pro => pro.Id)
                                                                                                                      .SingleOrDefault())
                                                                 .Select(proEmp => proEmp.CajasProducidas).SingleOrDefault();
                _parametros[i] = _cajasEmpacador.HasValue ? _cajasEmpacador.Value.ToString() : null;
            }
            dtProduccion.Rows.Add(_parametros);

            object[] _parametrosCiclosMin = new object[_idsProductosMaquina.Count + 1];
            _parametrosCiclosMin[0] = _dia.Day + "-" + (Mes)_dia.Month;
            for (int i = 1; i <= _idsProductosMaquina.Count; i++)
            {
                decimal? _ciclosMin = _producciones.Where(pro => pro.IdProducto.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(0) &&
                                                                 pro.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1) &&
                                                                 pro.IdTurno.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(2) &&
                                                                 pro.Fecha.Day == _dia.Day)
                                                   .Select(pro => pro.CiclosMin)
                                                   .SingleOrDefault();
                decimal? _tolerancia = _producciones.Where(pro => pro.IdProducto.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(0) &&
                                                                  pro.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1) &&
                                                                  pro.IdTurno.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(2) &&
                                                                  pro.Fecha.Day == _dia.Day)
                                                    .Select(pro => pro.Tolerancia)
                                                    .SingleOrDefault();
                
                if (_idsProductosMaquina[i - 1].Split('_').ElementAt(2) == "1")
                {
                    _parametrosCiclosMin[i] = _ciclosMin.HasValue &&
                                              _tolerancia.HasValue ? ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(_ciclosMin.Value,
                                                                                                                             _tolerancia.Value,
                                                                                                                             int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0))) :
                                                                     MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0)), conZupla).Where(maqP => maqP.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1))
                                                                                                                                                                                        .Select(maqP => maqP.CapacidadT1).Single();
                }
                else if (_idsProductosMaquina[i - 1].Split('_').ElementAt(2) == "3")
                {
                    _parametrosCiclosMin[i] = _ciclosMin.HasValue &&
                                              _tolerancia.HasValue ? ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(_ciclosMin.Value,
                                                                                                                             _tolerancia.Value,
                                                                                                                             int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0))) :
                                                                    MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0)), conZupla).Where(maqP => maqP.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1))
                                                                                                                                                                                        .Select(maqP => maqP.CapacidadT2).Single();
                }
                else if (_idsProductosMaquina[i - 1].Split('_').ElementAt(2) == "4")
                {
                    _parametrosCiclosMin[i] = _ciclosMin.HasValue &&
                                              _tolerancia.HasValue ? ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(_ciclosMin.Value,
                                                                                                                             _tolerancia.Value,
                                                                                                                             int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0))) :
                                                                    MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(_idsProductosMaquina[i - 1].Split('_').ElementAt(0)), conZupla).Where(maqP => maqP.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1))
                                                                                                                                                                                        .Select(maqP => maqP.CapacidadT3).Single();
                }
                //_parametrosCiclosMin[i] = _ciclosMin.HasValue ? _ciclosMin.Value.ToString() : null;
                //if (_ciclosMin.HasValue)
                //    tblSemanaEmpacador.Rows[1].Cells[i].Text = Math.Floor(decimal.Parse(_parametrosCiclosMin[i].ToString())).ToString();
            }
            dtCiclosMinProduccion.Rows.Add(_parametrosCiclosMin);

            object[] _parametrosEmpacadores = new object[_idsProductosMaquina.Count + 1];
            _parametrosEmpacadores[0] = _dia.Day + "-" + (Mes)_dia.Month;
            for (int i = 1; i <= _idsProductosMaquina.Count; i++)
            {
                var a = _producciones.Where(pro => pro.IdProducto.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(0) &&
                                                   pro.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1) &&
                                                   pro.IdTurno.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(2) &&
                                                   pro.Fecha.Day == _dia.Day)
                                     .Select(pro => pro.Id)
                                     .SingleOrDefault();
                var b = _produccionEmpacadores.Where(proEmp => proEmp.IdProduccion == a).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                decimal? _empacadores = _produccionEmpacadores.Where(proEmp => proEmp.IdProduccion == _producciones.Where(pro => pro.IdProducto.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(0) &&
                                                                                                                                 pro.IdMaquina.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(1) &&
                                                                                                                                 pro.IdTurno.ToString() == _idsProductosMaquina[i - 1].Split('_').ElementAt(2) &&
                                                                                                                                 pro.Fecha.Day == _dia.Day)
                                                                                                                   .Select(pro => pro.Id)
                                                                                                                   .SingleOrDefault())
                                                              .Select(proEmp => proEmp.IdTrabajador).Count();
                _parametrosEmpacadores[i] = _empacadores.HasValue ? _empacadores.Value.ToString() : null;
            }
            dtEmpacadoresProduccion.Rows.Add(_parametrosEmpacadores);
        }

        foreach (DataRow drProduccion in dtProduccion.Rows)
        {
            TableRow tr = new TableRow();
            for (int i = 0; i < drProduccion.ItemArray.Count(); i++)
            {
                tr.Cells.Add(new TableCell { Text = drProduccion[i].ToString(),
                                             ToolTip = i > 0 ? "Empacadores: " + dtEmpacadoresProduccion.Rows[dtProduccion.Rows.IndexOf(drProduccion)][i].ToString() + "\nCajas maq: " + Math.Floor(decimal.Parse(dtCiclosMinProduccion.Rows[dtProduccion.Rows.IndexOf(drProduccion)][i].ToString())).ToString() : "",
                                             HorizontalAlign = HorizontalAlign.Center,
                                             BorderWidth = new Unit(1)
                });
            }
            tblSemanaEmpacador.Rows.Add(tr);
        }

        //// totaliza tblSemanaEmpacador
        for (int i = 2; i < tblSemanaEmpacador.Rows.Count; i++)
        {
            decimal _totalDia = 0;
            decimal _eficiencia = 0;
            for (int j = 1; j < tblSemanaEmpacador.Rows[i].Cells.Count; j++)
            {
                _totalDia += (tblSemanaEmpacador.Rows[i].Cells[j].Text != "" ? decimal.Parse(tblSemanaEmpacador.Rows[i].Cells[j].Text) : 0);
                _eficiencia += (tblSemanaEmpacador.Rows[i].Cells[j].Text != "" ?
                               decimal.Parse(tblSemanaEmpacador.Rows[i].Cells[j].Text) /
                               ((tblSemanaEmpacador.Rows[i].Cells[j].ToolTip.Length > 26 ?
                                 Math.Floor(decimal.Parse(tblSemanaEmpacador.Rows[i].Cells[j].ToolTip.Substring(26, tblSemanaEmpacador.Rows[i].Cells[j].ToolTip.Length - 26))) :
                                 decimal.Parse(tblSemanaEmpacador.Rows[1].Cells[j].Text)) / decimal.Parse(tblSemanaEmpacador.Rows[i].Cells[j].ToolTip.Substring(13, 1))) : 0);
            }
            tblSemanaEmpacador.Rows[i].Cells.Add(new TableCell { Text = _totalDia.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) });
            tblSemanaEmpacador.Rows[i].Cells.Add(new TableCell { Text = string.Format("{0:p}", _eficiencia), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) });
        }

        lblEmpacadora.Text = ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[0].Text;
        lblSemana.Text = ((Table)((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Parent).Rows[1].Cells[((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((LinkButton)sender).Parent)].Text;

        modSemanaEmpacador.Show();
    }

    private decimal CalcularEficienciaPorEmpacador(List<proProduccion> pProds, List<proMaquinaProducto> pMaquinasProductos, int pIdEmpacador, List<proCalendario> pCalendario)
    {
        int _diasLaborablesSemana = 0;
        DateTime tempFecha = pProds.Select(pro => pro.Fecha).First();
        DateTime _primerDiaSemana = tempFecha.AddDays(- (double)tempFecha.DayOfWeek + 1);
        DateTime _ultimoDiaSemana = tempFecha.AddDays(5 - (double)tempFecha.DayOfWeek);

        while (_primerDiaSemana.Month != tempFecha.Month)
        {
            _primerDiaSemana = _primerDiaSemana.AddDays(1);
        }

        while (_ultimoDiaSemana.Month != tempFecha.Month)
        {
            _ultimoDiaSemana = _ultimoDiaSemana.AddDays(-1);
        }

        _diasLaborablesSemana = ((_ultimoDiaSemana.Day - _primerDiaSemana.Day) + 1) - pCalendario.Count(cal => cal.Fecha >= _primerDiaSemana && cal.Fecha <= _ultimoDiaSemana);
        #region Condiciones epeciales para restar días hábiles de la semana
        //// formación con Franklin
        DateTime _diaFormacionConFranklin = new DateTime(2015, 4, 20);
        if (_primerDiaSemana <= _diaFormacionConFranklin && _ultimoDiaSemana >= _diaFormacionConFranklin)
            _diasLaborablesSemana = 4;
        #endregion

        List<proProduccionEmpacador> _prodsEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(pProds.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionEmpacador> _prodsEmpacador = _prodsEmpacadores.Where(proEmp => proEmp.IdTrabajador == pIdEmpacador).ToList();
        List<decimal> _eficienciaDiaria = new List<decimal>();

        try
        {
            decimal _eficienciaAcumulada = 0;
            foreach (proProduccionEmpacador _proEmpacador in _prodsEmpacador)
            {
                int _idProducto = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdProducto).Single().Value;
                int _idMaquina = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdMaquina).Single();
                if (pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdTurno).Single() == 1)
                {
                    int _capacidadT1 = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.CiclosMin.HasValue) &&
                                       pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.Tolerancia.HasValue) ?
                                       int.Parse(Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.CiclosMin.Value).Single(),
                                                                                                                    pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Tolerancia.Value).Single(),
                                                                                                                    int.Parse(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdProducto).Single().ToString()))).ToString()) :
                                       pMaquinasProductos.Where(maqPro => maqPro.IdProducto == _idProducto && maqPro.IdMaquina == _idMaquina).Select(maqPro => maqPro.CapacidadT1).Single();
                    if (_capacidadT1 > 0)
                    {
                        //_eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / _capacidadT1;
                        var a = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Id).First();
                        var b = _prodsEmpacadores.Where(proEmp => proEmp.IdProduccion == a).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                        _eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / (_capacidadT1 / b);
                    }
                }
                else if (pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdTurno).Single() == 3)
                {

                    int _capacidadT2 = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.CiclosMin.HasValue) &&
                                       pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.Tolerancia.HasValue) ?
                                       int.Parse(Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.CiclosMin.Value).Single(),
                                                                                                                    pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Tolerancia.Value).Single(),
                                                                                                                    int.Parse(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdProducto).Single().ToString()))).ToString()) : 
                                       pMaquinasProductos.Where(maqPro => maqPro.IdProducto == _idProducto && maqPro.IdMaquina == _idMaquina).Select(maqPro => maqPro.CapacidadT2).Single();
                    if (_capacidadT2 > 0)
                    {
                        //_eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / _capacidadT2;
                        var a = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Id).First();
                        var b = _prodsEmpacadores.Where(proEmp => proEmp.IdProduccion == a).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                        _eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / (_capacidadT2 / b);
                    }
                }
                else if (pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdTurno).Single() == 4)
                {

                    int _capacidadT3 = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.CiclosMin.HasValue) &&
                                       pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Any(pro => pro.Tolerancia.HasValue) ?
                                       int.Parse(Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.CiclosMin.Value).Single(),
                                                                                                                    pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Tolerancia.Value).Single(),
                                                                                                                    int.Parse(pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.IdProducto).Single().ToString()))).ToString()) :
                                       pMaquinasProductos.Where(maqPro => maqPro.IdProducto == _idProducto && maqPro.IdMaquina == _idMaquina).Select(maqPro => maqPro.CapacidadT3).Single();
                    if (_capacidadT3 > 0)
                    {
                        //_eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / _capacidadT3;
                        var a = pProds.Where(pro => pro.Id == _proEmpacador.IdProduccion).Select(pro => pro.Id).First();
                        var b = _prodsEmpacadores.Where(proEmp => proEmp.IdProduccion == a).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                        _eficienciaAcumulada += _proEmpacador.CajasProducidas.Value / (_capacidadT3 / b);
                    }
                }
            }

            //return _eficienciaAcumulada > 0 ? _eficienciaAcumulada / pProds.Select(pro => pro.Fecha).Distinct().Count() : _eficienciaAcumulada;
            return _eficienciaAcumulada > 0 ? _eficienciaAcumulada / _diasLaborablesSemana : _eficienciaAcumulada;
        }
        catch (Exception ex)
        {
            throw new Exception(string.Format(Recursos.ErrorCalculandoEficiencia) + "\n\n" + ex.Message);
        }
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        //CargarProduccion();
    }
    
    protected void lnkSemana_Click(object sender, EventArgs e)
    {
        for (int _columna = 1; _columna < tblEmpacadores.Rows[1].Cells.Count - 1; _columna++)
        {
            ((LinkButton)tblEmpacadores.Rows[1].Cells[_columna].Controls[0]).ToolTip = "false";
        }
        ((LinkButton)sender).ToolTip = "true";
        OrdenarEmpacadores(int.Parse(((LinkButton)sender).CommandArgument));
    }

    private void OrdenarEmpacadores(int pColSeleccionada)
    {
        for (int i = 2; i < tblEmpacadores.Rows.Count; i++)
        {
            for (int j = i + 1; j < tblEmpacadores.Rows.Count; j++)
            {
                decimal _lineaI = 0;
                decimal _lineaJ = 0;
                if (pColSeleccionada == 6)
                {
                    _lineaI = tblEmpacadores.Rows[i].Cells[pColSeleccionada].Text != "" ? decimal.Parse(tblEmpacadores.Rows[i].Cells[pColSeleccionada].Text.Replace(" %", "")) : 0;
                    _lineaJ = tblEmpacadores.Rows[j].Cells[pColSeleccionada].Text != "" ? decimal.Parse(tblEmpacadores.Rows[j].Cells[pColSeleccionada].Text.Replace(" %", "")) : 0;
                }
                else
                {
                    _lineaI = ((LinkButton)tblEmpacadores.Rows[i].Cells[pColSeleccionada].Controls[0]).Text != "" ? decimal.Parse(((LinkButton)tblEmpacadores.Rows[i].Cells[pColSeleccionada].Controls[0]).Text.Replace(" %", "")) : 0;
                    _lineaJ = ((LinkButton)tblEmpacadores.Rows[j].Cells[pColSeleccionada].Controls[0]).Text != "" ? decimal.Parse(((LinkButton)tblEmpacadores.Rows[j].Cells[pColSeleccionada].Controls[0]).Text.Replace(" %", "")) : 0;
                }
                if (_lineaI < _lineaJ)
                {
                    TableRow mayor = tblEmpacadores.Rows[j];
                    TableRow menor = tblEmpacadores.Rows[i];
                    tblEmpacadores.Rows.Remove(mayor);
                    tblEmpacadores.Rows.Remove(menor);
                    tblEmpacadores.Rows.AddAt(i, mayor);
                    tblEmpacadores.Rows.AddAt(j, menor);
                }
            }
        }
    }

    private void EscribirObservaciones()
    {
        int _lineaMayor = 2;
        decimal _total = tblEmpacadores.Rows[2].Cells[6].Text != "" ? decimal.Parse(tblEmpacadores.Rows[2].Cells[6].Text.Replace(" %", "")) : 0;
        if (_total >= 100)
            tblEmpacadores.Rows[2].Cells[7].Text = "EXCELENTE DESEMPEÑO";
        else if (_total >= 95)
            tblEmpacadores.Rows[2].Cells[7].Text = "MUY BUEN DESEMPEÑO";
        else if (_total >= 90)
            tblEmpacadores.Rows[2].Cells[7].Text = "BUEN DESEMPEÑO";
        else if (_total >= 80)
            tblEmpacadores.Rows[2].Cells[7].Text = "REGULAR DESEMPEÑO";
        else
            tblEmpacadores.Rows[2].Cells[7].Text = "DEFICIENTE DESEMPEÑO";

        for (int i = 2; i < tblEmpacadores.Rows.Count - 1; i++)
        {
            decimal _lineaI = tblEmpacadores.Rows[_lineaMayor].Cells[6].Text != "" ? decimal.Parse(tblEmpacadores.Rows[_lineaMayor].Cells[6].Text.Replace(" %", "")) : 0;
            decimal _lineaIMas1 = tblEmpacadores.Rows[i + 1].Cells[6].Text != "" ? decimal.Parse(tblEmpacadores.Rows[i + 1].Cells[6].Text.Replace(" %", "")) : 0;
            
            if (_lineaI < _lineaIMas1)
            {
                _lineaMayor = i + 1;
            }

            if (_lineaIMas1 >= 100)
                tblEmpacadores.Rows[i + 1].Cells[7].Text = "EXCELENTE DESEMPEÑO";
            else if (_lineaIMas1 >= 95)
                tblEmpacadores.Rows[i + 1].Cells[7].Text = "MUY BUEN DESEMPEÑO";
            else if (_lineaIMas1 >= 90)
                tblEmpacadores.Rows[i + 1].Cells[7].Text = "BUEN DESEMPEÑO";
            else if (_lineaIMas1 >= 80)
                tblEmpacadores.Rows[i + 1].Cells[7].Text = "REGULAR DESEMPEÑO";
            else
                tblEmpacadores.Rows[i + 1].Cells[7].Text = "DEFICIENTE DESEMPEÑO";
        }

        tblEmpacadores.Rows[_lineaMayor].Cells[7].Text = "MEJOR DEL MES!!";
    }
}