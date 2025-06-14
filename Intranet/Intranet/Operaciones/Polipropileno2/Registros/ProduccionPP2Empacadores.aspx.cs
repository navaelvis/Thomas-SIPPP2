using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Polipropileno2_ProduccionPP2Empacadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de producción de PP2" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPP.Substring(0, 1) == "1")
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

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();

            #region Llenado de listas y combos
            Session.Add("dtTrabajadores", conZupla.ObtenerTrabajadores());
            DataTable dtTrabajadores = (DataTable)Session["dtTrabajadores"];
            genConfiguracion _configuracion = (genConfiguracion)Application["genConfiguracion"];

            LlenarListasDeCasusasYEmpacadores();

            drpMaquina.DataSource = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5);
            drpMaquina.DataTextField = "nombre";
            drpMaquina.DataValueField = "id";
            drpMaquina.DataBind();
            drpMaquina.Items.Insert(0, new ListItem("Seleccione..."));
            drpMaquina.SelectedIndex = 0;

            foreach (DataRow linea in dtTrabajadores.Rows)
            {
                DateTime _fechaDesactivacion;
                DateTime.TryParse(linea["fechaDesactivacion"].ToString(), out _fechaDesactivacion);
                if (linea["idRol"].ToString() == "4" && linea["idPlanta"].ToString() == "5" && ((bool)linea["activo"] || _fechaDesactivacion >= DateTime.Parse(txtFecha.Text)))
                {
                    drpSupervisorT1.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                    drpSupervisorT2.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                    drpSupervisorT3.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                }

                if (linea["idRol"].ToString() == "2" && linea["idPlanta"].ToString() == "5" && ((bool)linea["activo"] || _fechaDesactivacion >= DateTime.Parse(txtFecha.Text)))
                {
                    drpOperadorT1.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                    drpOperadorT2.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                    drpOperadorT3.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                }
            }
            drpSupervisorT1.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT2.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT3.Items.Insert(0, new ListItem("Seleccione..."));

            drpSupervisorT1.SelectedIndex = _configuracion != null ? drpSupervisorT1.Items.IndexOf(drpSupervisorT1.Items.FindByValue(_configuracion.IdSupervisorTurno1PS.ToString())) : 0;
            drpSupervisorT2.SelectedIndex = _configuracion != null ? drpSupervisorT2.Items.IndexOf(drpSupervisorT2.Items.FindByValue(_configuracion.IdSupervisorTurno2PP.ToString())) : 0;
            drpSupervisorT3.SelectedIndex = _configuracion != null ? drpSupervisorT3.Items.IndexOf(drpSupervisorT3.Items.FindByValue(_configuracion.IdSupervisorTurno3PP.ToString())) : 0;

            drpOperadorT1.Items.Insert(0, new ListItem("Seleccione..."));
            drpOperadorT2.Items.Insert(0, new ListItem("Seleccione..."));
            drpOperadorT3.Items.Insert(0, new ListItem("Seleccione..."));
            #endregion

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
            dt.Rows.Add("1", "");
            grvPesajesT1.DataSource = dt;
            grvPesajesT1.DataBind();
            grvPesajesT2.DataSource = dt;
            grvPesajesT2.DataBind();
            grvPesajesT3.DataSource = dt;
            grvPesajesT3.DataBind();

            /////// agregar los scripts //////
            txtPesoPromT1.Attributes.Add("OnKeyPress", "txtPesoPromT1_KeyPress()");
            txtPesoPromT2.Attributes.Add("OnKeyPress", "txtPesoPromT2_KeyPress()");
            txtPesoPromT3.Attributes.Add("OnKeyPress", "txtPesoPromT3_KeyPress()");

            //txtPesoT1.Attributes.Add("OnKeyPress", "txtPesoT1_KeyPress()");
            //txtFecha.Focus();
        }
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        popCalFecha.Cancel();
        if (txtFecha.Text == "__/__/____")
            txtFecha.Focus();
        else
            drpMaquina.Focus();
        //CargarProduccionPorFechaMaquina();
        //CargarProductosPorMaquina();
    }

    protected void drpMaquina_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime fecha;
        if (DateTime.TryParse(txtFecha.Text, out fecha))
        {
            CargarProductosPorMaquina();
            CargarProduccionPorFechaMaquina();
        }
        drpMaquina.Focus();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProduccionPP.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtFecha.Text == "" || drpMaquina.SelectedIndex < 0)
        {
            lblInfo.Text = "Verifique los datos de fecha y máquina.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
        //else if (txtProduccionT1.Text == "" && txtProduccionT2.Text == "" && txtProduccionT3.Text == "")
        //{
        //    lblInfo.Text = "Ingrese al menos un registro de producción para un turno.";
        //    lblInfo.ForeColor = System.Drawing.Color.Red;
        //}
        else if (!ValidarCausasParada())
        {

        }
        else
        {
            List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 5, conZupla);
            if (txtProduccionT1.Text != "")
            {
                if (drpProductoT1.SelectedIndex > 0 && drpOperadorT1.SelectedIndex > 0 && drpSupervisorT1.SelectedIndex > 0)
                {
                    ProcesarTurno(_producciones.Where(pro => pro.IdTurno == 1).ToList(), drpProductoT1, drpOperadorT1, drpSupervisorT1, txtProduccionT1, txtPesoPromT1, grvEmpacadoresT1, grvCausasT1, grvPesajesT1, 1);
                }
            }
            if (txtProduccionT2.Text != "")
            {
                if (drpProductoT2.SelectedIndex > 0 && drpOperadorT2.SelectedIndex > 0 && drpSupervisorT2.SelectedIndex > 0)
                {
                    ProcesarTurno(_producciones.Where(pro => pro.IdTurno == 3).ToList(), drpProductoT2, drpOperadorT2, drpSupervisorT2, txtProduccionT2, txtPesoPromT2, grvEmpacadoresT2, grvCausasT2, grvPesajesT2, 3);
                }
            }
            if (txtProduccionT3.Text != "")
            {
                if (drpProductoT3.SelectedIndex > 0 && drpOperadorT3.SelectedIndex > 0 && drpSupervisorT3.SelectedIndex > 0)
                {
                    ProcesarTurno(_producciones.Where(pro => pro.IdTurno == 4).ToList(), drpProductoT3, drpOperadorT3, drpSupervisorT3, txtProduccionT3, txtPesoPromT3, grvEmpacadoresT3, grvCausasT3, grvPesajesT3, 4);
                }
            }

            //// prodcede a guardar el registro de causas de parada
            proProduccion _produccion = new proProduccion();
            if (grvCausasT1.Rows.Count > 0 && txtProduccionT1.Text != "")
            {
                _produccion = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 5, conZupla).Where(pro => pro.IdTurno == 1 && pro.IdMaquina == Int32.Parse(drpMaquina.SelectedValue)).First();
                MetodosProduccionParada.BorrarPorIdProduccion(_produccion.Id, conZupla);
                foreach (GridViewRow _causa in grvCausasT1.Rows)
                {

                    proProduccionParada _parada = new proProduccionParada
                    {
                        IdProduccion = _produccion.Id,
                        IdCausaParada = int.Parse(((LinkButton)_causa.Cells[0].Controls[1]).Text),
                        HoraParada = ((TextBox)_causa.Cells[2].Controls[1]).Text != "" ?
                                     new DateTime(2000, 1, 1,
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(0, ((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":"))),
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":") + 1)),
                                                  0) : (DateTime?)null,
                        TiempoParada = int.Parse(((TextBox)_causa.Cells[3].Controls[1]).Text),
                        CajasAfectadas = int.Parse(_causa.Cells[4].Text),
                        Observacion = ((TextBox)_causa.Cells[5].Controls[1]).Text
                    };
                    MetodosProduccionParada.Insertar(_parada, conZupla);

                    lblInfo.Text = "Registro ingresado con éxito.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;
                }
            }

            if (grvCausasT2.Rows.Count > 0 && txtProduccionT1.Text != "")
            {
                _produccion = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 5, conZupla).Where(pro => pro.IdTurno == 3 && pro.IdMaquina == Int32.Parse(drpMaquina.SelectedValue)).First();
                MetodosProduccionParada.BorrarPorIdProduccion(_produccion.Id, conZupla);
                foreach (GridViewRow _causa in grvCausasT2.Rows)
                {
                    proProduccionParada _parada = new proProduccionParada
                    {
                        IdProduccion = _produccion.Id,
                        IdCausaParada = int.Parse(((LinkButton)_causa.Cells[0].Controls[1]).Text),
                        HoraParada = ((TextBox)_causa.Cells[2].Controls[1]).Text != "" ?
                                     new DateTime(2000, 1, 1,
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(0, ((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":"))),
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":") + 1)),
                                                  0) : (DateTime?)null,
                        TiempoParada = int.Parse(((TextBox)_causa.Cells[3].Controls[1]).Text),
                        CajasAfectadas = int.Parse(_causa.Cells[4].Text),
                        Observacion = ((TextBox)_causa.Cells[5].Controls[1]).Text
                    };
                    MetodosProduccionParada.Insertar(_parada, conZupla);

                    lblInfo.Text = "Registro ingresado con éxito.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;
                }
            }

            if (grvCausasT3.Rows.Count > 0 && txtProduccionT1.Text != "")
            {
                _produccion = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 5, conZupla).Where(pro => pro.IdTurno == 4 && pro.IdMaquina == Int32.Parse(drpMaquina.SelectedValue)).First();
                MetodosProduccionParada.BorrarPorIdProduccion(_produccion.Id, conZupla);
                foreach (GridViewRow _causa in grvCausasT3.Rows)
                {
                    proProduccionParada _parada = new proProduccionParada
                    {
                        IdProduccion = _produccion.Id,
                        IdCausaParada = int.Parse(((LinkButton)_causa.Cells[0].Controls[1]).Text),
                        HoraParada = ((TextBox)_causa.Cells[2].Controls[1]).Text != "" ? 
                                     new DateTime(2000, 1, 1,
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(0, ((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":"))),
                                                  int.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text.Substring(((TextBox)_causa.Cells[2].Controls[1]).Text.IndexOf(":") + 1)),
                                                  0) : (DateTime?)null,
                        TiempoParada = int.Parse(((TextBox)_causa.Cells[3].Controls[1]).Text),
                        CajasAfectadas = int.Parse(_causa.Cells[4].Text),
                        Observacion = ((TextBox)_causa.Cells[5].Controls[1]).Text
                    };
                    MetodosProduccionParada.Insertar(_parada, conZupla);

                    lblInfo.Text = "Registro ingresado con éxito.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

    }

    protected void lstExtCausasT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarCausaParada(grvCausasT1, lstExtCausasT1);
    }

    protected void lstExtCausasT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarCausaParada(grvCausasT2, lstExtCausasT2);
    }

    protected void lstExtCausasT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarCausaParada(grvCausasT3, lstExtCausasT3);
    }

    protected void grvCausasT1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        QuitarCausaParada(grvCausasT1, lstExtCausasT1, e);
    }

    protected void grvCausasT2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        QuitarCausaParada(grvCausasT2, lstExtCausasT2, e);
    }

    protected void grvCausasT3_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        QuitarCausaParada(grvCausasT3, lstExtCausasT3, e);
    }

    protected void drpEmpacadoresT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarEmpacador(grvEmpacadoresT1, drpEmpacadoresT1);
    }

    protected void drpEmpacadoresT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarEmpacador(grvEmpacadoresT2, drpEmpacadoresT2);
    }

    protected void drpEmpacadoresT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarEmpacador(grvEmpacadoresT3, drpEmpacadoresT3);
    }

    protected void lnkNombreT1_Click(object sender, EventArgs e)
    {
        QuitarEmpacador(sender, grvEmpacadoresT1, drpEmpacadoresT1, txtProduccionT1);
    }

    protected void lnkNombreT2_Click(object sender, EventArgs e)
    {
        QuitarEmpacador(sender, grvEmpacadoresT2, drpEmpacadoresT2, txtProduccionT2);
    }

    protected void lnkNombreT3_Click(object sender, EventArgs e)
    {
        QuitarEmpacador(sender, grvEmpacadoresT3, drpEmpacadoresT3, txtProduccionT3);
    }

    protected void txtProduccionT1_TextChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvEmpacadoresT1.Rows)
        {
            ((TextBox)_linea.Cells[1].Controls[1]).Text = Math.Round(decimal.Parse(txtProduccionT1.Text) / grvEmpacadoresT1.Rows.Count, 2).ToString();
        }
        txtPesoPromT1.Focus();
    }

    protected void txtProduccionT2_TextChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvEmpacadoresT2.Rows)
        {
            ((TextBox)_linea.Cells[1].Controls[1]).Text = Math.Round(decimal.Parse(txtProduccionT2.Text) / grvEmpacadoresT2.Rows.Count, 2).ToString();
        }
        txtPesoPromT2.Focus();
    }

    protected void txtProduccionT3_TextChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvEmpacadoresT3.Rows)
        {
            ((TextBox)_linea.Cells[1].Controls[1]).Text = Math.Round(decimal.Parse(txtProduccionT3.Text) / grvEmpacadoresT3.Rows.Count, 2).ToString();
        }
        txtPesoPromT3.Focus();
    }

    protected void txtCajasProducidasT1_TextChanged(object sender, EventArgs e)
    {
        CalcularProduccionDesdeEmpacador(grvEmpacadoresT1, txtProduccionT1, sender);
    }

    protected void txtCajasProducidasT2_TextChanged(object sender, EventArgs e)
    {
        CalcularProduccionDesdeEmpacador(grvEmpacadoresT2, txtProduccionT2, sender);
    }

    protected void txtCajasProducidasT3_TextChanged(object sender, EventArgs e)
    {
        CalcularProduccionDesdeEmpacador(grvEmpacadoresT3, txtProduccionT3, sender);
    }

    private void AgregarCausaParada(GridView pGrv, ListBox pLst)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("id");
        dt.Columns.Add("codigoCausaParada");
        dt.Columns.Add("cajasAfectadas");
        dt.Columns.Add("horaParada");
        dt.Columns.Add("tiempoParada");
        dt.Columns.Add("observacion");
        foreach (GridViewRow fila in pGrv.Rows)
        {
            dt.Rows.Add(((LinkButton)fila.Cells[0].Controls[1]).Text,
                        TraducirHTML(fila.Cells[1].Text),
                        fila.Cells[4].Text != "&nbsp;" ? fila.Cells[4].Text : "",
                        ((TextBox)fila.Cells[2].Controls[1]).Text,
                        ((TextBox)fila.Cells[3].Controls[1]).Text,
                        ((TextBox)fila.Cells[5].Controls[1]).Text);
        }
        dt.Rows.Add(pLst.SelectedItem.Value, pLst.SelectedItem.Text, "");
        pGrv.DataSource = dt;
        pGrv.DataBind();
        pGrv.Rows[pGrv.Rows.Count - 1].Cells[2].Controls[1].Focus();

        pLst.Items.Remove(pLst.SelectedItem); 
        //DataTable dt = new DataTable();
        //dt.Columns.Add("id");
        //dt.Columns.Add("codigoCausaParada");
        //dt.Columns.Add("cajasAfectadas");
        //foreach (GridViewRow fila in pGrv.Rows)
        //{
        //    dt.Rows.Add(((LinkButton)fila.Cells[0].Controls[1]).Text, TraducirHTML(fila.Cells[1].Text), ((TextBox)fila.Cells[2].Controls[1]).Text);
        //}
        //dt.Rows.Add(pLst.SelectedItem.Value, pLst.SelectedItem.Text, "");
        //pGrv.DataSource = dt;
        //pGrv.DataBind();
        //pGrv.Rows[pGrv.Rows.Count - 1].Cells[2].Controls[1].Focus();

        //pLst.Items.Remove(pLst.SelectedItem);
    }

    private void QuitarCausaParada(GridView pGrv, ListBox pLst, GridViewCommandEventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("id");
        dt.Columns.Add("codigoCausaParada");
        dt.Columns.Add("cajasAfectadas");
        dt.Columns.Add("horaParada");
        dt.Columns.Add("tiempoParada");
        dt.Columns.Add("observacion");
        foreach (GridViewRow fila in pGrv.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text != e.CommandArgument.ToString())
                dt.Rows.Add(((LinkButton)fila.Cells[0].Controls[1]).Text,
                            TraducirHTML(fila.Cells[1].Text),
                            fila.Cells[4].Text != "&nbsp;" ? fila.Cells[4].Text : "",
                            ((TextBox)fila.Cells[2].Controls[1]).Text,
                            ((TextBox)fila.Cells[3].Controls[1]).Text,
                            ((TextBox)fila.Cells[5].Controls[1]).Text);
            else
            {
                bool agregado = false;
                for (int i = 0; i < pLst.Items.Count; i++)
                {
                    if (pLst.Items[i].Text.CompareTo(e.CommandName.ToString()) > 0)
                    {
                        pLst.Items.Insert(i, new ListItem(e.CommandName, e.CommandArgument.ToString()));
                        pLst.SelectedIndex = -1;
                        agregado = true;
                        break;
                    }
                }
                if (!agregado)
                {
                    pLst.Items.Add(new ListItem(e.CommandName, e.CommandArgument.ToString()));
                    pLst.SelectedIndex = -1;
                }
            }
        }
        pGrv.DataSource = dt;
        pGrv.DataBind();
        //DataTable dt = new DataTable();
        //dt.Columns.Add("id");
        //dt.Columns.Add("codigoCausaParada");
        //dt.Columns.Add("cajasAfectadas");
        //foreach (GridViewRow fila in pGrv.Rows)
        //{
        //    if (((LinkButton)fila.Cells[0].Controls[1]).Text != e.CommandArgument.ToString())
        //        dt.Rows.Add(((LinkButton)fila.Cells[0].Controls[1]).Text, TraducirHTML(fila.Cells[1].Text), ((TextBox)fila.Cells[2].Controls[1]).Text);
        //    else
        //    {
        //        bool agregado = false;
        //        for (int i = 0; i < pLst.Items.Count; i++)
        //        {
        //            if (pLst.Items[i].Text.CompareTo(e.CommandName.ToString()) > 0)
        //            {
        //                pLst.Items.Insert(i, new ListItem(e.CommandName, e.CommandArgument.ToString()));
        //                pLst.SelectedIndex = -1;
        //                agregado = true;
        //                break;
        //            }
        //        }
        //        if (!agregado)
        //        {
        //            pLst.Items.Add(new ListItem(e.CommandName, e.CommandArgument.ToString()));
        //            pLst.SelectedIndex = -1;
        //        }
        //    }
        //}
        //pGrv.DataSource = dt;
        //pGrv.DataBind();
    }

    private void CalcularProduccionDesdeEmpacador(GridView pGrv, TextBox pTxtProduccion, object sender)
    {
        //((TextBox)sender).Text = ((TextBox)sender).Text.Replace('.', ',');
        //float _totalProduccionT1 = 0;
        //foreach (GridViewRow _linea in pGrv.Rows)
        //{
        //    float _cajas = 0;
        //    if (float.TryParse(((TextBox)_linea.Cells[1].Controls[1]).Text, out _cajas))
        //        _totalProduccionT1 += _cajas;
        //}
        //pTxtProduccion.Text = _totalProduccionT1.ToString();
        //pTxtProduccion.Focus();

        if (((GridViewRow)((DataControlFieldCell)((TextBox)sender).Parent).Parent).RowIndex < pGrv.Rows.Count - 1)
        {
            pGrv.Rows[((GridViewRow)((DataControlFieldCell)((TextBox)sender).Parent).Parent).RowIndex + 1].Cells[1].Controls[1].Focus();
        }
        else
        {
            pGrv.Rows[0].Cells[1].Controls[1].Focus();
        }
    }

    private void AgregarEmpacador(GridView pGrv, DropDownList pDrp)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text, ((Label)_linea.Cells[0].Controls[3]).Text, ((TextBox)_linea.Cells[1].Controls[1]).Text);
        }
        dt.Rows.Add(pDrp.SelectedItem.Text, pDrp.SelectedItem.Value);
        pGrv.DataSource = dt;
        pGrv.DataBind();
        pDrp.Items.Remove(pDrp.SelectedItem);
        pDrp.Focus();
    }

    private void QuitarEmpacador(object sender, GridView pGrv, DropDownList pDrp, TextBox pTxtProduccion)
    {
        foreach (ListItem _empacador in pDrp.Items)
        {
            if (_empacador.Text != "Seleccione...")
            {
                if (_empacador.Text.CompareTo(((LinkButton)sender).Text) > 0)
                {
                    pDrp.Items.Insert(pDrp.Items.IndexOf(_empacador), new ListItem(((LinkButton)sender).Text,
                                                                                                           ((Label)((LinkButton)sender).Parent.Controls[3]).Text));
                    DataTable dt = new DataTable();
                    dt.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
                    foreach (GridViewRow _linea in pGrv.Rows)
                    {
                        if (_linea.RowIndex != ((GridViewRow)((DataControlFieldCell)((LinkButton)sender).Parent).Parent).RowIndex)
                            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text, ((Label)_linea.Cells[0].Controls[3]).Text, ((TextBox)_linea.Cells[1].Controls[1]).Text);
                    }
                    pGrv.DataSource = dt;
                    pGrv.DataBind();
                    //decimal _totalProduccion = 0;
                    //decimal _aux = 0;
                    //foreach (GridViewRow _linea in pGrv.Rows)
                    //{
                    //    if (decimal.TryParse(((TextBox)_linea.Cells[1].Controls[1]).Text, out _aux))
                    //        _totalProduccion += _aux;
                    //}
                    //pTxtProduccion.Text = Math.Floor(_totalProduccion).ToString();
                    pDrp.Focus();
                    return;
                }
            }
        }
        pDrp.Items.Add(new ListItem(((LinkButton)sender).Text, ((Label)((LinkButton)sender).Parent.Controls[3]).Text));
        DataTable dt2 = new DataTable();
        dt2.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            if (_linea.RowIndex != ((GridViewRow)((DataControlFieldCell)((LinkButton)sender).Parent).Parent).RowIndex)
                dt2.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text, ((Label)_linea.Cells[0].Controls[3]).Text, ((TextBox)_linea.Cells[1].Controls[1]).Text);
        }
        pGrv.DataSource = dt2;
        pGrv.DataBind();
        //decimal _totalProduccion2 = 0;
        //decimal _aux2 = 0;
        //foreach (GridViewRow _linea in pGrv.Rows)
        //{
        //    if (decimal.TryParse(((TextBox)_linea.Cells[1].Controls[1]).Text, out _aux2))
        //        _totalProduccion2 += _aux2;
        //}
        //pTxtProduccion.Text = Math.Floor(_totalProduccion2).ToString();
        pDrp.Focus();
    }

    private string TraducirHTML(string pCadena)
    {
        string res = "";
        if (pCadena.IndexOf("&#225;") > 0)
            res = pCadena.Replace("&#225;", "á");
        else if (pCadena.IndexOf("&#233;") > 0)
            res = pCadena.Replace("&#233;", "é");
        else if (pCadena.IndexOf("&#237;") > 0)
            res = pCadena.Replace("&#237;", "í");
        else if (pCadena.IndexOf("&#243;") > 0)
            res = pCadena.Replace("&#243;", "ó");
        else if (pCadena.IndexOf("&#250;") > 0)
            res = pCadena.Replace("&#250;", "ú");
        else
            res = pCadena;

        if (res.IndexOf("&#") > 0)
            res = TraducirHTML(res);

        return res;
    }

    private void CargarProduccionPorFechaMaquina()
    {
        genConfiguracion _configuracion = (genConfiguracion)Application["genConfiguracion"];
        LimpiarFormulario();
        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha) && drpMaquina.SelectedIndex > 0)
        {
            List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(_fecha, 5, conZupla).Where(pro => pro.IdMaquina == Int32.Parse(drpMaquina.SelectedValue)).ToList();
            if (_producciones.Count == 0)
            {

            }
            else
            {
                List<Tuple<int, decimal>> _pesosProm = new List<Tuple<int,decimal>>();
                try
                {
                    _pesosProm = MetodosPesoProm.CalcularPesosPromedio(_producciones.Select(pro => pro.Id).ToList(), conZupla);
                    lblInfo.Text = "";
                }
                catch
                {
                    lblInfo.Text = "Revise por favor los datos de peso promedio de la fecha seleccionada.";
                }

                foreach (proProduccion _produccion in _producciones)
                {
                    if (_produccion.IdTurno == 1)
                    {
                        drpProductoT1.SelectedIndex = drpProductoT1.Items.IndexOf(drpProductoT1.Items.FindByValue(_produccion.IdProducto.ToString()));
                        drpSupervisorT1.SelectedIndex = _produccion.IdSupervisor != null ? drpSupervisorT1.Items.IndexOf(drpSupervisorT1.Items.FindByValue(_produccion.IdSupervisor.ToString())) :
                            (_configuracion != null ? drpSupervisorT1.Items.IndexOf(drpSupervisorT1.Items.FindByValue(_configuracion.IdSupervisorTurno1PP.ToString())) : 0);
                        drpOperadorT1.SelectedIndex = drpOperadorT1.Items.IndexOf(drpOperadorT1.Items.FindByValue(_produccion.IdOperador.ToString()));
                        txtProduccionT1.Text = _produccion.CajasBulto.ToString();
                        //txtPesoPromT1.Text = _produccion.Peso.HasValue ? _produccion.Peso.Value.ToString() : "";
                        txtPesoPromT1.Text = _pesosProm.Any(pes => pes.Item1 == _produccion.Id) ? Math.Round(_pesosProm.Where(pes => pes.Item1 == _produccion.Id).Select(pes => pes.Item2).Single(), 2).ToString() : "";

                        DataTable dt = new DataTable();
                        dt.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
                        List<proProduccionEmpacador> _empacadores = MetodosProduccionEmpacador.BuscarEmpacadoresPorProduccion(_produccion.Id, conZupla);
                        foreach (proProduccionEmpacador _empacador in _empacadores)
                        {
                            dt.Rows.Add(MetodosTrabajador.Buscar(_empacador.IdTrabajador, conZupla).Nombre, _empacador.IdTrabajador.ToString(), _empacador.CajasProducidas.HasValue ? _empacador.CajasProducidas.ToString() : "");
                            
                            drpEmpacadoresT1.Items.Remove(drpEmpacadoresT1.Items.FindByValue(_empacador.IdTrabajador.ToString()));
                        }
                        grvEmpacadoresT1.DataSource = dt;
                        grvEmpacadoresT1.DataBind();

                        DataTable dt3 = new DataTable();
                        dt3.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
                        List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                        foreach (proPesoPromedio _pesaje in _pesoPromedio)
                        {
                            dt3.Rows.Add(_pesaje.Pesaje, _pesaje.Peso);
                        }
                        dt3.Rows.Add(_pesoPromedio.Count + 1, "");
                        grvPesajesT1.DataSource = dt3;
                        grvPesajesT1.DataBind();

                        List<proProduccionParada> _causasParada = MetodosProduccionParada.BuscarCausasParadaPorProduccion(_produccion.Id, conZupla);
                        if (_causasParada.Count > 0)
                        {
                            DataTable dt2 = new DataTable();
                            dt2.Columns.Add("id");
                            dt2.Columns.Add("codigoCausaParada");
                            dt2.Columns.Add("cajasAfectadas");
                            dt2.Columns.Add("horaParada");
                            dt2.Columns.Add("tiempoParada");
                            dt2.Columns.Add("observacion");
                            foreach (proProduccionParada _causa in _causasParada)
                            {
                                dt2.Rows.Add(_causa.IdCausaParada,
                                             MetodosCausaParada.Buscar(_causa.IdCausaParada, conZupla).CodigoCausaParada,
                                             _causa.CajasAfectadas,
                                             _causa.HoraParada.HasValue ? _causa.HoraParada.Value.ToString("HH:mm") : "",
                                             _causa.TiempoParada,
                                             _causa.Observacion);
                                lstExtCausasT1.Items.Remove(lstExtCausasT1.Items.FindByValue(_causa.IdCausaParada.ToString()));
                            }
                            grvCausasT1.DataSource = dt2;
                            grvCausasT1.DataBind();
                        }
                    }
                    else if (_produccion.IdTurno == 3)
                    {
                        drpProductoT2.SelectedIndex = drpProductoT2.Items.IndexOf(drpProductoT2.Items.FindByValue(_produccion.IdProducto.ToString()));
                        drpSupervisorT2.SelectedIndex = _produccion.IdSupervisor != null ? drpSupervisorT2.Items.IndexOf(drpSupervisorT2.Items.FindByValue(_produccion.IdSupervisor.ToString())) :
                            (_configuracion != null ? drpSupervisorT2.Items.IndexOf(drpSupervisorT2.Items.FindByValue(_configuracion.IdSupervisorTurno2PP.ToString())) : 0);
                        drpOperadorT2.SelectedIndex = drpOperadorT2.Items.IndexOf(drpOperadorT2.Items.FindByValue(_produccion.IdOperador.ToString()));
                        txtProduccionT2.Text = _produccion.CajasBulto.ToString();
                        //txtPesoPromT2.Text = _produccion.Peso.HasValue ? _produccion.Peso.Value.ToString() : "";
                        txtPesoPromT2.Text = _pesosProm.Any(pes => pes.Item1 == _produccion.Id) ? Math.Round(_pesosProm.Where(pes => pes.Item1 == _produccion.Id).Select(pes => pes.Item2).Single(), 2).ToString() : "";

                        DataTable dt = new DataTable();
                        dt.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
                        List<proProduccionEmpacador> _empacadores = MetodosProduccionEmpacador.BuscarEmpacadoresPorProduccion(_produccion.Id, conZupla);
                        foreach (proProduccionEmpacador _empacador in _empacadores)
                        {
                            dt.Rows.Add(MetodosTrabajador.Buscar(_empacador.IdTrabajador, conZupla).Nombre, _empacador.IdTrabajador.ToString(), _empacador.CajasProducidas.HasValue ? _empacador.CajasProducidas.ToString() : "");
                            //lstEmpacadoresT2.Items.Add(new ListItem(MetodosTrabajador.Buscar(_empacador.IdTrabajador, conZupla).Nombre, _empacador.IdTrabajador.ToString()));
                            //lstEmpacadoresT2.Visible = true;
                            drpEmpacadoresT2.Items.Remove(drpEmpacadoresT2.Items.FindByValue(_empacador.IdTrabajador.ToString()));
                            //lstExtEmpacadoresT2.Items.Remove(lstExtEmpacadoresT2.Items.FindByValue(_empacador.IdTrabajador.ToString()));
                        }
                        grvEmpacadoresT2.DataSource = dt;
                        grvEmpacadoresT2.DataBind();

                        DataTable dt3 = new DataTable();
                        dt3.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
                        List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                        foreach (proPesoPromedio _pesaje in _pesoPromedio)
                        {
                            dt3.Rows.Add(_pesaje.Pesaje, _pesaje.Peso);
                        }
                        dt3.Rows.Add(_pesoPromedio.Count + 1, "");
                        grvPesajesT2.DataSource = dt3;
                        grvPesajesT2.DataBind();

                        List<proProduccionParada> _causasParada = MetodosProduccionParada.BuscarCausasParadaPorProduccion(_produccion.Id, conZupla);
                        if (_causasParada.Count > 0)
                        {
                            DataTable dt2 = new DataTable();
                            dt2.Columns.Add("id");
                            dt2.Columns.Add("codigoCausaParada");
                            dt2.Columns.Add("cajasAfectadas");
                            dt2.Columns.Add("horaParada");
                            dt2.Columns.Add("tiempoParada");
                            dt2.Columns.Add("observacion");
                            foreach (proProduccionParada _causa in _causasParada)
                            {
                                dt2.Rows.Add(_causa.IdCausaParada,
                                             MetodosCausaParada.Buscar(_causa.IdCausaParada, conZupla).CodigoCausaParada,
                                             _causa.CajasAfectadas,
                                             _causa.HoraParada.HasValue ? _causa.HoraParada.Value.ToString("HH:mm") : "",
                                             _causa.TiempoParada,
                                             _causa.Observacion);
                                lstExtCausasT2.Items.Remove(lstExtCausasT2.Items.FindByValue(_causa.IdCausaParada.ToString()));
                            }
                            grvCausasT2.DataSource = dt2;
                            grvCausasT2.DataBind();
                        }
                    }
                    else if (_produccion.IdTurno == 4)
                    {
                        drpProductoT3.SelectedIndex = drpProductoT3.Items.IndexOf(drpProductoT3.Items.FindByValue(_produccion.IdProducto.ToString()));
                        drpSupervisorT3.SelectedIndex = _produccion.IdSupervisor != null ? drpSupervisorT3.Items.IndexOf(drpSupervisorT3.Items.FindByValue(_produccion.IdSupervisor.ToString())) :
                            (_configuracion != null ? drpSupervisorT3.Items.IndexOf(drpSupervisorT3.Items.FindByValue(_configuracion.IdSupervisorTurno3PP.ToString())) : 0);
                        drpOperadorT3.SelectedIndex = drpOperadorT3.Items.IndexOf(drpOperadorT3.Items.FindByValue(_produccion.IdOperador.ToString()));
                        txtProduccionT3.Text = _produccion.CajasBulto.ToString();
                        //txtPesoPromT3.Text = _produccion.Peso.HasValue ? _produccion.Peso.Value.ToString() : "";
                        txtPesoPromT3.Text = _pesosProm.Any(pes => pes.Item1 == _produccion.Id) ? Math.Round(_pesosProm.Where(pes => pes.Item1 == _produccion.Id).Select(pes => pes.Item2).Single(), 2).ToString() : "";

                        DataTable dt = new DataTable();
                        dt.Columns.AddRange(new DataColumn[] { new DataColumn("text"), new DataColumn("id"), new DataColumn("cajas") });
                        List<proProduccionEmpacador> _empacadores = MetodosProduccionEmpacador.BuscarEmpacadoresPorProduccion(_produccion.Id, conZupla);
                        foreach (proProduccionEmpacador _empacador in _empacadores)
                        {
                            dt.Rows.Add(MetodosTrabajador.Buscar(_empacador.IdTrabajador, conZupla).Nombre, _empacador.IdTrabajador.ToString(), _empacador.CajasProducidas.HasValue ? _empacador.CajasProducidas.ToString() : "");
                            //lstEmpacadoresT3.Items.Add(new ListItem(MetodosTrabajador.Buscar(_empacador.IdTrabajador, conZupla).Nombre, _empacador.IdTrabajador.ToString()));
                            //lstEmpacadoresT3.Visible = true;
                            drpEmpacadoresT3.Items.Remove(drpEmpacadoresT3.Items.FindByValue(_empacador.IdTrabajador.ToString()));
                            //lstExtEmpacadoresT3.Items.Remove(lstExtEmpacadoresT3.Items.FindByValue(_empacador.IdTrabajador.ToString()));
                        }
                        grvEmpacadoresT3.DataSource = dt;
                        grvEmpacadoresT3.DataBind();

                        DataTable dt3 = new DataTable();
                        dt3.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
                        List<proPesoPromedio> _pesoPromedio = MetodosPesoPromedio.BuscarPorProduccion(_produccion.Id, conZupla);
                        foreach (proPesoPromedio _pesaje in _pesoPromedio)
                        {
                            dt3.Rows.Add(_pesaje.Pesaje, _pesaje.Peso);
                        }
                        dt3.Rows.Add(_pesoPromedio.Count + 1, "");
                        grvPesajesT3.DataSource = dt3;
                        grvPesajesT3.DataBind();

                        List<proProduccionParada> _causasParada = MetodosProduccionParada.BuscarCausasParadaPorProduccion(_produccion.Id, conZupla);
                        if (_causasParada.Count > 0)
                        {
                            DataTable dt2 = new DataTable();
                            dt2.Columns.Add("id");
                            dt2.Columns.Add("codigoCausaParada");
                            dt2.Columns.Add("cajasAfectadas");
                            dt2.Columns.Add("horaParada");
                            dt2.Columns.Add("tiempoParada");
                            dt2.Columns.Add("observacion");
                            foreach (proProduccionParada _causa in _causasParada)
                            {
                                dt2.Rows.Add(_causa.IdCausaParada,
                                             MetodosCausaParada.Buscar(_causa.IdCausaParada, conZupla).CodigoCausaParada,
                                             _causa.CajasAfectadas,
                                             _causa.HoraParada.HasValue ? _causa.HoraParada.Value.ToString("HH:mm") : "",
                                             _causa.TiempoParada,
                                             _causa.Observacion);
                                lstExtCausasT1.Items.Remove(lstExtCausasT1.Items.FindByValue(_causa.IdCausaParada.ToString()));
                            }
                            grvCausasT3.DataSource = dt2;
                            grvCausasT3.DataBind();
                        }
                    }
                }
            }
        }
    }

    private void LimpiarFormulario()
    {
        genConfiguracion _configuracion = (genConfiguracion)Application["genConfiguracion"];

        drpProductoT1.SelectedIndex = 0;
        drpProductoT2.SelectedIndex = 0;
        drpProductoT3.SelectedIndex = 0;
        drpSupervisorT1.SelectedIndex = _configuracion != null ? drpSupervisorT1.Items.IndexOf(drpSupervisorT1.Items.FindByValue(_configuracion.IdSupervisorTurno1PP.ToString())) : 0;
        drpSupervisorT2.SelectedIndex = _configuracion != null ? drpSupervisorT2.Items.IndexOf(drpSupervisorT2.Items.FindByValue(_configuracion.IdSupervisorTurno2PP.ToString())) : 0;
        drpSupervisorT3.SelectedIndex = _configuracion != null ? drpSupervisorT3.Items.IndexOf(drpSupervisorT3.Items.FindByValue(_configuracion.IdSupervisorTurno3PP.ToString())) : 0;
        drpOperadorT1.SelectedIndex = 0;
        drpOperadorT2.SelectedIndex = 0;
        drpOperadorT3.SelectedIndex = 0;
        grvEmpacadoresT1.DataSource = null;
        grvEmpacadoresT1.DataBind();
        grvEmpacadoresT2.DataSource = null;
        grvEmpacadoresT2.DataBind();
        grvEmpacadoresT3.DataSource = null;
        grvEmpacadoresT3.DataBind();
        txtProduccionT1.Text = "";
        txtProduccionT2.Text = "";
        txtProduccionT3.Text = "";
        grvCausasT1.DataSource = null;
        grvCausasT2.DataSource = null;
        grvCausasT3.DataSource = null;
        grvCausasT1.DataBind();
        grvCausasT2.DataBind();
        grvCausasT3.DataBind();
        btnCancelarPesoPromT1_Click(null, null);
        btnCancelarPesoPromT2_Click(null, null);
        btnCancelarPesoPromT3_Click(null, null);
        lblInfo.Text = "";

        LlenarListasDeCasusasYEmpacadores();
    }

    private void LlenarListasDeCasusasYEmpacadores()
    {
        DataTable dtTrabajadores = Session["dtTrabajadores"] != null ? (DataTable)Session["dtTrabajadores"] : conZupla.ObtenerTrabajadores();
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

        lstExtCausasT1.Items.Clear();
        lstExtCausasT2.Items.Clear();
        lstExtCausasT3.Items.Clear();
        List<proCausaParada> _causasParada = MetodosCausaParada.ObtenerTodos(conZupla).OrderBy(cau => cau.CodigoCausaParada).ToList(); ;
        foreach (proCausaParada causa in _causasParada)
        {
            lstExtCausasT1.Items.Add(new ListItem(causa.CodigoCausaParada, causa.Id.ToString()));
            lstExtCausasT2.Items.Add(new ListItem(causa.CodigoCausaParada, causa.Id.ToString()));
            lstExtCausasT3.Items.Add(new ListItem(causa.CodigoCausaParada, causa.Id.ToString()));
        }

        drpEmpacadoresT1.Items.Clear();
        drpEmpacadoresT2.Items.Clear();
        drpEmpacadoresT3.Items.Clear();
        drpEmpacadoresT1.Items.Add("---------------PS-----------------");
        drpEmpacadoresT2.Items.Add("---------------PS-----------------");
        drpEmpacadoresT3.Items.Add("---------------PS-----------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdPlanta == 1 && tra.IdRol == 1 && (tra.Activo || tra.FechaDesactivacion >= DateTime.Parse(txtFecha.Text))).OrderBy(tra => tra.Nombre))
        {
            drpEmpacadoresT1.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT2.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT3.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
        }
        drpEmpacadoresT1.Items.Add("---------------PP-----------------");
        drpEmpacadoresT2.Items.Add("---------------PP-----------------");
        drpEmpacadoresT3.Items.Add("---------------PP-----------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdPlanta == 4 && tra.IdRol == 1 && (tra.Activo || tra.FechaDesactivacion >= DateTime.Parse(txtFecha.Text))).OrderBy(tra => tra.Nombre))
        {
            drpEmpacadoresT1.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT2.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT3.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
        }
        drpEmpacadoresT1.Items.Add("---------------PP2----------------");
        drpEmpacadoresT2.Items.Add("---------------PP2----------------");
        drpEmpacadoresT3.Items.Add("---------------PP2----------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdPlanta == 5 && tra.IdRol == 1 && (tra.Activo || tra.FechaDesactivacion >= DateTime.Parse(txtFecha.Text))).OrderBy(tra => tra.Nombre))
        {
            drpEmpacadoresT1.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT2.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            drpEmpacadoresT3.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
        }
        drpEmpacadoresT1.Items.Insert(0, new ListItem("Seleccione..."));
        drpEmpacadoresT2.Items.Insert(0, new ListItem("Seleccione..."));
        drpEmpacadoresT3.Items.Insert(0, new ListItem("Seleccione..."));
    }

    private bool ValidarCausasParada()
    {
        if (grvCausasT1.Rows.Count > 0 || grvCausasT2.Rows.Count > 0 || grvCausasT3.Rows.Count > 0)
        {
            for (int i = 0; i < i + 1; i++)
            {
                if (grvCausasT1.Rows.Count <= i && grvCausasT1.Rows.Count <= i && grvCausasT1.Rows.Count <= i)
                {
                    return true;
                }
                if (grvCausasT1.Rows.Count > i)
                {
                    if (((TextBox)grvCausasT1.Rows[i].Cells[3].Controls[1]).Text == "")
                    {
                        lblInfo.Text = "Verifique los datos de las causas de paradas de T1";
                        lblInfo.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }
                if (grvCausasT2.Rows.Count > i)
                {
                    if (((TextBox)grvCausasT2.Rows[i].Cells[3].Controls[1]).Text == "")
                    {
                        lblInfo.Text = "Verifique los datos de las causas de paradas de T2";
                        lblInfo.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }
                if (grvCausasT3.Rows.Count > i)
                {
                    if (((TextBox)grvCausasT3.Rows[i].Cells[3].Controls[1]).Text == "")
                    {
                        lblInfo.Text = "Verifique los datos de las causas de paradas de T3";
                        lblInfo.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }
            }
            return true;
        }
        else
            return true;
    }

    private void ProcesarTurno(List<proProduccion> pProducciones, DropDownList pDrpProducto, DropDownList pDrpOperador, DropDownList pDrpSupervisor, TextBox pTxtProduccion, TextBox pTxtPesoProm, GridView pGrvEmpacadores, GridView pGrvCausas, GridView pGrvPesaje, int pTurno)
    {
        if (pDrpProducto.SelectedIndex == 0 || pDrpOperador.SelectedIndex == 0 || pDrpSupervisor.SelectedIndex == 0)
        {
            lblInfo.Text = "Verifique los datos de producto, supervisor y operador";
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            proProduccion _produccion = pProducciones.FirstOrDefault(pro => pro.IdTurno == pTurno && pro.IdMaquina == Int32.Parse(drpMaquina.SelectedValue));
            if (_produccion != null)
            {
                _produccion.IdSupervisor = Int32.Parse(pDrpSupervisor.SelectedValue);
                _produccion.Fecha = DateTime.Parse(txtFecha.Text);
                _produccion.IdMaquina = Int32.Parse(drpMaquina.SelectedValue);
                _produccion.IdTurno = pTurno;
                _produccion.RealPlan = true;
                _produccion.IdPlanta = 5;
                _produccion.IdProducto = Int32.Parse(pDrpProducto.SelectedValue);
                _produccion.IdOperador = Int32.Parse(pDrpOperador.SelectedValue);
                _produccion.CajasBulto = Int32.Parse(pTxtProduccion.Text);
                _produccion.Peso = pTxtPesoProm.Text != "" ? Double.Parse(pTxtPesoProm.Text) : (double?)null;

                // borra los empacadores anteriores
                List<proProduccionEmpacador> _empacadores = MetodosProduccionEmpacador.BuscarEmpacadoresPorProduccion(_produccion.Id, conZupla);
                foreach (proProduccionEmpacador _empacador in _empacadores)
                {
                    MetodosProduccionEmpacador.Borrar(_empacador.IdProduccion, _empacador.IdTrabajador, conZupla);
                }

                // borra el pesaje para la fecha y el turno actual
                MetodosPesoPromedio.BorrarPorProduccion(_produccion.Id, conZupla);

                // borrar las causas anteriores
                List<proProduccionParada> _causasParada = MetodosProduccionParada.BuscarCausasParadaPorProduccion(_produccion.Id, conZupla);
                foreach (proProduccionParada _causa in _causasParada)
                {
                    MetodosProduccionParada.Borrar(_causa.Id, conZupla);
                }

                if (MetodosProduccion.Actualizar(_produccion, conZupla))
                {
                    proProduccion pro = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, conZupla);

                    foreach (GridViewRow _empacador in pGrvEmpacadores.Rows)
                    {
                        MetodosProduccionEmpacador.Insertar(new proProduccionEmpacador { IdProduccion = pro.Id, IdTrabajador = Int32.Parse(((Label)_empacador.Cells[0].Controls[3]).Text), CajasProducidas = Math.Round(decimal.Parse(((TextBox)_empacador.Cells[1].Controls[1]).Text), 2) }, conZupla);
                    }

                    foreach (GridViewRow _pesaje in pGrvPesaje.Rows)
                    {
                        if (((TextBox)_pesaje.Cells[1].Controls[1]).Text != "")
                            MetodosPesoPromedio.Insertar(new proPesoPromedio { IdProduccion = pro.Id, Pesaje = Int32.Parse(((LinkButton)_pesaje.Cells[0].Controls[1]).Text), Peso = Math.Round(decimal.Parse(((TextBox)_pesaje.Cells[1].Controls[1]).Text), 2) }, conZupla);
                    }

                    //foreach (GridViewRow _causa in pGrvCausas.Rows)
                    //{
                    //    MetodosProduccionParada.Insertar(new proProduccionParada { IdProduccion = pro.Id, IdCausaParada = Int32.Parse(((LinkButton)_causa.Cells[0].Controls[1]).Text), CajasAfectadas = Int32.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text) }, conZupla);
                    //}

                    lblInfo.Text = "Registro actualizado con éxito.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;
                }
            }
            else
            {
                _produccion = new proProduccion
                {
                    Fecha = DateTime.Parse(txtFecha.Text),
                    IdMaquina = Int32.Parse(drpMaquina.SelectedValue),
                    IdTurno = pTurno,
                    RealPlan = true,
                    IdPlanta = 5,
                    IdProducto = Int32.Parse(pDrpProducto.SelectedValue),
                    IdSupervisor = Int32.Parse(pDrpSupervisor.SelectedValue),
                    IdOperador = Int32.Parse(pDrpOperador.SelectedValue),
                    CajasBulto = Int32.Parse(pTxtProduccion.Text),
                    Peso = pTxtPesoProm.Text != "" ? double.Parse(pTxtPesoProm.Text) : (double?)null
                };

                try
                {
                    if (MetodosProduccion.Insertar(_produccion, conZupla))
                    {
                        proProduccion pro = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, conZupla);

                        foreach (GridViewRow _empacador in pGrvEmpacadores.Rows)
                        {
                            MetodosProduccionEmpacador.Insertar(new proProduccionEmpacador { IdProduccion = pro.Id, IdTrabajador = Int32.Parse(((Label)_empacador.Cells[0].Controls[3]).Text), CajasProducidas = Math.Round(decimal.Parse(((TextBox)_empacador.Cells[1].Controls[1]).Text), 2) }, conZupla);
                        }

                        foreach (GridViewRow _pesaje in pGrvPesaje.Rows)
                        {
                            if (((TextBox)_pesaje.Cells[1].Controls[1]).Text != "")
                                MetodosPesoPromedio.Insertar(new proPesoPromedio { IdProduccion = pro.Id, Pesaje = Int32.Parse(((LinkButton)_pesaje.Cells[0].Controls[1]).Text), Peso = Math.Round(decimal.Parse(((TextBox)_pesaje.Cells[1].Controls[1]).Text), 2) }, conZupla);
                        }

                        foreach (GridViewRow _causa in pGrvCausas.Rows)
                        {
                            MetodosProduccionParada.Insertar(new proProduccionParada { IdProduccion = pro.Id, IdCausaParada = Int32.Parse(((LinkButton)_causa.Cells[0].Controls[1]).Text), CajasAfectadas = Int32.Parse(((TextBox)_causa.Cells[2].Controls[1]).Text) }, conZupla);
                        }

                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                catch (Exception ex)
                {
                    lblInfo.Text = string.Format(Recursos.ErrorRegistrandoProduccion, ex.Message);
                    lblInfo.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }

    private void CargarProductosPorMaquina()
    {
        if (drpMaquina.SelectedIndex > 0)
        {
            List<int> _idsProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(mp => mp.IdMaquina.ToString() == drpMaquina.SelectedValue).Select(mp => mp.IdProducto).ToList();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductos.Contains(pro.Id)).ToList();
            if (_productos.Count > 0)
            {
                drpProductoT1.DataSource = _productos;
                drpProductoT1.DataTextField = "codigoProducto";
                drpProductoT1.DataValueField = "id";
                drpProductoT1.DataBind();
                drpProductoT1.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT1.SelectedIndex = 0;

                drpProductoT2.DataSource = _productos;
                drpProductoT2.DataTextField = "codigoProducto";
                drpProductoT2.DataValueField = "id";
                drpProductoT2.DataBind();
                drpProductoT2.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT2.SelectedIndex = 0;

                drpProductoT3.DataSource = _productos;
                drpProductoT3.DataTextField = "codigoProducto";
                drpProductoT3.DataValueField = "id";
                drpProductoT3.DataBind();
                drpProductoT3.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT3.SelectedIndex = 0;
            }
            else
            {
                drpProductoT1.Items.Clear();
                drpProductoT1.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT1.SelectedIndex = 0;

                drpProductoT2.Items.Clear();
                drpProductoT2.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT2.SelectedIndex = 0;

                drpProductoT3.Items.Clear();
                drpProductoT3.Items.Insert(0, new ListItem("Seleccione..."));
                drpProductoT3.SelectedIndex = 0;
            }
        }
    }

    private void CalcularPesoPromedio(GridView pGrv, Label pLblInfoPesaje, Label pLblPesoPromedio, TextBox pTxtPesoPromedio, AjaxControlToolkit.ModalPopupExtender pMod)
    {
        decimal _pesoTotal = 0;
        int _conteoPesos = 0;
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            if (((TextBox)_linea.Cells[1].Controls[1]).Text != "")
            {
                _conteoPesos += 1;
                decimal _peso = 0;
                if (decimal.TryParse(((TextBox)_linea.Cells[1].Controls[1]).Text, out _peso))
                {
                    _pesoTotal += _peso;
                    pLblInfoPesaje.Text = "";
                    pLblPesoPromedio.Text = Math.Round(_pesoTotal / _conteoPesos, 2).ToString();
                    pTxtPesoPromedio.Text = pLblPesoPromedio.Text;
                }
                else
                {
                    pLblInfoPesaje.Text = "Verifique los valores de los pesajes.";
                    pMod.Show();
                    return;
                }
            }
        }

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text, ((TextBox)_linea.Cells[1].Controls[1]).Text);
        }
        if (((TextBox)pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[1]).Text != "")
            dt.Rows.Add(pGrv.Rows.Count + 1, "");
        pGrv.DataSource = dt;
        pGrv.DataBind();

        pMod.Show();

        pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[1].Focus();
    }

    private void QuitarPesaje(Object sender, GridView pGrv, AjaxControlToolkit.ModalPopupExtender pMod)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
        int i = 1;
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).Text != ((LinkButton)sender).Text)
            {
                dt.Rows.Add(i, ((TextBox)_linea.Cells[1].Controls[1]).Text);
                i++;
            }

        }
        pGrv.DataSource = dt;
        pGrv.DataBind();

        pMod.Show();

        pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[1].Focus();
    }

    private void AgregarEventoKeyPress(GridViewRowEventArgs e, string pTurno)
    {
        if (e.Row.RowIndex >= 0)
            ((TextBox)e.Row.Cells[1].Controls[1]).Attributes.Add("OnKeyPress", "txtPeso" + pTurno + "_KeyPress(" + (e.Row.RowIndex + 2) + ")");
    }

    private void AgregarEventoKeyPressEmpacadores(GridViewRowEventArgs e, string pTurno)
    {
        if (e.Row.RowIndex >= 0)
            ((TextBox)e.Row.Cells[1].Controls[1]).Attributes.Add("OnKeyPress", "txtCajasProducidas" + pTurno + "_KeyPress(" + (e.Row.RowIndex + 2) + ")");
    }

    private void CancelarCargaPesoPromedio(GridView pGrv, Label pLblPesoPromedio, Label pLblInfoPesaje, TextBox pTxtPesoPromedio)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("pesaje"), new DataColumn("peso") });
        dt.Rows.Add("1", "");
        pGrv.DataSource = dt;
        pGrv.DataBind();
        pLblPesoPromedio.Text = "";
        pLblInfoPesaje.Text = "";
        pTxtPesoPromedio.Text = "";
    }

    protected void txtPesoT1_TextChanged(object sender, EventArgs e)
    {
        CalcularPesoPromedio(grvPesajesT1, lblInfoPesajeT1, lblPesoPromedioT1, txtPesoPromT1, modTxtPesoPromT1);
    }

    protected void txtPesoT2_TextChanged(object sender, EventArgs e)
    {
        CalcularPesoPromedio(grvPesajesT2, lblInfoPesajeT2, lblPesoPromedioT2, txtPesoPromT2, modTxtPesoPromT2);
    }

    protected void txtPesoT3_TextChanged(object sender, EventArgs e)
    {
        CalcularPesoPromedio(grvPesajesT3, lblInfoPesajeT3, lblPesoPromedioT3, txtPesoPromT3, modTxtPesoPromT3);
    }

    protected void lnkNumeroPesajeT1_Click(object sender, EventArgs e)
    {
        QuitarPesaje(sender, grvPesajesT1, modTxtPesoPromT1);
    }

    protected void lnkNumeroPesajeT2_Click(object sender, EventArgs e)
    {
        QuitarPesaje(sender, grvPesajesT2, modTxtPesoPromT2);
    }

    protected void lnkNumeroPesajeT3_Click(object sender, EventArgs e)
    {
        QuitarPesaje(sender, grvPesajesT3, modTxtPesoPromT3);
    }

    protected void grvPesajesT1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPress(e, "T1");
    }

    protected void grvPesajesT2_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPress(e, "T2");
    }

    protected void grvPesajesT3_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPress(e, "T3");
    }

    protected void btnCancelarPesoPromT1_Click(object sender, EventArgs e)
    {
        CancelarCargaPesoPromedio(grvPesajesT1, lblPesoPromedioT1, lblInfoPesajeT1, txtPesoPromT1);
    }

    protected void btnCancelarPesoPromT2_Click(object sender, EventArgs e)
    {
        CancelarCargaPesoPromedio(grvPesajesT2, lblPesoPromedioT2, lblInfoPesajeT2, txtPesoPromT2);
    }

    protected void btnCancelarPesoPromT3_Click(object sender, EventArgs e)
    {
        CancelarCargaPesoPromedio(grvPesajesT3, lblPesoPromedioT3, lblInfoPesajeT3, txtPesoPromT3);
    }

    protected void btnConsulta_Click(object sender, EventArgs e)
    {
        CargarProductosPorMaquina();
        CargarProduccionPorFechaMaquina();
    }

    protected void grvEmpacadoresT1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPressEmpacadores(e, "T1");
    }

    protected void grvEmpacadoresT2_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPressEmpacadores(e, "T2");
    }

    protected void grvEmpacadoresT3_RowCreated(object sender, GridViewRowEventArgs e)
    {
        AgregarEventoKeyPressEmpacadores(e, "T3");
    }

    protected void calFecha_SelectionChanged(object sender, EventArgs e)
    {
        if (calFecha.SelectedDate == null)
        {
            txtFecha.Focus();
            return;
        }
        txtFecha.Text = calFecha.SelectedDate.ToShortDateString();
        popCalFecha.Cancel();
        drpMaquina.Focus();
    }

    protected void txtTiempoDeParadaT1_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text != "")
        {
            int _fila = ((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((TextBox)sender).Parent).Parent) - 1;
            //proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(drpProductoT1.SelectedValue), conZupla)
            //                                                            .Where(maqP => maqP.IdMaquina.ToString() == drpMaquina.SelectedValue)
            //                                                            .First();

            grvCausasT1.Rows[_fila].Cells[4].Text = Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempo(Int16.Parse(drpMaquina.SelectedValue),
                                                                                                                  decimal.Parse(((TextBox)grvCausasT1.Rows[_fila].Cells[3].Controls[1]).Text),
                                                                                                                  //MetodosMaquina.Buscar(_maquinaProducto.IdMaquina, conZupla).Tolerancia.Value,
                                                                                                                  Int16.Parse(drpProductoT1.SelectedValue))).ToString();
            grvCausasT1.Rows[_fila].Cells[5].Controls[1].Focus();
        }
    }

    protected void txtTiempoDeParadaT2_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text != "")
        {
            int _fila = ((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((TextBox)sender).Parent).Parent) - 1;
            //proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(drpProductoT2.SelectedValue), conZupla)
            //                                                            .Where(maqP => maqP.IdMaquina.ToString() == drpMaquina.SelectedValue)
            //                                                            .First();

            grvCausasT2.Rows[_fila].Cells[4].Text = Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempo(Int16.Parse(drpMaquina.SelectedValue),
                                                                                                                  decimal.Parse(((TextBox)grvCausasT2.Rows[_fila].Cells[3].Controls[1]).Text),
                                                                                                                  //MetodosMaquina.Buscar(_maquinaProducto.IdMaquina, conZupla).Tolerancia.Value,
                                                                                                                  Int16.Parse(drpProductoT1.SelectedValue))).ToString();
            grvCausasT2.Rows[_fila].Cells[5].Controls[1].Focus();
        }
    }

    protected void txtTiempoDeParadaT3_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text != "")
        {
            int _fila = ((Table)((TableRow)((TableCell)((TextBox)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((TextBox)sender).Parent).Parent) - 1;
            //proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(int.Parse(drpProductoT3.SelectedValue), conZupla)
            //                                                            .Where(maqP => maqP.IdMaquina.ToString() == drpMaquina.SelectedValue)
            //                                                            .First();

            grvCausasT3.Rows[_fila].Cells[4].Text = Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempo(Int16.Parse(drpMaquina.SelectedValue),
                                                                                                                  decimal.Parse(((TextBox)grvCausasT3.Rows[_fila].Cells[3].Controls[1]).Text),
                                                                                                                  //MetodosMaquina.Buscar(_maquinaProducto.IdMaquina, conZupla).Tolerancia.Value,
                                                                                                                  Int16.Parse(drpProductoT1.SelectedValue))).ToString();
            grvCausasT3.Rows[_fila].Cells[5].Controls[1].Focus();
        }
    }
}

class DTOProduccionPP
{
    public DateTime Fecha { get; set; }
    public int IdSupervisor { get; set; }
    public int IdTurno { get; set; }
    public int IdMaquina { get; set; }
    public int IdProducto { get; set; }
    public int ProduccionPP { get; set; }
    public List<int> IdsEmpadores { get; set; }
    public int IdOperador { get; set; }
}