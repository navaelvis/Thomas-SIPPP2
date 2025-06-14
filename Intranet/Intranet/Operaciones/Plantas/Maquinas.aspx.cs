using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Plantas_Maquinas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de máquinas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProMaquina.Substring(0, 1) == "1")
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

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("nombre"), new DataColumn("nombrePlanta") });
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).OrderBy(maq => maq.Nombre).ToList();
        foreach (proMaquina _maq in _maquinas)
        {
            dt.Rows.Add(_maq.Id, _maq.Nombre, _maq.IdPlanta.HasValue ? MetodosPlanta.Buscar(_maq.IdPlanta.Value, conZupla).Nombre : "");
        }
        grvMaquinas.DataSource = dt;
        grvMaquinas.DataBind();

        if (!Page.IsPostBack)
        {
            drpPlanta.Items.Clear();
            drpPlanta.Items.Add(new ListItem("Seleccione...", "0"));
            List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
            foreach (proPlanta pla in _plantas)
            {
                drpPlanta.Items.Add(new ListItem(pla.Nombre, pla.Id.ToString()));
            }
            drpPlanta.SelectedIndex = -1;
            drpPlanta.DataBind();

            //CargarMoldesListBox(lstExtMoldes);
            CargarProductosListBox(lstExtProductos);
            CargarProductosListBox(lstExtProductosPrograma);
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);
        CargarProductosListBox(lstExtProductos);
        CargarProductosListBox(lstExtProductosPrograma);
        //CargarMoldesListBox(lstExtMoldes);

        proMaquina _maquina = MetodosMaquina.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtNombre.Text = _maquina.Nombre;
        drpPlanta.SelectedIndex = _maquina.IdPlanta.HasValue ? drpPlanta.Items.IndexOf(drpPlanta.Items.FindByValue(_maquina.IdPlanta.Value.ToString())) : -1;
        txtCapacidadInstalada.Text = _maquina.CapacidadInstalada.ToString();
        txtTolerancia.Text = _maquina.Tolerancia.ToString();

        List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(mp => mp.IdMaquina == _maquina.Id).ToList();
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (proMaquinaProducto mp in _maquinaProductos)
        {
            dt.Rows.Add(MetodosProducto.Buscar(mp.IdProducto, conZupla).CodigoProducto, mp.IdProducto, (mp.VelocidadTrabajo.HasValue ? mp.VelocidadTrabajo.Value.ToString() : ""), mp.CapacidadT1, mp.CapacidadT2, mp.CapacidadT3,
                                               mp.CapacidadT1 + mp.CapacidadT2 + mp.CapacidadT3);
        }
        grvProductos.DataSource = dt;
        grvProductos.DataBind();

        List<proMaquinaProductoPrograma> _maquinaProductosPrograma = MetodosMaquinaProductoPrograma.ObtenerTodos(conZupla).Where(mp => mp.IdMaquina == _maquina.Id).ToList();
        DataTable dtPrograma = new DataTable();
        dtPrograma.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (proMaquinaProductoPrograma mpP in _maquinaProductosPrograma)
        {
            dtPrograma.Rows.Add(MetodosProducto.Buscar(mpP.IdProducto, conZupla).CodigoProducto, mpP.IdProducto, (mpP.VelocidadTrabajo.HasValue ? mpP.VelocidadTrabajo.Value.ToString() : ""), mpP.CapacidadT1, mpP.CapacidadT2, mpP.CapacidadT3,
                                               mpP.CapacidadT1 + mpP.CapacidadT2 + mpP.CapacidadT3);
        }
        grvProductosPrograma.DataSource = dtPrograma;
        grvProductosPrograma.DataBind();

        //List<proMoldeMaquina> _moldesMaquina = MetodosMoldeMaquina.ObtenerTodos(conZupla).Where(mm => mm.IdMaquina == _maquina.Id).ToList();
        //foreach (proMoldeMaquina mm in _moldesMaquina)
        //{
        //    proMolde _molde = MetodosMolde.Buscar(mm.IdMolde, conZupla);
        //    lstMoldes.Items.Add(new ListItem(_molde.Nombre, _molde.Id.ToString()));
        //    lstMoldes.Visible = true;
        //    lstMoldes.SelectedIndex = lstMoldes.Items.Count - 1;
        //    lstExtMoldes.Items.Remove(lstExtMoldes.Items.FindByValue(_molde.Id.ToString()));
        //}

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvMaquinas.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvMaquinas.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        CargarProductosListBox(lstExtProductos);
        CargarProductosListBox(lstExtProductosPrograma);
        //CargarMoldesListBox(lstExtMoldes);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProMaquina.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombre.Text != "")
        {
            try
            {
                proMaquina _maquina = new proMaquina
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    Nombre = txtNombre.Text,
                    IdPlanta = drpPlanta.SelectedIndex > 0 ? Int32.Parse(drpPlanta.SelectedValue) : (int?)null,
                    CapacidadInstalada = txtCapacidadInstalada.Text != "" ? int.Parse(txtCapacidadInstalada.Text) : 0,
                    Tolerancia = txtTolerancia.Text != "" ? decimal.Parse(txtTolerancia.Text) : 0
                };
                if (_maquina.Id == 0)
                {
                    if (MetodosMaquina.Insertar(_maquina, conZupla))
                    {
                        int id = MetodosMaquina.BuscarPorNombre(_maquina.Nombre, conZupla).Id;

                        foreach (GridViewRow _linea in grvProductos.Rows)
                        {
                            MetodosMaquinaProducto.Insertar(new proMaquinaProducto { IdMaquina = id,
                                                                                     IdProducto = Int32.Parse(((Label)_linea.Cells[0].Controls[3]).Text),
                                                                                     VelocidadTrabajo = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                                                                                     CapacidadT1 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[3].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                                                                                     CapacidadT2 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[4].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : 0,
                                                                                     CapacidadT3 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[5].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text) : 0
                            }, conZupla);
                        }

                        foreach (GridViewRow _linea in grvProductosPrograma.Rows)
                        {
                            MetodosMaquinaProductoPrograma.Insertar(new proMaquinaProductoPrograma
                            {
                                IdMaquina = id,
                                IdProducto = Int32.Parse(((Label)_linea.Cells[0].Controls[3]).Text),
                                VelocidadTrabajo = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                                CapacidadT1 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[3].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                                CapacidadT2 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[4].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : 0,
                                CapacidadT3 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[5].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text) : 0
                            }, conZupla);
                        }

                        //foreach (ListItem _item in lstMoldes.Items)
                        //{    
                        //    MetodosMoldeMaquina.Insertar(new proMoldeMaquina { IdMaquina = id, IdMolde = Int32.Parse(_item.Value) }, conZupla);
                        //}
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    MetodosMaquinaProducto.BorrarPorMaquina(Int32.Parse(lblId.Text), conZupla);
                    MetodosMaquinaProductoPrograma.BorrarPorMaquina(Int32.Parse(lblId.Text), conZupla);
                    foreach (GridViewRow _linea in grvProductos.Rows)
                    {
                        MetodosMaquinaProducto.Insertar(new proMaquinaProducto { IdMaquina = _maquina.Id,
                                                                                 IdProducto = Int32.Parse(((Label)_linea.Cells[0].Controls[3]).Text),
                                                                                 VelocidadTrabajo = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                                                                                 CapacidadT1 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[3].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                                                                                 CapacidadT2 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[4].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : 0,
                                                                                 CapacidadT3 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[5].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text) : 0
                        }, conZupla);
                    }

                    foreach (GridViewRow _linea in grvProductosPrograma.Rows)
                    {
                        MetodosMaquinaProductoPrograma.Insertar(new proMaquinaProductoPrograma
                        {
                            IdMaquina = _maquina.Id,
                            IdProducto = Int32.Parse(((Label)_linea.Cells[0].Controls[3]).Text),
                            VelocidadTrabajo = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                            CapacidadT1 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[3].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                            CapacidadT2 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[4].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : 0,
                            CapacidadT3 = !string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[5].Controls[1]).Text) ? Int32.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text) : 0
                        }, conZupla);
                    }

                    //MetodosMoldeMaquina.BorrarPorMaquina(Int32.Parse(lblId.Text), conZupla);
                    //foreach (ListItem _item in lstMoldes.Items)
                    //{
                    //    MetodosMoldeMaquina.Insertar(new proMoldeMaquina { IdMaquina = _maquina.Id, IdMolde = Int32.Parse(_item.Value) }, conZupla);
                    //}

                    if (MetodosMaquina.Actualizar(_maquina, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("nombre"), new DataColumn("nombrePlanta") });
                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).OrderBy(maq => maq.Nombre).ToList();
                foreach (proMaquina _maq in _maquinas)
                {
                    dt.Rows.Add(_maq.Id, _maq.Nombre, _maq.IdPlanta.HasValue ? MetodosPlanta.Buscar(_maq.IdPlanta.Value, conZupla).Nombre : "");
                }
                grvMaquinas.DataSource = dt;
                grvMaquinas.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProMaquina.Substring(2, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblError.Text = "Seleccione un registro para eliminar.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosProduccion.BuscarPorMaquina(Int32.Parse(lblId.Text), conZupla) == null)
                {

                    MetodosMoldeMaquina.BorrarPorMaquina(Int32.Parse(lblId.Text), conZupla);

                    if (MetodosMaquina.Borrar(Int32.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    DataTable dt = new DataTable();
                    dt.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("nombre"), new DataColumn("nombrePlanta") });
                    List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).OrderBy(maq => maq.Nombre).ToList();
                    foreach (proMaquina _maq in _maquinas)
                    {
                        dt.Rows.Add(_maq.Id, _maq.Nombre, _maq.IdPlanta.HasValue ? MetodosPlanta.Buscar(_maq.IdPlanta.Value, conZupla).Nombre : "");
                    }
                    grvMaquinas.DataSource = dt;
                    grvMaquinas.DataBind();
                }
                else
                {
                    lblError.Text = Recursos.ImposibleEliminar;
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtNombre.Text = "";
        drpPlanta.SelectedIndex = -1;
        txtCapacidadInstalada.Text = "";
        txtTolerancia.Text = "";
        lstMoldes.Items.Clear();
        lstMoldes.Visible = false;
        lblError.Text = "";
        grvProductos.DataSource = null;
        grvProductos.DataBind();
        grvProductosPrograma.DataSource = null;
        grvProductosPrograma.DataBind();
    }

    private void CargarMoldesListBox(ListBox lst)
    {
        lst.Items.Clear();
        lst.DataSource = MetodosMolde.ObtenerTodos(conZupla);
        lst.DataTextField = "nombre";
        lst.DataValueField = "id";
        lst.DataBind();
    }

    private void CargarProductosListBox(ListBox lst)
    {
        lst.Items.Clear();
        lst.DataSource = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto);
        lst.DataTextField = "codigoProducto";
        lst.DataValueField = "id";
        lst.DataBind();
    }

    protected void btnQuitarMolde_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < lstExtMoldes.Items.Count; i++)
        {
            if (lstExtMoldes.Items[i].Text.CompareTo(lstMoldes.SelectedItem.Text) > 0)
            {
                lstExtMoldes.Items.Insert(i, new ListItem(lstMoldes.SelectedItem.Text, lstMoldes.SelectedItem.Value));
                lstExtMoldes.SelectedIndex = -1;
                lstMoldes.Items.Remove(lstMoldes.SelectedItem);
                if (lstMoldes.Items.Count == 0)
                    lstMoldes.Visible = false;
                return;
            }
        }
        lstExtMoldes.Items.Add(new ListItem(lstMoldes.SelectedItem.Text, lstMoldes.SelectedItem.Value));
        lstExtMoldes.SelectedIndex = -1;
        lstMoldes.Items.Remove(lstMoldes.SelectedItem);

        if (lstMoldes.Items.Count == 0)
            lstMoldes.Visible = false;
    }

    protected void lstExtMoldes_SelectedIndexChanged(object sender, EventArgs e)
    {
        lstMoldes.Visible = true;
        lstMoldes.Items.Add(new ListItem(lstExtMoldes.SelectedItem.Text, lstExtMoldes.SelectedItem.Value));
        lstMoldes.SelectedIndex = lstMoldes.Items.Count - 1;
        lstExtMoldes.Items.Remove(lstExtMoldes.SelectedItem);
    }

    protected void lstExtProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool _agregado = false;
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (GridViewRow _linea in grvProductos.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).Text.CompareTo(lstExtProductos.SelectedItem.Text) > 0)
            {
                if (!_agregado)
                {
                    //if (drpPlanta.SelectedItem.Text == "PP") // camibiar por código de configuración de PP
                    //{
                    //    dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value,
                    //                string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))),
                    //                string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))),
                    //                string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))));
                    //}
                    //else
                    //    dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value, "0", "0", "0");
                    dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value, "", "", "", "", "");
                    _agregado = true;
                }
            }
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text,
                        ((Label)_linea.Cells[0].Controls[3]).Text,
                        ((TextBox)_linea.Cells[1].Controls[1]).Text,
                        ((TextBox)_linea.Cells[3].Controls[1]).Text,
                        ((TextBox)_linea.Cells[4].Controls[1]).Text,
                        ((TextBox)_linea.Cells[5].Controls[1]).Text);
        }
        if (!_agregado)
        {
            //if (drpPlanta.SelectedItem.Text == "PP") // camibiar por código de configuración de PP
            //{
                //dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value,
                //            string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))),
                //            string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))),
                //            string.Format("{0:n0}", ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(int.Parse(lblId.Text), int.Parse(lstExtProductos.SelectedItem.Value))));
            //}
            //else
            //    dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value, "0", "0", "0");
            dt.Rows.Add(lstExtProductos.SelectedItem.Text, lstExtProductos.SelectedItem.Value, "", "", "", "");
        }
        grvProductos.DataSource = dt;
        grvProductos.DataBind();
    }

    protected void lstExtProductosPrograma_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool _agregado = false;
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (GridViewRow _linea in grvProductosPrograma.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).Text.CompareTo(lstExtProductosPrograma.SelectedItem.Text) > 0)
            {
                if (!_agregado)
                {
                    dt.Rows.Add(lstExtProductosPrograma.SelectedItem.Text, lstExtProductosPrograma.SelectedItem.Value, "", "", "", "", "");
                    _agregado = true;
                }
            }
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text,
                        ((Label)_linea.Cells[0].Controls[3]).Text,
                        ((TextBox)_linea.Cells[1].Controls[1]).Text,
                        ((TextBox)_linea.Cells[3].Controls[1]).Text,
                        ((TextBox)_linea.Cells[4].Controls[1]).Text,
                        ((TextBox)_linea.Cells[5].Controls[1]).Text);
        }
        if (!_agregado)
        {
            dt.Rows.Add(lstExtProductosPrograma.SelectedItem.Text, lstExtProductosPrograma.SelectedItem.Value, "", "", "", "");
        }
        grvProductosPrograma.DataSource = dt;
        grvProductosPrograma.DataBind();
    }

    protected void grvProductos_DataBound(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvProductos.Rows)
        {
            ListItem _lst = lstExtProductos.Items.FindByValue(((Label)_linea.Cells[0].Controls[3]).Text);
            if (_lst != null)
                lstExtProductos.Items.Remove(_lst);

            if (drpPlanta.SelectedItem.Text == "PP") // cambiar esto por la configuración del código de PP
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = true;

                if (!string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) && txtCapacidadInstalada.Text != "")
                {
                    _linea.Cells[2].Text = txtCapacidadInstalada.Text != "0" ? string.Format("{0:p}", decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text)) : "";
                }
            }
            if (drpPlanta.SelectedItem.Text == "PP2") // cambiar esto por la configuración del código de PP
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = true;

                if (!string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) && txtCapacidadInstalada.Text != "" && txtCapacidadInstalada.Text != "0")
                {
                    _linea.Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                }
            }
            else
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = false;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = false;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = false;
            }
        }
    }

    protected void grvProductosPrograma_DataBound(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvProductosPrograma.Rows)
        {
            ListItem _lst = lstExtProductosPrograma.Items.FindByValue(((Label)_linea.Cells[0].Controls[3]).Text);
            if (_lst != null)
                lstExtProductosPrograma.Items.Remove(_lst);

            if (drpPlanta.SelectedItem.Text == "PP") // cambiar esto por la configuración del código de PP
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = true;

                if (!string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) && txtCapacidadInstalada.Text != "")
                {
                    _linea.Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                }
            }
            if (drpPlanta.SelectedItem.Text == "PP2") // cambiar esto por la configuración del código de PP
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = true;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = true;

                if (!string.IsNullOrWhiteSpace(((TextBox)_linea.Cells[1].Controls[1]).Text) && txtCapacidadInstalada.Text != "" && txtCapacidadInstalada.Text != "0")
                {
                    _linea.Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                }
            }
            else
            {
                ((TextBox)_linea.Cells[3].Controls[1]).ReadOnly = false;
                ((TextBox)_linea.Cells[4].Controls[1]).ReadOnly = false;
                ((TextBox)_linea.Cells[5].Controls[1]).ReadOnly = false;
            }
        }
    }

    protected void lnkProducto_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (GridViewRow _linea in grvProductos.Rows)
        {
            if (((LinkButton)sender).Text != ((LinkButton)_linea.Cells[0].Controls[1]).Text)
            {
                dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text,
                            ((Label)_linea.Cells[0].Controls[3]).Text,
                            ((TextBox)_linea.Cells[1].Controls[1]).Text,
                            ((TextBox)_linea.Cells[3].Controls[1]).Text,
                            ((TextBox)_linea.Cells[4].Controls[1]).Text,
                            ((TextBox)_linea.Cells[5].Controls[1]).Text,
                            decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) +
                            decimal.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) +
                            decimal.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text));
            }
        }
        grvProductos.DataSource = dt;
        grvProductos.DataBind();

        foreach (ListItem _producto in lstExtProductos.Items)
        {
            if (_producto.Text.CompareTo(((LinkButton)sender).Text) > 0)
            {
                lstExtProductos.Items.Insert(lstExtProductos.Items.IndexOf(_producto), new ListItem(((LinkButton)sender).Text, ((Label)((DataControlFieldCell)((LinkButton)sender).Parent).Controls[3]).Text));
                return;
            }
        }
        lstExtProductos.Items.Add(new ListItem(((LinkButton)sender).Text, ((Label)((DataControlFieldCell)((LinkButton)sender).Parent).Controls[3]).Text));
    }

    protected void lnkProductoPrograma_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("codigoProducto"), new DataColumn("id"), new DataColumn("velocidadTrabajo"), new DataColumn("capacidadT1"), new DataColumn("capacidadT2"), new DataColumn("capacidadT3"), new DataColumn("totalDia") });
        foreach (GridViewRow _linea in grvProductosPrograma.Rows)
        {
            if (((LinkButton)sender).Text != ((LinkButton)_linea.Cells[0].Controls[1]).Text)
            {
                dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text,
                            ((Label)_linea.Cells[0].Controls[3]).Text,
                            ((TextBox)_linea.Cells[1].Controls[1]).Text,
                            ((TextBox)_linea.Cells[3].Controls[1]).Text,
                            ((TextBox)_linea.Cells[4].Controls[1]).Text,
                            ((TextBox)_linea.Cells[5].Controls[1]).Text,
                            decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) +
                            decimal.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) +
                            decimal.Parse(((TextBox)_linea.Cells[5].Controls[1]).Text));
            }
        }
        grvProductosPrograma.DataSource = dt;
        grvProductosPrograma.DataBind();

        foreach (ListItem _producto in lstExtProductosPrograma.Items)
        {
            if (_producto.Text.CompareTo(((LinkButton)sender).Text) > 0)
            {
                lstExtProductosPrograma.Items.Insert(lstExtProductosPrograma.Items.IndexOf(_producto), new ListItem(((LinkButton)sender).Text, ((Label)((DataControlFieldCell)((LinkButton)sender).Parent).Controls[3]).Text));
                return;
            }
        }
        lstExtProductosPrograma.Items.Add(new ListItem(((LinkButton)sender).Text, ((Label)((DataControlFieldCell)((LinkButton)sender).Parent).Controls[3]).Text));
    }

    protected void txtCapacidadT1_PreRender(object sender, EventArgs e)
    {
        ((TextBox)sender).Focus();
    }

    protected void txtCapacidadT2_PreRender(object sender, EventArgs e)
    {
        ((TextBox)sender).Focus();
    }

    protected void txtCapacidadT3_PreRender(object sender, EventArgs e)
    {
        ((TextBox)sender).Focus();
    }

    protected void txtCapacidadInstalada_TextChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grvProductos.Rows.Count; i++)
        {
            if (drpPlanta.SelectedItem.Text == "PP") // cambiar esto por la configuración del código de PP
            {
                if (((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text != "" && txtCapacidadInstalada.Text != "")
                {
                    grvProductos.Rows[i].Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[6].Controls[1]).Text = (decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text)).ToString();
                }
                else
                {
                    grvProductos.Rows[i].Cells[2].Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text = "";
                }
            }
            if (drpPlanta.SelectedItem.Text == "PP2") // cambiar esto por la configuración del código de PP
            {
                if (((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text != "" && txtCapacidadInstalada.Text != "" && txtCapacidadInstalada.Text != "0")
                {
                    grvProductos.Rows[i].Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text =
                        Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                                           (100 - decimal.Parse(txtTolerancia.Text)) / 100, 
                                                                                           int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[6].Controls[1]).Text = (decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text)).ToString();
                }
                else
                {
                    grvProductos.Rows[i].Cells[2].Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text = "";
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text = "";
                }
            }
        }
    }

    protected void txtVelocidadTrabajo_TextChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grvProductos.Rows.Count; i++)
        {
            if (drpPlanta.SelectedItem.Text == "PP") // cambiar esto por la configuración del código de PP
            {
                if (txtCapacidadInstalada.Text != "" && !string.IsNullOrWhiteSpace(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text))
                    grvProductos.Rows[i].Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                else
                    grvProductos.Rows[i].Cells[2].Text = "";
                if (!string.IsNullOrWhiteSpace(((TextBox)sender).Text))
                {
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                            (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                            int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                            (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                            int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                            (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                            int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[6].Controls[1]).Text = (decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text)).ToString();

                }
            }
            if (drpPlanta.SelectedItem.Text == "PP2") // cambiar esto por la configuración del código de PP
            {
                if (txtCapacidadInstalada.Text != "" && !string.IsNullOrWhiteSpace(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text) && txtCapacidadInstalada.Text != "0")
                    grvProductos.Rows[i].Cells[2].Text = string.Format("{0:p}", decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text) / decimal.Parse(txtCapacidadInstalada.Text));
                else
                    grvProductos.Rows[i].Cells[2].Text = "";
                if (!string.IsNullOrWhiteSpace(((TextBox)sender).Text))
                {
                    ((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT1(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                             (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                             int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT2(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                            (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                            int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text = Math.Floor(ServicioProMaquina.CalcularCapacidadProduccionMaquinaT3(decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[1].Controls[1]).Text),
                                                                            (100 - decimal.Parse(txtTolerancia.Text)) / 100,
                                                                            int.Parse(((Label)grvProductos.Rows[i].Cells[0].Controls[3]).Text))).ToString();
                    ((TextBox)grvProductos.Rows[i].Cells[6].Controls[1]).Text = (decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[3].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[4].Controls[1]).Text) +
                                                                                 decimal.Parse(((TextBox)grvProductos.Rows[i].Cells[5].Controls[1]).Text)).ToString();

                }
            }
        }
    }

    protected void txtCapacidad_TextChanged(object sender, EventArgs e)
    {
        int _capacidadT1 = 0;
        int _capacidadT2 = 0;
        int _capacidadT3 = 0;
        TableRow _linea = (TableRow)((TableCell)((TextBox)sender).Parent).Parent;

        int.TryParse(((TextBox)_linea.Cells[3].Controls[1]).Text, out _capacidadT1);
        int.TryParse(((TextBox)_linea.Cells[4].Controls[1]).Text, out _capacidadT2);
        int.TryParse(((TextBox)_linea.Cells[5].Controls[1]).Text, out _capacidadT3);

        ((TextBox)_linea.Cells[6].Controls[1]).Text = string.Format("{0:n0}", _capacidadT1 + _capacidadT2 + _capacidadT3);
    }
}