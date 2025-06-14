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
using Transversal.Enums;

public partial class Operaciones_Polipropileno_Programas_de_produccion_ProgramaDiarioProduccionPPDinaminco : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
        List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductos.Any(maq => maq.IdProducto == pro.Id)).ToList();

        #region Guardar en session
        if (Session["_maquinasEnPlanta"] == null) Session.Add("_maquinasEnPlanta", _maquinasEnPlanta);
        if (Session["_idsMaquinasEnPlanta"] == null) Session.Add("_idsMaquinasEnPlanta", _idsMaquinasEnPlanta);
        if (Session["_maquinaProductos"] == null) Session.Add("_maquinaProductos", _maquinaProductos);
        if (Session["_productos"] == null) Session.Add("_productos", _productos);
        #endregion

        CrearPlantillaProgramaDiario(_maquinasEnPlanta, _maquinaProductos, _productos);
        //CargarProgramaMes(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);

        if(!IsPostBack)
            ResumenProduccionEstimada(_maquinasEnPlanta, _maquinaProductos, _productos);
    }

    private void CargarProgramaMes(int pAno, int pMes)
    {
        List<proProgramaProduccionDiaria> _programa = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(pMes, pAno, 4, conZupla);

        foreach (TableRow tr in tblProgramaProduccion.Rows)
        {
            if ((Control)tr.Cells[0].Controls[0] is Table)
            {
                CargarSemana((Table)tr.Cells[0].Controls[0], _programa);
            }
        }
    }

    private void CargarSemana(Table pTabla, List<proProgramaProduccionDiaria> pPrograma)
    {
        for (int i = 2; i < pTabla.Rows.Count - 1; i++)
        {
            //if (pPrograma.Any(pro => pro.IdMaquina.ToString() == pTabla.Rows[i].Cells[0].ToolTip))
            //{
                for (int j = 1; j < pTabla.Rows[i].Cells.Count - 2; j++)
                {
                    if (pPrograma.Any(pro => pro.IdMaquina.ToString() == pTabla.Rows[i].Cells[0].ToolTip &&
                                             pro.Fecha.ToString("dd-MM-yy") == pTabla.Rows[1].Cells[(j + 1) / 2].Text))
                    {
                        ListItem _item = ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).Items.FindByValue(pPrograma.Where(pro => pro.IdMaquina.ToString() == pTabla.Rows[i].Cells[0].ToolTip &&
                                                                                                                                      pro.Fecha.ToString("dd-MM-yy") == pTabla.Rows[1].Cells[(j + 1) / 2].Text)
                                                                                                                        .Select(pro => pro.IdProducto.ToString()).Single());
                        ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndexChanged -= drpProducto_SelectedIndexChanged;
                        ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndex = ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).Items.IndexOf(_item);

                        ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).TextChanged -= txtCajas_TextChanged;
                        ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text = string.Format("{0:n0}", pPrograma.Where(pro => pro.IdMaquina.ToString() == pTabla.Rows[i].Cells[0].ToolTip &&
                                                                                                                                 pro.Fecha.ToString("dd-MM-yy") == pTabla.Rows[1].Cells[(j + 1) / 2].Text)
                                                                                                                   .Select(pro => pro.Cajas).Single());
                    }
                    else
                    {
                        ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndexChanged -= drpProducto_SelectedIndexChanged;
                        ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndex = 0;

                        ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).TextChanged -= txtCajas_TextChanged;
                        ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text = "";
                    }

                    j++;
                }
            //}
        }
    }

    private void ResumenProduccionEstimada(List<proMaquina> pMaquinasEnPlanta, List<proMaquinaProducto> pMaquinaProductos,
                                              List<proProducto> pProductos)
    {
        DateTime _fechaSeleccionada = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        lblMesResumen.Text = _fechaSeleccionada.ToString("MMMM").ToUpper();
        lblAnoResumen.Text = _fechaSeleccionada.Year.ToString();

        int _totalEstimadoMes = 0;

        foreach (proMaquina _maquina in pMaquinasEnPlanta)
        {
            TableRow trMaquina = new TableRow { };
            tblResumenPorMaquinaProducto.Rows.Add(trMaquina);
            trMaquina.Cells.Add(new TableCell { Text = _maquina.Nombre, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, RowSpan = pMaquinaProductos.Count(maqPro => maqPro.IdMaquina == _maquina.Id) });
            int i = 0;
            int _totalMaquina = 0;
            foreach (proMaquinaProducto _maquinaProducto in pMaquinaProductos.Where(maqPro => maqPro.IdMaquina == _maquina.Id))
            {
                if (i == 0)
                {
                    _totalMaquina = CalcularTotalProductoMaquina(_maquinaProducto.IdProducto, _maquina.Id);
                    trMaquina.Cells.AddRange(new TableCell[]
                    { 
                        new TableCell { Text = pProductos.Where(pro => pro.Id == _maquinaProducto.IdProducto).Select(pro => pro.CodigoProducto).Single(),
                                        BorderWidth = new Unit(1) },
                        new TableCell { Text = string.Format("{0:n0}", _totalMaquina), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right },
                        new TableCell { Text = string.Format("{0:n0}", _totalMaquina), BorderWidth = new Unit(1), RowSpan = pMaquinaProductos.Count(maqPro => maqPro.IdMaquina == _maquina.Id), HorizontalAlign = HorizontalAlign.Right }
                    });
                }
                else
                {
                    int _totalProductoMaquina = CalcularTotalProductoMaquina(_maquinaProducto.IdProducto, _maquina.Id);
                    _totalMaquina += _totalProductoMaquina;
                    TableRow trProducto = new TableRow { };
                    trProducto.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = pProductos.Where(pro => pro.Id == _maquinaProducto.IdProducto).Select(pro => pro.CodigoProducto).Single(),
                                        BorderWidth = new Unit(1) },
                        new TableCell { Text = string.Format("{0:n0}", _totalProductoMaquina), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }
                    });
                    trMaquina.Cells[3].Text = string.Format("{0:n0}", _totalMaquina);
                    tblResumenPorMaquinaProducto.Rows.Add(trProducto);
                }
                i++;
            }
            _totalEstimadoMes += _totalMaquina;
        }

        TableRow tcTotal = new TableRow { };
        tcTotal.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 3 },
            new TableCell { Text = string.Format("{0:n0}", _totalEstimadoMes), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });

        tblResumenPorMaquinaProducto.Rows.Add(tcTotal);
    }

    private int CalcularTotalProductoMaquina(int pIdProducto, int pIdMaquina)
    {
        int _totalProductoMaquina = 0;

        foreach (TableRow tr in tblProgramaProduccion.Rows)
        {
            if ((Control)tr.Cells[0].Controls[0] is Table)
                _totalProductoMaquina += ResumirTabla((Table)tr.Cells[0].Controls[0], pIdProducto, pIdMaquina);
        }

        return _totalProductoMaquina;
    }

    private int ResumirTabla(Table pTabla, int pIdProducto, int pIdMaquina)
    {
        int _total = 0;
        for (int i = 2; i < pTabla.Rows.Count - 1; i++)
        {
            if (pTabla.Rows[i].Cells[0].ToolTip == pIdMaquina.ToString())
            {
                for (int j = 1; j < pTabla.Rows[i].Cells.Count - 2; j++)
                {
                    if (((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndex > 0 && ((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedValue == pIdProducto.ToString())
                    {
                        if (((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text != "")
                        {
                            _total += int.Parse(((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text);
                        }
                    }
                    j++;
                }
                //break;
            }
        }

        return _total;
    }

    private void CrearPlantillaProgramaDiario(List<proMaquina> pMaquinasEnPlanta, List<proMaquinaProducto> pMaquinaProductos,
                                              List<proProducto> pProductos)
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
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).OrderByDescending(cal => cal.Fecha).ToList();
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

        //List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
        //List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        //List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductos.Any(maq => maq.IdProducto == pro.Id)).ToList();

        List<proProgramaProduccionDiaria> _programa = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 4, conZupla);

        List<int> _diasSemanas = new List<int> { _diasSemana1, _diasSemana2, _diasSemana3, _diasSemana4, _diasSemana5 };
        DateTime _inicioSemanaActual = new DateTime();
        for (int _semana = 0; _semana < 5; _semana++)
        {
            if (_diasSemanas[_semana] == 0)
            {
                continue;
            }

            Table tblSemana = new Table { CellSpacing = 0 };
            tblSemana.Font.Size = new FontUnit(9);

            TableRow tr1 = new TableRow { };
            tr1.Cells.AddRange(new TableCell[]
            {
                new TableCell { },
                new TableCell { Text = "LUN", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
                new TableCell { Text = "MAR", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
                new TableCell { Text = "MIÉ", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
                new TableCell { Text = "JUE", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
                new TableCell { Text = "VIE", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) }
            });

            if (_semana == 0)
            {
                _inicioSemanaActual = _ultSemana1.AddDays(-4);
            }
            else if (_semana == 1)
                _inicioSemanaActual = _ultSemana2.AddDays(-4);
            else if (_semana == 2)
                _inicioSemanaActual = _ultSemana3.AddDays(-4);
            else if (_semana == 3)
                _inicioSemanaActual = _ultSemana4.AddDays(-4);
            else if (_semana == 4)
                _inicioSemanaActual = _inicioSemanaActual.AddDays(7);
            //else if (_semana == 1)
            //    _inicioSemanaActual = _inicioSemanaActual.AddDays(7);
            //else if (_semana == 2)
            //    _inicioSemanaActual = _inicioSemanaActual.AddDays(7);
            //else if (_semana == 3)
            //    _inicioSemanaActual = _inicioSemanaActual.AddDays(7);
            //else if (_semana == 4)
            //    _inicioSemanaActual = _inicioSemanaActual.AddDays(7);

            TableRow tr2 = new TableRow { };
            tr2.Cells.Add(new TableCell { Text = "TERMF N°", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(90, 90, 90), ForeColor = Color.White, BorderColor = Color.Black });
            for (int _dia = 0; _dia < 5; _dia++)
            {
                if (_calendario.Any(cal => cal.Fecha.Date == _inicioSemanaActual.AddDays(_dia).Date && !cal.Laborable) || _inicioSemanaActual.AddDays(_dia).Month != _ultSemana1.Month)
                    tr2.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) });
                else
                {
                    tr2.Cells.Add(new TableCell { Text = _inicioSemanaActual.AddDays(_dia).ToString("dd-MM-yy"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) });
                }

                //if (_inicioSemanaActual.Month != _ultSemana1.Month)
                //{
                //    _inicioSemanaActual = _inicioSemanaActual.AddDays(1);
                //}
            }
            //tr2.Cells.AddRange(new TableCell[]
            //{
                
            //    new TableCell { Text = _inicioSemanaActual.DayOfWeek == DayOfWeek.Monday ? _inicioSemanaActual.ToString("dd-MM-yy") : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
            //    new TableCell { Text = _inicioSemanaActual.DayOfWeek == DayOfWeek.Monday ? _inicioSemanaActual.AddDays(1).ToString("dd-MM-yy") :
            //                           (_inicioSemanaActual.DayOfWeek == DayOfWeek.Tuesday ? _inicioSemanaActual.ToString("dd-MM-yy") : ""), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
            //    new TableCell { Text = _ultimoSemanaActual.AddDays(-2).ToString("dd-MM-yy"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
            //    new TableCell { Text = _ultimoSemanaActual.AddDays(-1).ToString("dd-MM-yy"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) },
            //    new TableCell { Text = _ultimoSemanaActual.ToString("dd-MM-yy"), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2, BackColor = Color.FromArgb(238, 236, 225) }
            //});

            tblSemana.Rows.AddRange(new TableRow[]
            {
                tr1,
                tr2
            });

            foreach (proMaquina _maquina in pMaquinasEnPlanta)
            {
                TableRow trMaquina = new TableRow { };
                trMaquina.Cells.Add(new TableCell { Text = _maquina.Nombre, ToolTip = _maquina.Id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(90, 90, 90), ForeColor = Color.White, BorderColor = Color.Black });
                for (int _dia = 0; _dia < 5; _dia++)
                {
                    bool _existeProgramadoParaLaFecha = _programa.Any(pro => pro.IdMaquina == _maquina.Id && pro.Fecha.ToString("dd-MM-yy") == tr2.Cells[_dia + 1].Text);
                    bool _diaLaborable = _calendario.Any(cal => cal.Fecha.Date == _inicioSemanaActual.AddDays(_dia).Date && !cal.Laborable) || _inicioSemanaActual.AddDays(_dia).Month != _ultSemana1.Month ?
                        false :
                        true;
                    DropDownList drpProducto = new DropDownList { BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(197, 190, 151), AutoPostBack = true, Enabled = _diaLaborable };
                    drpProducto.Font.Size = new FontUnit(9);
                    drpProducto.Items.Add("Seleccione...");
                    foreach (proProducto _producto in pProductos.Where(pro => pMaquinaProductos.Any(maqPro => maqPro.IdMaquina == _maquina.Id && maqPro.IdProducto == pro.Id)))
                    {
                        drpProducto.Items.Add(new ListItem { Text = _producto.CodigoProducto, Value = _producto.Id.ToString() });
                    }
                    if (_existeProgramadoParaLaFecha)
                        drpProducto.SelectedIndex = drpProducto.Items.IndexOf(drpProducto.Items.FindByValue(_programa.Where(pro => pro.IdMaquina == _maquina.Id &&
                                                                                                                                   pro.Fecha.ToString("dd-MM-yy") == tr2.Cells[_dia + 1].Text)
                                                                                                                     .Select(pro => pro.IdProducto.ToString()).Single()));
                    else
                        drpProducto.SelectedIndex = 0;
                    drpProducto.SelectedIndexChanged += drpProducto_SelectedIndexChanged;
                    TableCell tcProducto = new TableCell { BorderWidth = new Unit(1), BackColor = Color.FromArgb(197, 190, 151) };
                    tcProducto.Controls.Add(drpProducto);
                    TextBox txtCajas = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(50), AutoPostBack = true, Enabled = _diaLaborable };
                    txtCajas.Style.Add("text-align", "right");
                    txtCajas.Font.Size = new FontUnit(9);
                    if (_existeProgramadoParaLaFecha)
                    {
                        txtCajas.ToolTip = _programa.Where(pro => pro.IdMaquina == _maquina.Id &&
                                                                  pro.Fecha.ToString("dd-MM-yy") == tr2.Cells[_dia + 1].Text)
                                                    .Select(pro => pro.Id.ToString()).Single();
                        txtCajas.Text = _programa.Where(pro => pro.IdMaquina == _maquina.Id &&
                                                               pro.Fecha.ToString("dd-MM-yy") == tr2.Cells[_dia + 1].Text)
                                                 .Select(pro => pro.Cajas.ToString()).Single();
                    }
                    else
                    {
                        txtCajas.ToolTip = "";
                        txtCajas.Text = "";
                    }
                    txtCajas.TextChanged += txtCajas_TextChanged;
                    TableCell tcCajas = new TableCell { BorderWidth = new Unit(1) };
                    tcCajas.Controls.Add(txtCajas);
                    trMaquina.Cells.AddRange(new TableCell[]
                    {
                        tcProducto,
                        tcCajas
                    });
                }
                trMaquina.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _maquina.Nombre, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(90, 90, 90), ForeColor = Color.White, BorderColor = Color.Black },
                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });

                tblSemana.Rows.Add(trMaquina);
            }
            TableRow trTotal = new TableRow { };
            trTotal.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "TOTAL/DÍA", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(90, 90, 90), ForeColor = Color.White, BorderColor = Color.Black },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2 },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2 },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2 },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2 },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2 },
                new TableCell { Text = "TOTAL/SEMANA", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(90, 90, 90), ForeColor = Color.White, BorderColor = Color.Black },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }
            });

            tblSemana.Rows.Add(trTotal);
            
            TableCell tc = new TableCell { };
            tc.Controls.Add(tblSemana);
            TableRow tr = new TableRow {};
            tr.Cells.Add(tc);
            tblProgramaProduccion.Rows.Add(tr);
        }
    }

    void txtCajas_TextChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((Control)((Control)sender).Parent).Parent;
        int _indiceDeCelda = tr.Cells.GetCellIndex((TableCell)((Control)sender).Parent);

        CalcularTotalDia((Table)tr.Parent, _indiceDeCelda);
        CalcularTotalLinea(tr);
        CalcularTotalSemana((Table)tr.Parent);

        List<proMaquina> _maquinasEnPlanta = (List<proMaquina>)Session["_maquinasEnPlanta"];
        List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _maquinaProductos = (List<proMaquinaProducto>)Session["_maquinaProductos"];
        List<proProducto> _productos = (List<proProducto>)Session["_productos"];

        ResumenProduccionEstimada(_maquinasEnPlanta, _maquinaProductos, _productos);
    }

    void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedItem.Text.Contains("Seleccione"))
            return;

        TableRow tr = (TableRow)((Control)((Control)sender).Parent).Parent;
        int _idProducto = int.Parse(((DropDownList)sender).SelectedValue);
        int _indiceDeCelda = tr.Cells.GetCellIndex((TableCell)((Control)sender).Parent);

        proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(_idProducto, conZupla).Where(maqPro => maqPro.IdMaquina == int.Parse(tr.Cells[0].ToolTip)).First();

        ((TextBox)tr.Cells[_indiceDeCelda + 1].Controls[0]).Text = string.Format("{0:n0}", _maquinaProducto.CapacidadT1 + _maquinaProducto.CapacidadT2 + _maquinaProducto.CapacidadT3);

        CalcularTotalLinea(tr);
        CalcularTotalDia((Table)tr.Parent, _indiceDeCelda + 1);
        CalcularTotalSemana((Table)tr.Parent);

        List<proMaquina> _maquinasEnPlanta = (List<proMaquina>)Session["_maquinasEnPlanta"];
        List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _maquinaProductos = (List<proMaquinaProducto>)Session["_maquinaProductos"];
        List<proProducto> _productos = (List<proProducto>)Session["_productos"];

        ResumenProduccionEstimada(_maquinasEnPlanta, _maquinaProductos, _productos);
    }

    private void CalcularTotalLinea(TableRow pTr)
    {
        int _dia1 = 0;
        int _dia2 = 0;
        int _dia3 = 0;
        int _dia4 = 0;
        int _dia5 = 0;

        int.TryParse(((TextBox)pTr.Cells[2].Controls[0]).Text, out _dia1);
        int.TryParse(((TextBox)pTr.Cells[4].Controls[0]).Text, out _dia2);
        int.TryParse(((TextBox)pTr.Cells[6].Controls[0]).Text, out _dia3);
        int.TryParse(((TextBox)pTr.Cells[8].Controls[0]).Text, out _dia4);
        int.TryParse(((TextBox)pTr.Cells[10].Controls[0]).Text, out _dia5);

        pTr.Cells[12].Text = string.Format("{0:n0}", _dia1 + _dia2 + _dia3 + _dia4 + _dia5);
    }

    private void CalcularTotalDia(Table pTable, int pIndiceDeCelda)
    {
        int _maquina1 = 0;
        int _maquina2 = 0;
        int _maquina3 = 0;
        int _maquina4 = 0;

        int.TryParse(((TextBox)pTable.Rows[2].Cells[pIndiceDeCelda].Controls[0]).Text, out _maquina1);
        int.TryParse(((TextBox)pTable.Rows[3].Cells[pIndiceDeCelda].Controls[0]).Text, out _maquina2);
        int.TryParse(((TextBox)pTable.Rows[4].Cells[pIndiceDeCelda].Controls[0]).Text, out _maquina3);
        int.TryParse(((TextBox)pTable.Rows[5].Cells[pIndiceDeCelda].Controls[0]).Text, out _maquina4);

        pTable.Rows[6].Cells[pIndiceDeCelda / 2].Text = string.Format("{0:n0}", _maquina1 + _maquina2 + _maquina3 + _maquina4);
    }

    private void CalcularTotalSemana(Table pTabla)
    {
        int _maquina1 = 0;
        int _maquina2 = 0;
        int _maquina3 = 0;
        int _maquina4 = 0;

        int.TryParse(pTabla.Rows[2].Cells[12].Text, out _maquina1);
        int.TryParse(pTabla.Rows[3].Cells[12].Text, out _maquina2);
        int.TryParse(pTabla.Rows[4].Cells[12].Text, out _maquina3);
        int.TryParse(pTabla.Rows[5].Cells[12].Text, out _maquina4);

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

        foreach (TableRow tr in tblProgramaProduccion.Rows)
        {
            if ((Control)tr.Cells[0].Controls[0] is Table)
            {
                ProcesarTabla((Table)tr.Cells[0].Controls[0]);
            }
        }
    }

    private void ProcesarTabla(Table pTabla)
    {
        for (int i = 2; i < pTabla.Rows.Count - 1; i++)
        {
            for (int j = 1; j < pTabla.Rows[i].Cells.Count - 2; j++)
            {
                if (((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedIndex > 0 && ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text != "")
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = ((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).ToolTip != "" ? int.Parse(((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).ToolTip) : 0,
                        IdPlanta = 4,
                        IdMaquina = int.Parse(pTabla.Rows[i].Cells[0].ToolTip),
                        IdProducto = int.Parse(((DropDownList)pTabla.Rows[i].Cells[j].Controls[0]).SelectedValue),
                        Fecha = DateTime.Parse(pTabla.Rows[1].Cells[(j + 1)/ 2].Text),
                        Cajas = int.Parse(((TextBox)pTabla.Rows[i].Cells[j + 1].Controls[0]).Text),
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

                j++;
            }
        }
    }
}