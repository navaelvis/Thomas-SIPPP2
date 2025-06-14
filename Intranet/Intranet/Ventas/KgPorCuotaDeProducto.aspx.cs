using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.Ventas;
using Dominio.General;
using Dominio.Produccion;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_KgPorCuotaDeProducto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Kg. proyectados por producto" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.MttoCuotas.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;

        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            CargarDatos();
        }
    }

    private void CargarDatos()
    {
        DataTable _dt = new DataTable();
        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("codiProd"),
            new DataColumn("cuotaProducto"),
            new DataColumn("kgProducto"),
            new DataColumn("resultadoProducto"),
            new DataColumn("kgResultadoProducto")
        });

        List<venCuota> _cuotas = MetodosCuota.BuscarParaMes(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, conZupla);
        List<venFactura> _facturas = MetodosFactura.BuscarPorMesSinRuta(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, conZupla);
        _facturas = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? _facturas.Where(fac => fac.TipoDocu != "DV").ToList() : _facturas;
        List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), conZupla);
        //List<venFacturaDetalle> _facturasDetalles = new List<venFacturaDetalle>();
        //_facturas.ForEach(fac =>
        //{
        //    _facturasDetalles.AddRange(MetodosFacturaDetalle.BuscarPorNumeDocu(fac.NumeDocu, conZupla));
        //});
        List<proProducto> _productos = Datos.Produccion.MetodosProducto.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaiones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);

        decimal _totalKgPorMes = 0;
        decimal _totalKgPorVolumenMes = 0;
        foreach (venCuota _cuota in _cuotas)
        {
            if (_cuota.CuotaProducto > 0)
            {
                _dt.Rows.Add(
                    _cuota.CodiProd,
                    _cuota.CuotaProducto,
                    _productos.Any(pro => pro.CodigoVentor == _cuota.CodiProd) &&
                    _especificaiones.Any(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id) &&
                    _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                        .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.HasValue ?
                        string.Format("{0:n2}", _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                                                                .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.Value * _cuota.CuotaProducto) :
                        "",
                    _facturasDetalles.Where(facDet => facDet.CodiProd == _cuota.CodiProd).Sum(facDet => facDet.Cajas) > 0 ? string.Format("{0:n0}", _facturasDetalles.Where(facDet => facDet.CodiProd == _cuota.CodiProd).Sum(facDet => facDet.Cajas)) : "",
                    _productos.Any(pro => pro.CodigoVentor == _cuota.CodiProd) && _facturasDetalles.Where(facDet => facDet.CodiProd == _cuota.CodiProd).Sum(facDet => facDet.Cajas) > 0 &&
                    _especificaiones.Any(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id) &&
                    _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                        .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.HasValue ?
                        string.Format("{0:n2}", _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                                                                .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.Value * _facturasDetalles.Where(facDet => facDet.CodiProd == _cuota.CodiProd).Sum(facDet => facDet.Cajas)) :
                        ""
                    );

                _totalKgPorMes += (decimal)
                (_productos.Any(pro => pro.CodigoVentor == _cuota.CodiProd) &&
                 _especificaiones.Any(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id) &&
                 _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                        .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.HasValue ?
                        _especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                                        .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.Value * _cuota.CuotaProducto :
                        0);
            }
        }

        grvCuotaPorProducto.DataSource = _dt;
        grvCuotaPorProducto.DataBind();


        TableRow _trEncabezados = new TableRow { };
        TableCell _tcBlank = new TableCell { BackColor = Color.LightGray };
        TableCell _tcEncabezadoCuota = new TableCell { Text = "Kg. x cuota" };
        TableCell _tcEncabezadoVolumen = new TableCell { Text = "Kg. x volumen", BackColor = Color.LightGray };
        _trEncabezados.Cells.AddRange(new TableCell[]
        {
            _tcBlank, _tcEncabezadoCuota, _tcEncabezadoVolumen
        });
        tblTotales.Rows.AddAt(tblTotales.Rows.Count - 1, _trEncabezados);

        foreach (proGrupoMateriaPrima _grupo in MetodosGrupoMateriaPrima.ObtenerTodos(conZupla))
        {
            List<string> _codisProd = _productos.Where(pro => pro.IdGrupoMateriaPrima == _grupo.Id).Select(pro => pro.CodigoVentor).Distinct().ToList();
            decimal _totalPorGrupo = 0;
            decimal _totalVolumenPorGrupo = 0;
            foreach (venCuota _cuota in _cuotas.Where(cuo => _codisProd.Contains(cuo.CodiProd)))
            {
                decimal _cuotaEnKgPorProducto = 0;
                if (_productos.Any(pro => pro.CodigoVentor == _cuota.CodiProd) &&
                    _especificaiones.Any(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id && esp.KgCaja.HasValue))
                {
                    _cuotaEnKgPorProducto = (decimal)_especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == _cuota.CodiProd).First().Id)
                                                            .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.Value * _cuota.CuotaProducto;
                }

                _totalPorGrupo += _cuotaEnKgPorProducto;
            }
            _facturasDetalles.Where(facDet => _codisProd.Contains(facDet.CodiProd)).ToList().ForEach(facDet =>
                {
                    
                    _totalVolumenPorGrupo += (decimal)(_facturas.Where(fac => fac.NumeDocu == facDet.NumeDocu).First().TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas) *
                        (decimal)_especificaiones.Where(esp => esp.IdProducto == _productos.Where(pro => pro.CodigoVentor == facDet.CodiProd).First().Id)
                                                            .OrderByDescending(esp => esp.FechaVigencia).First().KgCaja.Value;
                });
            _totalKgPorVolumenMes += _totalVolumenPorGrupo;

            TableRow _trGrupo = new TableRow { };
            TableCell _tcGrupo = new TableCell { Text = _grupo.CodigoGrupoMateriaPrima, Width = new Unit(70), BackColor = Color.LightGray };
            TableCell _tcTotalGrupo = new TableCell
            {
                Text = string.Format("{0:n2}", _totalPorGrupo),
                HorizontalAlign = HorizontalAlign.Right,
                Width = new Unit(120)
            };
            TableCell _tcTotalVolumenGrupo = new TableCell
            {
                Text = string.Format("{0:n2}", _totalVolumenPorGrupo),
                HorizontalAlign = HorizontalAlign.Right,
                Width = new Unit(120),
                BackColor = Color.LightGray
            };

            _trGrupo.Cells.AddRange(new TableCell[] { _tcGrupo, _tcTotalGrupo, _tcTotalVolumenGrupo });

            tblTotales.Rows.AddAt(tblTotales.Rows.Count - 1, _trGrupo);
        }

        lblKgTotales.Text = _totalKgPorMes > 0 ? string.Format("{0:n2}", _totalKgPorMes) : "";
        lblKgTotalesVolumen.Text = _totalKgPorVolumenMes > 0 ? string.Format("{0:n2}", _totalKgPorVolumenMes) : "";
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void txtAno_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
}