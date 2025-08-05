using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class SGC_Indicadores_DefinicionDeIndicador : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dtIndicadores = new DataTable();
    private DataTable _dtIndicadorParametros = new DataTable();
    private DataTable _dtIndiceGlobal = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Definición de indicadores" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcIndicador.Substring(0, 1) == "1")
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

        _dtIndicadores.Columns.AddRange(
            new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("codigoDeIndicador"),
                new DataColumn("proceso"),
                new DataColumn("activo")
            });

        _dtIndicadorParametros.Columns.AddRange(
            new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("fechaDeVigencia"),
                new DataColumn("formula"),
                new DataColumn("valorDeControl"),
                new DataColumn("frecuenciaDeMedicion"),
                new DataColumn("indiceDePeriodo")
            });

        _dtIndiceGlobal.Columns.AddRange(
            new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("fechaDeVigencia"),
                new DataColumn("peso")
            });

        if (!IsPostBack)
        {
            List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
            drpProcesos.DataSource = _procesos;
            drpProcesos.DataTextField = "codigoProceso";
            drpProcesos.DataValueField = "id";
            drpProcesos.DataBind();
            drpProcesos.Items.Insert(0, "");

            drpFiltroDeProcesos.DataSource = _procesos;
            drpFiltroDeProcesos.DataTextField = "codigoProceso";
            drpFiltroDeProcesos.DataValueField = "id";
            drpFiltroDeProcesos.DataBind();
            drpFiltroDeProcesos.Items.Insert(0, "Todos");
        
            List<sgcObjetivoEstrategico> _objetivosEstrategicos = MetodosObjetivoEstrategico.ObtenerTodos(conZupla);
            drpObjetivoEstrategico.DataSource = _objetivosEstrategicos;
            drpObjetivoEstrategico.DataTextField = "descripcion";
            drpObjetivoEstrategico.DataValueField = "id";
            drpObjetivoEstrategico.DataBind();
            drpObjetivoEstrategico.Items.Insert(0, "");

            List<sgcObjetivoDeCalidad> _objetivoDeCalidad = MetodosObjetivoDeCalidad.ObtenerTodos(conZupla);
            drpObjetivoDeCalidad.DataSource = _objetivoDeCalidad;
            drpObjetivoDeCalidad.DataTextField = "descripcion";
            drpObjetivoDeCalidad.DataValueField = "id";
            drpObjetivoDeCalidad.DataBind();
            drpObjetivoDeCalidad.Items.Insert(0, "");

            List<sgcIndicador> _indicadores = MetodosIndicador.ObtenerTodos(conZupla);
            foreach (sgcIndicador _indicador in _indicadores)
            {
                _dtIndicadores.Rows.Add(_indicador.Id, _indicador.CodigoDeIndicador, _procesos.First(pro => pro.Id == _indicador.IdProceso).CodigoProceso, _indicador.Activo ? "True" : "False");
            }
            grvIndicadores.DataSource = _dtIndicadores;
            grvIndicadores.DataBind();

            _dtIndicadorParametros.Rows.Add("", "", "", "");
            grvParametros.DataSource = _dtIndicadorParametros;
            grvParametros.DataBind();

            _dtIndiceGlobal.Rows.Add("", "", "");
            grvIndiceGlobal.DataSource = _dtIndiceGlobal;
            grvIndiceGlobal.DataBind();

            ((CheckBox)grvIndicadores.HeaderRow.Cells[2].Controls[1]).Checked = true;
        }
        else
        {
                
        }
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        lblInfo.Text = string.Empty;
        foreach (GridViewRow fila in grvIndicadores.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
                grvIndicadores.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcIndicador.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (!FormularioEsValido())
        {
            lblInfo.Text = "Revise los datos y vuelva a intentar.";
            lblInfo.ForeColor = System.Drawing.Color.Orange;
            return;
        }

        sgcIndicador _indicador = new sgcIndicador();
        if(pnlEditarIndicador.ToolTip == "")
        {
            _indicador.CodigoDeIndicador = txtCodigoDeIndicador.Text;
            _indicador.Activo = chkActivo.Checked;
            _indicador.Descripcion = txtDescripcion.Text;
            _indicador.IdProceso = int.Parse(drpProcesos.SelectedValue);
            //_indicador.IdObjetivoEstrategico = drpObjetivoDeCalidad.SelectedIndex > 0 ? int.Parse(drpObjetivoEstrategico.SelectedValue) : (int?)null;
            //_indicador.IdObjetivoDeCalidad = drpObjetivoDeCalidad.SelectedIndex > 0 ? int.Parse(drpObjetivoDeCalidad.SelectedValue) : (int?)null;
            _indicador.FuentesDeInformacion = txtFuentesDeInformacion.Text;
            _indicador.UnidadDeMedida = txtUnidadDeMedida.Text;
            _indicador.RegistroControlDeInformacion = txtRegistroControlDeInformacion.Text;
            _indicador.Responsable = txtResponsable.Text;
            _indicador.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

            MetodosIndicador.Insertar(_indicador, conZupla);

            _indicador = MetodosIndicador.BuscarPorCodigo(txtCodigoDeIndicador.Text, conZupla);

            foreach (ListItem _item in lstObjetivoEstrategico.Items)
            {
                sgcIndicadorObjetivoEstrategico _objEstrategico = new sgcIndicadorObjetivoEstrategico();
                _objEstrategico.IdIndicador = _indicador.Id;
                _objEstrategico.IdObjetivoEstrategico = int.Parse(_item.Value);
                MetodosIndicadorObjetivoEstrategico.Insertar(_objEstrategico, conZupla);
            }

            foreach (ListItem _item in lstObjetivoDeCalidad.Items)
            {
                sgcIndicadorObjetivoDeCalidad _objDeCalidad = new sgcIndicadorObjetivoDeCalidad();
                _objDeCalidad.IdIndicador = _indicador.Id;
                _objDeCalidad.IdObjetivoDeCalidad = int.Parse(_item.Value);
                MetodosIndicadorObjetivoDeCalidad.Insertar(_objDeCalidad, conZupla);
            }

            foreach (GridViewRow _linea in grvParametros.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    ((Label)_linea.Cells[0].Controls[1]).ToolTip != "")
                    continue;

                sgcIndicadorParametro _parametro = new sgcIndicadorParametro();
                _parametro.IdIndicador = MetodosIndicador.BuscarPorCodigo(_indicador.CodigoDeIndicador, conZupla).Id;
                _parametro.FechaDeVigencia = DateTime.Parse(((Label)_linea.Cells[0].Controls[1]).Text);
                _parametro.Formula = Utilidades.TraducirHTML(_linea.Cells[1].Text);
                _parametro.ValorDeControl = Utilidades.TraducirHTML(_linea.Cells[2].Text);
                _parametro.FrecuenciaDeMedicion = _linea.Cells[3].Text;
                _parametro.InicioDePeriodo = ((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue != "0" ? int.Parse(((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue) : (int?)null;

                MetodosIndicadorParametro.Insertar(_parametro, conZupla);
            }

            foreach (GridViewRow _linea in grvIndiceGlobal.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip != "")
                    continue;

                sgcIndiceGlobal _indice = new sgcIndiceGlobal();
                _indice.IdIndicador = MetodosIndicador.BuscarPorCodigo(_indicador.CodigoDeIndicador, conZupla).Id;
                _indice.FechaDeVigencia = DateTime.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text);
                _indice.Peso = _linea.Cells[1].Text != "-" ? decimal.Parse(_linea.Cells[1].Text) : (decimal?)null;

                MetodosIndiceGlobal.Insertar(_indice, conZupla);
            }

            lblInfo.Text = "Registro ingresado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        else
        {
            _indicador = MetodosIndicador.Buscar(int.Parse(pnlEditarIndicador.ToolTip), conZupla);

            _indicador.Activo = chkActivo.Checked;
            _indicador.Descripcion = txtDescripcion.Text;
            _indicador.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
            //_indicador.IdObjetivoEstrategico = drpObjetivoDeCalidad.SelectedIndex > 0 ? int.Parse(drpObjetivoEstrategico.SelectedValue) : (int?)null;
            //_indicador.IdObjetivoDeCalidad = drpObjetivoDeCalidad.SelectedIndex > 0 ? int.Parse(drpObjetivoDeCalidad.SelectedValue) : (int?)null;
            _indicador.FuentesDeInformacion = txtFuentesDeInformacion.Text;
            _indicador.UnidadDeMedida = txtUnidadDeMedida.Text;
            _indicador.RegistroControlDeInformacion = txtRegistroControlDeInformacion.Text;
            _indicador.Responsable = txtResponsable.Text;

            MetodosIndicador.Actualizar(_indicador, conZupla);

            MetodosIndicadorObjetivoEstrategico.BorrarPorIdIndicador(_indicador.Id, conZupla);
            MetodosIndicadorObjetivoDeCalidad.BorrarPorIdIndicador(_indicador.Id, conZupla);

            foreach (ListItem _item in lstObjetivoEstrategico.Items)
            {
                sgcIndicadorObjetivoEstrategico _objEstrategico = new sgcIndicadorObjetivoEstrategico();
                _objEstrategico.IdIndicador = _indicador.Id;
                _objEstrategico.IdObjetivoEstrategico = int.Parse(_item.Value);
                MetodosIndicadorObjetivoEstrategico.Insertar(_objEstrategico, conZupla);
            }

            foreach (ListItem _item in lstObjetivoDeCalidad.Items)
            {
                sgcIndicadorObjetivoDeCalidad _objDeCalidad = new sgcIndicadorObjetivoDeCalidad();
                _objDeCalidad.IdIndicador = _indicador.Id;
                _objDeCalidad.IdObjetivoDeCalidad = int.Parse(_item.Value);
                MetodosIndicadorObjetivoDeCalidad.Insertar(_objDeCalidad, conZupla);
            }

            foreach (GridViewRow _linea in grvParametros.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    ((Label)_linea.Cells[0].Controls[1]).Text == "")
                    continue;

                sgcIndicadorParametro _parametro = new sgcIndicadorParametro();
                _parametro.IdIndicador = _indicador.Id;
                _parametro.FechaDeVigencia = DateTime.Parse(((Label)_linea.Cells[0].Controls[1]).Text);
                _parametro.Formula = Utilidades.TraducirHTML(_linea.Cells[1].Text);
                _parametro.ValorDeControl = Utilidades.TraducirHTML(_linea.Cells[2].Text);
                _parametro.FrecuenciaDeMedicion = _linea.Cells[3].Text;
                _parametro.InicioDePeriodo = ((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue != "0" ? int.Parse(((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue) : (int?)null;

                if (((Label)_linea.Cells[0].Controls[1]).ToolTip == "")
                    MetodosIndicadorParametro.Insertar(_parametro, conZupla);
                else
                {
                    _parametro.Id = int.Parse(((Label)_linea.Cells[0].Controls[1]).ToolTip);
                    MetodosIndicadorParametro.Actualizar(_parametro, conZupla);
                }
            }

            foreach (GridViewRow _linea in grvIndiceGlobal.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip != "" ||
                    string.IsNullOrWhiteSpace(((LinkButton)_linea.Cells[0].Controls[1]).Text))
                    continue;

                sgcIndiceGlobal _indice = new sgcIndiceGlobal();
                _indice.IdIndicador = _indicador.Id;
                _indice.FechaDeVigencia = DateTime.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text);
                _indice.Peso = _linea.Cells[1].Text != "-" ? decimal.Parse(_linea.Cells[1].Text) : (decimal?)null;

                MetodosIndiceGlobal.Insertar(_indice, conZupla);
            }

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {

    }

    protected void btnGuardarParametro_Click(object sender, EventArgs e)
    {
        if (txtFechaDeVigencia.Text != "" &&
            txtFormula.Text != "" &&
            txtValorDeControl.Text != "" &&
            txtFrecuenciaDeMedicion.Text != "")
        {
            _dtIndicadorParametros.Rows.Clear();

            foreach (GridViewRow _linea in grvParametros.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    _linea.Cells[1].Text == "&nbsp;")
                    continue;

                _dtIndicadorParametros.Rows.Add(
                    ((Label)_linea.Cells[0].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[0].Controls[1]).Text,
                    _linea.Cells[1].Text,
                    _linea.Cells[2].Text,
                    _linea.Cells[3].Text,
                    ((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue
                    );
            }
            _dtIndicadorParametros.Rows.Add(
                "", txtFechaDeVigencia.Text, txtFormula.Text, txtValorDeControl.Text, txtFrecuenciaDeMedicion.Text, drpInicioDePeriodoNuevo.SelectedValue
                );

            grvParametros.DataSource = _dtIndicadorParametros;
            grvParametros.DataBind();
        }
        else
            modParametro.Show();
    }

    private void LimpiarControles()
    {
        grvIndicadores.SelectedIndex = -1;
        pnlEditarIndicador.ToolTip = "";
        txtCodigoDeIndicador.Text = txtDescripcion.Text =
            txtFuentesDeInformacion.Text = txtUnidadDeMedida.Text = txtRegistroControlDeInformacion.Text = txtResponsable.Text =  "";
        chkActivo.Checked = false;
        drpProcesos.SelectedIndex = drpObjetivoEstrategico.SelectedIndex = drpObjetivoDeCalidad.SelectedIndex = 0;
        _dtIndicadorParametros.Rows.Add("");
        grvParametros.DataSource = _dtIndicadorParametros;
        grvParametros.DataBind();
        grvIndiceGlobal.DataSource = _dtIndiceGlobal;
        grvIndiceGlobal.DataBind();
        lblInfo.Text = "";

        foreach (ListItem _item in lstObjetivoEstrategico.Items)
            drpObjetivoDeCalidad.Items.Add(_item);

        foreach (ListItem _item in lstObjetivoDeCalidad.Items)
            drpObjetivoDeCalidad.Items.Add(_item);

        txtCodigoDeIndicador.Focus();
    }

    private bool FormularioEsValido()
    {
        lblInfo.Text = "";

        return txtCodigoDeIndicador.Text != "" &&
            txtDescripcion.Text != "" &&
            drpProcesos.SelectedIndex > 0;
    }

    protected void btnCodigoDeIndicador_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).ToolTip);

        for (int _item = lstObjetivoEstrategico.Items.Count - 1; _item >= 0; _item--)
        {
            drpObjetivoEstrategico.Items.Add(lstObjetivoEstrategico.Items[_item]);
            lstObjetivoEstrategico.Items.RemoveAt(_item);
        }
        lstObjetivoEstrategico.SelectedIndex = -1;
        lstObjetivoEstrategico.Height = lstObjetivoEstrategico.Items.Count <= 1 ? 17 : lstObjetivoEstrategico.Items.Count * 17;

        for (int _item = lstObjetivoDeCalidad.Items.Count - 1; _item >= 0; _item--)
        {
            drpObjetivoDeCalidad.Items.Add(lstObjetivoDeCalidad.Items[_item]);
            lstObjetivoDeCalidad.Items.RemoveAt(_item);
        }
        lstObjetivoDeCalidad.SelectedIndex = -1;
        lstObjetivoDeCalidad.Height = lstObjetivoDeCalidad.Items.Count <= 1 ? 17 : lstObjetivoDeCalidad.Items.Count * 17;

        sgcIndicador _indicador = MetodosIndicador.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        pnlEditarIndicador.ToolTip = _indicador.Id.ToString();
        txtCodigoDeIndicador.Text = _indicador.CodigoDeIndicador;
        chkActivo.Checked = _indicador.Activo;
        txtDescripcion.Text = _indicador.Descripcion;
        drpProcesos.SelectedIndex = drpProcesos.Items.IndexOf(drpProcesos.Items.FindByValue(_indicador.IdProceso.ToString()));
        txtFuentesDeInformacion.Text = _indicador.FuentesDeInformacion;
        txtUnidadDeMedida.Text = _indicador.UnidadDeMedida;
        txtRegistroControlDeInformacion.Text = _indicador.RegistroControlDeInformacion;
        txtResponsable.Text = _indicador.Responsable;

        foreach (sgcIndicadorObjetivoEstrategico _objEstrategico in MetodosIndicadorObjetivoEstrategico.BuscarPorIdIndicador(_indicador.Id, conZupla))
        {
            foreach (ListItem _item in drpObjetivoEstrategico.Items)
            {
                if (_item.Value == _objEstrategico.IdObjetivoEstrategico.ToString())
                {
                    drpObjetivoEstrategico.Items.Remove(_item);
                    lstObjetivoEstrategico.Items.Add(_item);
                    break;
                }
            }
        }

        foreach (sgcIndicadorObjetivoDeCalidad _objDeCalidad in MetodosIndicadorObjetivoDeCalidad.BuscarPorIdIndicador(_indicador.Id, conZupla))
        {
            foreach (ListItem _item in drpObjetivoDeCalidad.Items)
            {
                if (_item.Value == _objDeCalidad.IdObjetivoDeCalidad.ToString())
                {
                    drpObjetivoDeCalidad.Items.Remove(_item);
                    lstObjetivoDeCalidad.Items.Add(_item);
                    break;
                }
            }
        }

        List <sgcIndicadorParametro> _parametros = MetodosIndicadorParametro.BuscarPorIdIndicador(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        foreach (sgcIndicadorParametro _parametro in _parametros.OrderByDescending(par => par.FechaDeVigencia))
        {
            _dtIndicadorParametros.Rows.Add(_parametro.Id, _parametro.FechaDeVigencia.ToShortDateString(), _parametro.Formula, _parametro.ValorDeControl, _parametro.FrecuenciaDeMedicion,
                _parametro.InicioDePeriodo.HasValue ? _parametro.InicioDePeriodo.Value : 0);
        }
        if (_dtIndicadorParametros.Rows.Count == 0)
            _dtIndicadorParametros.Rows.Add("");
        grvParametros.DataSource = _dtIndicadorParametros;
        grvParametros.DataBind();

        List<sgcIndiceGlobal> _indices = MetodosIndiceGlobal.BuscarPorIdIndicador(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        foreach (sgcIndiceGlobal _indice in _indices.OrderByDescending(par => par.FechaDeVigencia))
        {
            _dtIndiceGlobal.Rows.Add(_indice.Id, _indice.FechaDeVigencia.ToShortDateString(), _indice.Peso.HasValue ? string.Format("{0:n2}", _indice.Peso) : "-");
        }
        if (_dtIndiceGlobal.Rows.Count == 0)
            _dtIndiceGlobal.Rows.Add("");
        grvIndiceGlobal.DataSource = _dtIndiceGlobal;
        grvIndiceGlobal.DataBind();
    }

    protected void drpObjetivoEstrategico_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpObjetivoEstrategico.SelectedIndex < 1)
            return;

        ListItem _item = drpObjetivoEstrategico.SelectedItem;
        drpObjetivoEstrategico.Items.Remove(drpObjetivoEstrategico.SelectedItem);
        drpObjetivoEstrategico.SelectedIndex = 0;

        lstObjetivoEstrategico.Items.Add(_item);
        lstObjetivoEstrategico.SelectedIndex = -1;
        lstObjetivoEstrategico.Height = lstObjetivoEstrategico.Items.Count <= 1 ? 17 : lstObjetivoEstrategico.Items.Count * 17;
    }

    protected void lstObjetivoEstrategico_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstObjetivoEstrategico.SelectedIndex < 0)
            return;

        ListItem _item = lstObjetivoEstrategico.SelectedItem;
        lstObjetivoEstrategico.Items.Remove(lstObjetivoEstrategico.SelectedItem);
        lstObjetivoEstrategico.SelectedIndex = -1;
        lstObjetivoEstrategico.Height = lstObjetivoEstrategico.Items.Count <= 1 ? 17 : lstObjetivoEstrategico.Items.Count * 17;

        drpObjetivoEstrategico.Items.Add(_item);
        drpObjetivoEstrategico.SelectedIndex = 0;
    }

    protected void drpObjetivoDeCalidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpObjetivoDeCalidad.SelectedIndex < 1)
            return;

        ListItem _item = drpObjetivoDeCalidad.SelectedItem;
        drpObjetivoDeCalidad.Items.Remove(drpObjetivoDeCalidad.SelectedItem);
        drpObjetivoDeCalidad.SelectedIndex = 0;

        lstObjetivoDeCalidad.Items.Add(_item);
        lstObjetivoDeCalidad.SelectedIndex = -1;
        lstObjetivoDeCalidad.Height = lstObjetivoDeCalidad.Items.Count <= 1 ? 17 : lstObjetivoDeCalidad.Items.Count * 17;
    }

    protected void lstObjetivoDeCalidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstObjetivoDeCalidad.SelectedIndex < 0)
            return;

        ListItem _item = lstObjetivoDeCalidad.SelectedItem;
        lstObjetivoDeCalidad.Items.Remove(lstObjetivoDeCalidad.SelectedItem);
        lstObjetivoDeCalidad.SelectedIndex = -1;
        lstObjetivoDeCalidad.Height = lstObjetivoDeCalidad.Items.Count <= 1 ? 17 : lstObjetivoDeCalidad.Items.Count * 17;

        drpObjetivoDeCalidad.Items.Add(_item);
        drpObjetivoDeCalidad.SelectedIndex = 0;
    }

    protected void btnGuardarIndiceGlobalNuevo_Click(object sender, EventArgs e)
    {
        if (txtFechaDeVigenciaNuevo.Text != "" &&
            txtPesoNuevo.Text != "")
        {
            _dtIndiceGlobal.Rows.Clear();

            foreach (GridViewRow _linea in grvIndiceGlobal.Rows)
            {
                if (_linea.RowType == DataControlRowType.Header ||
                    _linea.Cells[1].Text == "&nbsp;")
                    continue;

                _dtIndiceGlobal.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                    _linea.Cells[1].Text
                    );
            }
            _dtIndiceGlobal.Rows.Add(
                "", txtFechaDeVigenciaNuevo.Text, txtPesoNuevo.Text
                );

            grvIndiceGlobal.DataSource = _dtIndiceGlobal;
            grvIndiceGlobal.DataBind();
        }
        else
            modIndiceGlobal.Show();
    }

    protected void lblIdBorrarIG_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para EliminarPesoDeIG
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcIndicador.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if(((LinkButton)sender).ToolTip != "")
        {
            string _periodo = ((LinkButton)sender).Text.Substring(3).Replace('/', '-');
            List<sgcMedicion> _mediciones = MetodosMedicion.ObtenerTodos(conZupla);

            if (!_mediciones.Any(med => med.IdIndicador == int.Parse(pnlEditarIndicador.ToolTip) && med.Periodo == _periodo))
            {
                MetodosIndiceGlobal.Borrar(int.Parse(((LinkButton)sender).ToolTip), conZupla);

                btnCodigoDeIndicador_Click(grvIndicadores.SelectedRow.Cells[0].Controls[1], new EventArgs());
            }
            else
            {
                lblInfo.Text = "Este periodo ya tiene medición registrada.";
                lblInfo.ForeColor = System.Drawing.Color.Red;
                return;
            }
        }
    }

    protected void drpFiltroDeProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        List<sgcIndicador> _indicadores = MetodosIndicador.ObtenerTodos(conZupla);

        if (drpFiltroDeProcesos.SelectedIndex > 0)
        {
            foreach (sgcIndicador _indicador in _indicadores.Where(ind => ind.IdProceso == int.Parse(drpFiltroDeProcesos.SelectedValue)))
            {
                _dtIndicadores.Rows.Add(_indicador.Id, _indicador.CodigoDeIndicador, _procesos.First(pro => pro.Id == _indicador.IdProceso).CodigoProceso, _indicador.Activo ? "True" : "False");
            }
            grvIndicadores.DataSource = _dtIndicadores;
            grvIndicadores.DataBind();
        }
        else
        {
            foreach (sgcIndicador _indicador in _indicadores)
            {
                _dtIndicadores.Rows.Add(_indicador.Id, _indicador.CodigoDeIndicador, _procesos.First(pro => pro.Id == _indicador.IdProceso).CodigoProceso, _indicador.Activo ? "True" : "False");
            }
            grvIndicadores.DataSource = _dtIndicadores;
            grvIndicadores.DataBind();
        }

        grvIndicadores.SelectedIndex = -1;

        _dtIndicadorParametros.Rows.Add("", "", "", "");
        grvParametros.DataSource = _dtIndicadorParametros;
        grvParametros.DataBind();

        _dtIndiceGlobal.Rows.Add("", "", "");
        grvIndiceGlobal.DataSource = _dtIndiceGlobal;
        grvIndiceGlobal.DataBind();
    }

    protected void grvParametros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            ((DropDownList)e.Row.Cells[4].Controls[1]).SelectedIndex =
                ((DropDownList)e.Row.Cells[4].Controls[1]).Items.IndexOf(
                ((DropDownList)e.Row.Cells[4].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[4].Controls[3]).Text));
        }
    }
}