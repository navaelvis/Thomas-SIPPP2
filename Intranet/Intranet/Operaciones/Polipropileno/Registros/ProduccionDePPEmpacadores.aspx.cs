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
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Polipropileno_Registros_ProduccionDePPEmpacadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtCausasDeParadaT1 = new DataTable();
    private DataTable dtCausasDeParadaT2 = new DataTable();
    private DataTable dtCausasDeParadaT3 = new DataTable();
    private DataTable dtProduccionT1 = new DataTable();
    private DataTable dtProduccionT2 = new DataTable();
    private DataTable dtProduccionT3 = new DataTable();
    private DataTable dtEmpacadoresPorProductoT1 = new DataTable();
    private DataTable dtEmpacadoresPorProductoT2 = new DataTable();
    private DataTable dtEmpacadoresPorProductoT3 = new DataTable();
    private List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
    List<proCausaParada> _causasDeParada = new List<proCausaParada>();
    List<proProduccionEmpacador> _produccionEmpacador = new List<proProduccionEmpacador>();
    List<proProduccionParada> _paradas = new List<proProduccionParada>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de producción de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPP.Substring(0, 1) == "1")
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

        dtCausasDeParadaT1.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoCausaParada"),
            new DataColumn("tiempoParada"),
            new DataColumn("cajasAfectadas"),
            new DataColumn("horaParada"),
            new DataColumn("observacion"),
            new DataColumn("idCausaParada")
        });
        dtCausasDeParadaT2.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoCausaParada"),
            new DataColumn("tiempoParada"),
            new DataColumn("cajasAfectadas"),
            new DataColumn("horaParada"),
            new DataColumn("observacion"),
            new DataColumn("idCausaParada")
        });
        dtCausasDeParadaT3.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoCausaParada"),
            new DataColumn("tiempoParada"),
            new DataColumn("cajasAfectadas"),
            new DataColumn("horaParada"),
            new DataColumn("observacion"),
            new DataColumn("idCausaParada")
        });
        dtProduccionT1.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idSupervisor"),
            new DataColumn("idOperador"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion"),
            new DataColumn("idProducto")
        });
        dtProduccionT2.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idSupervisor"),
            new DataColumn("idOperador"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion"),
            new DataColumn("idProducto")
        });
        dtProduccionT3.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idSupervisor"),
            new DataColumn("idOperador"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion"),
            new DataColumn("idProducto")
        });
        dtEmpacadoresPorProductoT1.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idTrabajador"),
            new DataColumn("nombre"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion")
        });
        dtEmpacadoresPorProductoT2.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idTrabajador"),
            new DataColumn("nombre"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion")
        });
        dtEmpacadoresPorProductoT3.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("producto"),
            new DataColumn("idTrabajador"),
            new DataColumn("nombre"),
            new DataColumn("cajas"),
            new DataColumn("idProduccion")
        });
        _causasDeParada = MetodosCausaParada.ObtenerTodos(conZupla)
            .OrderBy(cau => cau.CodigoCausaParada).ToList();
        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla).OrderBy(tra => tra.Nombre).ToList();

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.AddDays(-1).ToShortDateString();

            List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
            drpMaquina.DataSource = _maquinas;
            drpMaquina.DataTextField = "nombre";
            drpMaquina.DataValueField = "id";
            drpMaquina.DataBind();
            drpMaquina.Items.Insert(0, new ListItem("Seleccione..."));
        }

        lblInfo.Text = "";
    }

    private void CargarProduccionDelDiaMaquina()
    {
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(
            DateTime.Parse(txtFecha.Text), 4, conZupla)
            .Where(pro => pro.IdMaquina == int.Parse(drpMaquina.SelectedValue)).ToList();
        if (_producciones.Count > 0)
        {
            _produccionEmpacador = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
            _paradas = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
        }

        LimpiarControles();

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

        if (_producciones.Any(pro => pro.IdTurno == 1))
        {
            foreach (proProduccion _produccion in _producciones.Where(pro => pro.IdTurno == 1))
            {
                dtProduccionT1.Rows.Add(
                    _productos.Where(pro => pro.Id == _produccion.IdProducto).First().CodigoProducto,
                    _produccion.IdSupervisor,
                    _produccion.IdOperador,
                    _produccion.CajasBulto,
                    _produccion.Id,
                    _produccion.IdProducto);
            }

            grvProduccionT1.DataSource = dtProduccionT1;
            grvProduccionT1.DataBind();

            foreach (proProduccionParada _parada in _paradas.Where(par => _producciones.Where(pro => pro.IdTurno == 1).Select(pro => pro.Id).Contains(par.IdProduccion)))
            {
                dtCausasDeParadaT1.Rows.Add(
                    _parada.Id,
                    _causasDeParada.Where(cau => cau.Id == _parada.IdCausaParada).First().CodigoCausaParada,
                    _parada.TiempoParada.HasValue ? _parada.TiempoParada.Value.ToString() : null,
                    _parada.CajasAfectadas.HasValue ? _parada.CajasAfectadas.Value.ToString() : null,
                    _parada.HoraParada.HasValue ? _parada.HoraParada.Value.ToString("HH:mm") : null,
                    _parada.Observacion,
                    _parada.IdCausaParada);
            }
            grvCausasDeParadaT1.DataSource = dtCausasDeParadaT1;
            grvCausasDeParadaT1.DataBind();
        }
        if (_producciones.Any(pro => pro.IdTurno == 3))
        {
            foreach (proProduccion _produccion in _producciones.Where(pro => pro.IdTurno == 3))
            {
                dtProduccionT2.Rows.Add(
                    _productos.Where(pro => pro.Id == _produccion.IdProducto).First().CodigoProducto,
                    _produccion.IdSupervisor,
                    _produccion.IdOperador,
                    _produccion.CajasBulto,
                    _produccion.Id,
                    _produccion.IdProducto);
            }

            grvProduccionT2.DataSource = dtProduccionT2;
            grvProduccionT2.DataBind();

            foreach (proProduccionParada _parada in _paradas.Where(par => _producciones.Where(pro => pro.IdTurno == 3).Select(pro => pro.Id).Contains(par.IdProduccion)))
            {
                dtCausasDeParadaT2.Rows.Add(
                    _parada.Id,
                    _causasDeParada.Where(cau => cau.Id == _parada.IdCausaParada).First().CodigoCausaParada,
                    _parada.TiempoParada.HasValue ? _parada.TiempoParada.Value.ToString() : null,
                    _parada.CajasAfectadas.HasValue ? _parada.CajasAfectadas.Value.ToString() : null,
                    _parada.HoraParada.HasValue ? _parada.HoraParada.Value.ToString("HH:mm") : null,
                    _parada.Observacion,
                    _parada.IdCausaParada);
            }
            grvCausasDeParadaT2.DataSource = dtCausasDeParadaT2;
            grvCausasDeParadaT2.DataBind();
        }
        if (_producciones.Any(pro => pro.IdTurno == 4))
        {
            foreach (proProduccion _produccion in _producciones.Where(pro => pro.IdTurno == 4))
            {
                dtProduccionT3.Rows.Add(
                    _productos.Where(pro => pro.Id == _produccion.IdProducto).First().CodigoProducto,
                    _produccion.IdSupervisor,
                    _produccion.IdOperador,
                    _produccion.CajasBulto,
                    _produccion.Id,
                    _produccion.IdProducto);
            }

            grvProduccionT3.DataSource = dtProduccionT3;
            grvProduccionT3.DataBind();

            foreach (proProduccionParada _parada in _paradas.Where(par => _producciones.Where(pro => pro.IdTurno == 4).Select(pro => pro.Id).Contains(par.IdProduccion)))
            {
                dtCausasDeParadaT3.Rows.Add(
                    _parada.Id,
                    _causasDeParada.Where(cau => cau.Id == _parada.IdCausaParada).First().CodigoCausaParada,
                    _parada.TiempoParada.HasValue ? _parada.TiempoParada.Value.ToString() : null,
                    _parada.CajasAfectadas.HasValue ? _parada.CajasAfectadas.Value.ToString() : null,
                    _parada.HoraParada.HasValue ? _parada.HoraParada.Value.ToString("HH:mm") : null,
                    _parada.Observacion,
                    _parada.IdCausaParada);
            }
            grvCausasDeParadaT3.DataSource = dtCausasDeParadaT3;
            grvCausasDeParadaT3.DataBind();
        }
    }

    protected void btnAgregarCausaT1_Click(object sender, EventArgs e)
    {
        AgregarCausaDeParada(grvCausasDeParadaT1, dtCausasDeParadaT1);
    }

    protected void btnAgregarCausaT2_Click(object sender, EventArgs e)
    {
        AgregarCausaDeParada(grvCausasDeParadaT2, dtCausasDeParadaT2);
    }

    protected void btnAgregarCausaT3_Click(object sender, EventArgs e)
    {
        AgregarCausaDeParada(grvCausasDeParadaT3, dtCausasDeParadaT3);
    }

    private void AgregarCausaDeParada(GridView pGrv, DataTable pDt)
    {
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            pDt.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                ((DropDownList)_linea.Cells[1].Controls[1]).SelectedItem.Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((Label)_linea.Cells[4].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[5].Controls[1]).Text,
                ((DropDownList)_linea.Cells[1].Controls[1]).SelectedItem.Value);
        }

        pDt.Rows.Add(null, null);

        pGrv.DataSource = pDt;
        pGrv.DataBind();
    }

    protected void btnConsulta_Click(object sender, EventArgs e)
    {
        DateTime temp = new DateTime();
        if (DateTime.TryParse(txtFecha.Text, out temp) && drpMaquina.SelectedIndex > 0)
            CargarProduccionDelDiaMaquina();
    }

    protected void txtTiempoDeParadaT1_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)sender).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT1, (TextBox)sender, int.Parse(((TextBox)grvProduccionT1.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    protected void txtTiempoDeParadaT2_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)sender).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT2, (TextBox)sender, int.Parse(((TextBox)grvProduccionT2.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    protected void txtTiempoDeParadaT3_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)sender).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT3, (TextBox)sender, int.Parse(((TextBox)grvProduccionT3.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    private void ActualizarParada(GridViewRow pRow, GridView pGrv, TextBox pTxt, int pIdProducto)
    {
        try
        {
            if (((LinkButton)pRow.Cells[0].Controls[1]).Text == "")
            {
                proProduccionParada _parada = new proProduccionParada
                {
                    IdCausaParada = int.Parse(((DropDownList)pRow.Cells[1].Controls[1]).SelectedValue),
                    IdProduccion = int.Parse(((TextBox)pGrv.Rows[0].Cells[4].Controls[1]).ToolTip),
                    HoraParada = ((TextBox)pRow.Cells[2].Controls[1]).Text != "" ? new DateTime(2000, 1, 1, int.Parse(((TextBox)pRow.Cells[2].Controls[1]).Text.Substring(0, ((TextBox)pRow.Cells[2].Controls[1]).Text.IndexOf(":"))), int.Parse(((TextBox)pRow.Cells[2].Controls[1]).Text.Substring(((TextBox)pRow.Cells[2].Controls[1]).Text.IndexOf(":") + 1)), 0)
                                 : (DateTime?)null,
                    TiempoParada = double.Parse(pTxt.Text),
                    CajasAfectadas = int.Parse(Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempo(int.Parse(drpMaquina.SelectedValue),
                                                                                                                 decimal.Parse(pTxt.Text),
                                                                                                                 pIdProducto)).ToString()),
                    Observacion = ((TextBox)pRow.Cells[5].Controls[1]).Text
                };
                MetodosProduccionParada.Insertar(_parada, conZupla);
            }
            else
            {
                proProduccionParada _parada = MetodosProduccionParada.Buscar(int.Parse(((LinkButton)pRow.Cells[0].Controls[1]).Text), conZupla);
                _parada.IdCausaParada = int.Parse(((DropDownList)pRow.Cells[1].Controls[1]).SelectedValue);
                _parada.HoraParada = ((TextBox)pRow.Cells[2].Controls[1]).Text != "" ?
                    new DateTime(2000, 1, 1, int.Parse(((TextBox)pRow.Cells[2].Controls[1]).Text.Substring(0, ((TextBox)pRow.Cells[2].Controls[1]).Text.IndexOf(":"))), int.Parse(((TextBox)pRow.Cells[2].Controls[1]).Text.Substring(((TextBox)pRow.Cells[2].Controls[1]).Text.IndexOf(":") + 1)), 0) :
                    (DateTime?)null;
                _parada.TiempoParada = double.Parse(pTxt.Text);
                _parada.CajasAfectadas = int.Parse(Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempo(int.Parse(drpMaquina.SelectedValue),
                                                                                                             decimal.Parse(pTxt.Text),
                                                                                                             pIdProducto)).ToString());
                _parada.Observacion = ((TextBox)pRow.Cells[5].Controls[1]).Text;

                MetodosProduccionParada.Actualizar(_parada, conZupla);
            }

            CargarProduccionDelDiaMaquina();

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        catch (Exception ex)
        {
            lblInfo.Text = string.Format(Recursos.ErrorRegistrandoProduccion, ex.Message);
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void grvCausasDeParada_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = _causasDeParada;
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "codigoCausaParada";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "id";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
        ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, new ListItem("Seleccione..."));

        ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[1].Controls[3]).Text));
    }

    protected void drpEmpacadorT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex == 0)
            return;

        GridViewRow _row = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        AgregarEmpacador((DropDownList)sender, (GridView)_row.Cells[3].Controls[3], dtEmpacadoresPorProductoT1, _row);
    }

    protected void drpEmpacadorT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex == 0)
            return;

        GridViewRow _row = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        AgregarEmpacador((DropDownList)sender, (GridView)_row.Cells[3].Controls[3], dtEmpacadoresPorProductoT2, _row);
    }

    protected void drpEmpacadorT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex == 0)
            return;

        GridViewRow _row = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        AgregarEmpacador((DropDownList)sender, (GridView)_row.Cells[3].Controls[3], dtEmpacadoresPorProductoT3, _row);
    }

    private void AgregarEmpacador(DropDownList pDrp, GridView pGrv, DataTable pDt, GridViewRow pRow)
    {
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            pDt.Rows.Add(
                ((TextBox)pRow.Cells[0].Controls[1]).Text,
                ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)pRow.Cells[4].Controls[1]).Text
                );
        }
        pDt.Rows.Add(
            ((TextBox)pRow.Cells[0].Controls[1]).Text,
            pDrp.SelectedItem.Value,
            pDrp.SelectedItem.Text,
            null);

        pGrv.DataSource = pDt;
        pGrv.DataBind();

        pDrp.Items.Remove(pDrp.SelectedItem);
    }

    protected void grvProduccionT1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CargarCajasPorEmpacador(e, dtEmpacadoresPorProductoT1);
    }

    protected void grvProduccionT2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CargarCajasPorEmpacador(e, dtEmpacadoresPorProductoT2);
    }

    protected void grvProduccionT3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CargarCajasPorEmpacador(e, dtEmpacadoresPorProductoT3);
    }

    private void CargarCajasPorEmpacador(GridViewRowEventArgs e, DataTable pDt)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = _trabajadores.Where(tra => tra.IdRol == 4).ToList();
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "nombre";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "id";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
        ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "Seleccione...");
        if (((Label)e.Row.Cells[1].Controls[3]).Text != "")
            ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[1].Controls[3]).Text));

        ((DropDownList)e.Row.Cells[2].Controls[1]).DataSource = _trabajadores.Where(tra => tra.IdRol == 2).ToList();
        ((DropDownList)e.Row.Cells[2].Controls[1]).DataTextField = "nombre";
        ((DropDownList)e.Row.Cells[2].Controls[1]).DataValueField = "id";
        ((DropDownList)e.Row.Cells[2].Controls[1]).DataBind();
        ((DropDownList)e.Row.Cells[2].Controls[1]).Items.Insert(0, "Seleccione...");
        if (((Label)e.Row.Cells[2].Controls[3]).Text != "")
            ((DropDownList)e.Row.Cells[2].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[2].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[2].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[2].Controls[3]).Text));

        ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add("---------------PS---------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdRol == 1 && tra.IdPlanta == 1))
        {
            ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
        }
        ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add("---------------PP---------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdRol == 1 && tra.IdPlanta == 4))
        {
            ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
        }
        ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add("---------------PP2---------------");
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => tra.IdRol == 1 && tra.IdPlanta == 5))
        {
            ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
        }
        ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Insert(0, "Seleccione...");

        pDt.Rows.Clear();
        foreach (proProduccionEmpacador _produccion in _produccionEmpacador.Where(pro => pro.IdProduccion == int.Parse(((TextBox)e.Row.Cells[4].Controls[1]).ToolTip)).ToList())
        {
            pDt.Rows.Add(
                ((TextBox)e.Row.Cells[0].Controls[1]).Text,
                _produccion.IdTrabajador,
                _trabajadores.Where(tra => tra.id == _produccion.IdTrabajador).First().Nombre,
                _produccion.CajasProducidas,
                _produccion.IdProduccion);
        }
        ((GridView)e.Row.Cells[3].Controls[3]).DataSource = pDt;
        ((GridView)e.Row.Cells[3].Controls[3]).DataBind(); 
    }

    protected void lnkEmpacadorT1_Click(object sender, EventArgs e)
    {
        GridView grvEmpacadoresPorProductoT1 = (GridView)(((GridViewRow)((Control)((Control)sender).Parent).Parent).Parent).Parent;

        GridViewRow _row = (GridViewRow)((Control)grvEmpacadoresPorProductoT1.Parent).Parent;

        QuitarEmpacador(grvEmpacadoresPorProductoT1, _row, (LinkButton)sender, dtEmpacadoresPorProductoT1);

    }

    protected void lnkEmpacadorT2_Click(object sender, EventArgs e)
    {
        GridView grvEmpacadoresPorProductoT2 = (GridView)(((GridViewRow)((Control)((Control)sender).Parent).Parent).Parent).Parent;

        GridViewRow _row = (GridViewRow)((Control)grvEmpacadoresPorProductoT2.Parent).Parent;

        QuitarEmpacador(grvEmpacadoresPorProductoT2, _row, (LinkButton)sender, dtEmpacadoresPorProductoT2);

    }

    protected void lnkEmpacadorT3_Click(object sender, EventArgs e)
    {
        GridView grvEmpacadoresPorProductoT3 = (GridView)(((GridViewRow)((Control)((Control)sender).Parent).Parent).Parent).Parent;

        GridViewRow _row = (GridViewRow)((Control)grvEmpacadoresPorProductoT3.Parent).Parent;

        QuitarEmpacador(grvEmpacadoresPorProductoT3, _row, (LinkButton)sender, dtEmpacadoresPorProductoT3);

    }

    private void QuitarEmpacador(GridView pGrv, GridViewRow pRow, LinkButton pLnk, DataTable pDt)
    {
        foreach (GridViewRow _linea in pGrv.Rows)
        {
            if (pLnk.Text == ((LinkButton)_linea.Cells[0].Controls[1]).Text)
                continue;

            pDt.Rows.Add(
                ((TextBox)pRow.Cells[0].Controls[1]).Text,
                ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)pRow.Cells[4].Controls[1]).Text
                );
        }

        pGrv.DataSource = dtEmpacadoresPorProductoT1;
        pGrv.DataBind();

        bool _agregado = false;
        foreach (ListItem _item in ((DropDownList)pRow.Cells[3].Controls[1]).Items)
        {
            if (_item.Text == "Seleccione...")
                continue;

            if (pLnk.Text.CompareTo(_item.Text) <= 0)
            {
                ((DropDownList)pRow.Cells[3].Controls[1]).Items.Insert(
                    ((DropDownList)pRow.Cells[3].Controls[1]).Items.IndexOf(_item),
                    new ListItem { Text = pLnk.Text, Value = pLnk.ToolTip });
                _agregado = true;
                break;
            }
        }
        if (!_agregado)
            ((DropDownList)pRow.Cells[3].Controls[1]).Items.Add(
                    new ListItem { Text = pLnk.Text, Value = pLnk.ToolTip });

        //// elimina el registro de la base de datos
        MetodosProduccionEmpacador.Borrar(int.Parse(((TextBox)pRow.Cells[4].Controls[1]).ToolTip), int.Parse(pLnk.ToolTip), conZupla);
    }

    private void LimpiarControles()
    {
        grvProduccionT1.DataBind();
        grvProduccionT2.DataBind();
        grvProduccionT3.DataBind();
        grvCausasDeParadaT1.DataBind();
        grvCausasDeParadaT2.DataBind();
        grvCausasDeParadaT3.DataBind();
    }

    protected void drpSupervisorT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    protected void drpSupervisorT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    protected void drpSupervisorT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    protected void drpOperadorT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    protected void drpOperadorT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    protected void drpOperadorT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;

        ActualizarProduccionConSupervisorOperador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), _row);
    }

    private void ActualizarProduccionConSupervisorOperador(int pIdProduccion, GridViewRow pRow)
    {
        proProduccion _produccion = MetodosProduccion.Buscar(pIdProduccion, conZupla);
        if (((DropDownList)pRow.Cells[1].Controls[1]).SelectedIndex > 0)
            _produccion.IdSupervisor = int.Parse(((DropDownList)pRow.Cells[1].Controls[1]).SelectedValue);
        if (((DropDownList)pRow.Cells[2].Controls[1]).SelectedIndex > 0)
            _produccion.IdOperador = int.Parse(((DropDownList)pRow.Cells[2].Controls[1]).SelectedValue);
        try
        {
            MetodosProduccion.Actualizar(_produccion, conZupla);

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        catch (Exception ex)
        {
            lblInfo.Text = string.Format(Recursos.ErrorRegistrandoProduccion, ex.Message);
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void txtCajasPorEmpacadorT1_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text == "")
            return;

        GridViewRow _row = (GridViewRow)((Control)((GridView)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Parent.Parent).Parent).Parent;

        AgregarCajasPorEmpacador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), (TextBox)sender, (LinkButton)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Cells[0].Controls[1]);
    }

    protected void txtCajasPorEmpacadorT2_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text == "")
            return;

        GridViewRow _row = (GridViewRow)((Control)((GridView)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Parent.Parent).Parent).Parent;

        AgregarCajasPorEmpacador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), (TextBox)sender, (LinkButton)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Cells[0].Controls[1]);
    }

    protected void txtCajasPorEmpacadorT3_TextChanged(object sender, EventArgs e)
    {
        if (((TextBox)sender).Text == "")
            return;

        GridViewRow _row = (GridViewRow)((Control)((GridView)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Parent.Parent).Parent).Parent;

        AgregarCajasPorEmpacador(int.Parse(((TextBox)_row.Cells[4].Controls[1]).ToolTip), (TextBox)sender, (LinkButton)((GridViewRow)((Control)((TextBox)sender).Parent).Parent).Cells[0].Controls[1]);
    }

    protected void AgregarCajasPorEmpacador(int pIdProduccion, TextBox pTxt, LinkButton pBtn)
    {
        List<int> _idsProduccion = new List<int>();
        _idsProduccion.Add(pIdProduccion);

        proProduccionEmpacador _produccionPorEmpacador = pTxt.ToolTip != "" ? MetodosProduccionEmpacador.BuscarPorIdsProduccion(_idsProduccion, conZupla)
            .Where(pro => pro.IdTrabajador == int.Parse(pBtn.ToolTip)).FirstOrDefault() :
            null;

        try
        {
            if (_produccionPorEmpacador != null)
            {
                MetodosProduccionEmpacador.Actualizar(_produccionPorEmpacador, conZupla);
            }
            else
            {
                _produccionPorEmpacador = new proProduccionEmpacador
                {
                    IdProduccion = pIdProduccion,
                    IdTrabajador = int.Parse(pBtn.ToolTip),
                    CajasProducidas = decimal.Parse(pTxt.Text)
                };
                MetodosProduccionEmpacador.Insertar(_produccionPorEmpacador, conZupla);
            }

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        catch (Exception ex)
        {
            lblInfo.Text = string.Format(Recursos.ErrorRegistrandoProduccion, ex.Message);
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void txtObservacionT1_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)_row.Cells[3].Controls[1]).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT1, (TextBox)_row.Cells[3].Controls[1], int.Parse(((TextBox)grvProduccionT1.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    protected void txtObservacionT2_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)_row.Cells[3].Controls[1]).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT2, (TextBox)_row.Cells[3].Controls[1], int.Parse(((TextBox)grvProduccionT2.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    protected void txtObservacionT3_TextChanged(object sender, EventArgs e)
    {
        GridViewRow _row = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        if (((TextBox)_row.Cells[3].Controls[1]).Text == "" || ((DropDownList)_row.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        ActualizarParada(_row, grvProduccionT3, (TextBox)_row.Cells[3].Controls[1], int.Parse(((TextBox)grvProduccionT3.Rows[0].Cells[0].Controls[1]).ToolTip));
    }

    protected void btnQuitarCausa_Click(object sender, EventArgs e)
    {
        MetodosProduccionParada.Borrar(int.Parse(((LinkButton)sender).Text), conZupla);
        CargarProduccionDelDiaMaquina();
    }
}