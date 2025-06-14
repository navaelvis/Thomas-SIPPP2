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
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Programas_de_produccion_ProgramaMensualProductoMaquinaPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa mensual de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProgramaPS.Substring(0, 1) == "1")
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
            List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).Select(maq => maq.Id).ToList();
            List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
            Session.Add("_productos", MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductosPrograma.Any(maq => maq.IdProducto == pro.Id)).ToList());
            Session.Add("_productosEspecificacion", MetodosProductoEspecificacion.ObtenerTodos(conZupla));

            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            CargarMaquinas();
        }
        else
        {
            
        }

        CargarProductos();

        lblInfo.Text = "";
    }

    private void CargarProductos()
    {
        DateTime _inicioMes = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _ultimoMes = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1);
        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;

        ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
        tblProgramaMensual.Rows[1].Cells[1].Text = "Semana 1<br />(" + _diasSemana1 + " día" + (_diasSemana1 > 1 ? "s)" : ")");
        tblProgramaMensual.Rows[1].Cells[2].Text = "Semana 2<br />(" + _diasSemana2 + " día" + (_diasSemana2 > 1 ? "s)" : ")");
        tblProgramaMensual.Rows[1].Cells[3].Text = "Semana 3<br />(" + _diasSemana3 + " día" + (_diasSemana3 > 1 ? "s)" : ")");
        tblProgramaMensual.Rows[1].Cells[4].Text = "Semana 4<br />(" + _diasSemana4 + " día" + (_diasSemana4 > 1 ? "s)" : ")");
        tblProgramaMensual.Rows[1].Cells[5].Text = "Semana 5<br />(" + _diasSemana5 + " día" + (_diasSemana5 > 1 ? "s)" : ")");

        //List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).Select(maq => maq.Id).ToList();
        //List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductosPrograma.Any(maq => maq.IdProducto == pro.Id)).ToList();
        List<proProducto> _productos = (List<proProducto>)Session["_productos"] != null ? (List<proProducto>)Session["_productos"] : MetodosProducto.ObtenerTodos(conZupla);
        foreach (proProducto _producto in _productos)
        {
            TableRow trProducto = new TableRow { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };

            //// celda de referencia
            TableCell tcReferencia = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            Label lblProducto = new Label { Text = _producto.CodigoProducto, ToolTip = _producto.Id.ToString() };
            Label lblSlash = new Label { Text = " / " };
            LinkButton lnkMaquina = new LinkButton { Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" }; lnkMaquina.Font.Underline = false;
            lnkMaquina.BackColor = Color.LightGray;
            lnkMaquina.Click += lnkMaquina_Click;
            Label lblIdProgramaProduccionSemanal = new Label { ID = "lblIdProgramaProduccionSemanal-" + lblProducto.ToolTip, Visible = false };
            tcReferencia.Controls.Add(lblProducto);
            tcReferencia.Controls.Add(lblSlash);
            tcReferencia.Controls.Add(lnkMaquina);
            tcReferencia.Controls.Add(lblIdProgramaProduccionSemanal);

            //// celdas para modificar la cantidad de cajas/semana
            TableCell tcCajasSemana1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TextBox txtCajasSemana1 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(55), AutoPostBack = true };
            txtCajasSemana1.TextChanged += txtCajasSemana_TextChanged;
            txtCajasSemana1.Style.Add("text-align", "center");
            tcCajasSemana1.Controls.Add(txtCajasSemana1);

            TableCell tcCajasSemana2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TextBox txtCajasSemana2 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(55), AutoPostBack = true };
            txtCajasSemana2.TextChanged += txtCajasSemana_TextChanged;
            txtCajasSemana2.Style.Add("text-align", "center");
            tcCajasSemana2.Controls.Add(txtCajasSemana2);

            TableCell tcCajasSemana3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TextBox txtCajasSemana3 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(55), AutoPostBack = true };
            txtCajasSemana3.TextChanged += txtCajasSemana_TextChanged;
            txtCajasSemana3.Style.Add("text-align", "center");
            tcCajasSemana3.Controls.Add(txtCajasSemana3);

            TableCell tcCajasSemana4 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TextBox txtCajasSemana4 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(55), AutoPostBack = true };
            txtCajasSemana4.TextChanged += txtCajasSemana_TextChanged;
            txtCajasSemana4.Style.Add("text-align", "center");
            tcCajasSemana4.Controls.Add(txtCajasSemana4);

            TableCell tcCajasSemana5 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TextBox txtCajasSemana5 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(55), AutoPostBack = true };
            txtCajasSemana5.TextChanged += txtCajasSemana_TextChanged;
            txtCajasSemana5.Style.Add("text-align", "center");
            tcCajasSemana5.Controls.Add(txtCajasSemana5);

            //// celdas para asignar empacadores
            TableCell tcSemana1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false };
            AgregarTablaDeTurnos(tcSemana1);

            TableCell tcSemana2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false };
            AgregarTablaDeTurnos(tcSemana2);

            TableCell tcSemana3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false };
            AgregarTablaDeTurnos(tcSemana3);

            TableCell tcSemana4 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false };
            AgregarTablaDeTurnos(tcSemana4);

            TableCell tcSemana5 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false };
            AgregarTablaDeTurnos(tcSemana5);

            //// celda de kg. requeridos
            TableCell tcKgRequeridosPS = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
            TableCell tcKgRequeridosJ600 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };

            trProducto.Cells.AddRange(new TableCell[] { tcReferencia,
                                                        tcCajasSemana1,
                                                        tcCajasSemana2,
                                                        tcCajasSemana3,
                                                        tcCajasSemana4,
                                                        tcCajasSemana5,
                                                        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.FromArgb(197, 217, 241) },
                                                        tcSemana1,
                                                        tcSemana2,
                                                        tcSemana3,
                                                        tcSemana4,
                                                        tcSemana5,
                                                        tcKgRequeridosPS,
                                                        tcKgRequeridosJ600
                                                      });
            tblProgramaMensual.Rows.Add(trProducto);
        }

        //// celdas de totales
        TableRow trTotales = new TableRow { BackColor = Color.FromArgb(0, 176, 240) };
        trTotales.Cells.AddRange(new TableCell[] { new TableCell { Text = "Totales", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Visible = false },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });

        tblProgramaMensual.Rows.Add(trTotales);

        //// celdas de cajas / día
        TableRow trCajasDia = new TableRow { BackColor = Color.FromArgb(197, 217, 241) };
        trCajasDia.Cells.AddRange(new TableCell[] { new TableCell { Text = "CAJAS / DÍA", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                    new TableCell { Visible = false },
                                                    new TableCell { Visible = false },
                                                    new TableCell { Visible = false },
                                                    new TableCell { Visible = false },
                                                    new TableCell { Visible = false },
                                                    new TableCell { ColumnSpan = 2, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });

        tblProgramaMensual.Rows.Add(trCajasDia);
        //RecalcularCapacidades();
    }

    void txtCajasSemana_TextChanged(object sender, EventArgs e)
    {
        int _indiceDeCelda = ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells.GetCellIndex(((TableCell)((TextBox)sender).Parent));

        if (_indiceDeCelda == 5)
            ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[7].Focus();
        else
            ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[_indiceDeCelda + 1].Focus();

        CalcularTotales();
    }

    private void AgregarTablaDeTurnos(TableCell pTc)
    {
        Table _table = new Table { CellSpacing = 0, CellPadding = 0 };
        _table.Rows.Add(new TableRow { VerticalAlign = VerticalAlign.Top });
        _table.Rows[0].Cells.AddRange(new TableCell[] { new TableCell { VerticalAlign = VerticalAlign.Top }, new TableCell { VerticalAlign = VerticalAlign.Top }, new TableCell { VerticalAlign = VerticalAlign.Top } });
        _table.Rows[0].Cells[0].Controls.Add(new TextBox { Width = new Unit(17), MaxLength = 1, BorderWidth = new Unit(1), BorderColor = Color.LightGray, AutoPostBack = true });
        ((TextBox)_table.Rows[0].Cells[0].Controls[0]).Style.Add("font-size", "11px");
        ((TextBox)_table.Rows[0].Cells[0].Controls[0]).Style.Add("text-align", "center");
        ((TextBox)_table.Rows[0].Cells[0].Controls[0]).TextChanged += txtEmpacadores_TextChanged;
        _table.Rows[0].Cells[1].Controls.Add(new TextBox { Width = new Unit(17), MaxLength = 1, BorderWidth = new Unit(1), BorderColor = Color.LightGray, AutoPostBack = true });
        ((TextBox)_table.Rows[0].Cells[1].Controls[0]).Style.Add("font-size", "11px");
        ((TextBox)_table.Rows[0].Cells[1].Controls[0]).Style.Add("text-align", "center");
        ((TextBox)_table.Rows[0].Cells[1].Controls[0]).TextChanged += txtEmpacadores_TextChanged;
        _table.Rows[0].Cells[2].Controls.Add(new TextBox { Width = new Unit(17), MaxLength = 1, BorderWidth = new Unit(1), BorderColor = Color.LightGray, AutoPostBack = true });
        ((TextBox)_table.Rows[0].Cells[2].Controls[0]).Style.Add("font-size", "11px");
        ((TextBox)_table.Rows[0].Cells[2].Controls[0]).Style.Add("text-align", "center");
        ((TextBox)_table.Rows[0].Cells[2].Controls[0]).TextChanged += txtEmpacadores_TextChanged;
        pTc.Controls.Add(_table);
    }

    private void txtEmpacadores_TextChanged(object sender, EventArgs e)
    {
        int _indiceDeCeldaMadre = ((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent).Cells.GetCellIndex((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent);

        CalcularTotalesEmpacadores();

        if (_indiceDeCeldaMadre == 11)
        {
            int _indiceDeFilaMadre = ((Table)((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent);
            if (_indiceDeFilaMadre == 26)
            {
                int _indiceDeCeldaEmpacadores = ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((TextBox)sender).Parent);
                if (_indiceDeCeldaEmpacadores == 2)
                    txtAno.Focus();
                else
                    ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[_indiceDeCeldaEmpacadores + 1].Controls[0].Focus();
            }
            else
            {
                int _indiceDeCeldaEmpacadores = ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((TextBox)sender).Parent);
                if (_indiceDeCeldaEmpacadores == 2)
                    ((Table)((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent).Parent).Rows[_indiceDeFilaMadre + 1].Cells[7].Focus();
                else
                    ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[_indiceDeCeldaEmpacadores + 1].Controls[0].Focus();
            }
        }
        else
        {
            int _indiceDeCeldaEmpacadores = ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((TextBox)sender).Parent);
            if (_indiceDeCeldaEmpacadores == 2)
                ((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent).Cells[((TableRow)((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent).Parent).Cells.GetCellIndex((TableCell)((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Parent) + 1].Focus();
            else
                ((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[_indiceDeCeldaEmpacadores + 1].Controls[0].Focus();
        }
    }

    private void CalcularTotalesEmpacadores()
    {
        //// recorre la filas (por producto)
        for (int j = 7; j <= 11; j++)
        {
            int _empacadoresT1 = 0;
            int _empacadoresT2 = 0;
            int _empacadoresT3 = 0;

            //// recorre la columna (por semana)
            for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
            {
                Table _tablaSemana = (Table)tblProgramaMensual.Rows[i].Cells[j].Controls[0];

                _empacadoresT1 += ((TextBox)_tablaSemana.Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)_tablaSemana.Rows[0].Cells[0].Controls[0]).Text) : 0;
                _empacadoresT2 += ((TextBox)_tablaSemana.Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)_tablaSemana.Rows[0].Cells[1].Controls[0]).Text) : 0;
                _empacadoresT3 += ((TextBox)_tablaSemana.Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)_tablaSemana.Rows[0].Cells[2].Controls[0]).Text) : 0;
            }

            tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[j].Text = _empacadoresT1 + _empacadoresT2 + _empacadoresT3 > 0 ? (_empacadoresT1 + _empacadoresT2 + _empacadoresT3).ToString() : "";
        }
    }

    void lnkMaquina_Click(object sender, EventArgs e)
    {
        //// si el texto del boton es distinto de vacio inserta el item en la lista de máquinas
        if (((LinkButton)sender).Text != "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
        {
            foreach (ListItem _item in lstMaquinas.Items)
            {
                if (Int32.Parse(_item.Value) > Int32.Parse(((LinkButton)sender).ToolTip))
                {
                    lstMaquinas.Items.Insert(lstMaquinas.Items.IndexOf(_item), new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                    ((LinkButton)sender).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                    ((LinkButton)sender).ToolTip = "";
                    break;
                }
            }
        }

        ////// quita de la lista de máquinas las seleccionadas en otros productos
        //for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        //{
        //    lstMaquinas.Items.Remove(lstMaquinas.Items.FindByText(((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).Text));
        //}

        //// desactiva todos los items contenidos en la lista
        foreach (ListItem _item in lstMaquinas.Items)
        {
            _item.Enabled = false;
        }

        //// limpia las celdas de estimados por semana para la fila seleccionada
        int _lineaSeleccionada = ((Table)((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((LinkButton)sender).Parent).Parent);
        for (int _celda = 1; _celda <= 6; _celda++)
        {
            if (_celda < 6)
                ((TextBox)tblProgramaMensual.Rows[_lineaSeleccionada].Cells[_celda].Controls[0]).Text = "";
            else
                tblProgramaMensual.Rows[_lineaSeleccionada].Cells[_celda].Text = "";
        }


        pnlMaquinas.ToolTip = ((Label)((TableCell)((LinkButton)sender).Parent).Controls[0]).Text;
        List<proMaquinaProductoPrograma> _maquinasProductoPrograma = MetodosMaquinaProductoPrograma.BuscarPorIdProducto(Int32.Parse(((Label)((TableCell)((LinkButton)sender).Parent).Controls[0]).ToolTip), conZupla);
        foreach (proMaquinaProductoPrograma _maquina in _maquinasProductoPrograma)
        {
            ListItem _item = lstMaquinas.Items.FindByValue(_maquina.IdMaquina.ToString());
            if (_item != null)
                _item.Enabled = true;
        }
        modMaquinas.Show();

        CalcularTotales();
    }

    private void CargarMaquinas()
    {
        //// llena la lista de máquinas
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        foreach (proMaquina _maquina in _maquinas)
        {
            lstMaquinas.Items.Add(new ListItem { Text = _maquina.Nombre, Value = _maquina.Id.ToString(), Enabled = false });
        }
    }

    protected void lstMaquinas_SelectedIndexChanged(object sender, EventArgs e)
    {
        int _diasSemana1 = int.Parse(tblProgramaMensual.Rows[1].Cells[1].Text.Substring(tblProgramaMensual.Rows[1].Cells[1].Text.IndexOf('(') + 1, 1));
        int _diasSemana2 = int.Parse(tblProgramaMensual.Rows[1].Cells[2].Text.Substring(tblProgramaMensual.Rows[1].Cells[2].Text.IndexOf('(') + 1, 1));
        int _diasSemana3 = int.Parse(tblProgramaMensual.Rows[1].Cells[3].Text.Substring(tblProgramaMensual.Rows[1].Cells[3].Text.IndexOf('(') + 1, 1));
        int _diasSemana4 = int.Parse(tblProgramaMensual.Rows[1].Cells[4].Text.Substring(tblProgramaMensual.Rows[1].Cells[4].Text.IndexOf('(') + 1, 1));
        int _diasSemana5 = int.Parse(tblProgramaMensual.Rows[1].Cells[5].Text.Substring(tblProgramaMensual.Rows[1].Cells[5].Text.IndexOf('(') + 1, 1));

        List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.BuscarPorIdsMaquina(new List<int> { int.Parse(lstMaquinas.SelectedItem.Value) }, conZupla);
        for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        {
            if (((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).Text == pnlMaquinas.ToolTip)
            {
                ((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).Text = lstMaquinas.SelectedItem.Text;
                ((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).ToolTip = lstMaquinas.SelectedItem.Value;
                ((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).BackColor = Color.LightGray;

                proMaquinaProductoPrograma _maquinaProductoPrograma = _maquinaProductosPrograma.Where(maqPro => maqPro.IdProducto.ToString() == ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip).FirstOrDefault();
                ((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana1,
                                                                                    ((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0],
                                                                                    _maquinaProductoPrograma.CapacidadT1,
                                                                                    _maquinaProductoPrograma.CapacidadT2,
                                                                                    _maquinaProductoPrograma.CapacidadT3);
                ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana2,
                                                                                    ((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0],
                                                                                    _maquinaProductoPrograma.CapacidadT1,
                                                                                    _maquinaProductoPrograma.CapacidadT2,
                                                                                    _maquinaProductoPrograma.CapacidadT3);
                ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana3,
                                                                                    ((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0],
                                                                                    _maquinaProductoPrograma.CapacidadT1,
                                                                                    _maquinaProductoPrograma.CapacidadT2,
                                                                                    _maquinaProductoPrograma.CapacidadT3);
                ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana4,
                                                                                    ((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0],
                                                                                    _maquinaProductoPrograma.CapacidadT1,
                                                                                    _maquinaProductoPrograma.CapacidadT2,
                                                                                    _maquinaProductoPrograma.CapacidadT3);
                ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana5,
                                                                                    ((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0],
                                                                                    _maquinaProductoPrograma.CapacidadT1,
                                                                                    _maquinaProductoPrograma.CapacidadT2,
                                                                                    _maquinaProductoPrograma.CapacidadT3);

                //lstMaquinas.Items.Remove(lstMaquinas.SelectedItem);
                lstMaquinas.SelectedIndex = -1;
                break;
            }
        }

        CalcularTotales();
    }

    private string CalcularProgramadoSemana(int pDiasSemana, TableRow pTr, int pCapacidadT1, int pCapacidadT2, int pCapacidadT3)
    {
        //int _empacadoresT1 = ((TextBox)pTr.Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)pTr.Cells[0].Controls[0]).Text) : 0;
        //int _empacadoresT2 = ((TextBox)pTr.Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)pTr.Cells[1].Controls[0]).Text) : 0;
        //int _empacadoresT3 = ((TextBox)pTr.Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)pTr.Cells[2].Controls[0]).Text) : 0;
        int _empacadoresT1 = ((TextBox)pTr.Cells[0].Controls[0]).Text != "" ? 1 : 0;
        int _empacadoresT2 = ((TextBox)pTr.Cells[1].Controls[0]).Text != "" ? 1 : 0;
        int _empacadoresT3 = ((TextBox)pTr.Cells[2].Controls[0]).Text != "" ? 1 : 0;

        int _total = pDiasSemana * (_empacadoresT1 * pCapacidadT1 + _empacadoresT2 * pCapacidadT2 + _empacadoresT3 * pCapacidadT3);

        return _total > 0 ? _total.ToString() : "";
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarTablaProgramaProduccionMensual();
        List<proProgramaProduccionMensual> _programaProduccionMensual = MetodosProgramaProduccionMensual.BuscarPorMesAno(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), conZupla);
        if (_programaProduccionMensual.Count > 0)
        {
            CargarProgramaParaElMesSeleccionado();
            CalcularTotales();
            CalcularTotalesEmpacadores();
        }
        //else
        //    RecalcularCapacidades();
    }

    private void RecalcularCapacidades()
    {
        if (IsPostBack)
        {
            int _diasSemana1 = int.Parse(tblProgramaMensual.Rows[1].Cells[1].Text.Substring(tblProgramaMensual.Rows[1].Cells[1].Text.IndexOf('(') + 1, 1));
            int _diasSemana2 = int.Parse(tblProgramaMensual.Rows[1].Cells[2].Text.Substring(tblProgramaMensual.Rows[1].Cells[2].Text.IndexOf('(') + 1, 1));
            int _diasSemana3 = int.Parse(tblProgramaMensual.Rows[1].Cells[3].Text.Substring(tblProgramaMensual.Rows[1].Cells[3].Text.IndexOf('(') + 1, 1));
            int _diasSemana4 = int.Parse(tblProgramaMensual.Rows[1].Cells[4].Text.Substring(tblProgramaMensual.Rows[1].Cells[4].Text.IndexOf('(') + 1, 1));
            int _diasSemana5 = int.Parse(tblProgramaMensual.Rows[1].Cells[5].Text.Substring(tblProgramaMensual.Rows[1].Cells[5].Text.IndexOf('(') + 1, 1));

            List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.BuscarPorIdsMaquina(new List<int> { int.Parse(lstMaquinas.SelectedItem.Value) }, conZupla);
            for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
            {
                if (((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).Text != "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
                {
                    proMaquinaProductoPrograma _maquinaProductoPrograma = _maquinaProductosPrograma.Where(maqPro => maqPro.IdProducto.ToString() == ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip).FirstOrDefault();

                    ((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana1,
                                                                                                ((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0],
                                                                                                _maquinaProductoPrograma.CapacidadT1,
                                                                                                _maquinaProductoPrograma.CapacidadT2,
                                                                                                _maquinaProductoPrograma.CapacidadT3);
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana2,
                                                                                        ((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0],
                                                                                        _maquinaProductoPrograma.CapacidadT1,
                                                                                        _maquinaProductoPrograma.CapacidadT2,
                                                                                        _maquinaProductoPrograma.CapacidadT3);
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana3,
                                                                                        ((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0],
                                                                                        _maquinaProductoPrograma.CapacidadT1,
                                                                                        _maquinaProductoPrograma.CapacidadT2,
                                                                                        _maquinaProductoPrograma.CapacidadT3);
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana4,
                                                                                        ((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0],
                                                                                        _maquinaProductoPrograma.CapacidadT1,
                                                                                        _maquinaProductoPrograma.CapacidadT2,
                                                                                        _maquinaProductoPrograma.CapacidadT3);
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text = CalcularProgramadoSemana(_diasSemana5,
                                                                                        ((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0],
                                                                                        _maquinaProductoPrograma.CapacidadT1,
                                                                                        _maquinaProductoPrograma.CapacidadT2,
                                                                                        _maquinaProductoPrograma.CapacidadT3);
                }
            }

            CalcularTotales();
        }
    }

    private void CalcularTotales()
    {
        List<proGrupoMateriaPrima> _gruposDeMateriaPrima = MetodosGrupoMateriaPrima.ObtenerTodos(conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

        int _diasSemana1 = int.Parse(tblProgramaMensual.Rows[1].Cells[1].Text.Substring(tblProgramaMensual.Rows[1].Cells[1].Text.IndexOf('(') + 1, 1));
        int _diasSemana2 = int.Parse(tblProgramaMensual.Rows[1].Cells[2].Text.Substring(tblProgramaMensual.Rows[1].Cells[2].Text.IndexOf('(') + 1, 1));
        int _diasSemana3 = int.Parse(tblProgramaMensual.Rows[1].Cells[3].Text.Substring(tblProgramaMensual.Rows[1].Cells[3].Text.IndexOf('(') + 1, 1));
        int _diasSemana4 = int.Parse(tblProgramaMensual.Rows[1].Cells[4].Text.Substring(tblProgramaMensual.Rows[1].Cells[4].Text.IndexOf('(') + 1, 1));
        int _diasSemana5 = int.Parse(tblProgramaMensual.Rows[1].Cells[5].Text.Substring(tblProgramaMensual.Rows[1].Cells[5].Text.IndexOf('(') + 1, 1));

        int _totalSemana1 = 0;
        int _totalSemana2 = 0;
        int _totalSemana3 = 0;
        int _totalSemana4 = 0;
        int _totalSemana5 = 0;

        decimal _totalKgRequeridosPS = 0;
        decimal _totalKgRequeridosJ600 = 0;

        for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        {
            //// cajas
            int _totalProductoSemana1 = ((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text) : 0;
            int _totalProductoSemana2 = ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text) : 0;
            int _totalProductoSemana3 = ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text) : 0;
            int _totalProductoSemana4 = ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text) : 0;
            int _totalProductoSemana5 = ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text) : 0;

            _totalSemana1 += _totalProductoSemana1;
            _totalSemana2 += _totalProductoSemana2;
            _totalSemana3 += _totalProductoSemana3;
            _totalSemana4 += _totalProductoSemana4;
            _totalSemana5 += _totalProductoSemana5;

            int _totalProducto = _totalProductoSemana1 + _totalProductoSemana2 + _totalProductoSemana3 + _totalProductoSemana4 + _totalProductoSemana5;
            tblProgramaMensual.Rows[i].Cells[6].Text = _totalProducto > 0 ? _totalProducto.ToString() : "";

            //// total kg requerido para el producto
            int _idProducto = int.Parse(((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip);
            /*var x = ((List<proProductoEspecificacion>)Session["_productosEspecificacion"]).Where(esp => esp.IdProducto == _idProducto &&
                                                                                                                                       esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 28))
                                                                                                                         .OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First();*/
            decimal _kgRequeridoProductoPS = !(_productos.First(pro => pro.Id == _idProducto).IdGrupoMateriaPrima == _gruposDeMateriaPrima.First(gru => gru.CodigoGrupoMateriaPrima == "J600").Id) ?
                (decimal)_totalProducto * (decimal)((List<proProductoEspecificacion>)Session["_productosEspecificacion"]).Where(esp => esp.IdProducto == _idProducto &&
                                                                                                                                       esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 28))
                                                                                                                         .OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First() :
                0;
            decimal _kgRequeridoProductoJ600 = _productos.First(pro => pro.Id == _idProducto).IdGrupoMateriaPrima == _gruposDeMateriaPrima.First(gru => gru.CodigoGrupoMateriaPrima == "J600").Id ?
                (decimal)_totalProducto * (decimal)((List<proProductoEspecificacion>)Session["_productosEspecificacion"]).Where(esp => esp.IdProducto == _idProducto &&
                                                                                                                                       esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 28))
                                                                                                                         .OrderByDescending(esp => esp.FechaVigencia).Select(esp => esp.KgCaja).First() :
                0;
            _totalKgRequeridosPS += !(new int[] { 32, 33, 62 }.Contains(_idProducto)) ? _kgRequeridoProductoPS : 0;
            _totalKgRequeridosJ600 += new int[] { 32, 33, 62 }.Contains(_idProducto) ? _kgRequeridoProductoJ600 : 0;
            tblProgramaMensual.Rows[i].Cells[12].Text = _kgRequeridoProductoPS > 0 ?
                string.Format("{0:n2}", _kgRequeridoProductoPS) :
                "";
            tblProgramaMensual.Rows[i].Cells[13].Text = _kgRequeridoProductoJ600 > 0 ?
                string.Format("{0:n2}", _kgRequeridoProductoJ600) :
                "";
        }

        //// totales cajas
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[1].Text = _totalSemana1 > 0 ? _totalSemana1.ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[2].Text = _totalSemana2 > 0 ? _totalSemana2.ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[3].Text = _totalSemana3 > 0 ? _totalSemana3.ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[4].Text = _totalSemana4 > 0 ? _totalSemana4.ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[5].Text = _totalSemana5 > 0 ? _totalSemana5.ToString() : "";

        int _total = _totalSemana1 + _totalSemana2 + _totalSemana3 + _totalSemana4 + _totalSemana5;
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[6].Text = _total > 0 ? _total.ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[12].Text = _totalKgRequeridosPS > 0 ? string.Format("{0:n2}", _totalKgRequeridosPS) : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[13].Text = _totalKgRequeridosJ600 > 0 ? string.Format("{0:n2}", _totalKgRequeridosJ600) : "";

        //// casjas / día
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[1].Text = _totalSemana1 > 0 && _diasSemana1 > 0 ? (_totalSemana1 / _diasSemana1).ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[2].Text = _totalSemana2 > 0 && _diasSemana2 > 0 ? (_totalSemana2 / _diasSemana2).ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[3].Text = _totalSemana3 > 0 && _diasSemana3 > 0 ? (_totalSemana3 / _diasSemana3).ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[4].Text = _totalSemana4 > 0 && _diasSemana4 > 0 ? (_totalSemana4 / _diasSemana4).ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[5].Text = _totalSemana5 > 0 && _diasSemana5 > 0 ? (_totalSemana5 / _diasSemana5).ToString() : "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[6].Text = _totalSemana1 > 0 || _totalSemana2 > 0 || _totalSemana3 > 0 || _totalSemana4 > 0 || _totalSemana4 > 0 ?
                                                                                   ((_totalSemana1 + _totalSemana2 + _totalSemana3 + _totalSemana4 + _totalSemana5) /
                                                                                    (_diasSemana1 + _diasSemana2 + _diasSemana3 + _diasSemana4 + _diasSemana5)).ToString() :
                                                                                   "";
        tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[12].Text = _totalKgRequeridosPS > 0 || _totalKgRequeridosJ600 > 0 ? string.Format("{0:n2}", _totalKgRequeridosPS + _totalKgRequeridosJ600) : "";
    }

    protected void btnGuardarProgramaMensual_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProgramaPS.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        List<proProgramaProduccionMensual> _programaMes = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(
            //// mes
            drpMes.SelectedIndex + 1,
            //// ano
            int.Parse(txtAno.Text),
            //// idplanta
            1, conZupla);
        foreach (proProgramaProduccionMensual _programa in _programaMes)
        {
            MetodosProgramaProduccionMensual.Borrar(_programa.Id, conZupla);
        }
        //// recorre las filas buscando maquinas seleccionadas
        for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        {
            if (((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).Text != "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
            {
                if (((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text != "" ||
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text != "" ||
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text != "" ||
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text != "" ||
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text != "")
                {
                    proProgramaProduccionMensual _programa = new proProgramaProduccionMensual
                    {
                        Id = ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[3]).Text != "" ? int.Parse(((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[3]).Text) : 0,
                        IdProducto = int.Parse(((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip),
                        IdMaquina = int.Parse(((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).ToolTip),
                        Ano = int.Parse(txtAno.Text),
                        Mes = drpMes.SelectedIndex + 1,
                        CajasSemana1 = ((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text) : (int?)null,
                        CajasSemana2 = ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text) : (int?)null,
                        CajasSemana3 = ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text) : (int?)null,
                        CajasSemana4 = ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text) : (int?)null,
                        CajasSemana5 = ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text != "" ? int.Parse(((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana1T1 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[0].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana1T2 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[1].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana1T3 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[2].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana2T1 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[0].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana2T2 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[1].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana2T3 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[2].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana3T1 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[0].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana3T2 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[1].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana3T3 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[2].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana4T1 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[0].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana4T2 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[1].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana4T3 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[2].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana5T1 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[0].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[0].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana5T2 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[1].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[1].Controls[0]).Text) : (int?)null,
                        EmpacadoresSemana5T3 = ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[2].Controls[0]).Text != "" ? int.Parse(((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[2].Controls[0]).Text) : (int?)null,
                        IdPlanta = 1
                    };

                    if (_programa.Id > 0)
                    {
                        //// actualiza el registro
                        if (MetodosProgramaProduccionMensual.Insertar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro actualizado con éxito.";
                            lblInfo.ForeColor = Color.Green;
                        }
                        else
                        {
                            lblInfo.Text = "No se logró altualizar el programa de producción, vuelva a intentar o consulte al Analista de Sistemas.";
                            lblInfo.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        //// inserta el registro
                        if(MetodosProgramaProduccionMensual.Insertar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro ingresado con éxito.";
                            lblInfo.ForeColor = Color.Green;
                        }
                        else
                        {
                            lblInfo.Text = "No se logró registrar el programa de producción, vuelva a intentar o consulte al Analista de Sistemas.";
                            lblInfo.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }
    }

    private void CargarProgramaParaElMesSeleccionado()
    {
        List<proProgramaProduccionMensual> _programaProduccionMensual = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 1, conZupla);

        for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        {
            var _pro = _programaProduccionMensual.Where(pro => pro.IdProducto == int.Parse(((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip)).FirstOrDefault();

            if (_pro != null)
            {
                //// asigna el id de proProgramaProduccionMensual para poder actualzarlo
                ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[3]).Text = _pro.Id.ToString();
                ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).ToolTip = _pro.IdProducto.ToString();
                ((Label)tblProgramaMensual.Rows[i].Cells[0].Controls[0]).Text = MetodosProducto.Buscar(_pro.IdProducto, conZupla).CodigoProducto;
                ((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).ToolTip = _pro.IdMaquina.ToString();
                ((LinkButton)tblProgramaMensual.Rows[i].Cells[0].Controls[2]).Text = MetodosMaquina.Buscar(_pro.IdMaquina, conZupla).Nombre;
                //// asigna la programación semanal si existe
                ((TextBox)tblProgramaMensual.Rows[i].Cells[1].Controls[0]).Text = _pro.CajasSemana1 > 0 ? _pro.CajasSemana1.ToString() : "";
                ((TextBox)tblProgramaMensual.Rows[i].Cells[2].Controls[0]).Text = _pro.CajasSemana2 > 0 ? _pro.CajasSemana2.ToString() : "";
                ((TextBox)tblProgramaMensual.Rows[i].Cells[3].Controls[0]).Text = _pro.CajasSemana3 > 0 ? _pro.CajasSemana3.ToString() : "";
                ((TextBox)tblProgramaMensual.Rows[i].Cells[4].Controls[0]).Text = _pro.CajasSemana4 > 0 ? _pro.CajasSemana4.ToString() : "";
                ((TextBox)tblProgramaMensual.Rows[i].Cells[5].Controls[0]).Text = _pro.CajasSemana5 > 0 ? _pro.CajasSemana5.ToString() : "";
                //// asigna los empacadores por semana y turno
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[0].Controls[0]).Text = _pro.EmpacadoresSemana1T1 > 0 ? _pro.EmpacadoresSemana1T1.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[1].Controls[0]).Text = _pro.EmpacadoresSemana1T2 > 0 ? _pro.EmpacadoresSemana1T2.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[7].Controls[0]).Rows[0].Cells[2].Controls[0]).Text = _pro.EmpacadoresSemana1T3 > 0 ? _pro.EmpacadoresSemana1T3.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[0].Controls[0]).Text = _pro.EmpacadoresSemana2T1 > 0 ? _pro.EmpacadoresSemana2T1.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[1].Controls[0]).Text = _pro.EmpacadoresSemana2T2 > 0 ? _pro.EmpacadoresSemana2T2.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[8].Controls[0]).Rows[0].Cells[2].Controls[0]).Text = _pro.EmpacadoresSemana2T3 > 0 ? _pro.EmpacadoresSemana2T3.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[0].Controls[0]).Text = _pro.EmpacadoresSemana3T1 > 0 ? _pro.EmpacadoresSemana3T1.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[1].Controls[0]).Text = _pro.EmpacadoresSemana3T2 > 0 ? _pro.EmpacadoresSemana3T2.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[9].Controls[0]).Rows[0].Cells[2].Controls[0]).Text = _pro.EmpacadoresSemana3T3 > 0 ? _pro.EmpacadoresSemana3T3.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[0].Controls[0]).Text = _pro.EmpacadoresSemana4T1 > 0 ? _pro.EmpacadoresSemana4T1.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[1].Controls[0]).Text = _pro.EmpacadoresSemana4T2 > 0 ? _pro.EmpacadoresSemana4T2.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[10].Controls[0]).Rows[0].Cells[2].Controls[0]).Text = _pro.EmpacadoresSemana4T3 > 0 ? _pro.EmpacadoresSemana4T3.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[0].Controls[0]).Text = _pro.EmpacadoresSemana5T1 > 0 ? _pro.EmpacadoresSemana5T1.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[1].Controls[0]).Text = _pro.EmpacadoresSemana5T2 > 0 ? _pro.EmpacadoresSemana5T2.ToString() : "";
                ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[11].Controls[0]).Rows[0].Cells[2].Controls[0]).Text = _pro.EmpacadoresSemana5T3 > 0 ? _pro.EmpacadoresSemana5T3.ToString() : "";

            }
        }

        ////CalcularTotales();
    }

    private void LimpiarTablaProgramaProduccionMensual()
    {
        for (int i = 2; i < tblProgramaMensual.Rows.Count - 2; i++)
        {
            for (int j = 0; j < 12; j++)
            {
                if (j == 0)
                {
                    ((LinkButton)tblProgramaMensual.Rows[i].Cells[j].Controls[2]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                }
                else if (j == 6)
                {
                    tblProgramaMensual.Rows[i].Cells[j].Text = "";
                }
                else if (j > 6)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        ((TextBox)((Table)tblProgramaMensual.Rows[i].Cells[j].Controls[0]).Rows[0].Cells[k].Controls[0]).Text = "";
                    }
                }
                else
                {
                    ((TextBox)tblProgramaMensual.Rows[i].Cells[j].Controls[0]).Text = "";
                }
            }
        }

        for (int j = 1; j < 12; j++)
        {
            tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 2].Cells[j].Text = "";
            if(j < 7)
                tblProgramaMensual.Rows[tblProgramaMensual.Rows.Count - 1].Cells[j].Text = "";
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        LimpiarTablaProgramaProduccionMensual();
        List<proProgramaProduccionMensual> _programaProduccionMensual = MetodosProgramaProduccionMensual.BuscarPorMesAno(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), conZupla);
        if (_programaProduccionMensual.Count > 0)
        {
            CargarProgramaParaElMesSeleccionado();
            CalcularTotales();
            CalcularTotalesEmpacadores();
        }
    }
}