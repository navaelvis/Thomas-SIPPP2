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

public partial class RRHH_Reportes_EvaluacionIndividual : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();
    List<rrhhFactor> _factores = new List<rrhhFactor>();
    List<rrhhTrabajador> _trabajadores;
    private int _idNivel = 2;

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
        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
        BuscarEvaluacionParaPeriodoTrabajador();

        if (!IsPostBack) { }
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "Print", "jQuery('#divToPrint').print()", true);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Print", "javascript:ImprimirEvaluacion();", true);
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
            _tcRango.Style.Add("font-size", "12px");
            _tcRango.ColumnSpan = (int)_rango.LimiteSuperior - (int)_rango.LimiteInferior + 1;
            tblEvaluacion.Rows[0].Cells.Add(_tcRango);

            for (int _escala = (int)_rango.LimiteInferior; _escala <= _rango.LimiteSuperior; _escala++)
            {
                TableCell _tcEscala = new TableCell { Text = _escala.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
                _trEscalas.Font.Bold = true;
                _trEscalas.BackColor = Color.FromName("#c0c0c0");
                _trEscalas.Cells.Add(_tcEscala);
                if (_escalaMenor > _rango.LimiteInferior)
                    _escalaMenor = (int)_rango.LimiteInferior;
                if (_escalaMayor < _rango.LimiteSuperior)
                    _escalaMayor = (int)_rango.LimiteSuperior;
            }
        }
        TableCell _total = new TableCell { Text = "Puntos por<br/>competencia", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
        tblEvaluacion.Rows[0].Cells.Add(_total);
        tblEvaluacion.Rows.Add(_trEscalas);

        //// factores
        List<rrhhFactorNivel> _factoresNivel = MetodosFactorNivel.ObtenerTodos(conZupla).Where(fac => fac.IdNivel == _idNivel).ToList();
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
                CheckBox _chk = new CheckBox { };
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
        TableCell _tcTotalLiteral = new TableCell { Text = "INDICE DE COMPETENCIA INDIVIDUAL (TOTAL DE PUNTOS / No. COMPETENCIAS EVALUADAS)", HorizontalAlign = HorizontalAlign.Left, BorderWidth = new Unit(1), ColumnSpan = _escalaMayor - 1, Height = new Unit(30) };
        TableCell _tcTotal = new TableCell { ColumnSpan = 4, HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) };
        _tcTotal.Font.Size = new FontUnit(15);
        _tcTotal.Font.Bold = true;
        _trTotal.Cells.Add(_tcTotalLiteral);
        _trTotal.Cells.Add(_tcTotal);
        tblEvaluacion.Rows.Add(_trTotal);

        //// linea de calificación cualitativa
        TableRow _trCalificacionCualitativa = new TableRow { };
        TableCell _tcCalificaciónCualitativaLiteral = new TableCell { Text = "RESULTADO DE LA EVALUACIÓN GLOBAL", ColumnSpan = _escalaMayor - 1, HorizontalAlign = HorizontalAlign.Left, BorderWidth = new Unit(1) };
        TableCell _tcCalificaciónCualitativa = new TableCell { ColumnSpan = 4, HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) };
        _tcCalificaciónCualitativa.Font.Size = new FontUnit(15);
        _tcCalificaciónCualitativa.Font.Bold = true;
        _trCalificacionCualitativa.Cells.Add(_tcCalificaciónCualitativaLiteral);
        _trCalificacionCualitativa.Cells.Add(_tcCalificaciónCualitativa);
        tblEvaluacion.Rows.Add(_trCalificacionCualitativa);
    }

    private void BuscarEvaluacionParaPeriodoTrabajador()
    {
        string _idPeriodo = Request.QueryString["evaluacion"].Split('-').ElementAt(0);
        string _idTrabajador = Request.QueryString["evaluacion"].Split('-').ElementAt(1);

        rrhhEvaluacion _evaluacion = MetodosEvaluacion.ObtenerTodos(conZupla)
            .First(eva => eva.IdTrabajador.ToString() == _idTrabajador &&
                                   eva.IdPeriodo.ToString() == _idPeriodo);

        rrhhNivel _nivel = MetodosNivel.Buscar(_evaluacion.IdNivel, conZupla);
        lblNivel.Text = _nivel.CodigoDeNivel;
        lblNivel.ToolTip = _nivel.Id.ToString();

        rrhhPeriodo _periodo = MetodosPeriodo.Buscar(_evaluacion.IdPeriodo, conZupla);
        lblDesde.Text = _periodo.Desde;
        lblHasta.Text = _periodo.Hasta;

        lblFecha.Text = _evaluacion.Fecha.ToShortDateString();

        _idNivel = _evaluacion.IdNivel;
        CrearPlantilla();

        if (_evaluacion != null)
        {
            rrhhTrabajador _trabajador = _trabajadores.First(tra => tra.id == _evaluacion.IdTrabajador);

            lblFecha.Text = _evaluacion.Fecha.ToShortDateString();
            lblPeriodo.Text = _periodo.CodigoDePeriodo;
            lblTrabajador.Text = _trabajador.Nombre;
            lblCedula.Text = _trabajador.Cedula;
            lblFechaIngreso.Text = _trabajador.FechaIngreso.ToShortDateString();
            lblCargo.Text = _trabajador.Cargo;
            lblDepartamento.Text = _trabajador.Departamento;
            lblEvaluador.Text = _trabajadores.First(tra => tra.id == _evaluacion.IdEvaluador).Nombre;
            txtFormacion.Text = _evaluacion.Formacion;
            txtMejoramiento.Text = _evaluacion.Mejoramiento;
            txtDesarrollo.Text = _evaluacion.Desarrollo;
            txtAspectosPositivos.Text = _evaluacion.AspectosPositivos;
            txtAspectosFortalecer.Text = _evaluacion.AspectosFortalecer;
            txtObjetivos.Text = _evaluacion.Objetivos;
            txtComentarios.Text = _evaluacion.Comentarios;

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

        CalcularEvaluacion();
    }

    protected void CalcularEvaluacion()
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

        //tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 2].Cells[0].Text = tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 2].Cells[0].Text + "&nbsp;" +
        //    (_sumaTotalesPorCompetencia > 0 ? MetodosRangoDeEvaluacion.ObtenerTodos(conZupla).Where(ran => (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) >= ran.LimiteInferior &&
        //        (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) <= ran.LimiteSuperior).First().CodigoDeRango : "");
        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 2].Cells[1].Text = _sumaTotalesPorCompetencia > 0 ? string.Format("{0:n2}", (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4)) : "";
        tblEvaluacion.Rows[tblEvaluacion.Rows.Count - 1].Cells[1].Text = _sumaTotalesPorCompetencia > 0 ? MetodosRangoDeEvaluacion.ObtenerTodos(conZupla).Where(ran => (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) >= ran.LimiteInferior &&
                                                                                                                                                                       (decimal)_sumaTotalesPorCompetencia / (tblEvaluacion.Rows.Count - 4) <= ran.LimiteSuperior).First().CodigoDeRango : "";
    }
}