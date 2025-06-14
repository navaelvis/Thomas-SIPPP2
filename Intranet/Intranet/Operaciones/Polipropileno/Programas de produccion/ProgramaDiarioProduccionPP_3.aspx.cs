using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Programas_de_produccion_ProgramaDiarioProduccionPP_3 : System.Web.UI.Page
{
    private decimal _totalKgRequeridoMes = 0;
    private int _totalMes = 0;
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa diario de producción de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProgramaPP.Substring(0, 1) == "1")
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

        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
        List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        //List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductosPrograma.Any(maq => maq.IdProducto == pro.Id)).ToList();

        #region Guardar en session
        if (Session["_maquinasEnPlantaPP"] == null) Session.Add("_maquinasEnPlantaPP", _maquinasEnPlanta);
        if (Session["_idsMaquinasEnPlantaPP"] == null) Session.Add("_idsMaquinasEnPlantaPP", _idsMaquinasEnPlanta);
        if (Session["_maquinaProductosPP"] == null) Session.Add("_maquinaProductosPP", _maquinaProductosPrograma);
        if (Session["_productosPP"] == null) Session.Add("_productosPP", _productos);
        #endregion

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            Session.Add("_especificacionesProductos", MetodosProductoEspecificacion.ObtenerTodos(conZupla));
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
            MontarMaquinas(_maquinasEnPlanta);
            EnlazarCombos(_productos);
        }

        EscribirFechas();

        if (!IsPostBack)
            CargarProduccion(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);
        else if(Request.Form["__EVENTTARGET"] != null && Request.Form["__EVENTTARGET"] != "" &&
                           !Request.Form["__EVENTTARGET"].Contains("drpProducto") &&
                           !Request.Form["__EVENTTARGET"].Contains("txtCajas"))
            CargarProduccion(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);

        lblInfo.Text = "";
    }

    private void CargarProduccion(int pAno, int pMes)
    {
        List<proProgramaProduccionDiaria> _programa = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 4, conZupla);
        if (_programa.Count > 0)
            AlternarBotonesAprobadoGuardar(_programa[0].Aprobado);
        else
            AlternarBotonesAprobadoGuardar(false);

        CargarProduccionDeLaSemana(_programa, tblSemana1);
        CargarProduccionDeLaSemana(_programa, tblSemana2);
        CargarProduccionDeLaSemana(_programa, tblSemana3);
        CargarProduccionDeLaSemana(_programa, tblSemana4);
        CargarProduccionDeLaSemana(_programa, tblSemana5);

        lblTotalMensual.Text = _totalMes > 0 ? string.Format("{0:n0}", _totalMes) : "";
        lblTotalKgRequeridos.Text = _totalKgRequeridoMes > 0 ? string.Format("{0:n2}", _totalKgRequeridoMes) : "";
    }

    private void CargarProduccionDeLaSemana(List<proProgramaProduccionDiaria> pPrograma, Table tblSemana)
    {
        List<proProductoEspecificacion> _especificacionesProductos = (List<proProductoEspecificacion>)Session["_especificacionesProductos"];

        decimal _totalKgRequeridoSemana = 0;
        int _totalSemana = 0;
        int[] _totalDia = new int[5];
        for (int i = 2; i < tblSemana.Rows.Count - 1; i++)
        {
            decimal _totalKgRequeridoMaquina = 0;
            int _totalMaquina = 0;
            for (int j = 2; j < tblSemana.Rows[i].Cells.Count - 2; j++)
            {
                if (pPrograma.Any(pro => pro.IdMaquina.ToString() == tblSemana.Rows[i].Cells[0].ToolTip &&
                                        pro.Fecha.ToString("dd-MM-yy") == tblSemana.Rows[1].Cells[j / 2].Text))
                {
                    int _idProduccion = pPrograma.Where(pro => pro.IdMaquina.ToString() == tblSemana.Rows[i].Cells[0].ToolTip &&
                                                               pro.Fecha.ToString("dd-MM-yy") == tblSemana.Rows[1].Cells[j / 2].Text)
                                                 .Select(pro => pro.Id).Single();
                    int _idProducto = pPrograma.Where(pro => pro.IdMaquina.ToString() == tblSemana.Rows[i].Cells[0].ToolTip &&
                                                             pro.Fecha.ToString("dd-MM-yy") == tblSemana.Rows[1].Cells[j / 2].Text)
                                               .Select(pro => pro.IdProducto).Single();
                    int _cajas = pPrograma.Where(pro => pro.IdMaquina.ToString() == tblSemana.Rows[i].Cells[0].ToolTip &&
                                                        pro.Fecha.ToString("dd-MM-yy") == tblSemana.Rows[1].Cells[j / 2].Text)
                                          .Select(pro => pro.Cajas).Single();
                    _totalSemana += _cajas;
                    _totalMaquina += _cajas;
                    _totalDia[(j / 2) - 1] += _cajas;

                    ((DropDownList)tblSemana.Rows[i].Cells[j - 1].Controls[0]).SelectedIndex = ((DropDownList)tblSemana.Rows[i].Cells[j - 1].Controls[0]).Items.IndexOf(
                                                                                                  ((DropDownList)tblSemana.Rows[i].Cells[j - 1].Controls[0]).Items.FindByValue(_idProducto.ToString()));
                    tblSemana.Rows[i].Cells[j - 1].ToolTip = _especificacionesProductos.Where(esp => esp.IdProducto == _idProducto &&
                                                                                                     esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 28))
                                                                                       .OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First().ToString();
                    ((TextBox)tblSemana.Rows[i].Cells[j].Controls[0]).Text = string.Format("{0:n0}", _cajas);
                    ((TextBox)tblSemana.Rows[i].Cells[j].Controls[0]).ToolTip = _idProduccion.ToString();

                    _totalKgRequeridoMaquina += _cajas * decimal.Parse(tblSemana.Rows[i].Cells[j - 1].ToolTip);
                    _totalKgRequeridoSemana += _cajas * decimal.Parse(tblSemana.Rows[i].Cells[j - 1].ToolTip);
                    _totalKgRequeridoMes += _cajas * decimal.Parse(tblSemana.Rows[i].Cells[j - 1].ToolTip);
                }
                else
                {
                    ((DropDownList)tblSemana.Rows[i].Cells[j - 1].Controls[0]).SelectedIndex = 0;
                    tblSemana.Rows[i].Cells[j - 1].ToolTip = "";
                    ((TextBox)tblSemana.Rows[i].Cells[j].Controls[0]).Text = "";
                    ((TextBox)tblSemana.Rows[i].Cells[j].Controls[0]).ToolTip = "";
                }

                j++;
            }
            tblSemana.Rows[i].Cells[12].Text = _totalMaquina > 0 ? string.Format("{0:n0}", _totalMaquina) : "";
            tblSemana.Rows[i].Cells[13].Text = _totalKgRequeridoMaquina > 0 ? string.Format("{0:n2}", _totalKgRequeridoMaquina) : "";
        }

        tblSemana.Rows[6].Cells[1].Text = _totalDia[0] > 0 ? string.Format("{0:n0}", _totalDia[0]) : "";
        tblSemana.Rows[6].Cells[2].Text = _totalDia[1] > 0 ? string.Format("{0:n0}", _totalDia[1]) : "";
        tblSemana.Rows[6].Cells[3].Text = _totalDia[2] > 0 ? string.Format("{0:n0}", _totalDia[2]) : "";
        tblSemana.Rows[6].Cells[4].Text = _totalDia[3] > 0 ? string.Format("{0:n0}", _totalDia[3]) : "";
        tblSemana.Rows[6].Cells[5].Text = _totalDia[4] > 0 ? string.Format("{0:n0}", _totalDia[4]) : "";
        tblSemana.Rows[6].Cells[7].Text = _totalSemana > 0 ? string.Format("{0:n0}", _totalSemana) : "";

        tblSemana.Rows[6].Cells[8].Text = _totalKgRequeridoSemana > 0 ? string.Format("{0:n2}", _totalKgRequeridoSemana) : "";
        _totalMes += _totalSemana;
    }

    private void MontarMaquinas(List<proMaquina> pMaquinasEnPlanta)
    {
        int i = 2;
        foreach (proMaquina _maquina in pMaquinasEnPlanta)
        {
            tblSemana1.Rows[i].Cells[0].ToolTip = _maquina.Id.ToString();
            tblSemana1.Rows[i].Cells[0].Text = _maquina.Nombre;
            tblSemana1.Rows[i].Cells[11].ToolTip = _maquina.Id.ToString();
            tblSemana1.Rows[i].Cells[11].Text = _maquina.Nombre;

            tblSemana2.Rows[i].Cells[0].ToolTip = _maquina.Id.ToString();
            tblSemana2.Rows[i].Cells[0].Text = _maquina.Nombre;
            tblSemana2.Rows[i].Cells[11].ToolTip = _maquina.Id.ToString();
            tblSemana2.Rows[i].Cells[11].Text = _maquina.Nombre;

            tblSemana3.Rows[i].Cells[0].ToolTip = _maquina.Id.ToString();
            tblSemana3.Rows[i].Cells[0].Text = _maquina.Nombre;
            tblSemana3.Rows[i].Cells[11].ToolTip = _maquina.Id.ToString();
            tblSemana3.Rows[i].Cells[11].Text = _maquina.Nombre;

            tblSemana4.Rows[i].Cells[0].ToolTip = _maquina.Id.ToString();
            tblSemana4.Rows[i].Cells[0].Text = _maquina.Nombre;
            tblSemana4.Rows[i].Cells[11].ToolTip = _maquina.Id.ToString();
            tblSemana4.Rows[i].Cells[11].Text = _maquina.Nombre;

            tblSemana5.Rows[i].Cells[0].ToolTip = _maquina.Id.ToString();
            tblSemana5.Rows[i].Cells[0].Text = _maquina.Nombre;
            tblSemana5.Rows[i].Cells[11].ToolTip = _maquina.Id.ToString();
            tblSemana5.Rows[i].Cells[11].Text = _maquina.Nombre;
            i++;
            if (i == 6)
                break;
        }
    }

    private void EscribirFechas()
    {
        #region determinar días por semana
        DateTime _inicioMes = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _ultimoMes = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1);
        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
        if (_inicioMes.DayOfWeek <= DayOfWeek.Monday || _inicioMes.DayOfWeek == DayOfWeek.Saturday)
            _diasSemana1 = 5;
        else
            _diasSemana1 = 6 - (int)_inicioMes.DayOfWeek;
        if (_ultimoMes.DayOfWeek < DayOfWeek.Monday)
            _diasSemana5 = 0;
        else if (_ultimoMes.DayOfWeek > DayOfWeek.Friday)
            _diasSemana5 = 5;
        else
            _diasSemana5 = 0 + (int)_ultimoMes.DayOfWeek;
        if (_inicioMes.DayOfWeek == DayOfWeek.Sunday || _inicioMes.DayOfWeek == DayOfWeek.Saturday)
        {
            if (_ultimoMes.Day >= 30)
            {
                _diasSemana5 = 0 + (int)_ultimoMes.DayOfWeek;
            }
            else
                _diasSemana5 = 0;
        }
        else if (_inicioMes.DayOfWeek == DayOfWeek.Friday && _ultimoMes.Day == 31)
            _diasSemana5 = 5;

        DateTime _ultSemana1 = _inicioMes.DayOfWeek == DayOfWeek.Saturday ?
                               _inicioMes.AddDays(2 + _diasSemana1 - 1) :
                               (_inicioMes.DayOfWeek == DayOfWeek.Sunday ? _inicioMes.AddDays(_diasSemana1) : _inicioMes.AddDays(_diasSemana1 - 1));
        DateTime _ultSemana2 = _ultSemana1.AddDays(2 + _diasSemana2);
        DateTime _ultSemana3 = _ultSemana2.AddDays(2 + _diasSemana3);
        DateTime _ultSemana4 = _ultSemana3.AddDays(2 + _diasSemana4);
        DateTime _ultSemana5 = _ultSemana4.AddDays(2 + _diasSemana5);
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == _inicioMes.Year).OrderByDescending(cal => cal.Fecha).ToList();
        foreach (proCalendario _cal in _calendario)
        {
            if (_inicioMes.Month == _cal.Fecha.Month)
            {
                if (_ultSemana1.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemana1 -= 1;
                }
                else if (_ultSemana2.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemana2 -= 1;
                }
                else if (_ultSemana3.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemana3 -= 1;
                }
                else if (_ultSemana4.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemana4 -= 1;
                }
                else if (_ultSemana5.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemana5 -= 1;
                }
            }
        }
        #endregion

        List<int> _diasSemanas = new List<int> { _diasSemana1, _diasSemana2, _diasSemana3, _diasSemana4, _diasSemana5 };
        DateTime _inicioSemanaActual = new DateTime();
        for (int _semana = 1; _semana <= 5; _semana++)
        {
            Table _tblSemana = new Table();
            foreach (Control _ctrl in Page.Form.Controls)
            {
                if (_ctrl.ID == "ContentPlaceHolder1")
                    _tblSemana = (Table)_ctrl.FindControl("tblSemana" + _semana.ToString());
            }

            if (_diasSemanas[_semana - 1] == 0)
            {
                _tblSemana.Visible = false;
            }

            _tblSemana.Visible = true;
            if (_semana == 1)
            {
                _inicioSemanaActual = _ultSemana1.AddDays(-4);
            }
            else if (_semana == 2)
                _inicioSemanaActual = _ultSemana2.AddDays(-4);
            else if (_semana == 3)
                _inicioSemanaActual = _ultSemana3.AddDays(-4);
            else if (_semana == 4)
                _inicioSemanaActual = _ultSemana4.AddDays(-4);
            else if (_semana == 5)
                _inicioSemanaActual = _inicioSemanaActual.AddDays(7);

            for (int _dia = 0; _dia < 5; _dia++)
            {
                if (_calendario.Any(cal => cal.Fecha.Date == _inicioSemanaActual.AddDays(_dia).Date && !cal.Laborable) || _inicioSemanaActual.AddDays(_dia).Month != _ultSemana1.Month)
                {
                    _tblSemana.Rows[2].Cells[(_dia + 1) * 2 - 1].Enabled = false;
                    _tblSemana.Rows[2].Cells[(_dia + 1) * 2].Enabled = false;
                    _tblSemana.Rows[3].Cells[(_dia + 1) * 2 - 1].Enabled = false;
                    _tblSemana.Rows[3].Cells[(_dia + 1) * 2].Enabled = false;
                    _tblSemana.Rows[4].Cells[(_dia + 1) * 2 - 1].Enabled = false;
                    _tblSemana.Rows[4].Cells[(_dia + 1) * 2].Enabled = false;
                    _tblSemana.Rows[5].Cells[(_dia + 1) * 2 - 1].Enabled = false;
                    _tblSemana.Rows[5].Cells[(_dia + 1) * 2].Enabled = false;

                    _tblSemana.Rows[1].Cells[_dia + 1].Text = "";
                }
                else
                {
                    _tblSemana.Rows[2].Cells[(_dia + 1) * 2 - 1].Enabled = true;
                    _tblSemana.Rows[2].Cells[(_dia + 1) * 2].Enabled = true;
                    _tblSemana.Rows[3].Cells[(_dia + 1) * 2 - 1].Enabled = true;
                    _tblSemana.Rows[3].Cells[(_dia + 1) * 2].Enabled = true;
                    _tblSemana.Rows[4].Cells[(_dia + 1) * 2 - 1].Enabled = true;
                    _tblSemana.Rows[4].Cells[(_dia + 1) * 2].Enabled = true;
                    _tblSemana.Rows[5].Cells[(_dia + 1) * 2 - 1].Enabled = true;
                    _tblSemana.Rows[5].Cells[(_dia + 1) * 2].Enabled = true;

                    _tblSemana.Rows[1].Cells[_dia + 1].Text = _inicioSemanaActual.AddDays(_dia).ToString("dd-MM-yy");
                }
            }
        }
    }

    private void EnlazarCombos(List<proProducto> pProductos)
    {
        foreach (Control _ctrl in tblSemana1.Controls)
        {
            BuscarComboProductos(_ctrl, pProductos);
        }

        foreach (Control _ctrl in tblSemana2.Controls)
        {
            BuscarComboProductos(_ctrl, pProductos);
        }

        foreach (Control _ctrl in tblSemana3.Controls)
        {
            BuscarComboProductos(_ctrl, pProductos);
        }

        foreach (Control _ctrl in tblSemana4.Controls)
        {
            BuscarComboProductos(_ctrl, pProductos);
        }

        foreach (Control _ctrl in tblSemana5.Controls)
        {
            BuscarComboProductos(_ctrl, pProductos);
        }
    }

    private void BuscarComboProductos(Control pCtrl, List<proProducto> pProductos)
    {
        if (pCtrl is DropDownList)
        {
            //List<proMaquinaProducto> _maquinaProductos = (List<proMaquinaProducto>)Session["_maquinaProductos"];
            List<proMaquinaProductoPrograma> _maquinaProductos = (List<proMaquinaProductoPrograma>)Session["_maquinaProductosPP"];
            string _idMaquina = ((TableRow)pCtrl.Parent.Parent).Cells[0].ToolTip;

            ((DropDownList)pCtrl).BorderStyle = BorderStyle.None;
            ((DropDownList)pCtrl).Items.Add(new ListItem("Seleccione..."));
            foreach (proProducto _producto in pProductos.Where(pro => _maquinaProductos.Where(maqPro => maqPro.IdMaquina.ToString() == _idMaquina).Select(maqPro => maqPro.IdProducto).Contains(pro.Id)).OrderBy(pro => pro.CodigoProducto, new Comparador()))
            {
                ((DropDownList)pCtrl).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
            }
        }
        else if (pCtrl.Controls.Count > 0)
        {
            foreach (Control _ctrl in pCtrl.Controls)
            {
                BuscarComboProductos(_ctrl, pProductos);
            }
        }
    }

    protected void drpProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedItem.Text.Contains("Seleccione"))
        {
            ((TableCell)((DropDownList)sender).Parent).ToolTip = "";
            return;
        }

        TableRow tr = (TableRow)((Control)((Control)sender).Parent).Parent;
        int _idProducto = int.Parse(((DropDownList)sender).SelectedValue);
        int _indiceDeCelda = tr.Cells.GetCellIndex((TableCell)((Control)sender).Parent);

        //proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(_idProducto, conZupla).Where(maqPro => maqPro.IdMaquina == int.Parse(tr.Cells[0].ToolTip)).First();
        proMaquinaProductoPrograma _maquinaProducto = MetodosMaquinaProductoPrograma.BuscarPorIdProducto(_idProducto, conZupla).Where(maqPro => maqPro.IdMaquina == int.Parse(tr.Cells[0].ToolTip)).First();
        List<proProductoEspecificacion> _especificacionesProducto = MetodosProductoEspecificacion.BuscarPorIdProducto(_idProducto, conZupla);

        ((TableCell)((DropDownList)sender).Parent).ToolTip =
            _especificacionesProducto.Where(esp => esp.IdProducto == _idProducto &&
                                                   esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 28))
                                     .OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First().ToString();
        ((TextBox)tr.Cells[_indiceDeCelda + 1].Controls[0]).Text = string.Format("{0:n0}", _maquinaProducto.CapacidadT1 + _maquinaProducto.CapacidadT2 + _maquinaProducto.CapacidadT3);
        //tr.Cells[_indiceDeCelda + 1].ToolTip =
        //    string.Format("{0:n0}", (_maquinaProducto.CapacidadT1 + _maquinaProducto.CapacidadT2 + _maquinaProducto.CapacidadT3) *
        //                            _especificacionesProducto.Where(esp => esp.IdProducto == _idProducto).OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First());

        CalcularTotalLinea(tr);
        CalcularTotalDia((Table)tr.Parent, _indiceDeCelda + 1);
        CalcularTotalSemana((Table)tr.Parent);

        //List<proMaquina> _maquinasEnPlanta = (List<proMaquina>)Session["_maquinasEnPlanta"];
        //List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        //List<proMaquinaProducto> _maquinaProductos = (List<proMaquinaProducto>)Session["_maquinaProductos"];
        //List<proProducto> _productos = (List<proProducto>)Session["_productos"];

        //ResumenProduccionEstimada(_maquinasEnPlanta, _maquinaProductos, _productos);
    }

    protected void txtCajas_TextChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((Control)((Control)sender).Parent).Parent;
        int _indiceDeCelda = tr.Cells.GetCellIndex((TableCell)((Control)sender).Parent);

        CalcularTotalDia((Table)tr.Parent, _indiceDeCelda);
        CalcularTotalLinea(tr);
        CalcularTotalSemana((Table)tr.Parent);

        //List<proMaquina> _maquinasEnPlanta = (List<proMaquina>)Session["_maquinasEnPlanta"];
        //List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        //List<proMaquinaProducto> _maquinaProductos = (List<proMaquinaProducto>)Session["_maquinaProductos"];
        //List<proProducto> _productos = (List<proProducto>)Session["_productos"];

        //ResumenProduccionEstimada(_maquinasEnPlanta, _maquinaProductos, _productos);
    }

    private void CalcularTotalLinea(TableRow pTr)
    {
        int _dia1 = 0;
        int _dia2 = 0;
        int _dia3 = 0;
        int _dia4 = 0;
        int _dia5 = 0;
        //decimal _kgDia1 = 0;
        //decimal _kgDia2 = 0;
        //decimal _kgDia3 = 0;
        //decimal _kgDia4 = 0;
        //decimal _kgDia5 = 0;

        int.TryParse(((TextBox)pTr.Cells[2].Controls[0]).Text.Replace(".", ""), out _dia1);
        int.TryParse(((TextBox)pTr.Cells[4].Controls[0]).Text.Replace(".", ""), out _dia2);
        int.TryParse(((TextBox)pTr.Cells[6].Controls[0]).Text.Replace(".", ""), out _dia3);
        int.TryParse(((TextBox)pTr.Cells[8].Controls[0]).Text.Replace(".", ""), out _dia4);
        int.TryParse(((TextBox)pTr.Cells[10].Controls[0]).Text.Replace(".", ""), out _dia5);
        //decimal.TryParse(pTr.Cells[2].ToolTip, out _kgDia1);
        //decimal.TryParse(pTr.Cells[4].ToolTip, out _kgDia2);
        //decimal.TryParse(pTr.Cells[6].ToolTip, out _kgDia3);
        //decimal.TryParse(pTr.Cells[8].ToolTip, out _kgDia4);
        //decimal.TryParse(pTr.Cells[10].ToolTip, out _kgDia5);

        pTr.Cells[12].Text = string.Format("{0:n0}", _dia1 + _dia2 + _dia3 + _dia4 + _dia5);
        //pTr.Cells[13].Text = string.Format("{0:n2}", _kgDia1 + _kgDia2 + _kgDia3 + _kgDia4 + _kgDia5);
    }

    private void CalcularTotalDia(Table pTable, int pIndiceDeCelda)
    {
        int _maquina1 = 0;
        int _maquina2 = 0;
        int _maquina3 = 0;
        int _maquina4 = 0;

        int.TryParse(((TextBox)pTable.Rows[2].Cells[pIndiceDeCelda].Controls[0]).Text.Replace(".", ""), out _maquina1);
        int.TryParse(((TextBox)pTable.Rows[3].Cells[pIndiceDeCelda].Controls[0]).Text.Replace(".", ""), out _maquina2);
        int.TryParse(((TextBox)pTable.Rows[4].Cells[pIndiceDeCelda].Controls[0]).Text.Replace(".", ""), out _maquina3);
        int.TryParse(((TextBox)pTable.Rows[5].Cells[pIndiceDeCelda].Controls[0]).Text.Replace(".", ""), out _maquina4);

        pTable.Rows[6].Cells[pIndiceDeCelda / 2].Text = string.Format("{0:n0}", _maquina1 + _maquina2 + _maquina3 + _maquina4);
    }

    private void CalcularTotalSemana(Table pTabla)
    {
        int _maquina1 = 0;
        int _maquina2 = 0;
        int _maquina3 = 0;
        int _maquina4 = 0;

        int.TryParse(pTabla.Rows[2].Cells[12].Text.Replace(".", ""), out _maquina1);
        int.TryParse(pTabla.Rows[3].Cells[12].Text.Replace(".", ""), out _maquina2);
        int.TryParse(pTabla.Rows[4].Cells[12].Text.Replace(".", ""), out _maquina3);
        int.TryParse(pTabla.Rows[5].Cells[12].Text.Replace(".", ""), out _maquina4);

        pTabla.Rows[6].Cells[7].Text = string.Format("{0:n0}", _maquina1 + _maquina2 + _maquina3 + _maquina4);
    }

    protected void btnGuardarPrograma_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProgramaPP.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        ProcesarTabla(tblSemana1);
        ProcesarTabla(tblSemana2);
        ProcesarTabla(tblSemana3);
        ProcesarTabla(tblSemana4);
        ProcesarTabla(tblSemana5);

        CargarProduccion(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);
    }

    private void ProcesarTabla(Table pTabla)
    {
        for (int i = 2; i < pTabla.Rows.Count - 1; i++)
        {
            for (int j = 1; j < 6; j++)
            {
                if (((DropDownList)pTabla.Rows[i].Cells[(j * 2) - 1].Controls[0]).SelectedIndex > 0 && ((TextBox)pTabla.Rows[i].Cells[j * 2].Controls[0]).Text != "")
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = ((TextBox)pTabla.Rows[i].Cells[j * 2].Controls[0]).ToolTip != "" ? int.Parse(((TextBox)pTabla.Rows[i].Cells[j * 2].Controls[0]).ToolTip) : 0,
                        IdPlanta = 4,
                        IdMaquina = int.Parse(pTabla.Rows[i].Cells[0].ToolTip),
                        IdProducto = int.Parse(((DropDownList)pTabla.Rows[i].Cells[(j * 2) - 1].Controls[0]).SelectedValue),
                        Fecha = DateTime.Parse(pTabla.Rows[1].Cells[j].Text),
                        Cajas = int.Parse(((TextBox)pTabla.Rows[i].Cells[j * 2].Controls[0]).Text.Replace(".", "")),
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    if (_programa.Id == 0)
                    {
                        if (MetodosProgramaProduccionDiaria.Insertar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro ingresado con éxito.";
                            lblInfo.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                    else
                    {
                        if (MetodosProgramaProduccionDiaria.Actualizar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro actualizado con éxito.";
                            lblInfo.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                }
            }
        }
    }

    protected void btnAprobar_Click(object sender, EventArgs e)
    {
        try
        {
            if (ServicioProProduccion.AprobarProgramaDeProduccionDiaria(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 4, User.Identity.Name.Split('\\').ElementAt(1), true))
            {
                btnAprobar.BorderStyle = BorderStyle.Inset;
                btnAprobar.Text = Recursos.Aprobado;
                btnAprobar.BackColor = Color.Green;
                AlternarBotonesAprobadoGuardar(true);

                lblInfo.Text = "Programa aprobado con éxito";
                lblInfo.ForeColor = Color.Green;
            }
        }
        catch (Exception exp)
        {
            lblInfo.Text = exp.Message;
            lblInfo.ForeColor = Color.Red;
        }
    }

    private void AlternarBotonesAprobadoGuardar(bool pProgramaAprobado)
    {
        if (pProgramaAprobado)
        {
            btnAprobar.BorderStyle = BorderStyle.Inset;
            btnAprobar.Text = Recursos.Aprobado;
            btnAprobar.BackColor = Color.Green;
        }
        else
        {
            btnAprobar.BorderStyle = BorderStyle.Inset;
            btnAprobar.Text = Recursos.Aprobar;
            btnAprobar.BackColor = Color.Orange;
        }
        btnAprobar.Enabled = !pProgramaAprobado;
        btnGuardarPrograma.Enabled = !pProgramaAprobado;
        btnAprobar.Enabled = !pProgramaAprobado;
        btnGuardarPrograma.Enabled = !pProgramaAprobado;
    }
}

class Comparador : IComparer<string>
{
    public int Compare(string x, string y)
    {
        int r = 0;
        if (int.TryParse(x[0].ToString(), out r) && !int.TryParse(y[0].ToString(), out r))
            return 1;
        else if (!int.TryParse(x[0].ToString(), out r) && int.TryParse(y[0].ToString(), out r))
            return -1;
        else if (int.TryParse(x[0].ToString(), out r) && int.TryParse(y[0].ToString(), out r))
        {
            int p1 = x.Length == 4 ? int.Parse(x.Substring(0, 2)) : int.Parse(x.Substring(0, 3));
            int p2 = y.Length == 4 ? int.Parse(y.Substring(0, 2)) : int.Parse(y.Substring(0, 3));
            return p1.CompareTo(p2);
        }
        else
            return x.CompareTo(y);
    }
}
