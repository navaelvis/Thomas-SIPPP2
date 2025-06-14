using Aplicacion.Ventas;
using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Ventas;
using Transversal.Enums;

public partial class Ventas_EvaluacionClienteTrasnportista_EvaluacionClienteTrasportista : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo y Ventas";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluación de cliente a trasnportista" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.VenEvaluacionClienteTransportista.Substring(0, 1) == "1")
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
            
        }
        else if (txtGuia.Text != "" ||
            Request["__EVENTTARGET"].Contains("btnBuscar") ||
            (Request.Form.Keys.Count > 10 && Request.Form.Keys[11].Contains("btnGuardar")))
        {
            CargarFacturas(MetodosFactura.BuscarPorNumeGuia(txtGuia.Text, conZupla));
        }

        txtGuia.Focus();
    }

    protected void txtGuia_TextChanged(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtGuia.Text))
            return;

        //venEvaluacionClienteTransportista _venEvaluacionClienteTransportista = MetodosEvaluacionClienteTransportista.BuscarPorNumeroDeGuia(txtGuia.Text, conZupla);
        //if(_venEvaluacionClienteTransportista != null)
        //{

        //}

        //CargarFacturas(MetodosFactura.BuscarPorNumeGuia(txtGuia.Text, conZupla));
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.VenEvaluacionClienteTransportista.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        List<DTOEvaluacionClienteTransportista> _evaluaciones = new List<DTOEvaluacionClienteTransportista>();
        string _factura = "";
        for (int _linea = 1; _linea < tblEvaluacionClienteTransportista.Rows.Count; _linea++)
        {
            DTOEvaluacionClienteTransportista _evaluacion = new DTOEvaluacionClienteTransportista();
            _evaluacion.Guia = txtGuia.Text;
            if (tblEvaluacionClienteTransportista.Rows[_linea].Cells.Count == 6 &&
                (((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).Checked ||
                    (((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[3].Controls[0]).Checked ||
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[4].Controls[0]).Checked ||
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[5].Controls[0]).Checked)))
            {
                _evaluacion.Id = ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).ToolTip != "" ?
                    int.Parse(((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).ToolTip) : 0;
                _evaluacion.IdAspecto = int.Parse(tblEvaluacionClienteTransportista.Rows[_linea].Cells[1].ToolTip);
                _evaluacion.Factura = tblEvaluacionClienteTransportista.Rows[_linea].Cells[0].Text;
                _evaluacion.Calificacion = ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).Checked ? 1 :
                    (((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[3].Controls[0]).Checked ? 2 :
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[4].Controls[0]).Checked ? 3 :
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[5].Controls[0]).Checked ? 4 : 0);
                _factura = tblEvaluacionClienteTransportista.Rows[_linea].Cells[0].Text;
                _evaluaciones.Add(_evaluacion);
            }
            else if(tblEvaluacionClienteTransportista.Rows[_linea].Cells.Count < 6 &&
                ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[1].Controls[0]).Checked ||
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).Checked ||
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[3].Controls[0]).Checked ||
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[4].Controls[0]).Checked)
            {
                _evaluacion.Id = ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[1].Controls[0]).ToolTip != "" ?
                    int.Parse(((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[1].Controls[0]).ToolTip) : 0;
                _evaluacion.IdAspecto = int.Parse(tblEvaluacionClienteTransportista.Rows[_linea].Cells[0].ToolTip);
                _evaluacion.Factura = _factura;
                _evaluacion.Calificacion = ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[1].Controls[0]).Checked ? 1 :
                    (((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[2].Controls[0]).Checked ? 2 :
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[3].Controls[0]).Checked ? 3 :
                    ((CheckBox)tblEvaluacionClienteTransportista.Rows[_linea].Cells[4].Controls[0]).Checked ? 4 : 0);
                _evaluaciones.Add(_evaluacion);
            }
        }
        if (ServicioVenEvaluacionClienteTransportista.ActualizarEvaluacionClienteTransportista(_evaluaciones, ""))
        {
            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = Color.Green;
        }
        else
        {
            lblInfo.Text = "Falló el intento de actualización.";
            lblInfo.ForeColor = Color.Red;
        }
    }

    protected void btnBuscarGuia_Click(object sender, EventArgs e)
    {
        txtGuia_TextChanged(sender, e);
    }

    private void CargarFacturas(List<venFactura> pFacturas)
    {
        if (pFacturas.Count > 0)
        {
            bool _sombreadoFactura = false;
            List<venAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla).Where(asp => asp.Activo).ToList();
            List<venEvaluacionClienteTransportista> _evaluaciones = MetodosEvaluacionClienteTransportista.BuscarPorNumeroDeGuia(txtGuia.Text, conZupla);

            foreach (venFactura _factura in pFacturas)
            {
                TableRow _trFactura = new TableRow { BorderWidth = new Unit(1) };
                TableCell _tcFactura = new TableCell { Text = _factura.NumeDocu, BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent, HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), RowSpan = _aspectos.Count };
                _trFactura.Cells.Add(_tcFactura);
                tblEvaluacionClienteTransportista.Rows.Add(_trFactura);
                bool _primeraLineaDeFactura = true;
                foreach (venAspecto _aspecto in _aspectos)
                {
                    TableRow _trAspecto = new TableRow { BorderWidth = new Unit(1) };
                    TableCell _tcAspecto = new TableCell { Text = _aspecto.Descripcion, ToolTip = _aspecto.Id.ToString(), BorderWidth = new Unit(1), BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent };
                    TableCell _tcMalo = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent };
                    CheckBox _chkMalo = new CheckBox { Checked = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id && eva.Calificacion == 1),
                        ToolTip = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id) ?
                                  _evaluaciones.First(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id).Id.ToString() :
                                  ""
                    };
                    _tcMalo.Controls.Add(_chkMalo);
                    TableCell _tcRegular = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent };
                    CheckBox _chkRegular = new CheckBox { Checked = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id && eva.Calificacion == 2),
                        ToolTip = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id) ?
                                  _evaluaciones.First(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id).Id.ToString() :
                                  ""
                    };
                    _tcRegular.Controls.Add(_chkRegular);
                    TableCell _tcBueno = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent };
                    CheckBox _chkBueno = new CheckBox { Checked = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id && eva.Calificacion == 3),
                        ToolTip = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id) ?
                                  _evaluaciones.First(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id).Id.ToString() :
                                  ""
                    };
                    _tcBueno.Controls.Add(_chkBueno);
                    TableCell _tcExcelente = new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BackColor = _sombreadoFactura ? Color.LightGray : Color.Transparent };
                    CheckBox _chkExcelente = new CheckBox { Checked = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id && eva.Calificacion == 4),
                        ToolTip = _evaluaciones.Any(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id) ?
                                  _evaluaciones.First(eva => eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id).Id.ToString() :
                                  ""
                    };
                    _tcExcelente.Controls.Add(_chkExcelente);
                    if (_primeraLineaDeFactura)
                    {
                        _trFactura.Cells.Add(_tcAspecto);
                        _trFactura.Cells.Add(_tcMalo);
                        _trFactura.Cells.Add(_tcRegular);
                        _trFactura.Cells.Add(_tcBueno);
                        _trFactura.Cells.Add(_tcExcelente);
                    }
                    else
                    {
                        _trAspecto.Cells.Add(_tcAspecto);
                        _trAspecto.Cells.Add(_tcMalo);
                        _trAspecto.Cells.Add(_tcRegular);
                        _trAspecto.Cells.Add(_tcBueno);
                        _trAspecto.Cells.Add(_tcExcelente);
                        tblEvaluacionClienteTransportista.Rows.Add(_trAspecto);

                    }
                    _primeraLineaDeFactura = false;
                }
                _sombreadoFactura = !_sombreadoFactura;
            }
        }
    }
}