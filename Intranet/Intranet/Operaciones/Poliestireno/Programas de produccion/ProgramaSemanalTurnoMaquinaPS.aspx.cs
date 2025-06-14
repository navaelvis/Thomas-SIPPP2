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
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Programas_de_produccion_ProgramaSemanalTurnoMaquinaPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa semanal de producción de PS" });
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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!IsPostBack)
        {
            txtDesde.Text = DateTime.Now.AddDays(-(int)DateTime.Today.DayOfWeek + 1).ToShortDateString();
            txtHasta.Text = DateTime.Parse(txtDesde.Text).AddDays(4).ToShortDateString();
            txtDesdeTurno2.Text = DateTime.Now.AddDays(-(int)DateTime.Today.DayOfWeek + 1).ToShortDateString();
            txtHastaTurno2.Text = DateTime.Parse(txtDesdeTurno2.Text).AddDays(4).ToShortDateString();

            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            DataTable dtOperadores = new DataTable();
            DataTable dtEmpacadores = new DataTable();
            dtOperadores.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("nombre") });
            dtEmpacadores.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("nombre") });
            foreach (DataRow _trabajador in dtTrabajadores.Rows)
            {
                if (_trabajador["idRol"].ToString() == "2" && _trabajador["idPlanta"].ToString() == "1")
                {
                    dtOperadores.Rows.Add(_trabajador["id"].ToString(), _trabajador["nombre"].ToString());
                }
                else if (_trabajador["idRol"].ToString() == "1" && _trabajador["idPlanta"].ToString() == "1")
                {
                    dtEmpacadores.Rows.Add(_trabajador["id"].ToString(), _trabajador["nombre"].ToString());
                }
            }
            lstOperadoresTurno1.DataSource = dtOperadores;
            lstOperadoresTurno1.DataBind();
            lstOperadoresTurno2.DataSource = dtOperadores;
            lstOperadoresTurno2.DataBind();

            lstEmpacadoresTurno1.DataSource = dtEmpacadores;
            lstEmpacadoresTurno1.DataBind();
            lstEmpacadoresTurno2.DataSource = dtEmpacadores;
            lstEmpacadoresTurno2.DataBind();
        }

        CargarPlantillaSemana(tblTurno1, "T1");
        CargarPlantillaSemana(tblTurno2, "T2");
        if (!IsPostBack)
        {
            CargarProgramaSemana(tblTurno1, "T1");
            CargarProgramaSemana(tblTurno2, "T2");
        }

        lblInfo.Text = "";
    }

    protected void txtDesde_TextChanged(object sender, EventArgs e)
    {
        txtHasta.Text = DateTime.Parse(txtDesde.Text).AddDays(4).ToShortDateString();
        txtDesdeTurno2.Text = txtDesde.Text;
        txtHastaTurno2.Text = DateTime.Parse(txtDesdeTurno2.Text).AddDays(4).ToShortDateString();

        CargarProgramaSemana(tblTurno1, "T1");
        CargarProgramaSemana(tblTurno2, "T2");
    }

    protected void txtHasta_TextChanged(object sender, EventArgs e)
    {
        txtDesde.Text = DateTime.Parse(txtHasta.Text).AddDays(-4).ToShortDateString();
        txtHastaTurno2.Text = txtHasta.Text;
        txtDesdeTurno2.Text = DateTime.Parse(txtHastaTurno2.Text).AddDays(-4).ToShortDateString();

        CargarProgramaSemana(tblTurno1, "T1");
        CargarProgramaSemana(tblTurno2, "T2");
    }

    protected void txtDesdeTurno2_TextChanged(object sender, EventArgs e)
    {
        txtHastaTurno2.Text = DateTime.Parse(txtDesdeTurno2.Text).AddDays(4).ToShortDateString();
        txtDesde.Text = txtDesdeTurno2.Text;
        txtHasta.Text = DateTime.Parse(txtDesde.Text).AddDays(4).ToShortDateString();

        CargarProgramaSemana(tblTurno1, "T1");
        CargarProgramaSemana(tblTurno2, "T2");
    }

    protected void txtHastaTurno2_TextChanged(object sender, EventArgs e)
    {
        txtDesdeTurno2.Text = DateTime.Parse(txtHastaTurno2.Text).AddDays(-4).ToShortDateString();
        txtHasta.Text = txtHastaTurno2.Text;
        txtDesde.Text = DateTime.Parse(txtHasta.Text).AddDays(-4).ToShortDateString();

        CargarProgramaSemana(tblTurno1, "T1");
        CargarProgramaSemana(tblTurno2, "T2");
    }

    private void CargarPlantillaSemana(Table pTbl, string pTurno)
    {
        int _idTurno = 0;
        if (pTurno == "T1")
        {
            _idTurno = 1;
        }
        else if (pTurno == "T2")
        {
            _idTurno = 3;
        }
        else if (pTurno == "T3")
        {
            _idTurno = 4;
        }

        if (txtDesde.Text != "")
        {
            List<proMaquina> _maquinasPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta.Value == 1).ToList();
            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            
            //// agregas las máquinas a las tablas
            foreach (proMaquina _maquina in _maquinasPlanta)
            {
                //// crea el linkButton para los operadores
                string _textoDelBotonOperadores = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                string _toolTipBotonOperadores = "";
                LinkButton btnOperadores = new LinkButton { ID = "btnOperadores-" + pTurno + "-" + _maquina.Id.ToString(), Text = _textoDelBotonOperadores, ToolTip = _toolTipBotonOperadores };
                btnOperadores.Font.Underline = false;
                btnOperadores.Click += btnOperadores_Click;
                TableCell tcOperadores = new TableCell { BorderWidth = new Unit(1) };
                tcOperadores.Controls.Add(btnOperadores);

                //// crea el combo con los productos
                List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(new List<int> { _maquina.Id }, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                DropDownList drpProductos = new DropDownList { ID = "drpProductos" + _maquina.Nombre + "-" + _idTurno, Width = new Unit(103), BorderStyle = BorderStyle.None, AutoPostBack = true };
                drpProductos.SelectedIndexChanged += drpProductos_SelectedIndexChanged;
                drpProductos.Font.Size = new FontUnit(9);
                drpProductos.Items.Add("");
                foreach (proMaquinaProducto _maquinaProducto in _maquinaProductos)
                {
                    drpProductos.Items.Add(new ListItem { Text = _productos.Where(pro => pro.Id == _maquinaProducto.IdProducto).Select(pro => pro.CodigoProducto).Single(), Value = _maquinaProducto.IdProducto.ToString() });
                }
                TableCell tcProductos = new TableCell { BorderWidth = new Unit(1) };
                tcProductos.Controls.Add(drpProductos);

                //// crea el linkButton para los empacadores
                string _textoDelBotonEmpacadores = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                string _toolTipBotonEmpacadores = "";
                LinkButton btnEmpacadores = new LinkButton { ID = "btnEmpacadores-" + pTurno + "-" + _maquina.Id.ToString(), Text = _textoDelBotonEmpacadores, ToolTip = _toolTipBotonEmpacadores };
                btnEmpacadores.Font.Underline = false;
                btnEmpacadores.Click += btnEmpacadores_Click;
                TableCell tcEmpacadores = new TableCell { BorderWidth = new Unit(1) };
                tcEmpacadores.Controls.Add(btnEmpacadores);

                //// crea el cuadro para el valor de cajas por máquina
                TextBox txtCajasMaquina = new TextBox { ID = "txtCajasMaquina" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                txtCajasMaquina.Style.Add("text-align", "center");
                //txtCajasMaquina.TextChanged += txtCajasMaquina_TextChanged;
                TableCell tcCajasMaquina = new TableCell { BorderWidth = new Unit(1) };
                tcCajasMaquina.Controls.Add(txtCajasMaquina);

                TextBox txtDia1 = new TextBox { ID = "txtDia1" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                TextBox txtDia2 = new TextBox { ID = "txtDia2" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                TextBox txtDia3 = new TextBox { ID = "txtDia3" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                TextBox txtDia4 = new TextBox { ID = "txtDia4" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                TextBox txtDia5 = new TextBox { ID = "txtDia5" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };

                TableCell tcDia1 = new TableCell { BorderWidth = new Unit(1) };
                TableCell tcDia2 = new TableCell { BorderWidth = new Unit(1) };
                TableCell tcDia3 = new TableCell { BorderWidth = new Unit(1) };
                TableCell tcDia4 = new TableCell { BorderWidth = new Unit(1) };
                TableCell tcDia5 = new TableCell { BorderWidth = new Unit(1) };

                tcDia1.Controls.Add(txtDia1); txtDia1.Style.Add("text-align", "center");
                tcDia2.Controls.Add(txtDia2); txtDia2.Style.Add("text-align", "center");
                tcDia3.Controls.Add(txtDia3); txtDia3.Style.Add("text-align", "center");
                tcDia4.Controls.Add(txtDia4); txtDia4.Style.Add("text-align", "center");
                tcDia5.Controls.Add(txtDia5); txtDia5.Style.Add("text-align", "center");

                TableRow trMaquina = new TableRow();
                trMaquina.Cells.AddRange(new TableCell[] { tcOperadores,
                                                           new TableCell { Text = _maquina.Nombre, BorderWidth = new Unit(1), ToolTip = _maquina.Id.ToString(), Wrap = false },
                                                           tcProductos,
                                                           tcEmpacadores,
                                                           tcCajasMaquina,
                                                           tcDia1,
                                                           tcDia2,
                                                           tcDia3,
                                                           tcDia4,
                                                           tcDia5 });
                //// maraña que captura el índice seleccionado
                int aux = drpProductos.SelectedIndex;
                pTbl.Rows.Add(trMaquina);
                //// vuele a setear el índice seleccionado
                ((DropDownList)trMaquina.Cells[2].Controls[0]).SelectedIndex = aux;
            }
        }
    }

    private void CargarProgramaSemana(Table pTbl, string pTurno)
    {
        int _idTurno = 0;
        if (pTurno == "T1")
        {
            _idTurno = 1;
        }
        else if (pTurno == "T2")
        {
            _idTurno = 3;
        }
        else if (pTurno == "T3")
        {
            _idTurno = 4;
        }

        if (txtDesde.Text != "")
        {
            List<proProduccionSemanal> _produccionSemanal = MetodosProduccionSemanal.BuscarPorRangoFechaPlanta(DateTime.Parse(txtDesde.Text), DateTime.Parse(txtHasta.Text), 1, conZupla).Where(pro => pro.IdTurno == _idTurno).ToList();
            List<proProduccionSemanalOperador> _produccionSemanalOperadores = MetodosProduccionSemanalOperador.ObtenerTodos(conZupla).Where(proOper => _produccionSemanal.Select(pro => pro.Id).ToList().Contains(proOper.IdProduccionSemanal)).ToList();
            List<proProduccionSemanalEmpacador> _produccionSemanalEmpacadores = MetodosProduccionSemanalEmpacador.ObtenerTodos(conZupla).Where(proEmp => _produccionSemanal.Select(pro => pro.Id).ToList().Contains(proEmp.IdProduccionSemanal)).ToList();
            //List<proMaquina> _maquinasPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta.Value == 1).ToList();
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

            for (int i = 2; i < pTbl.Rows.Count; i++)
            {
                ((LinkButton)pTbl.Rows[i].Cells[0].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                ((DropDownList)pTbl.Rows[i].Cells[2].Controls[0]).SelectedIndex = -1;
                ((LinkButton)pTbl.Rows[i].Cells[3].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                ((TextBox)pTbl.Rows[i].Cells[4].Controls[0]).Text = "";
                ((TextBox)pTbl.Rows[i].Cells[4].Controls[0]).ToolTip = "";
                ((TextBox)pTbl.Rows[i].Cells[5].Controls[0]).Text = "";
                ((TextBox)pTbl.Rows[i].Cells[6].Controls[0]).Text = "";
                ((TextBox)pTbl.Rows[i].Cells[7].Controls[0]).Text = "";
                ((TextBox)pTbl.Rows[i].Cells[8].Controls[0]).Text = "";
                ((TextBox)pTbl.Rows[i].Cells[9].Controls[0]).Text = "";

                if (_produccionSemanal.Any(pro => pro.IdMaquina.ToString() == pTbl.Rows[i].Cells[1].ToolTip))
                {
                    proProduccionSemanal _proSem = _produccionSemanal.Where(pro => pro.IdMaquina.ToString() == pTbl.Rows[i].Cells[1].ToolTip).First();
                    //// operadores
                    string _textoDelBotonOperadores = "";
                    string _toolTipBotonOperadores = "";
                    foreach (proProduccionSemanalOperador _operador in _produccionSemanalOperadores.Where(pro => pro.IdProduccionSemanal == _proSem.Id))
                    {
                        if (_textoDelBotonOperadores == "")
                        {
                            _textoDelBotonOperadores = _trabajadores.Where(tra => tra.id == _operador.IdOperador).Select(tra => tra.Nombre).Single();
                            _toolTipBotonOperadores = _operador.IdOperador.ToString();
                        }
                        else
                        {
                            _textoDelBotonOperadores += " / " + _trabajadores.Where(tra => tra.id == _operador.IdOperador).Select(tra => tra.Nombre).Single();
                            _toolTipBotonOperadores += " / " + _operador.IdOperador.ToString();
                        }
                    }
                    ((LinkButton)pTbl.Rows[i].Cells[0].Controls[0]).Text = _textoDelBotonOperadores;
                    ((LinkButton)pTbl.Rows[i].Cells[0].Controls[0]).ToolTip = _toolTipBotonOperadores;

                    //// producto
                    ((DropDownList)pTbl.Rows[i].Cells[2].Controls[0]).SelectedIndex = ((DropDownList)pTbl.Rows[i].Cells[2].Controls[0]).Items.IndexOf(
                                                                                                                                        ((DropDownList)pTbl.Rows[i].Cells[2].Controls[0]).Items
                                                                                                                                        .FindByValue(_proSem.IdProducto.ToString()));

                    //// empacadores
                    string _textoDelBotonEmpacadores = "";
                    string _toolTipBotonEmpacadores = "";
                    foreach (proProduccionSemanalEmpacador _empacador in _produccionSemanalEmpacadores.Where(pro => pro.IdProduccionSemanal == _proSem.Id))
                    {
                        if (_textoDelBotonEmpacadores == "")
                        {
                            _textoDelBotonEmpacadores = _trabajadores.Where(tra => tra.id == _empacador.IdEmpacador).Select(tra => tra.Nombre).Single();
                            _toolTipBotonEmpacadores = _empacador.IdEmpacador.ToString();
                        }
                        else
                        {
                            _textoDelBotonEmpacadores += " / " + _trabajadores.Where(tra => tra.id == _empacador.IdEmpacador).Select(tra => tra.Nombre).Single();
                            _toolTipBotonEmpacadores += " / " + _empacador.IdEmpacador.ToString();
                        }
                    }
                    ((LinkButton)pTbl.Rows[i].Cells[3].Controls[0]).Text = _textoDelBotonEmpacadores;
                    ((LinkButton)pTbl.Rows[i].Cells[3].Controls[0]).ToolTip = _toolTipBotonEmpacadores;

                    //// cajas programadas
                    ((TextBox)pTbl.Rows[i].Cells[4].Controls[0]).Text = _proSem.CajasProgramadas.ToString();
                    ((TextBox)pTbl.Rows[i].Cells[4].Controls[0]).ToolTip = _proSem.Id.ToString();
                }

                ////// crea el combo con los productos
                //List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(new List<int> { _maquina.Id }, conZupla);
                //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                //DropDownList drpProductos = new DropDownList { ID = "drpProductos" + _maquina.Nombre + "-" + _idTurno, Width = new Unit(103), BorderStyle = BorderStyle.None, AutoPostBack = true };
                //drpProductos.SelectedIndexChanged += drpProductos_SelectedIndexChanged;
                //drpProductos.Font.Size = new FontUnit(9);
                //drpProductos.Items.Add("");
                //foreach (proMaquinaProducto _maquinaProducto in _maquinaProductos)
                //{
                //    drpProductos.Items.Add(new ListItem { Text = _productos.Where(pro => pro.Id == _maquinaProducto.IdProducto).Select(pro => pro.CodigoProducto).Single(), Value = _maquinaProducto.IdProducto.ToString() });
                //}
                //if (_produccionSemanalMaquina != null)
                //{
                //    drpProductos.SelectedIndex = drpProductos.Items.IndexOf(drpProductos.Items.FindByValue(_produccionSemanalMaquina.IdProducto.ToString()));
                //}
                //TableCell tcProductos = new TableCell { BorderWidth = new Unit(1) };
                //tcProductos.Controls.Add(drpProductos);

                ////// crea el linkButton para los empacadores
                //string _textoDelBotonEmpacadores = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                //string _toolTipBotonEmpacadores = "";
                //if (_produccionSemanalMaquina != null)
                //{
                //    foreach (proProduccionSemanalEmpacador _empacador in _produccionSemanalEmpacadores.Where(pro => pro.IdProduccionSemanal == _produccionSemanalMaquina.Id).ToList())
                //    {
                //        if (_textoDelBotonEmpacadores == "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
                //        {
                //            _textoDelBotonEmpacadores = MetodosTrabajador.Buscar(_empacador.IdEmpacador, conZupla).Nombre;
                //            _toolTipBotonEmpacadores = _empacador.IdEmpacador.ToString();
                //        }
                //        else
                //        {
                //            _textoDelBotonEmpacadores += " / " + MetodosTrabajador.Buscar(_empacador.IdEmpacador, conZupla).Nombre;
                //            _toolTipBotonEmpacadores += " /<br />" + _empacador.IdEmpacador.ToString();
                //        }
                //    }
                //}
                //LinkButton btnEmpacadores = new LinkButton { ID = "btnEmpacadores-" + pTurno + "-" + _maquina.Id.ToString(), Text = _textoDelBotonEmpacadores, ToolTip = _toolTipBotonEmpacadores };
                //btnEmpacadores.Font.Underline = false;
                //btnEmpacadores.Click += btnEmpacadores_Click;
                //TableCell tcEmpacadores = new TableCell { BorderWidth = new Unit(1) };
                //tcEmpacadores.Controls.Add(btnEmpacadores);

                ////// crea el cuadro para el valor de cajas por máquina
                //TextBox txtCajasMaquina = new TextBox { ID = "txtCajasMaquina" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                //txtCajasMaquina.Style.Add("text-align", "center");
                //txtCajasMaquina.ToolTip = _produccionSemanal.Count(pro => pro.IdMaquina == _maquina.Id && pro.IdTurno == _idTurno) > 0 ? _produccionSemanal.Where(pro => pro.IdMaquina == _maquina.Id && pro.IdTurno == _idTurno).Select(pro => pro.Id).Single().ToString() : "";
                //txtCajasMaquina.Text = _produccionSemanal.Count(pro => pro.IdMaquina == _maquina.Id && pro.IdTurno == _idTurno) > 0 ? _produccionSemanal.Where(pro => pro.IdMaquina == _maquina.Id && pro.IdTurno == _idTurno).Select(pro => pro.CajasProgramadas).Single().ToString() : "";
                ////txtCajasMaquina.TextChanged += txtCajasMaquina_TextChanged;
                //TableCell tcCajasMaquina = new TableCell { BorderWidth = new Unit(1) };
                //tcCajasMaquina.Controls.Add(txtCajasMaquina);

                //TextBox txtDia1 = new TextBox { ID = "txtDia1" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                //TextBox txtDia2 = new TextBox { ID = "txtDia2" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                //TextBox txtDia3 = new TextBox { ID = "txtDia3" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                //TextBox txtDia4 = new TextBox { ID = "txtDia4" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };
                //TextBox txtDia5 = new TextBox { ID = "txtDia5" + _maquina.Nombre, Width = new Unit(50), BorderStyle = BorderStyle.None };

                //TableCell tcDia1 = new TableCell { BorderWidth = new Unit(1) };
                //TableCell tcDia2 = new TableCell { BorderWidth = new Unit(1) };
                //TableCell tcDia3 = new TableCell { BorderWidth = new Unit(1) };
                //TableCell tcDia4 = new TableCell { BorderWidth = new Unit(1) };
                //TableCell tcDia5 = new TableCell { BorderWidth = new Unit(1) };

                //tcDia1.Controls.Add(txtDia1); txtDia1.Style.Add("text-align", "center");
                //tcDia2.Controls.Add(txtDia2); txtDia2.Style.Add("text-align", "center");
                //tcDia3.Controls.Add(txtDia3); txtDia3.Style.Add("text-align", "center");
                //tcDia4.Controls.Add(txtDia4); txtDia4.Style.Add("text-align", "center");
                //tcDia5.Controls.Add(txtDia5); txtDia5.Style.Add("text-align", "center");

                //TableRow trMaquina = new TableRow();
                //trMaquina.Cells.AddRange(new TableCell[] { tcOperadores,
                //                                           new TableCell { Text = _maquina.Nombre, BorderWidth = new Unit(1), ToolTip = _maquina.Id.ToString(), Wrap = false },
                //                                           tcProductos,
                //                                           tcEmpacadores,
                //                                           tcCajasMaquina,
                //                                           tcDia1,
                //                                           tcDia2,
                //                                           tcDia3,
                //                                           tcDia4,
                //                                           tcDia5 });
                ////// maraña que captura el índice seleccionado
                //int aux = drpProductos.SelectedIndex;
                //pTbl.Rows.Add(trMaquina);
                ////// vuele a setear el índice seleccionado
                //((DropDownList)trMaquina.Cells[2].Controls[0]).SelectedIndex = aux;
            }
        }
    }

    void drpProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Request["__EVENTTARGET"].IndexOf("btn") > 0)
            return;

        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;

        if (((DropDownList)sender).SelectedIndex > 0)
        {
            int _idMaquina = int.Parse(tr.Cells[1].ToolTip);
            int _idProducto = int.Parse(((DropDownList)sender).SelectedValue);
            proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(_idProducto, conZupla).Where(maq => maq.IdMaquina == _idMaquina).First();
            ((TextBox)tr.Cells[4].Controls[0]).Text = ((DropDownList)sender).ID.Split('-').Last() == "1" ? _maquinaProducto.CapacidadT1.ToString() : (
                                                      ((DropDownList)sender).ID.Split('-').Last() == "3" ? _maquinaProducto.CapacidadT2.ToString() : (
                                                      ((DropDownList)sender).ID.Split('-').Last() == "4" ? _maquinaProducto.CapacidadT3.ToString() : ""));
        }
        else
        {
            ((TextBox)tr.Cells[4].Controls[0]).Text = "";
        }
    }

    void btnEmpacadores_Click(object sender, EventArgs e)
    {
        if (((LinkButton)sender).ID.Contains("T1"))
            MostrarModalTrabajadores((LinkButton)sender, tblTurno1, lstEmpacadoresTurno1, lblLlamadorEmpacadoresTurno1, modEmpacadoresTurno1);
        else if (((LinkButton)sender).ID.Contains("T2"))
            MostrarModalTrabajadores((LinkButton)sender, tblTurno2, lstEmpacadoresTurno2, lblLlamadorEmpacadoresTurno2, modEmpacadoresTurno2);
    }

    void btnOperadores_Click(object sender, EventArgs e)
    {
        if (((LinkButton)sender).ID.Contains("T1"))
            MostrarModalTrabajadores((LinkButton)sender, tblTurno1, lstOperadoresTurno1, lblLlamadorOperadoresTurno1, modOperadoresTurno1);
        else if (((LinkButton)sender).ID.Contains("T2"))
            MostrarModalTrabajadores((LinkButton)sender, tblTurno2, lstOperadoresTurno2, lblLlamadorOperadoresTurno2, modOperadoresTurno2);
    }

    private void MostrarModalTrabajadores(LinkButton pLnk, Table pTbl, ListView pLst, Label pLbl, AjaxControlToolkit.ModalPopupExtender pMod)
    {
        List<string> _operadoresSeleccionados = SepararOperadores(((LinkButton)pTbl.FindControl(pLnk.ID)).Text);
        foreach (ListViewDataItem _operador in pLst.Items)
        {
            if (_operadoresSeleccionados.Contains(((CheckBox)_operador.Controls[1]).Text))
                ((CheckBox)_operador.Controls[1]).Checked = true;
            else
                ((CheckBox)_operador.Controls[1]).Checked = false;
        }
        pLbl.Text = pLnk.ID;
        pMod.Show();
    }

    private List<string> SepararOperadores(string pOperadores)
    {
        List<string> _resultado = new List<string>();
        while (pOperadores.Contains(" /<br />") || pOperadores.Contains(" / "))
        {
            if (pOperadores.IndexOf(" /<br />") > 0)
            {
                _resultado.Add(pOperadores.Substring(0, pOperadores.IndexOf(" /<br />")));
                pOperadores = pOperadores.Substring(pOperadores.IndexOf(" /<br />") + 8);
            }
            else if (pOperadores.IndexOf(" / ") > 0)
            {
                _resultado.Add(pOperadores.Substring(0, pOperadores.IndexOf(" / ")));
                pOperadores = pOperadores.Substring(pOperadores.IndexOf(" / ") + 3);
            }
        }
        _resultado.Add(pOperadores);

        return _resultado;
    }

    protected void btnCalcularTotalesTurno2_Click(object sender, EventArgs e)
    {
    //    CalcularTotalesTurno2();
    }

    protected void btnCalcularTotalesTurno1_Click(object sender, EventArgs e)
    {
    //    CalcularTotalesTurno1();
    }

    protected void btnGuardarTurno1_Click(object sender, EventArgs e)
    {
        for (int i = 2; i < tblTurno1.Rows.Count; i++)
        {
            if (((TextBox)tblTurno1.Rows[i].Cells[4].Controls[0]).Text != "")
            {
                proProduccionSemanal _produccionSemanal = new proProduccionSemanal
                {
                    Id = ((TextBox)tblTurno1.Rows[i].Cells[4].Controls[0]).ToolTip != "" ? Int32.Parse(((TextBox)tblTurno1.Rows[i].Cells[4].Controls[0]).ToolTip) : 0,
                    IdPlanta = 1,
                    IdTurno = 1,
                    FechaDesde = DateTime.Parse(txtDesde.Text),
                    FechaHasta = DateTime.Parse(txtHasta.Text),
                    IdMaquina = Int32.Parse(tblTurno1.Rows[i].Cells[1].ToolTip),
                    IdProducto = Int32.Parse(((DropDownList)tblTurno1.Rows[i].Cells[2].Controls[0]).SelectedValue),
                    CajasProgramadas = Int32.Parse(((TextBox)tblTurno1.Rows[i].Cells[4].Controls[0]).Text)
                };

                if (_produccionSemanal.Id == 0)
                {
                    if (MetodosProduccionSemanal.Insertar(_produccionSemanal, conZupla))
                    {
                        int _idProduccionSemanal = MetodosProduccionSemanal.BuscarPorRangoFechaPlanta(_produccionSemanal.FechaDesde, _produccionSemanal.FechaHasta, 1, conZupla).Where(pro => pro.IdMaquina == _produccionSemanal.IdMaquina).Select(pro => pro.Id).Single();
                        List<string> _IdsOperadoresCargados = SepararOperadores(((LinkButton)tblTurno1.Rows[i].Cells[0].Controls[0]).ToolTip);
                        for (int j = 0; j < _IdsOperadoresCargados.Count; j++)
                        {
                            //MetodosProduccionSemanalOperador.Borrar(_idProduccionSemanal, Int32.Parse(_IdsOperadoresCargados[j]), conZupla);
                            proProduccionSemanalOperador _produccionSemanalOperador = new proProduccionSemanalOperador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdOperador = Int32.Parse(_IdsOperadoresCargados[j])
                            };
                            MetodosProduccionSemanalOperador.Insertar(_produccionSemanalOperador, conZupla);
                        }

                        List<string> _idsEmpacadoresCargados = SepararOperadores(((LinkButton)tblTurno1.Rows[i].Cells[3].Controls[0]).ToolTip);
                        for (int j = 0; j < _idsEmpacadoresCargados.Count; j++)
                        {
                            //MetodosProduccionSemanalEmpacador.Borrar(_idProduccionSemanal, Int32.Parse(_idsEmpacadorCargados[j]), conZupla);
                            proProduccionSemanalEmpacador _produccionSemanalEmpacador = new proProduccionSemanalEmpacador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdEmpacador = Int32.Parse(_idsEmpacadoresCargados[j]),
                                CajasProgramadas = _produccionSemanal.CajasProgramadas / _idsEmpacadoresCargados.Count
                            };
                            MetodosProduccionSemanalEmpacador.Insertar(_produccionSemanalEmpacador, conZupla);
                        }
                    }

                    lblInfo.Text = "Registro ingresado con éxito";
                    lblInfo.ForeColor = Color.Green;
                }
                else
                {
                    if (MetodosProduccionSemanal.Actualizar(_produccionSemanal, conZupla))
                    {
                        int _idProduccionSemanal = _produccionSemanal.Id;
                        List<string> _IdsOperadoresCargados = SepararOperadores(((LinkButton)tblTurno1.Rows[i].Cells[0].Controls[0]).ToolTip);
                        for (int j = 0; j < _IdsOperadoresCargados.Count; j++)
                        {
                            MetodosProduccionSemanalOperador.Borrar(_idProduccionSemanal, Int32.Parse(_IdsOperadoresCargados[j]), conZupla);
                            proProduccionSemanalOperador _produccionSemanalOperador = new proProduccionSemanalOperador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdOperador = Int32.Parse(_IdsOperadoresCargados[j])
                            };
                            MetodosProduccionSemanalOperador.Insertar(_produccionSemanalOperador, conZupla);
                        }

                        List<string> _idsEmpacadoresCargados = SepararOperadores(((LinkButton)tblTurno1.Rows[i].Cells[3].Controls[0]).ToolTip);
                        for (int j = 0; j < _idsEmpacadoresCargados.Count; j++)
                        {
                            MetodosProduccionSemanalEmpacador.Borrar(_idProduccionSemanal, Int32.Parse(_idsEmpacadoresCargados[j]), conZupla);
                            proProduccionSemanalEmpacador _produccionSemanalEmpacador = new proProduccionSemanalEmpacador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdEmpacador = Int32.Parse(_idsEmpacadoresCargados[j]),
                                CajasProgramadas = decimal.Parse(_produccionSemanal.CajasProgramadas.ToString()) / decimal.Parse(_idsEmpacadoresCargados.Count.ToString())
                            };
                            MetodosProduccionSemanalEmpacador.Insertar(_produccionSemanalEmpacador, conZupla);
                        }
                    }

                    lblInfo.Text = "Registro actualizado con éxito";
                    lblInfo.ForeColor = Color.Green;
                }
            }
        }
    }

    protected void btnGuardarTurno2_Click(object sender, EventArgs e)
    {
        for (int i = 2; i < tblTurno2.Rows.Count; i++)
        {
            if (((TextBox)tblTurno2.Rows[i].Cells[4].Controls[0]).Text != "")
            {
                proProduccionSemanal _produccionSemanal = new proProduccionSemanal
                {
                    Id = ((TextBox)tblTurno2.Rows[i].Cells[4].Controls[0]).ToolTip != "" ? Int32.Parse(((TextBox)tblTurno2.Rows[i].Cells[4].Controls[0]).ToolTip) : 0,
                    IdPlanta = 1,
                    IdTurno = 3,
                    FechaDesde = DateTime.Parse(txtDesde.Text),
                    FechaHasta = DateTime.Parse(txtHasta.Text),
                    IdMaquina = Int32.Parse(tblTurno2.Rows[i].Cells[1].ToolTip),
                    IdProducto = Int32.Parse(((DropDownList)tblTurno2.Rows[i].Cells[2].Controls[0]).SelectedValue),
                    CajasProgramadas = Int32.Parse(((TextBox)tblTurno2.Rows[i].Cells[4].Controls[0]).Text)
                };

                if (_produccionSemanal.Id == 0)
                {
                    if (MetodosProduccionSemanal.Insertar(_produccionSemanal, conZupla))
                    {
                        int _idProduccionSemanal = MetodosProduccionSemanal.BuscarPorRangoFechaPlanta(_produccionSemanal.FechaDesde, _produccionSemanal.FechaHasta, 1, conZupla).Where(pro => pro.IdMaquina == _produccionSemanal.IdMaquina).Select(pro => pro.Id).Single();
                        List<string> _IdsOperadoresCargados = SepararOperadores(((LinkButton)tblTurno2.Rows[i].Cells[0].Controls[0]).ToolTip);
                        for (int j = 0; j < _IdsOperadoresCargados.Count; j++)
                        {
                            //MetodosProduccionSemanalOperador.Borrar(_idProduccionSemanal, Int32.Parse(_IdsOperadoresCargados[j]), conZupla);
                            proProduccionSemanalOperador _produccionSemanalOperador = new proProduccionSemanalOperador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdOperador = Int32.Parse(_IdsOperadoresCargados[j])
                            };
                            MetodosProduccionSemanalOperador.Insertar(_produccionSemanalOperador, conZupla);
                        }

                        List<string> _idsEmpacadoresCargados = SepararOperadores(((LinkButton)tblTurno2.Rows[i].Cells[3].Controls[0]).ToolTip);
                        for (int j = 0; j < _idsEmpacadoresCargados.Count; j++)
                        {
                            //MetodosProduccionSemanalEmpacador.Borrar(_idProduccionSemanal, Int32.Parse(_idsEmpacadorCargados[j]), conZupla);
                            proProduccionSemanalEmpacador _produccionSemanalEmpacador = new proProduccionSemanalEmpacador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdEmpacador = Int32.Parse(_idsEmpacadoresCargados[j]),
                                CajasProgramadas = _produccionSemanal.CajasProgramadas / _idsEmpacadoresCargados.Count
                            };
                            MetodosProduccionSemanalEmpacador.Insertar(_produccionSemanalEmpacador, conZupla);
                        }
                    }

                    lblInfo.Text = "Registro ingresado con éxito";
                    lblInfo.ForeColor = Color.Green;
                }
                else
                {
                    if (MetodosProduccionSemanal.Actualizar(_produccionSemanal, conZupla))
                    {
                        int _idProduccionSemanal = _produccionSemanal.Id;
                        List<string> _IdsOperadoresCargados = SepararOperadores(((LinkButton)tblTurno2.Rows[i].Cells[0].Controls[0]).ToolTip);
                        for (int j = 0; j < _IdsOperadoresCargados.Count; j++)
                        {
                            MetodosProduccionSemanalOperador.Borrar(_idProduccionSemanal, Int32.Parse(_IdsOperadoresCargados[j]), conZupla);
                            proProduccionSemanalOperador _produccionSemanalOperador = new proProduccionSemanalOperador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdOperador = Int32.Parse(_IdsOperadoresCargados[j])
                            };
                            MetodosProduccionSemanalOperador.Insertar(_produccionSemanalOperador, conZupla);
                        }

                        List<string> _idsEmpacadoresCargados = SepararOperadores(((LinkButton)tblTurno2.Rows[i].Cells[3].Controls[0]).ToolTip);
                        for (int j = 0; j < _idsEmpacadoresCargados.Count; j++)
                        {
                            MetodosProduccionSemanalEmpacador.Borrar(_idProduccionSemanal, Int32.Parse(_idsEmpacadoresCargados[j]), conZupla);
                            proProduccionSemanalEmpacador _produccionSemanalEmpacador = new proProduccionSemanalEmpacador
                            {
                                IdProduccionSemanal = _idProduccionSemanal,
                                IdEmpacador = Int32.Parse(_idsEmpacadoresCargados[j]),
                                CajasProgramadas = decimal.Parse(_produccionSemanal.CajasProgramadas.ToString()) / decimal.Parse(_idsEmpacadoresCargados.Count.ToString())
                            };
                            MetodosProduccionSemanalEmpacador.Insertar(_produccionSemanalEmpacador, conZupla);
                        }
                    }

                    lblInfo.Text = "Registro actualizado con éxito";
                    lblInfo.ForeColor = Color.Green;
                }
            }
        }
    }

    protected void btnAceptarOperadoresTurno1_Click(object sender, EventArgs e)
    {
        CargarTrabajadoresSeleccionados(((LinkButton)tblTurno1.FindControl(((Label)pnlOperadoresTurno1.Controls[5]).Text)), lstOperadoresTurno1);
    }

    protected void btnAceptarEmpacadoresTurno1_Click(object sender, EventArgs e)
    {
        CargarTrabajadoresSeleccionados(((LinkButton)tblTurno1.FindControl(((Label)pnlEmpacadoresTurno1.Controls[5]).Text)), lstEmpacadoresTurno1);
    }

    protected void btnAceptarOperadoresTurno2_Click(object sender, EventArgs e)
    {
        CargarTrabajadoresSeleccionados(((LinkButton)tblTurno2.FindControl(((Label)pnlOperadoresTurno2.Controls[5]).Text)), lstOperadoresTurno2);
    }

    protected void btnAceptarEmpacadoresTurno2_Click(object sender, EventArgs e)
    {
        CargarTrabajadoresSeleccionados(((LinkButton)tblTurno2.FindControl(((Label)pnlEmpacadoresTurno2.Controls[5]).Text)), lstEmpacadoresTurno2);
    }

    private void CargarTrabajadoresSeleccionados(LinkButton pLnk, ListView pLst)
    {
        pLnk.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
        foreach (ListViewDataItem _operador in pLst.Items)
        {
            if (((CheckBox)_operador.Controls[1]).Checked == true)
            {
                if (pLnk.Text == "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
                {
                    pLnk.Text = ((CheckBox)_operador.Controls[1]).Text;
                    pLnk.ToolTip = ((Label)_operador.Controls[3]).Text;
                }
                else
                {
                    pLnk.Text += " /<br />" + ((CheckBox)_operador.Controls[1]).Text;
                    pLnk.ToolTip += " /<br />" + ((Label)_operador.Controls[3]).Text;
                }
            }
        }
    }
}