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

public partial class RRHH_Reportes_EvaluacionVsMatrizIdeal : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _matrizIdeal = new DataTable();
    List<rrhhFactor> _factores = new List<rrhhFactor>();
    List<int> _ordenIdsFactores = new List<int>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Matriz ideal" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFactor.Substring(0, 1) == "1")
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


        _factores = MetodosFactor.ObtenerTodos(conZupla);
        CrearPlantilla();

        if (!IsPostBack)
        {
            drpPeriodos.DataSource = MetodosPeriodo.ObtenerTodos(conZupla).OrderByDescending(per => per.Id);
            drpPeriodos.DataTextField = "codigoDePeriodo";
            drpPeriodos.DataValueField = "id";
            drpPeriodos.DataBind();

            drpTrabajadores.DataSource = MetodosTrabajador.ObtenerTodos(conZupla).OrderBy(tra => tra.Nombre);
            drpTrabajadores.DataTextField = "nombre";
            drpTrabajadores.DataValueField = "id";
            drpTrabajadores.DataBind();
            drpTrabajadores.Items.Insert(0, "Seleccione...");

            //CargarDatos();
        }
    }

    private void CrearPlantilla()
    {
        #region cabecera (factores)
        TableRow _trCabecera = new TableRow { };
        _trCabecera.Font.Size = new FontUnit(11);

        TableCell _tcAreaProceso = new TableCell { Text = "Area/Proceso", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
        _trCabecera.Cells.Add(_tcAreaProceso);

        for (int _fac = 0; _fac < _factores.Count; _fac++)
        {
            divMatrizIdeal.Controls.Add(
                new LiteralControl(
                    @"<b style=""border: 1px solid #000000; transform: rotate(270deg); position: absolute; font-size: 13px; height: 27px; width: 350px; top: 195px; left:" +
                    (183 + (28 * _fac)).ToString() + @"px; "" title=""" + _factores[_fac].Descripcion + @""" >" + _factores[_fac].CodigoDeFactor + "</b>"
                )
            );

            _ordenIdsFactores.Add(_factores[_fac].Id);
        }
        #endregion

        

        #region indice por competencias
        //TableRow _trIndice = new TableRow { BackColor = _lineaSombreada ? Color.LightGray : Color.White };
        //_trIndice.Font.Size = new FontUnit(11);
        //TableCell _tcIndice = new TableCell { Text = _Indice.CodigoDeIndice, ToolTip = _Indice.Id.ToString(), BorderWidth = new Unit(1), Wrap = false };
        //_trIndice.Cells.Add(_tcIndice);
        //for (int _columna = 0; _columna < _factores.Count; _columna++)
        //{
        //    TextBox _txtIndiceFactor = new TextBox { Width = new Unit(20) };
        //    _txtIndiceFactor.Style.Add("border", "none");
        //    _txtIndiceFactor.Style.Add("text-align", "center");
        //    //_txtIndiceFactor.TextChanged += TxtIndiceFactor_TextChanged;
        //    _txtIndiceFactor.AutoPostBack = true;
        //    _txtIndiceFactor.BackColor = Color.Transparent;

        //    TableCell _tcIndiceFactor = new TableCell
        //    {
        //        BorderWidth = new Unit(1),
        //        HorizontalAlign = HorizontalAlign.Center,
        //        Width = new Unit(27),
        //        ToolTip = _factores[_columna].Id.ToString()
        //    };

        //    if (!_factorNivel.Any(facNiv => facNiv.IdNivel == _Indice.IdNivel && _tcIndiceFactor.ToolTip == facNiv.IdFactor.ToString()))
        //        _tcIndiceFactor.BackColor = Color.Gray;
        //    else
        //        _tcIndiceFactor.Controls.Add(_txtIndiceFactor);

        //    _trIndice.Cells.Add(_tcIndiceFactor);
        //}

        //TableCell _tcPromedioIndice = new TableCell { Width = new Unit(50), BorderWidth = new Unit(1) };
        //_trIndice.Cells.Add(_tcPromedioIndice);

        //tblMatrizIdeal.Rows.Add(_trIndice);
        #endregion
    }

    private void CargarDatos()
    {
        rrhhTrabajador _trabajador = MetodosTrabajador.Buscar(int.Parse(drpTrabajadores.SelectedValue), conZupla);
        rrhhCargo _cargo = MetodosCargo.ObtenerTodos(conZupla).First(car => car.CodigoDeCargo == _trabajador.Cargo);
        rrhhEvaluacion _evaluacion = MetodosEvaluacion.BuscarPorPeriodo(int.Parse(drpPeriodos.SelectedValue), conZupla).First(eva => eva.IdTrabajador == _trabajador.id);
        List<rrhhEvaluacionDetalle> _detalleDeEvaluacion = MetodosEvaluacionDetalle.BuscarPorIdEvaluacion(_evaluacion.Id, conZupla);
        List<rrhhFactor> _factores = MetodosFactor.ObtenerTodos(conZupla);
        List<rrhhMatrizIdeal> _matrizIdeal = MetodosMatrizIdeal.ObtenerTodos(conZupla).Where(mat => mat.IdCargo == _cargo.Id).ToList();
        

        TableRow _trTrabajador = new TableRow { BackColor = Color.LightGray };
        _trTrabajador.Font.Size = new FontUnit(11);
        TableRow _trMatrizIdeal = new TableRow { BackColor = Color.White };
        _trMatrizIdeal.Font.Size = new FontUnit(11);
        TableRow _trLinea = new TableRow { BorderStyle = BorderStyle.None };
        TableRow _trDiferencia = new TableRow { BackColor = Color.White };
        _trDiferencia.Font.Size = new FontUnit(11);

        TableCell _tcTrabajador = new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), Wrap = false, Width = new Unit(344) };
        _trTrabajador.Cells.Add(_tcTrabajador);
        TableCell _tcMatrizIdeal = new TableCell { Text = _trabajador.Cargo, BorderWidth = new Unit(1), Wrap = false, Width = new Unit(344) };
        _trMatrizIdeal.Cells.Add(_tcMatrizIdeal);
        TableCell _tcLinea = new TableCell { Text = "<hr />", BorderStyle = BorderStyle.None, Wrap = false, ColumnSpan = 50 };
        _trLinea.Cells.Add(_tcLinea);
        TableCell _tcDiferencia = new TableCell { Text = "Diferencia", BorderStyle = BorderStyle.None, Wrap = false, Width = new Unit(344) };
        _trDiferencia.Cells.Add(_tcDiferencia);

        foreach (rrhhFactor _factor in _factores)
        {
            TableCell _tcFactor = new TableCell
            {
                Text = _detalleDeEvaluacion.Any(det => det.IdFactor == _factor.Id) ? _detalleDeEvaluacion.First(det => det.IdFactor == _factor.Id).Calificacion.ToString() : "",
                Width = new Unit(27),
                BorderWidth = new Unit(1),
                Wrap = false,
                HorizontalAlign = HorizontalAlign.Center
            };
            TableCell _tcFactorMatrizIdeal = new TableCell
            {
                Text = _matrizIdeal.Any(det => det.IdFactor == _factor.Id) ? _matrizIdeal.First(mat => mat.IdFactor == _factor.Id).ValorIdeal.ToString() : "",
                Width = new Unit(27),
                BorderWidth = new Unit(1),
                Wrap = false,
                HorizontalAlign = HorizontalAlign.Center
            };

            TableCell _tcFactorDiferencia = new TableCell
            {
                Text = _detalleDeEvaluacion.Any(det => det.IdFactor == _factor.Id) && _detalleDeEvaluacion.First(det => det.IdFactor == _factor.Id).Calificacion < _matrizIdeal.First(mat => mat.IdFactor == _factor.Id).ValorIdeal
                ? (_matrizIdeal.First(mat => mat.IdFactor == _factor.Id).ValorIdeal - _detalleDeEvaluacion.First(det => det.IdFactor == _factor.Id).Calificacion).ToString() : "",
                Width = new Unit(27),
                BorderWidth = _detalleDeEvaluacion.Any(det => det.IdFactor == _factor.Id) && _detalleDeEvaluacion.First(det => det.IdFactor == _factor.Id).Calificacion < _matrizIdeal.First(mat => mat.IdFactor == _factor.Id).ValorIdeal ?
                new Unit(1) : new Unit(0),
                Wrap = false,
                HorizontalAlign = HorizontalAlign.Center
            };

            _trTrabajador.Cells.Add(_tcFactor);
            _trMatrizIdeal.Cells.Add(_tcFactorMatrizIdeal);
            _trDiferencia.Cells.Add(_tcFactorDiferencia);
        }

        tblMatrizIdeal.Rows.Add(_trTrabajador);
        tblMatrizIdeal.Rows.Add(_trMatrizIdeal);
        tblMatrizIdeal.Rows.Add(_trLinea);
        tblMatrizIdeal.Rows.Add(_trDiferencia);
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
}