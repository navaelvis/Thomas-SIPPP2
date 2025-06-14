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
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Evaluacion_MatrizIdeal : System.Web.UI.Page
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
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }


        _factores = MetodosFactor.ObtenerTodos(conZupla);
        CrearPlantilla();

        if (!IsPostBack)
        {
            drpVersionesDeMatrizIdeal.DataSource = MetodosMatrizIdeal.ObtenerTodos(conZupla)
                .Select(fac => new { Fecha = fac.Fecha.ToShortDateString() }).Distinct().OrderByDescending(fac => fac);
            drpVersionesDeMatrizIdeal.DataTextField = "fecha";
            drpVersionesDeMatrizIdeal.DataValueField = "fecha";
            drpVersionesDeMatrizIdeal.DataBind();
            //drpVersionesDeMatrizIdeal.Items.Insert(0, "");

            CargarDatos();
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
                    @"<b style=""border: 1px solid #000000; transform: rotate(270deg); position: absolute; font-size: 13px; height: 27px; width: 350px; top: 150px; left:" +
                    (183 + (28 * _fac)).ToString() + @"px; "" title=""" + _factores[_fac].Descripcion + @""" >" + _factores[_fac].CodigoDeFactor + "</b>"
                )
            );

            _ordenIdsFactores.Add(_factores[_fac].Id);
        }
        #endregion

        #region lineas (cargos)
        List<rrhhCargo> _cargos = MetodosCargo.ObtenerTodos(conZupla);
        List<rrhhFactorNivel> _factorNivel = MetodosFactorNivel.ObtenerTodos(conZupla);
        List<rrhhCargoNivel> _cargoNivel = MetodosCargoNivel.ObtenerTodos(conZupla);

        bool _lineaSombreada = true;
        foreach (rrhhCargo _cargo in _cargos.OrderBy(car => car.CodigoDeCargo))
        {
            TableRow _trCargo = new TableRow { BackColor = _lineaSombreada ? Color.LightGray : Color.White };
            _trCargo.Font.Size = new FontUnit(11);
            TableCell _tcCargo = new TableCell { Text = _cargo.CodigoDeCargo, ToolTip = _cargo.Id.ToString(), BorderWidth = new Unit(1), Wrap = false };
            _trCargo.Cells.Add(_tcCargo);
            for (int _columna = 0; _columna < _factores.Count; _columna++)
            {
                TextBox _txtCargoFactor = new TextBox {
                    //ID = "txtCargoFactor_" + _cargos.IndexOf(_cargo).ToString().PadLeft(2, '0') + "_" + _factores[_columna].Id.ToString().PadLeft(2, '0') + "_" + _columna.ToString().PadLeft(2, '0'),
                    ID = "txtCargoFactor_" + _cargos.IndexOf(_cargo).ToString().PadLeft(2, '0') + "_" + _columna.ToString().PadLeft(2, '0'),
                    Width = new Unit(20) };
                _txtCargoFactor.Style.Add("border", "none");
                _txtCargoFactor.Style.Add("text-align", "center");
                //_txtCargoFactor.TextChanged += TxtCargoFactor_TextChanged;
                //_txtCargoFactor.AutoPostBack = true;
                _txtCargoFactor.BackColor = Color.Transparent;
                _txtCargoFactor.MaxLength = 2;
                _txtCargoFactor.Attributes.Add("onchange", "calcularTotalPorLinea(this);");

                TableCell _tcCargoFactor = new TableCell
                {
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Center,
                    Width = new Unit(27),
                    ToolTip = _factores[_columna].Id.ToString()
                };

                if (!_factorNivel.Any(facNiv => facNiv.IdNivel == _cargo.IdNivel && _tcCargoFactor.ToolTip == facNiv.IdFactor.ToString()))
                    _tcCargoFactor.BackColor = Color.Gray;
                else
                    _tcCargoFactor.Controls.Add(_txtCargoFactor);

                _trCargo.Cells.Add(_tcCargoFactor);
            }

            TableCell _tcPromedioCargo = new TableCell { Width = new Unit(50), BorderWidth = new Unit(1) };
            TextBox _txtPromedioCargo = new TextBox {
                ID = "_txtPromedioCargo_" + _cargos.IndexOf(_cargo).ToString().PadLeft(2, '0'),
                Width = new Unit(50), BackColor = Color.Transparent, BorderStyle = BorderStyle.None };
            _txtPromedioCargo.Font.Bold = true;
            _txtPromedioCargo.Style.Add("text-align", "center");
            _tcPromedioCargo.Controls.Add(_txtPromedioCargo);

            _trCargo.Cells.Add(_tcPromedioCargo);
            tblMatrizIdeal.Rows.Add(_trCargo);

            _lineaSombreada = !_lineaSombreada;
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
        List<rrhhMatrizIdeal> _matrizIdeal = MetodosMatrizIdeal.ObtenerTodos(conZupla)
            .Where(mat => mat.Fecha.ToShortDateString() == drpVersionesDeMatrizIdeal.SelectedItem.Text).ToList();

        for (int _linea = 1; _linea < tblMatrizIdeal.Rows.Count; _linea++)
        {
            decimal _totalPorCargo = 0;
            decimal _cantidadDeRegistros = 0;
            List<rrhhMatrizIdeal> _matrizIdealParaElCargo = _matrizIdeal.Where(mat => mat.IdCargo.ToString() == tblMatrizIdeal.Rows[_linea].Cells[0].ToolTip).ToList();
            for (int _factor = 0; _factor < _factores.Count; _factor++)
            {
                if (_matrizIdealParaElCargo.Any(mat => mat.IdFactor == _factores[_factor].Id))
                {
                    ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).Text = _matrizIdealParaElCargo.First(mat => mat.IdFactor == _factores[_factor].Id).ValorIdeal.ToString();
                    ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).ToolTip = _matrizIdealParaElCargo.First(mat => mat.IdFactor == _factores[_factor].Id).Id.ToString();

                    _totalPorCargo += _matrizIdealParaElCargo.First(mat => mat.IdFactor == _factores[_factor].Id).ValorIdeal;
                    _cantidadDeRegistros += 1;
                }
                else
                {
                    if(tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls.Count > 0) ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).Text = "" ;
                    if (tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls.Count > 0) ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).ToolTip = "";
                }
            }

            ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factores.Count + 1].Controls[0]).Text = _cantidadDeRegistros > 0 ? string.Format("{0:n2}", _totalPorCargo / _cantidadDeRegistros) : "";
        }

        //foreach (TableRow _linea in tblMatrizIdeal.Rows)
        //{
        //    for (int _factor = 1; _factor < _linea.Cells.Count - 1; _factor++)
        //    {
        //        if (_matrizIdeal.Any(mat => mat.IdCargo.ToString() == _linea.Cells[0].ToolTip &&
        //                                   mat.IdFactor.ToString() == ((Label)tblMatrizIdeal.Rows[0].Cells[_factor].Controls[0]).ToolTip))
        //        {
        //            ((TextBox)_linea.Cells[_factor].Controls[0]).Text = _matrizIdeal.Where(mat => mat.IdCargo.ToString() == _linea.Cells[0].ToolTip &&
        //                                                                                           mat.IdFactor.ToString() == ((Label)tblMatrizIdeal.Rows[0].Cells[_factor].Controls[0]).ToolTip).First().ValorIdeal.ToString();
        //            ((TextBox)_linea.Cells[_factor].Controls[0]).ToolTip = _matrizIdeal.Where(mat => mat.IdCargo.ToString() == _linea.Cells[0].ToolTip &&
        //                                                                                           mat.IdFactor.ToString() == ((Label)tblMatrizIdeal.Rows[0].Cells[_factor].Controls[0]).ToolTip).First().Id.ToString();
        //        }
        //    }

        //    if(tblMatrizIdeal.Rows.GetRowIndex(_linea) > 0)
        //        CalcularPromedioCargo(tblMatrizIdeal.Rows.GetRowIndex(_linea));
        //}
    }

    private void CalcularPromedioCargo(int pIndiceDeFila)
    {
        decimal _cuenta = 0;
        decimal _suma = 0;
        for (int _columna = 1; _columna < tblMatrizIdeal.Rows[pIndiceDeFila].Cells.Count - 1; _columna++)
        {
            if (tblMatrizIdeal.Rows[pIndiceDeFila].Cells[_columna].Controls.Count > 0 &&
                ((TextBox)tblMatrizIdeal.Rows[pIndiceDeFila].Cells[_columna].Controls[0]).Text != "")
            {
                _cuenta++;
                _suma = _suma + decimal.Parse(((TextBox)tblMatrizIdeal.Rows[pIndiceDeFila].Cells[_columna].Controls[0]).Text);
            }
        }

        if (_cuenta > 0)
            tblMatrizIdeal.Rows[pIndiceDeFila].Cells[tblMatrizIdeal.Rows[pIndiceDeFila].Cells.Count - 1].Text = Math.Round(_suma / _cuenta, 2).ToString().PadRight(5, '0');
        tblMatrizIdeal.Rows[pIndiceDeFila].Cells[tblMatrizIdeal.Rows[pIndiceDeFila].Cells.Count - 1].HorizontalAlign = HorizontalAlign.Center;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComAspecto.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = Color.Red;
            return;
        }

        for (int _cargo = 1; _cargo < tblMatrizIdeal.Rows.Count; _cargo++)
        {
            for (int _columna = 1; _columna < tblMatrizIdeal.Rows[_cargo].Cells.Count - 1; _columna++)
            {
                if (tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls.Count > 0)
                {
                    if (((TextBox)tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls[0]).ToolTip != "")
                    {
                        MetodosMatrizIdeal.Actualizar(new rrhhMatrizIdeal
                        {
                            Id = int.Parse(((TextBox)tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls[0]).ToolTip),
                            Fecha = DateTime.Parse(drpVersionesDeMatrizIdeal.SelectedItem.Text),
                            IdCargo = int.Parse(tblMatrizIdeal.Rows[_cargo].Cells[0].ToolTip),
                            IdFactor = int.Parse(tblMatrizIdeal.Rows[_cargo].Cells[_columna].ToolTip),
                            ValorIdeal = decimal.Parse(((TextBox)tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls[0]).Text),
                            Usuario = !string.IsNullOrEmpty(User.Identity.Name) ? User.Identity.Name.Split('\\').ElementAt(1) : ""
                        }, conZupla);
                    }
                    else if (((TextBox)tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls[0]).Text != "")
                    {
                        MetodosMatrizIdeal.Insertar(new rrhhMatrizIdeal
                        {
                            Fecha = ((Button)sender).Text == "Modificar" ? DateTime.Parse(drpVersionesDeMatrizIdeal.SelectedItem.Text) : DateTime.Parse(txtFechaDeVigencia.Text),
                            IdCargo = int.Parse(tblMatrizIdeal.Rows[_cargo].Cells[0].ToolTip),
                            IdFactor = int.Parse(tblMatrizIdeal.Rows[_cargo].Cells[_columna].ToolTip),
                            ValorIdeal = decimal.Parse(((TextBox)tblMatrizIdeal.Rows[_cargo].Cells[_columna].Controls[0]).Text),
                            Usuario = !string.IsNullOrEmpty(User.Identity.Name) ? User.Identity.Name.Split('\\').ElementAt(1) : ""
                        }, conZupla);
                    }
                }
            }
        }

        CargarDatos();

        lblInfo.Text = "Matriz Ideal guardada con éxito.";
        lblInfo.ForeColor = Color.Green;
        return;
    }

    protected void drpVersionesDeMatrizIdeal_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpVersionesDeMatrizIdeal.SelectedIndex > 0)
        {
            CargarDatos();
        }
        else
        {
            LimpiarControles();
        }
    }

    private void LimpiarControles()
    {
        for (int _linea = 1; _linea < tblMatrizIdeal.Rows.Count; _linea++)
        {
            for (int _factor = 0; _factor < _factores.Count; _factor++)
            {
                if (tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls.Count > 0)
                {
                    ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).Text = "";
                    ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factor + 1].Controls[0]).ToolTip = "";
                }
            }

            ((TextBox)tblMatrizIdeal.Rows[_linea].Cells[_factores.Count + 1].Controls[0]).Text = "";
        }
    }
}