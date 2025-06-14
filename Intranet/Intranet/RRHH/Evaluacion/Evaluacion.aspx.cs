using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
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

public partial class RRHH_Evaluacion_Evaluacion : System.Web.UI.Page
{
    List<rrhhTrabajador> _trabajadores;
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<rrhhFactor> _factores = new List<rrhhFactor>();
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluación de personal" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHEvaluacion.Substring(0, 1) == "1")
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

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoDeRango")
        });

        _factores = MetodosFactor.ObtenerTodos(conZupla).Where(ran => ran.Activo).ToList();
        CrearPlantilla();

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Today.ToShortDateString();

            CargarControles();
        }
    }

    private void CargarControles()
    {
        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla).OrderBy(tra => tra.Nombre).ToList();

        drpTrabajador.DataSource = _trabajadores;
        drpTrabajador.DataTextField = "nombre";
        drpTrabajador.DataValueField = "id";
        drpTrabajador.DataBind();
        drpTrabajador.Items.Insert(0, "Seleccione...");
        drpTrabajador.BackColor = Color.Orange;

        drpEvaluador.DataSource = _trabajadores.Where(tra => tra.Evaluador);
        drpEvaluador.DataTextField = "nombre";
        drpEvaluador.DataValueField = "id";
        drpEvaluador.DataBind();
        drpEvaluador.Items.Insert(0, "Seleccione...");

        drpNivel.DataSource = MetodosNivel.ObtenerTodos(conZupla);
        drpNivel.DataTextField = "codigoDeNivel";
        drpNivel.DataValueField = "id";
        drpNivel.DataBind();
        drpNivel.SelectedIndex = 1;

        List<rrhhPeriodo> _periodos = MetodosPeriodo.ObtenerTodos(conZupla);//.Where(per => per.Activo).ToList();
        drpPeriodo.DataSource = _periodos.OrderByDescending(per => per.Id);
        drpPeriodo.DataTextField = "codigoDePeriodo";
        drpPeriodo.DataValueField = "id";
        drpPeriodo.DataBind();
        drpPeriodo.Items.Insert(0, "Seleccione...");
        drpPeriodo.BackColor = Color.Orange;
    }

    private void CrearPlantilla()
    {
        List<rrhhRangoDeEvaluacion> _rangos = MetodosRangoDeEvaluacion.ObtenerTodos(conZupla).Where(ran => ran.Activo).ToList();
        int _escalaMenor = 5;
        int _escalaMayor = 5;
        
        tblEvaluacion.Rows.Clear();

        TableRow _trHeader = new TableRow { BackColor = Color.FromName("#c0c0c0") };
        TableCell _tcHeader = new TableCell { Text = "Factores evaluados", ColumnSpan = 2, RowSpan = 2, HorizontalAlign = HorizontalAlign.Center };

        _trHeader.Cells.Add(_tcHeader);
        tblEvaluacion.Rows.Add(_trHeader);

        //// rangos
        TableRow _trEscalas = new TableRow { };
        foreach (rrhhRangoDeEvaluacion _rango in _rangos)
        {
            TableCell _tcRango = new TableCell { Text = "<b>" + _rango.CodigoDeRango + "</b>" + "<br/>" + "(" + _rango.Descripcion + ")", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80), BorderWidth = new Unit(1) };
            _tcRango.ColumnSpan = (int)_rango.LimiteSuperior - (int)_rango.LimiteInferior + 1;
            tblEvaluacion.Rows[0].Cells.Add(_tcRango);

            for (int _escala = (int)_rango.LimiteInferior; _escala <= _rango.LimiteSuperior; _escala++)
            {
                TableCell _tcEscala = new TableCell { Text = _escala.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
                _trEscalas.Font.Bold = true;
                _trEscalas.BackColor = Color.FromName("#c0c0c0");
                _trEscalas.Cells.Add(_tcEscala);
                if(_escalaMenor > _rango.LimiteInferior)
                    _escalaMenor = (int)_rango.LimiteInferior;
                if(_escalaMayor < _rango.LimiteSuperior)
                    _escalaMayor = (int)_rango.LimiteSuperior;
            }
        }
        TableCell _total = new TableCell { Text = "Puntos por<br/>competencia", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
        tblEvaluacion.Rows[0].Cells.Add(_total);
        tblEvaluacion.Rows.Add(_trEscalas);
        
        //// factores
        List<rrhhFactorNivel> _factoresNivel = MetodosFactorNivel.ObtenerTodos(conZupla).Where(fac => fac.IdNivel.ToString() == (IsPostBack ? drpNivel.SelectedItem.Value : "2")).ToList();
        foreach (rrhhFactor _factor in _factores)
        {
            if (!_factoresNivel.Any(facNiv => facNiv.IdFactor == _factor.Id))
                continue;

            TableRow _tr = new TableRow { };
            TableCell _tcFactor = new TableCell { Text = "<b>" + _factor.CodigoDeFactor + "</b>", ToolTip = _factor.Id.ToString(), BorderWidth = new Unit(1), Width = new Unit(150) };
            TableCell _tcDescripcion = new TableCell { Text = _factor.Descripcion, BorderWidth = new Unit(1), Width = new Unit(320) };
            _tcDescripcion.Font.Size = new FontUnit(7);
            _tr.Cells.Add(_tcFactor);
            _tr.Cells.Add(_tcDescripcion);
            for (int _columna = _escalaMenor; _columna <= _escalaMayor; _columna++)
            {
                TableCell _celda = new TableCell { BorderWidth = new Unit(1) };
                CheckBox _chk = new CheckBox { ID = _factor.Id + "-" + _columna, ViewStateMode = System.Web.UI.ViewStateMode.Enabled, EnableViewState = true };
                _celda.Controls.Add(_chk);
                _tr.Cells.Add(_celda);
            }
            TableCell _tcTotalPorCompetencia = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
            _tr.Cells.Add(_tcTotalPorCompetencia);
            tblEvaluacion.Rows.Add(_tr);
        }

        //// linea final de total
        TableRow _trTotal = new TableRow { };
        //_trTotal.Font.Size = new FontUnit(6);
        TableCell _tcTotalLiteral = new TableCell { Text = "INDICE DE COMPETENCIA INDIVIDUAL (TOTAL DE PUNTOS / No. COMPETENCIAS EVALUADAS)", HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1), ColumnSpan = _escalaMayor + 2, Height = new Unit(30) };
        TableCell _tcTotal = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
        _tcTotal.Font.Size = new FontUnit(15);
        _tcTotal.Font.Bold = true;
        _trTotal.Cells.Add(_tcTotalLiteral);
        _trTotal.Cells.Add(_tcTotal);
        tblEvaluacion.Rows.Add(_trTotal);

        //// linea de calificación cualitativa
        TableRow _trCalificacionCualitativa = new TableRow { };
        TableCell _tcCalificaciónCualitativa = new TableCell { ColumnSpan = 18, HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) };
        _trCalificacionCualitativa.Font.Size = new FontUnit(15);
        _trCalificacionCualitativa.Font.Bold = true;
        _trCalificacionCualitativa.Cells.Add(_tcCalificaciónCualitativa);
        tblEvaluacion.Rows.Add(_trCalificacionCualitativa);
    }

    protected void btnCalcularEvaluacion_Click(object sender, EventArgs e)
    {
        int _sumaTotalesPorCompetencia = 0;
        for (int _linea = 2; _linea < tblEvaluacion.Rows.Count - 1; _linea++)
        {
            for (int _columna = 2; _columna < tblEvaluacion.Rows[_linea].Cells.Count - 1; _columna++)
			{
                if (((CheckBox)tblEvaluacion.Rows[_linea].Cells[_columna].Controls[0]).Checked)
                {
                    tblEvaluacion.Rows[_linea].Cells[tblEvaluacion.Rows[_linea].Cells.Count - 1].Text = (_columna - 1).ToString();
                    _sumaTotalesPorCompetencia += _columna - 1;
                    break;
                }
			}
        }

        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 2].Cells[1].Text = _sumaTotalesPorCompetencia > 0 ? string.Format("{0:n2}", (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4)) : "";
        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 1].Cells[0].Text = _sumaTotalesPorCompetencia > 0 ? MetodosRangoDeEvaluacion.ObtenerTodos(conZupla).Where(ran => (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) >= ran.LimiteInferior &&
                                                                                                                                                                       (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) <= ran.LimiteSuperior).First().CodigoDeRango : "";
    }

    protected void drpTrabajador_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTrabajador.SelectedIndex > 0)
            drpTrabajador.BackColor = Color.White;

        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

        rrhhTrabajador _trabajador = _trabajadores.Where(tra => tra.id.ToString() == ((DropDownList)sender).SelectedValue).First();
        lblCedula.Text = _trabajador.Cedula;
        lblFechaIngreso.Text = _trabajador.FechaIngreso.ToShortDateString();
        lblCargo.Text = _trabajador.Cargo;
        lblDepartamento.Text = _trabajador.Departamento;

        try
        {
            int _idNivel = MetodosCargo.ObtenerTodos(conZupla).FirstOrDefault(car => car.CodigoDeCargo.ToLower() == _trabajador.Cargo.ToLower()).IdNivel;

            drpNivel.SelectedIndex = drpNivel.Items.IndexOf(drpNivel.Items.FindByValue(_idNivel.ToString()));

            drpNivel_SelectedIndexChanged(drpNivel, e);
        }
        catch { }

        BuscarEvaluacionParaPeriodoTrabajador();
    }

    protected void drpPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPeriodo.SelectedIndex > 0)
        {
            rrhhPeriodo _periodo = MetodosPeriodo.Buscar(int.Parse(drpPeriodo.SelectedValue), conZupla);
            lblDesde.Text = _periodo.Desde;
            lblHasta.Text = _periodo.Hasta;

            drpPeriodo.BackColor = Color.White;
        }

        BuscarEvaluacionParaPeriodoTrabajador();
    }

    private void BuscarEvaluacionParaPeriodoTrabajador()
    {
        LimpiarControles();

        if (drpTrabajador.SelectedIndex <= 0 || drpPeriodo.SelectedIndex <= 0)
            return;

        rrhhEvaluacion _evaluacion = MetodosEvaluacion.ObtenerTodos(conZupla)
            .FirstOrDefault(eva => eva.IdTrabajador.ToString() == drpTrabajador.SelectedValue &&
                                   eva.IdPeriodo.ToString() == drpPeriodo.SelectedValue);

        if (_evaluacion != null)
        {
            btnGuardarEvaluación.ToolTip = _evaluacion.Id.ToString();
            txtFecha.Text = _evaluacion.Fecha.ToShortDateString();
            drpEvaluador.SelectedIndex = drpEvaluador.Items.IndexOf(drpEvaluador.Items.FindByValue(_evaluacion.IdEvaluador.ToString()));
            lblCargo.Text = _evaluacion.Cargo != "" ? _evaluacion.Cargo : lblCargo.Text;
            txtFormacion.Text = _evaluacion.Formacion;
            txtMejoramiento.Text = _evaluacion.Mejoramiento;
            txtDesarrollo.Text = _evaluacion.Desarrollo;
            txtAspectosPositivos.Text = _evaluacion.AspectosPositivos;
            txtAspectosFortalecer.Text = _evaluacion.AspectosFortalecer;
            txtObjetivos.Text = _evaluacion.Objetivos;
            txtComentarios.Text = _evaluacion.Comentarios;
            drpNivel.SelectedIndex = drpNivel.Items.IndexOf(drpNivel.Items.FindByValue(_evaluacion.IdNivel.ToString()));

            CrearPlantilla();

            List<rrhhEvaluacionDetalle> _detalles = MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(_evaluacion.Id, conZupla);
            for (int _linea = 2; _linea < tblEvaluacion.Rows.Count - 1; _linea++)
            {
                for (int _columna = 2; _columna < tblEvaluacion.Rows[_linea].Cells.Count - 1; _columna++)
                {
                    if (_detalles.Any(det => det.IdFactor.ToString() == tblEvaluacion.Rows[_linea].Cells[0].ToolTip &&
                                             det.Calificacion == _columna - 1))
                    {
                        ((CheckBox)tblEvaluacion.Rows[_linea].Cells[_columna].Controls[0]).Checked = true;
                        break;
                    }
                }
            }
        }
        else
        {
            btnGuardarEvaluación.ToolTip = "";
        }

        btnCalcularEvaluacion_Click(new object(), new EventArgs());
        btnImprimir.Enabled = true;
    }

    protected void btnGuardarEvaluación_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo2.Text = "No tiene permisos para realizar esta acción.";
            lblInfo2.ForeColor = System.Drawing.Color.Red;
            return;
        }

        rrhhEvaluacion _evaluacion = new rrhhEvaluacion();
        List<rrhhEvaluacionDetalle> _evaluacionDetalles = new List<rrhhEvaluacionDetalle>();

        _evaluacion.CodigoDeEvaluacion = DateTime.Now.ToString("yyyyMMddHHmmssff");
        _evaluacion.Fecha = DateTime.Parse(txtFecha.Text);
        _evaluacion.IdTrabajador = int.Parse(drpTrabajador.SelectedValue);
        _evaluacion.Cargo = lblCargo.Text;
        _evaluacion.IdEvaluador = int.Parse(drpEvaluador.SelectedValue);
        _evaluacion.IdPeriodo = int.Parse(drpPeriodo.SelectedValue);
        _evaluacion.IdNivel = Int16.Parse(drpNivel.SelectedItem.Value);
        _evaluacion.CodigoDeNivel = drpNivel.SelectedItem.Text;
        _evaluacion.Formacion = txtFormacion.Text;
        _evaluacion.Mejoramiento = txtMejoramiento.Text;
        _evaluacion.Desarrollo = txtDesarrollo.Text;
        _evaluacion.AspectosPositivos = txtAspectosPositivos.Text;
        _evaluacion.AspectosFortalecer = txtAspectosFortalecer.Text;
        _evaluacion.Objetivos = txtObjetivos.Text;
        _evaluacion.Comentarios = txtComentarios.Text;
        _evaluacion.Departamento = lblDepartamento.Text;
        _evaluacion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

        if(btnGuardarEvaluación.ToolTip != "")
        {
            _evaluacion.Id = int.Parse(btnGuardarEvaluación.ToolTip);
            MetodosEvaluacion.Actualizar(_evaluacion, conZupla);
            MetodosEvaluacionDetalle.BorrarPorIdEvaluacion(_evaluacion.Id, conZupla);
        }
        else
        {
            MetodosEvaluacion.Insertar(_evaluacion, conZupla);
            _evaluacion = MetodosEvaluacion.Buscar(_evaluacion.CodigoDeEvaluacion, conZupla);
        }

        for (int _linea = 2; _linea < tblEvaluacion.Rows.Count - 1; _linea++)
        {
            for (int _columna = 2; _columna < tblEvaluacion.Rows[_linea].Cells.Count - 1; _columna++)
            {
                if (((CheckBox)tblEvaluacion.Rows[_linea].Cells[_columna].Controls[0]).Checked)
                {
                    rrhhEvaluacionDetalle _detalle = new rrhhEvaluacionDetalle();
                    _detalle.IdEvaluacion = _evaluacion.Id;
                    _detalle.IdFactor = int.Parse(tblEvaluacion.Rows[_linea].Cells[0].ToolTip);
                    _detalle.CodigoDeFactor = _factores.Where(fac => fac.Id.ToString() == tblEvaluacion.Rows[_linea].Cells[0].ToolTip).First().CodigoDeFactor;
                    _detalle.Calificacion = _columna - 1;
                    
                    //// si la celda 1 tiene tooltip axiste la evaluación: actualizar
                    if (tblEvaluacion.Rows[_linea].Cells[1].ToolTip != "")
                    {
                        _detalle.Id = int.Parse(tblEvaluacion.Rows[_linea].Cells[1].ToolTip);
                        MetodosEvaluacionDetalle.Actualizar(_detalle, conZupla);
                    }
                    else
                    {
                        MetodosEvaluacionDetalle.Insertar(_detalle, conZupla);
                    }
                }
            }
        }

        lblInfo1.Text = "Registro actualizado con éxito.";
        lblInfo2.Text = "Registro actualizado con éxito.";
        lblInfo1.ForeColor = Color.Green;
        lblInfo2.ForeColor = Color.Green;
    }

    private void LimpiarControles()
    {
        txtFormacion.Text = "";
        txtMejoramiento.Text = "";
        txtDesarrollo.Text = "";
        txtAspectosPositivos.Text = "";
        txtAspectosFortalecer.Text = "";
        txtObjetivos.Text = "";
        txtComentarios.Text = "";
        lblInfo1.Text = "";
        lblInfo2.Text = "";
        btnImprimir.Enabled = false;

        for (int _linea = 2; _linea < tblEvaluacion.Rows.Count - 1; _linea++)
        {
            for (int _columna = 2; _columna < tblEvaluacion.Rows[_linea].Cells.Count - 1; _columna++)
            {
                ((CheckBox)tblEvaluacion.Rows[_linea].Cells[_columna].Controls[0]).Checked = false;
            }
            tblEvaluacion.Rows[_linea].Cells[tblEvaluacion.Rows[_linea].Cells.Count - 1].Text = "";
        }
        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 2].Cells[1].Text = "";
        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 1].Cells[0].Text = "";
    }

    protected void drpNivel_SelectedIndexChanged(object sender, EventArgs e)
    {
        CrearPlantilla();
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/RRHH/Reportes/EvaluacionIndividual.aspx" + "?evaluacion=" + drpPeriodo.SelectedValue + "-" + drpTrabajador.SelectedValue, true);
    }
}