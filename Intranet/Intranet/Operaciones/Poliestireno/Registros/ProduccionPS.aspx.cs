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

public partial class Operaciones_Poliestireno_ProduccionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (this.Server.MachineName == "ZUPLA20")
        //    conZupla.ConexionZupla.ConnectionString = conZupla.ConexionZupla.ConnectionString.Replace("zupla", "zupla_demo");

        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPS.Substring(0, 1) == "1")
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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        CargarMaquinas();
        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.AddDays(-1).ToShortDateString();
            txtFecha_TextChanged(sender, e);
            //CargarListasDeMaquinas();
        }

        lblInfo.Text = "";

        tabRegistroDiarioProducicon.Height = new Unit(580);
    }

    private void CargarMaquinas()
    {
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proMaquinaProducto> _productosPorMaquina = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

        foreach (proMaquina _maquina in _maquinasEnPlanta)
        {
            //// celda de máquina
            TableCell tcMaquina = new TableCell { Text = _maquina.Nombre, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ToolTip = _maquina.Id.ToString() };
            
            //// celda de productos
            DropDownList drpProductos = new DropDownList { BorderStyle = BorderStyle.None, BorderWidth = new Unit(1), Width = new Unit(120), AutoPostBack = true };
            drpProductos.Items.Add("");
            drpProductos.SelectedIndexChanged += drpProductos_SelectedIndexChanged;
            foreach (proMaquinaProducto _producto in _productosPorMaquina.Where(pro => pro.IdMaquina == _maquina.Id).ToList())
            {
                drpProductos.Items.Add(new ListItem { Text = _productos.Where(pro => pro.Id == _producto.IdProducto).Select(pro => pro.CodigoProducto).First(), Value = _producto.IdProducto.ToString() });
            }
            TableCell tcProductos = new TableCell { BorderWidth = new Unit(1) };
            tcProductos.Controls.Add(drpProductos);

            //// celda cajas T1
            TextBox txtCajasT1 = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = true };
            txtCajasT1.Style.Add("text-align", "center");
            txtCajasT1.TextChanged += txtCajas_TextChanged;
            Label lblCajasT1 = new Label { Visible = false };
            TableCell tcCajasT1 = new TableCell { BorderWidth = new Unit(1) };
            tcCajasT1.Controls.Add(txtCajasT1);
            tcCajasT1.Controls.Add(lblCajasT1);

            //// celda cajas T2
            TextBox txtCajasT2 = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = true };
            txtCajasT2.Style.Add("text-align", "center");
            txtCajasT2.TextChanged += txtCajas_TextChanged;
            Label lblCajasT2 = new Label { Visible = false };
            TableCell tcCajasT2 = new TableCell { BorderWidth = new Unit(1) };
            tcCajasT2.Controls.Add(txtCajasT2);
            tcCajasT2.Controls.Add(lblCajasT2);

            //// celda cajas T3
            TextBox txtCajasT3 = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = true };
            txtCajasT3.Style.Add("text-align", "center");
            txtCajasT3.TextChanged += txtCajas_TextChanged;
            Label lblCajasT3 = new Label { Visible = false };
            TableCell tcCajasT3 = new TableCell { BorderWidth = new Unit(1) };
            tcCajasT3.Controls.Add(txtCajasT3);
            tcCajasT3.Controls.Add(lblCajasT3);

            //// celda cajas Funparm
            TextBox txtCajasFunparm = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = true };
            txtCajasFunparm.Style.Add("text-align", "center");
            txtCajasFunparm.TextChanged += txtCajas_TextChanged;
            Label lblCajasFunparm = new Label { Visible = false };
            TableCell tcCajasFunparm = new TableCell { BorderWidth = new Unit(1) };
            tcCajasFunparm.Controls.Add(txtCajasFunparm);
            tcCajasFunparm.Controls.Add(lblCajasFunparm);

            TableRow trMaquina = new TableRow { };
            trMaquina.Cells.AddRange(new TableCell[] { tcMaquina,
                                                       tcProductos,
                                                       tcCajasT1,
                                                       tcCajasT2,
                                                       tcCajasT3,
                                                       tcCajasFunparm,
                                                       new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }});
            //// agrega la linea a la tabla
            tblProduccion.Rows.Add(trMaquina);
        }

        TableRow trTotales = new TableRow { BackColor = Color.FromArgb(216, 216, 216) };
        trTotales.Cells.AddRange(new TableCell[] { new TableCell { Text = "TOTAL CAJAS", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 2 },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                   new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }});
        tblProduccion.Rows.Add(trTotales);

        for (int _turno = 1; _turno <= 4; _turno++)
        {
            for (int i = 1; i <= 15; i++)
            {
                TableCell[] celdas = new TableCell[13];
                //// celda de máquina
                LinkButton lnkMaquina = new LinkButton { ID = "Maquina_" + i + "_" + _turno, Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;", ForeColor = Color.Black };
                lnkMaquina.Font.Underline = false;
                lnkMaquina.Click += lnkMaquina_Click;
                TableCell tcMaquina = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
                tcMaquina.Controls.Add(lnkMaquina);
                celdas[0] = tcMaquina;

                //// celda de producto
                celdas[1] = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };

                //// celdas de peso
                for (int peso = 1; peso <= 10; peso++)
                {
                    TextBox txtPeso = new TextBox { ID = "txtPeso" + peso.ToString() + "_" + i.ToString() + "_" + _turno, Width = new Unit(50), BorderStyle = BorderStyle.None };
                    txtPeso.Style.Add("text-align", "center");
                    txtPeso.Attributes.Add("OnKeyPress", "txtPeso_KeyPress('" + txtPeso.ID + "')");
                    TableCell tcPeso = new TableCell { BorderWidth = new Unit(1) };
                    tcPeso.Controls.Add(txtPeso);
                    celdas[peso + 1] = tcPeso;
                }

                TextBox txtCajasTotal = new TextBox { ID = "txtCajasTotal_" + i.ToString() + "_" + _turno, Width = new Unit(50), BorderStyle = BorderStyle.None };
                txtCajasTotal.Style.Add("text-align", "center");
                TableCell tcCajasTotal = new TableCell { BorderWidth = new Unit(1) };
                tcCajasTotal.Controls.Add(txtCajasTotal);
                celdas[12] = tcCajasTotal;

                TableRow tr = new TableRow { };
                tr.Cells.AddRange(celdas);

                if (_turno == 1)
                    tblPesoPromTurno1.Rows.Add(tr);
                else if (_turno == 2)
                    tblPesoPromTurno2.Rows.Add(tr);
                else if (_turno == 3)
                    tblPesoPromTurno3.Rows.Add(tr);
                else if (_turno == 4)
                    tblPesoPromFunparm.Rows.Add(tr);
            }
        }
    }

    void drpProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex > 0)
        {
            ((DropDownList)sender).BackColor = Color.White;
        }
        else if (((TextBox)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[2].Controls[0]).Text != "" ||
            ((TextBox)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[3].Controls[0]).Text != "" ||
            ((TextBox)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[4].Controls[0]).Text != "" ||
            ((TextBox)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[5].Controls[0]).Text != "")
        {
            ((DropDownList)sender).BackColor = Color.OrangeRed;
        }

        ((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[2].Controls[0].Focus();
    }

    void txtCajas_TextChanged(object sender, EventArgs e)
    {
        if (((DropDownList)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[1].Controls[0]).SelectedIndex == 0)
            if (((TextBox)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[2].Controls[0]).Text != "" ||
                ((TextBox)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[3].Controls[0]).Text != "" ||
                ((TextBox)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Cells[4].Controls[0]).Text != "")
            {
                ((DropDownList)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[1].Controls[0]).BackColor = Color.OrangeRed;
            }
            else
                ((DropDownList)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[1].Controls[0]).BackColor = Color.White;

        CalcularTotales();

        int _indiceDeFila = ((Table)((TableRow)((TableCell)((Control)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((Control)sender).Parent).Parent);
        int _indiceDeColumna = ((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((Control)sender).Parent);
        if (_indiceDeColumna <= 4)
        {
            ((Table)((TableRow)((TableCell)((Control)sender).Parent).Parent).Parent).Rows[_indiceDeFila].Cells[_indiceDeColumna + 1].Focus();
        }
        else
        {
            if (_indiceDeFila < ((Table)((TableRow)((TableCell)((Control)sender).Parent).Parent).Parent).Rows.Count - 2)
            {
                ((Table)((TableRow)((TableCell)((Control)sender).Parent).Parent).Parent).Rows[_indiceDeFila + 1].Cells[2].Focus();
            }
            //else
            //    txtFecha.Focus();

        }
    }

    void lnkMaquina_Click(object sender, EventArgs e)
    {
        string _turno = ((LinkButton)sender).ID.Split('_').ElementAt(2);
        if (((LinkButton)sender).Text != "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
        {
            if (_turno == "1")
            {
                if (lstMaquinasTurno1.Items.FindByValue(((LinkButton)sender).ToolTip) == null)
                {
                    bool _agredado = false;
                    foreach (ListItem _maquina in lstMaquinasTurno1.Items)
                    {
                        if (Int32.Parse(((LinkButton)sender).ToolTip) < Int32.Parse(_maquina.Value))
                        {
                            lstMaquinasTurno1.Items.Insert(lstMaquinasTurno1.Items.IndexOf(_maquina), new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                            _agredado = true;
                            break;
                        }
                    }
                    if (!_agredado)
                        lstMaquinasTurno1.Items.Add(new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                }
                pnlMaquinasTurno1.ToolTip = ((LinkButton)sender).ID;
                modMaquinasTurno1.Show();
            }
            else if (_turno == "2")
            {
                if (lstMaquinasTurno2.Items.FindByValue(((LinkButton)sender).ToolTip) == null)
                {
                    bool _agredado = false;
                    foreach (ListItem _maquina in lstMaquinasTurno2.Items)
                    {
                        if (Int32.Parse(((LinkButton)sender).ToolTip) < Int32.Parse(_maquina.Value))
                        {
                            lstMaquinasTurno2.Items.Insert(lstMaquinasTurno2.Items.IndexOf(_maquina), new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                            _agredado = true;
                            break;
                        }
                    }
                    if (!_agredado)
                        lstMaquinasTurno2.Items.Add(new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                }
                pnlMaquinasTurno2.ToolTip = ((LinkButton)sender).ID;
                modMaquinasTurno2.Show();
            }
            else if (_turno == "3")
            {
                if (lstMaquinasTurno3.Items.FindByValue(((LinkButton)sender).ToolTip) == null)
                {
                    bool _agredado = false;
                    foreach (ListItem _maquina in lstMaquinasTurno3.Items)
                    {
                        if (Int32.Parse(((LinkButton)sender).ToolTip) < Int32.Parse(_maquina.Value))
                        {
                            lstMaquinasTurno3.Items.Insert(lstMaquinasTurno3.Items.IndexOf(_maquina), new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                            _agredado = true;
                            break;
                        }
                    }
                    if (!_agredado)
                        lstMaquinasTurno3.Items.Add(new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                }
                pnlMaquinasTurno3.ToolTip = ((LinkButton)sender).ID;
                modMaquinasTurno3.Show();
            }
            else if (_turno == "4")
            {
                if (lstMaquinasFunparm.Items.FindByValue(((LinkButton)sender).ToolTip) == null)
                {
                    bool _agredado = false;
                    foreach (ListItem _maquina in lstMaquinasFunparm.Items)
                    {
                        if (Int32.Parse(((LinkButton)sender).ToolTip) < Int32.Parse(_maquina.Value))
                        {
                            lstMaquinasFunparm.Items.Insert(lstMaquinasFunparm.Items.IndexOf(_maquina), new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                            _agredado = true;
                            break;
                        }
                    }
                    if (!_agredado)
                        lstMaquinasFunparm.Items.Add(new ListItem(((LinkButton)sender).Text, ((LinkButton)sender).ToolTip));
                }
                pnlMaquinasFunparm.ToolTip = ((LinkButton)sender).ID;
                modMaquinasFunparm.Show();
            }
        }

        if (_turno == "1")
        {
            pnlMaquinasTurno1.ToolTip = ((LinkButton)sender).ID;
            modMaquinasTurno1.Show();
        }
        else if (_turno == "2")
        {
            pnlMaquinasTurno2.ToolTip = ((LinkButton)sender).ID;
            modMaquinasTurno2.Show();
        }
        else if (_turno == "3")
        {
            pnlMaquinasTurno3.ToolTip = ((LinkButton)sender).ID;
            modMaquinasTurno3.Show();
        }
        else if (_turno == "4")
        {
            pnlMaquinasFunparm.ToolTip = ((LinkButton)sender).ID;
            modMaquinasFunparm.Show();
        }

        //((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[2].Controls[0].Focus();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProduccionPS.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
        {
            for (int _turno = 1; _turno <= 3; _turno++)
            {
                if (((TextBox)tblProduccion.Rows[i].Cells[_turno + 1].Controls[0]).Text != "" && ((TextBox)tblProduccion.Rows[i].Cells[_turno + 1].Controls[0]).Text != "0")
                {
                    proProduccion _produccion = new proProduccion();
                    if (((Label)tblProduccion.Rows[i].Cells[_turno + 1].Controls[1]).Text != "")
                    {
                        _produccion = MetodosProduccion.Buscar(Int32.Parse(((Label)tblProduccion.Rows[i].Cells[_turno + 1].Controls[1]).Text), conZupla);
                        _produccion.IdProducto = Int32.Parse(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedValue);
                        _produccion.CajasBulto = Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[_turno + 1].Controls[0]).Text);
                    }
                    else
                    {
                        _produccion = new proProduccion
                        {
                            IdPlanta = 1,
                            IdTurno = _turno == 1 ? 1 : _turno == 2 ? 3 : _turno == 3 ? 4 : 0,
                            IdMaquina = Int32.Parse(tblProduccion.Rows[i].Cells[0].ToolTip),
                            IdProducto = Int32.Parse(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                            Fecha = DateTime.Parse(txtFecha.Text),
                            RealPlan = true,
                            CajasBulto = Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[_turno + 1].Controls[0]).Text),
                            CiclosMin = MetodosMaquinaProducto.BuscarPorIdProducto(Int32.Parse(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                                                                                   conZupla)
                                                              .Where(maqP => maqP.IdMaquina == Int32.Parse(tblProduccion.Rows[i].Cells[0].ToolTip) && maqP.VelocidadTrabajo.HasValue)
                                                              .Select(maqP => maqP.VelocidadTrabajo.Value).FirstOrDefault()
                        };
                    }
                    _produccion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

                    if (_produccion.Id == 0)
                    {
                        try
                        {
                            if (MetodosProduccion.Insertar(_produccion, conZupla))
                            {
                                int _idProduccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, conZupla).Id;
                                if (_produccion.IdTurno == 1)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno1.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            ////// proPesoPromedio
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _idProduccion,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _idProduccion,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro ingresado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                                if (_produccion.IdTurno == 3)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno2.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _idProduccion,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _idProduccion,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro ingresado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                                if (_produccion.IdTurno == 4)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno3.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _idProduccion,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _idProduccion,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro ingresado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                            }
                            else
                            {
                                lblInfo.Text = "Felló el registro de la producción. Revise los datos y vuelva a intentar";
                                lblInfo.ForeColor = Color.Red;
                            }
                        }
                        catch (Exception ex)
                        {
                            lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                            lblInfo.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        try
                        {
                            if (MetodosProduccion.Actualizar(_produccion, conZupla))
                            {
                                MetodosPesoPromedio.BorrarPorProduccion(_produccion.Id, conZupla);
                                MetodosPesoProm.BorrarPorProduccion(_produccion.Id, conZupla);
                                if (_produccion.IdTurno == 1)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno1.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _produccion.Id,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _produccion.Id,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro actualizado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                                if (_produccion.IdTurno == 3)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno2.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _produccion.Id,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _produccion.Id,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro actualizado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                                if (_produccion.IdTurno == 4)
                                {
                                    for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno3.Rows.Count; _lineaPesoProm++)
                                    {
                                        if (((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
                                        {
                                            //for (int _pesaje = 1; _pesaje <= 10; _pesaje++)
                                            //{
                                            //    if (((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text != "")
                                            //    {
                                            //        proPesoPromedio _pesoPromedio = new proPesoPromedio
                                            //        {
                                            //            IdProduccion = _produccion.Id,
                                            //            Pesaje = _pesaje,
                                            //            Peso = decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[_pesaje + 1].Controls[0]).Text)
                                            //        };
                                            //        MetodosPesoPromedio.Insertar(_pesoPromedio, conZupla);
                                            //    }
                                            //}

                                            //// proPesoProm
                                            decimal _pesaje1 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                            decimal _pesaje2 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                            decimal _pesaje3 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                            decimal _pesaje4 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                            decimal _pesaje5 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                            decimal _pesaje6 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                            decimal _pesaje7 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                            decimal _pesaje8 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                            decimal _pesaje9 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                            decimal _pesaje10 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                            proPesoProm _pesoProm = new proPesoProm
                                            {
                                                IdProduccion = _produccion.Id,
                                                Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                                Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                                Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                                Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                                Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                                Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                                Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                                Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                                Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                                Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                                Funparm = false
                                            };
                                            MetodosPesoProm.Insertar(_pesoProm, conZupla);
                                        }
                                    }

                                    lblInfo.Text = "Registro actualizado con éxito";
                                    lblInfo.ForeColor = Color.Green;
                                }
                            }
                            else
                            {
                                lblInfo.Text = "Felló el registro de la producción. Revise los datos y vuelva a intentar";
                                lblInfo.ForeColor = Color.Red;
                            }
                        }
                        catch (Exception ex)
                        {
                            lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                            lblInfo.ForeColor = Color.Red;
                        }
                    }
                }
            }

            if (((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text != "")
            {
                proProduccionFunparm _produccionFunparm = new proProduccionFunparm();
                if (((Label)tblProduccion.Rows[i].Cells[5].Controls[1]).Text != "")
                {
                    _produccionFunparm = MetodosProduccionFunparm.Buscar(Int32.Parse(((Label)tblProduccion.Rows[i].Cells[5].Controls[1]).Text), conZupla);
                    _produccionFunparm.IdMaquina = MetodosMaquina.BuscarPorNombre(tblProduccion.Rows[i].Cells[0].Text, conZupla).Id;
                    _produccionFunparm.CajasProducidas = Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text);
                    _produccionFunparm.IdProducto = Int32.Parse(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedValue);
                    _produccionFunparm.IdPlanta = 1;
                }
                else
                {
                    _produccionFunparm = new proProduccionFunparm
                    {
                        IdMaquina = MetodosMaquina.BuscarPorNombre(tblProduccion.Rows[i].Cells[0].Text, conZupla).Id,
                        Fecha = DateTime.Parse(txtFecha.Text),
                        CajasProducidas = Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text),
                        IdProducto = Int32.Parse(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                        IdPlanta = 1
                    };
                }

                if (_produccionFunparm.Id == 0)
                {
                    if (MetodosProduccionFunparm.Insertar(_produccionFunparm, conZupla))
                    {
                        for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromTurno3.Rows.Count; _lineaPesoProm++)
                        {
                            if (((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccionFunparm.IdMaquina.ToString())
                            {
                                //// proPesoProm
                                decimal _pesaje1 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                decimal _pesaje2 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                decimal _pesaje3 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                decimal _pesaje4 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                decimal _pesaje5 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                decimal _pesaje6 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                decimal _pesaje7 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                decimal _pesaje8 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                decimal _pesaje9 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                decimal _pesaje10 = ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                proPesoProm _pesoProm = new proPesoProm
                                {
                                    IdProduccion = _produccionFunparm.Id,
                                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                    Funparm = true
                                };
                                MetodosPesoProm.Insertar(_pesoProm, conZupla);
                            }
                        }

                        lblInfo.Text = "Registro ingresado con éxito";
                        lblInfo.ForeColor = Color.Green;
                    }
                }
                else
                {
                    if (MetodosProduccionFunparm.Actualizar(_produccionFunparm, conZupla))
                    {
                        MetodosPesoProm.BorrarPorProduccionFunparm(_produccionFunparm.Id, conZupla);

                        for (int _lineaPesoProm = 3; _lineaPesoProm < tblPesoPromFunparm.Rows.Count; _lineaPesoProm++)
                        {
                            if (((LinkButton)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccionFunparm.IdMaquina.ToString())
                            {
                                //// proPesoProm
                                decimal _pesaje1 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[2].Controls[0]).Text) : 0;
                                decimal _pesaje2 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[3].Controls[0]).Text) : 0;
                                decimal _pesaje3 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[4].Controls[0]).Text) : 0;
                                decimal _pesaje4 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[5].Controls[0]).Text) : 0;
                                decimal _pesaje5 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[6].Controls[0]).Text) : 0;
                                decimal _pesaje6 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[7].Controls[0]).Text) : 0;
                                decimal _pesaje7 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[8].Controls[0]).Text) : 0;
                                decimal _pesaje8 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[9].Controls[0]).Text) : 0;
                                decimal _pesaje9 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[10].Controls[0]).Text) : 0;
                                decimal _pesaje10 = ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblPesoPromFunparm.Rows[_lineaPesoProm].Cells[11].Controls[0]).Text) : 0;

                                proPesoProm _pesoProm = new proPesoProm
                                {
                                    IdProduccion = _produccionFunparm.Id,
                                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                                    Funparm = true
                                };
                                MetodosPesoProm.Insertar(_pesoProm, conZupla);
                            }
                        }

                        lblInfo.Text = "Registro actualizado con éxito";
                        lblInfo.ForeColor = Color.Green;
                    }
                }
            }
        }

        FiltrarListasDeMaquinasConMaquinasSeleccionadas();
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 1, conZupla);
        List<proProduccionFunparm> _produccionesFunparm = MetodosProduccionFunparm.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 1, conZupla);
        List<int> _IdsMaquinasConProduccion = _producciones.OrderBy(pro => pro.IdMaquina).Select(pro => pro.IdMaquina).Distinct().ToList();
        List<int> _IdsMaquinasConProduccionFunparm = _produccionesFunparm.Select(pro => pro.IdMaquina).Distinct().ToList();
        CargarProduccion(_producciones, _maquinasEnPlanta);
        CargarPesosPromedios(_producciones, _produccionesFunparm, _maquinasEnPlanta, _IdsMaquinasConProduccion, _IdsMaquinasConProduccionFunparm);
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        DateTime _fecha;
        if (!DateTime.TryParse(txtFecha.Text, out _fecha))
            return;

        LimpiarControles();

        
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 1, conZupla);
        List<proProduccionFunparm> _produccionesFunparm = MetodosProduccionFunparm.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 1, conZupla);
        List<int> _IdsMaquinasConProduccion = _producciones.OrderBy(pro => pro.IdMaquina).Select(pro => pro.IdMaquina).Distinct().ToList();
        List<int> _IdsMaquinasConProduccionFunparm = _produccionesFunparm.Select(pro => pro.IdMaquina).Distinct().ToList();
        CargarProduccion(_producciones, _maquinasEnPlanta);
        CargarPesosPromedios(_producciones, _produccionesFunparm, _maquinasEnPlanta, _IdsMaquinasConProduccion, _IdsMaquinasConProduccionFunparm);

        CargarListasDeMaquinas();
        FiltrarListasDeMaquinasConMaquinasSeleccionadas();
        CalcularTotales();
    }

    protected void lstMaquinasTurno1_SelectedIndexChanged(object sender, EventArgs e)
    {
        SeleccionarMaquina(tblPesoPromTurno1, pnlMaquinasTurno1, lstMaquinasTurno1);
    }

    protected void lstMaquinasTurno2_SelectedIndexChanged(object sender, EventArgs e)
    {
        SeleccionarMaquina(tblPesoPromTurno2, pnlMaquinasTurno2, lstMaquinasTurno2);
    }

    protected void lstMaquinasTurno3_SelectedIndexChanged(object sender, EventArgs e)
    {
        SeleccionarMaquina(tblPesoPromTurno3, pnlMaquinasTurno3, lstMaquinasTurno3);
    }

    protected void lstMaquinasFunparm_SelectedIndexChanged(object sender, EventArgs e)
    {
        SeleccionarMaquina(tblPesoPromFunparm, pnlMaquinasFunparm, lstMaquinasFunparm);
    }

    private void SeleccionarMaquina(Table pTbl, Panel pPnl, ListBox pLst)
    {
        ((LinkButton)pTbl.FindControl(pPnl.ToolTip)).Text = pLst.SelectedItem.Text;
        ((LinkButton)pTbl.FindControl(pPnl.ToolTip)).ToolTip = pLst.SelectedItem.Value;

        for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
        {
            if (tblProduccion.Rows[i].Cells[0].Text == pLst.SelectedItem.Text)
            {
                ((TableRow)((TableCell)((LinkButton)pTbl.FindControl(pPnl.ToolTip)).Parent).Parent).Cells[1].Text = ((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedItem.Text;
            }
        }

        pLst.Items.Remove(pLst.SelectedItem);

        ((TableRow)((TableCell)((LinkButton)pTbl.FindControl(pPnl.ToolTip)).Parent).Parent).Cells[2].Controls[0].Focus();
    }

    private void CalcularTotales()
    {
        int _totalT1 = 0;
        int _totalT2 = 0;
        int _totalT3 = 0;
        int _totalFunparm = 0;
        int _totalMaquina = 0;
        for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
        {
            _totalT1 += (((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text) : 0);
            _totalT2 += (((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text) : 0);
            _totalT3 += (((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text) : 0);
            _totalFunparm += (((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text) : 0);
            _totalMaquina = (((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text) : 0) +
                            (((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text) : 0) +
                            (((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text) : 0) +
                            (((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text != "" ? Int32.Parse(((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text) : 0);

            tblProduccion.Rows[i].Cells[6].Text = _totalMaquina > 0 ?
                                                  _totalMaquina.ToString() :
                                                  "";
        }
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[1].Text = _totalT1.ToString();
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[2].Text = _totalT2.ToString();
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[3].Text = _totalT3.ToString();
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[4].Text = _totalFunparm.ToString();
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[5].Text = (_totalT1 + _totalT2 + _totalT3 + _totalFunparm).ToString();
    }

    private void CalcularTotalesPesoProm()
    {
        
    }

    private void CargarListasDeMaquinas()
    {
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        lstMaquinasTurno1.DataSource = _maquinasEnPlanta;
        lstMaquinasTurno1.DataTextField = "Nombre";
        lstMaquinasTurno1.DataValueField = "Id";
        lstMaquinasTurno1.DataBind();

        lstMaquinasTurno2.DataSource = _maquinasEnPlanta;
        lstMaquinasTurno2.DataTextField = "Nombre";
        lstMaquinasTurno2.DataValueField = "Id";
        lstMaquinasTurno2.DataBind();

        lstMaquinasTurno3.DataSource = _maquinasEnPlanta;
        lstMaquinasTurno3.DataTextField = "Nombre";
        lstMaquinasTurno3.DataValueField = "Id";
        lstMaquinasTurno3.DataBind();

        lstMaquinasFunparm.DataSource = _maquinasEnPlanta;
        lstMaquinasFunparm.DataTextField = "Nombre";
        lstMaquinasFunparm.DataValueField = "Id";
        lstMaquinasFunparm.DataBind();
    }

    private void FiltrarListasDeMaquinasConMaquinasSeleccionadas()
    {
        //// quita las máquinas que no se les registró produccioón 
        for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
        {
            if (((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text == "")
            {
                if (lstMaquinasTurno1.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip) != null)
                    lstMaquinasTurno1.Items.RemoveAt(lstMaquinasTurno1.Items.IndexOf(lstMaquinasTurno1.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip)));
            }
            if (((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text == "")
            {
                if (lstMaquinasTurno2.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip) != null)
                    lstMaquinasTurno2.Items.RemoveAt(lstMaquinasTurno2.Items.IndexOf(lstMaquinasTurno2.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip)));
            }
            if (((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text == "")
            {
                if (lstMaquinasTurno3.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip) != null)
                    lstMaquinasTurno3.Items.RemoveAt(lstMaquinasTurno3.Items.IndexOf(lstMaquinasTurno3.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip)));
            }
            if (((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text == "")
            {
                if (lstMaquinasFunparm.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip) != null)
                    lstMaquinasFunparm.Items.RemoveAt(lstMaquinasFunparm.Items.IndexOf(lstMaquinasFunparm.Items.FindByValue(tblProduccion.Rows[i].Cells[0].ToolTip)));
            }
        }
    }

    private void CargarProduccion(List<proProduccion> pProducciones, List<proMaquina> pMaquinasEnPlanta)
    {
        foreach (proProduccion _produccion in pProducciones)
        {
            CargarListasDeMaquinas();

            foreach (TableRow _fila in tblProduccion.Rows)
            {
                if (_fila.Cells[0].Text == pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).First())
                {
                    ((DropDownList)_fila.Cells[1].Controls[0]).SelectedIndex = ((DropDownList)_fila.Cells[1].Controls[0]).Items.IndexOf(((DropDownList)_fila.Cells[1].Controls[0]).Items.FindByValue(_produccion.IdProducto.ToString()));
                    if (_produccion.IdTurno == 1)
                    {
                        ((TextBox)_fila.Cells[2].Controls[0]).Text = _produccion.CajasBulto.ToString();
                        ((Label)_fila.Cells[2].Controls[1]).Text = _produccion.Id.ToString();
                    }
                    else if (_produccion.IdTurno == 3)
                    {
                        ((TextBox)_fila.Cells[3].Controls[0]).Text = _produccion.CajasBulto.ToString();
                        ((Label)_fila.Cells[3].Controls[1]).Text = _produccion.Id.ToString();
                    }
                    else if (_produccion.IdTurno == 4)
                    {
                        ((TextBox)_fila.Cells[4].Controls[0]).Text = _produccion.CajasBulto.ToString();
                        ((Label)_fila.Cells[4].Controls[1]).Text = _produccion.Id.ToString();
                    }
                }
            }
        }

        List<proProduccionFunparm> _produccionesFunparm = MetodosProduccionFunparm.BuscarPorFecha(DateTime.Parse(txtFecha.Text), conZupla);
        foreach (proProduccionFunparm _produccionFunparm in _produccionesFunparm)
        {
            for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
            {
                if (tblProduccion.Rows[i].Cells[0].ToolTip == _produccionFunparm.IdMaquina.ToString())
                {
                    ((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).Items.IndexOf(((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).Items.FindByValue(_produccionFunparm.IdProducto.ToString()));

                    ((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text = _produccionFunparm.CajasProducidas.ToString();
                    ((Label)tblProduccion.Rows[i].Cells[5].Controls[1]).Text = _produccionFunparm.Id.ToString();
                }
            }
        }
    }

    private void CargarPesosPromedios(List<proProduccion> pProducciones, List<proProduccionFunparm> pProduccionesFunparm, List<proMaquina> pMaquinasEnPlanta, List<int> pIdsMaquinasConProduccion,
                                      List<int> pIdsMaquinasConProduccionFunparm)
    {
        int _lineaPesoPromTurno1 = 3;
        int _lineaPesoPromTurno2 = 3;
        int _lineaPesoPromTurno3 = 3;
        int _lineaPesoPromFunparm = 3;
        for (int i = 0; i < pIdsMaquinasConProduccion.Count; i++)
        {
            List<proProduccion> _produccionTurno1 = pProducciones.Where(pro => pro.IdTurno == 1 && pro.IdMaquina == pIdsMaquinasConProduccion[i]).ToList();
            foreach (proProduccion _produccion in _produccionTurno1)
            {
                List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccion(_produccion.Id, conZupla);
                #region para eliminar
                if (_pesoPromedio.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    if (lstMaquinasTurno1.Items.FindByValue(_produccion.IdMaquina.ToString()) != null)
                        lstMaquinasTurno1.Items.RemoveAt(lstMaquinasTurno1.Items.IndexOf(lstMaquinasTurno1.Items.FindByValue(_produccion.IdMaquina.ToString())));
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                for (int pesaje = 0; pesaje < _pesoPromedio.Count; pesaje++)
                {
                    ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[pesaje + 2].Controls[0]).Text = _pesoPromedio[pesaje].Peso.ToString();
                }
                if (_pesoPromedio.Count > 0)
                    _lineaPesoPromTurno1++;
                #endregion
                if (_pesoProm.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    if (lstMaquinasTurno1.Items.FindByValue(_produccion.IdMaquina.ToString()) != null)
                        lstMaquinasTurno1.Items.RemoveAt(lstMaquinasTurno1.Items.IndexOf(lstMaquinasTurno1.Items.FindByValue(_produccion.IdMaquina.ToString())));
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                foreach (proPesoProm _peso in _pesoProm)
                {
                    if (_peso.Pesaje1.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[2].Controls[0]).Text = _peso.Pesaje1.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[2].Controls[0]).Text = "";
                    if (_peso.Pesaje2.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[3].Controls[0]).Text = _peso.Pesaje2.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[3].Controls[0]).Text = "";
                    if (_peso.Pesaje3.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[4].Controls[0]).Text = _peso.Pesaje3.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[4].Controls[0]).Text = "";
                    if (_peso.Pesaje4.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[5].Controls[0]).Text = _peso.Pesaje4.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[5].Controls[0]).Text = "";
                    if (_peso.Pesaje5.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[6].Controls[0]).Text = _peso.Pesaje5.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[6].Controls[0]).Text = "";
                    if (_peso.Pesaje6.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[7].Controls[0]).Text = _peso.Pesaje6.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[7].Controls[0]).Text = "";
                    if (_peso.Pesaje7.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[8].Controls[0]).Text = _peso.Pesaje7.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[8].Controls[0]).Text = "";
                    if (_peso.Pesaje8.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[9].Controls[0]).Text = _peso.Pesaje8.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[9].Controls[0]).Text = "";
                    if (_peso.Pesaje9.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[10].Controls[0]).Text = _peso.Pesaje9.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[10].Controls[0]).Text = "";
                    if (_peso.Pesaje10.HasValue) ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[11].Controls[0]).Text = _peso.Pesaje10.Value.ToString(); else ((TextBox)tblPesoPromTurno1.Rows[_lineaPesoPromTurno1].Cells[11].Controls[0]).Text = "";
                }
                if (_pesoProm.Count > 0)
                    _lineaPesoPromTurno1++;
            }

            List<proProduccion> _produccionTurno2 = pProducciones.Where(pro => pro.IdTurno == 3 && pro.IdMaquina == pIdsMaquinasConProduccion[i]).ToList();
            foreach (proProduccion _produccion in _produccionTurno2)
            {
                List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccion(_produccion.Id, conZupla);
                #region para eliminar
                if (_pesoPromedio.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                for (int pesaje = 0; pesaje < _pesoPromedio.Count; pesaje++)
                {
                    ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[pesaje + 2].Controls[0]).Text = _pesoPromedio[pesaje].Peso.ToString();
                }
                if (_pesoPromedio.Count > 0)
                    _lineaPesoPromTurno2++;
                #endregion
                if (_pesoProm.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    if (lstMaquinasTurno2.Items.FindByValue(_produccion.IdMaquina.ToString()) != null)
                        lstMaquinasTurno2.Items.RemoveAt(lstMaquinasTurno2.Items.IndexOf(lstMaquinasTurno2.Items.FindByValue(_produccion.IdMaquina.ToString())));
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                foreach (proPesoProm _peso in _pesoProm)
                {
                    if (_peso.Pesaje1.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[2].Controls[0]).Text = _peso.Pesaje1.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[2].Controls[0]).Text = "";
                    if (_peso.Pesaje2.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[3].Controls[0]).Text = _peso.Pesaje2.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[3].Controls[0]).Text = "";
                    if (_peso.Pesaje3.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[4].Controls[0]).Text = _peso.Pesaje3.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[4].Controls[0]).Text = "";
                    if (_peso.Pesaje4.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[5].Controls[0]).Text = _peso.Pesaje4.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[5].Controls[0]).Text = "";
                    if (_peso.Pesaje5.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[6].Controls[0]).Text = _peso.Pesaje5.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[6].Controls[0]).Text = "";
                    if (_peso.Pesaje6.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[7].Controls[0]).Text = _peso.Pesaje6.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[7].Controls[0]).Text = "";
                    if (_peso.Pesaje7.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[8].Controls[0]).Text = _peso.Pesaje7.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[8].Controls[0]).Text = "";
                    if (_peso.Pesaje8.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[9].Controls[0]).Text = _peso.Pesaje8.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[9].Controls[0]).Text = "";
                    if (_peso.Pesaje9.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[10].Controls[0]).Text = _peso.Pesaje9.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[10].Controls[0]).Text = "";
                    if (_peso.Pesaje10.HasValue) ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[11].Controls[0]).Text = _peso.Pesaje10.Value.ToString(); else ((TextBox)tblPesoPromTurno2.Rows[_lineaPesoPromTurno2].Cells[11].Controls[0]).Text = "";
                }
                if (_pesoProm.Count > 0)
                    _lineaPesoPromTurno2++;
            }

            List<proProduccion> _produccionTurno3 = pProducciones.Where(pro => pro.IdTurno == 4 && pro.IdMaquina == pIdsMaquinasConProduccion[i]).ToList();
            foreach (proProduccion _produccion in _produccionTurno3)
            {
                List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccion(_produccion.Id, conZupla);
                #region para eliminar
                if (_pesoPromedio.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                for (int pesaje = 0; pesaje < _pesoPromedio.Count; pesaje++)
                {
                    ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[pesaje + 2].Controls[0]).Text = _pesoPromedio[pesaje].Peso.ToString();
                }
                if (_pesoPromedio.Count > 0)
                    _lineaPesoPromTurno3++;
                #endregion
                if (_pesoProm.Count > 0)
                {
                    ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    if (lstMaquinasTurno3.Items.FindByValue(_produccion.IdMaquina.ToString()) != null)
                        lstMaquinasTurno3.Items.RemoveAt(lstMaquinasTurno3.Items.IndexOf(lstMaquinasTurno3.Items.FindByValue(_produccion.IdMaquina.ToString())));
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                foreach (proPesoProm _peso in _pesoProm)
                {
                    if (_peso.Pesaje1.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[2].Controls[0]).Text = _peso.Pesaje1.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[2].Controls[0]).Text = "";
                    if (_peso.Pesaje2.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[3].Controls[0]).Text = _peso.Pesaje2.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[3].Controls[0]).Text = "";
                    if (_peso.Pesaje3.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[4].Controls[0]).Text = _peso.Pesaje3.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[4].Controls[0]).Text = "";
                    if (_peso.Pesaje4.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[5].Controls[0]).Text = _peso.Pesaje4.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[5].Controls[0]).Text = "";
                    if (_peso.Pesaje5.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[6].Controls[0]).Text = _peso.Pesaje5.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[6].Controls[0]).Text = "";
                    if (_peso.Pesaje6.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[7].Controls[0]).Text = _peso.Pesaje6.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[7].Controls[0]).Text = "";
                    if (_peso.Pesaje7.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[8].Controls[0]).Text = _peso.Pesaje7.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[8].Controls[0]).Text = "";
                    if (_peso.Pesaje8.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[9].Controls[0]).Text = _peso.Pesaje8.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[9].Controls[0]).Text = "";
                    if (_peso.Pesaje9.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[10].Controls[0]).Text = _peso.Pesaje9.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[10].Controls[0]).Text = "";
                    if (_peso.Pesaje10.HasValue) ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[11].Controls[0]).Text = _peso.Pesaje10.Value.ToString(); else ((TextBox)tblPesoPromTurno3.Rows[_lineaPesoPromTurno3].Cells[11].Controls[0]).Text = "";
                }
                if (_pesoProm.Count > 0)
                    _lineaPesoPromTurno3++;
            }
        }

        for (int i = 0; i < pIdsMaquinasConProduccionFunparm.Count; i++)
        {
            List<proProduccionFunparm> _produccionFunparm = pProduccionesFunparm.Where(pro => pro.IdMaquina == pIdsMaquinasConProduccionFunparm[i]).ToList();
            foreach (proProduccionFunparm _produccion in _produccionFunparm)
            {
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccionFunparm(_produccion.Id, conZupla);
                if (_pesoProm.Count > 0)
                {
                    ((LinkButton)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[0].Controls[0]).Text = pMaquinasEnPlanta.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single();
                    ((LinkButton)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[0].Controls[0]).ToolTip = _produccion.IdMaquina.ToString();
                    if (lstMaquinasFunparm.Items.FindByValue(_produccion.IdMaquina.ToString()) != null)
                        lstMaquinasFunparm.Items.RemoveAt(lstMaquinasFunparm.Items.IndexOf(lstMaquinasFunparm.Items.FindByValue(_produccion.IdMaquina.ToString())));
                    for (int j = 2; j < tblProduccion.Rows.Count - 1; j++)
                    {
                        //// verifica si coincide la máquina para tomar el produccto asociado a ella
                        if (tblProduccion.Rows[j].Cells[0].Text == ((LinkButton)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[0].Controls[0]).Text)
                        {
                            tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[1].Text = ((DropDownList)tblProduccion.Rows[j].Cells[1].Controls[0]).SelectedItem.Text;
                            break;
                        }
                    }
                }
                foreach (proPesoProm _peso in _pesoProm)
                {
                    if (_peso.Pesaje1.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[2].Controls[0]).Text = _peso.Pesaje1.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[2].Controls[0]).Text = "";
                    if (_peso.Pesaje2.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[3].Controls[0]).Text = _peso.Pesaje2.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[3].Controls[0]).Text = "";
                    if (_peso.Pesaje3.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[4].Controls[0]).Text = _peso.Pesaje3.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[4].Controls[0]).Text = "";
                    if (_peso.Pesaje4.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[5].Controls[0]).Text = _peso.Pesaje4.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[5].Controls[0]).Text = "";
                    if (_peso.Pesaje5.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[6].Controls[0]).Text = _peso.Pesaje5.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[6].Controls[0]).Text = "";
                    if (_peso.Pesaje6.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[7].Controls[0]).Text = _peso.Pesaje6.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[7].Controls[0]).Text = "";
                    if (_peso.Pesaje7.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[8].Controls[0]).Text = _peso.Pesaje7.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[8].Controls[0]).Text = "";
                    if (_peso.Pesaje8.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[9].Controls[0]).Text = _peso.Pesaje8.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[9].Controls[0]).Text = "";
                    if (_peso.Pesaje9.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[10].Controls[0]).Text = _peso.Pesaje9.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[10].Controls[0]).Text = "";
                    if (_peso.Pesaje10.HasValue) ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[11].Controls[0]).Text = _peso.Pesaje10.Value.ToString(); else ((TextBox)tblPesoPromFunparm.Rows[_lineaPesoPromFunparm].Cells[11].Controls[0]).Text = "";
                }
                if (_pesoProm.Count > 0)
                    _lineaPesoPromFunparm++;
            }
        }
    }

    private void LimpiarControles()
    {
        for (int i = 2; i < tblProduccion.Rows.Count - 1; i++)
        {
            ((DropDownList)tblProduccion.Rows[i].Cells[1].Controls[0]).SelectedIndex = 0;
            ((TextBox)tblProduccion.Rows[i].Cells[2].Controls[0]).Text = "";
            ((Label)tblProduccion.Rows[i].Cells[2].Controls[1]).Text = "";
            ((TextBox)tblProduccion.Rows[i].Cells[3].Controls[0]).Text = "";
            ((Label)tblProduccion.Rows[i].Cells[3].Controls[1]).Text = "";
            ((TextBox)tblProduccion.Rows[i].Cells[4].Controls[0]).Text = "";
            ((Label)tblProduccion.Rows[i].Cells[4].Controls[1]).Text = "";
            ((TextBox)tblProduccion.Rows[i].Cells[5].Controls[0]).Text = "";
            ((Label)tblProduccion.Rows[i].Cells[5].Controls[1]).Text = "";
            tblProduccion.Rows[i].Cells[6].Text = "";
        }
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[1].Text = "";
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[2].Text = "";
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[3].Text = "";
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[4].Text = "";
        tblProduccion.Rows[tblProduccion.Rows.Count - 1].Cells[5].Text = "";

        for (int i = 3; i < tblPesoPromTurno1.Rows.Count; i++)
        {
            ((LinkButton)tblPesoPromTurno1.Rows[i].Cells[0].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            ((LinkButton)tblPesoPromTurno1.Rows[i].Cells[0].Controls[0]).ToolTip = "";
            tblPesoPromTurno1.Rows[i].Cells[1].Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[2].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[3].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[4].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[5].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[6].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[7].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[8].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[9].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[10].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[11].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno1.Rows[i].Cells[12].Controls[0]).Text = "";

            ((LinkButton)tblPesoPromTurno2.Rows[i].Cells[0].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            ((LinkButton)tblPesoPromTurno2.Rows[i].Cells[0].Controls[0]).ToolTip = "";
            tblPesoPromTurno2.Rows[i].Cells[1].Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[2].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[3].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[4].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[5].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[6].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[7].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[8].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[9].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[10].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[11].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno2.Rows[i].Cells[12].Controls[0]).Text = "";

            ((LinkButton)tblPesoPromTurno3.Rows[i].Cells[0].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            ((LinkButton)tblPesoPromTurno3.Rows[i].Cells[0].Controls[0]).ToolTip = "";
            tblPesoPromTurno3.Rows[i].Cells[1].Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[2].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[3].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[4].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[5].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[6].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[7].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[8].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[9].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[10].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[11].Controls[0]).Text = "";
            ((TextBox)tblPesoPromTurno3.Rows[i].Cells[12].Controls[0]).Text = "";

            ((LinkButton)tblPesoPromFunparm.Rows[i].Cells[0].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
            ((LinkButton)tblPesoPromFunparm.Rows[i].Cells[0].Controls[0]).ToolTip = "";
            tblPesoPromFunparm.Rows[i].Cells[1].Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[2].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[3].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[4].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[5].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[6].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[7].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[8].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[9].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[10].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[11].Controls[0]).Text = "";
            ((TextBox)tblPesoPromFunparm.Rows[i].Cells[12].Controls[0]).Text = "";
        }
    }
}