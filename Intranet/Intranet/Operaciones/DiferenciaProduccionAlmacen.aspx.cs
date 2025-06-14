using AjaxControlToolkit;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.Ventas;
using Dominio.General;
using Dominio.Produccion;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_DiferenciaProduccionAlmacen : System.Web.UI.Page
{
    private Conexion con = new Conexion(TipoBaseDatos.MySql);
    List<venRuta> _rutas = new List<venRuta>();
    List<venFactura> _facturasAno = new List<venFactura>();
    List<proProduccion> _produccionAno = new List<proProduccion>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Diferencia entre producción y ventas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), con);

            if (_usuario != null && _usuario.TableroIndicadores.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 2;
        }

        _rutas = MetodosRuta.ObtenerTodos(con);
        _facturasAno = MetodosFactura.BuscarPorAno(int.Parse(txtAno.Text));
        _produccionAno = MetodosProduccion.BuscarPorAno(int.Parse(txtAno.Text), con);

        CrearPlantilla();
        CargarDatos();
        GenerarGraficaBalanceAlmacen();
    }

    private void CrearPlantilla()
    {
        var _productosVentor = Datos.Produccion.MetodosProducto.ObtenerTodos(con).GroupBy(pro => pro.CodigoVentor).ToList();

        foreach (var _productoVentor in _productosVentor)
        {
            string _idsProducto = "";
            foreach (proProducto _producto in _productoVentor)
            {
                _idsProducto += _producto.Id + "-";
            }

            TableRow trProducto = new TableRow { };
            trProducto.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _productoVentor.Key, ToolTip = _idsProducto, HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) },
            });
            tblResumen.Rows.Add(trProducto);
        }

        TableRow trTotal = new TableRow { BackColor = Color.FromName("#8db4e3"), BorderWidth = new Unit(1) };
        trTotal.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Totales", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
        });
        tblResumen.Rows.Add(trTotal);
    }

    private void GenerarGraficaBalanceAlmacen()
    {
        for (int i = 1; i <= drpMes.SelectedIndex + 1; i++)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(con);
            List<venFactura> _facturasMes = new List<venFactura>();
            foreach (venRuta _ruta in _rutas)
            {
                //_facturasMes.AddRange(MetodosFactura.BuscarPorMesRuta(int.Parse(txtAno.Text), i, _ruta.CodigoRuta.Trim(), con));
                _facturasMes.AddRange(_facturasAno.Where(fac => fac.Ruta.CodigoRuta.Trim() == _ruta.CodigoRuta.Trim() && fac.Fecha.Month == i).ToList());
            }
            //List<proProduccion> _produccionMes = MetodosProduccion.BuscarPorMes((Mes)(i), int.Parse(txtAno.Text), con);
            List<proProduccion> _produccionMes = _produccionAno.Where(pro => pro.Fecha.Month == i).ToList();

            graBalanceAlmacen.Series[0].Points.AddXY(((Mes)i).ToString(), _produccionMes.Sum(pro => pro.CajasBulto) - _facturasMes.Sum(fac => fac.Detalles.Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas)));
        }
    }

    private void CargarDatos()
    {
        
        List<venFactura> _facturasMes = new List<venFactura>();
        foreach (venRuta _ruta in _rutas)
        {
            //_facturasMes.AddRange(MetodosFactura.BuscarPorMesRuta(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _ruta.CodigoRuta.Trim(), con));
            _facturasMes.AddRange(_facturasAno.Where(fac => fac.Ruta.CodigoRuta.Trim() == _ruta.CodigoRuta.Trim() && fac.Fecha.Month == drpMes.SelectedIndex + 1).ToList());
        }
        //List<proProduccion> _produccionMes = MetodosProduccion.BuscarPorMes((Mes)(drpMes.SelectedIndex + 1), int.Parse(txtAno.Text), con);
        List<proProduccion> _produccionMes = _produccionAno.Where(pro => pro.Fecha.Month == drpMes.SelectedIndex + 1).ToList();

        lblCajasProducidas.Text = string.Format("{0:n0}", _produccionMes.Sum(pro => pro.CajasBulto));
        lblCajasVendidas.Text = string.Format("{0:n0}", _facturasMes.Sum(fac => fac.Detalles.Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas)));
        btnBalanceAlmacen.Text = string.Format("{0:n0}", _produccionMes.Sum(pro => pro.CajasBulto) - _facturasMes.Sum(fac => fac.Detalles.Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas)));

        int _totalProducidas = 0;
        int _totalVendidas = 0;
        //// desglose por producto
        for (int i = 2; i < tblResumen.Rows.Count - 1; i++)
        {
            int _cajasProducidas = 0;
            int _cajasVendidas = 0;

            //// cajas producidas
            if (_produccionMes.Any(pro => tblResumen.Rows[i].Cells[0].ToolTip.Split('-').Contains(pro.IdProducto.ToString())))
            {
                tblResumen.Rows[i].Cells[1].Text = string.Format("{0:n0}", _produccionMes.Where(pro => tblResumen.Rows[i].Cells[0].ToolTip.Split('-').Contains(pro.IdProducto.ToString())).Sum(pro => pro.CajasBulto));

                _totalProducidas += _produccionMes.Where(pro => tblResumen.Rows[i].Cells[0].ToolTip.Split('-').Contains(pro.IdProducto.ToString())).Sum(pro => pro.CajasBulto);
                _cajasProducidas += _produccionMes.Where(pro => tblResumen.Rows[i].Cells[0].ToolTip.Split('-').Contains(pro.IdProducto.ToString())).Sum(pro => pro.CajasBulto);
            }
            else
                tblResumen.Rows[i].Cells[1].Text = "";

            //// cajas vendidas
            if (_facturasMes.Any(fac => fac.Detalles.Any(facDet => facDet.CodiProd == tblResumen.Rows[i].Cells[0].Text)))
            {
                tblResumen.Rows[i].Cells[2].Text = string.Format("{0:n0}", _facturasMes.Sum(fac => fac.Detalles.Where(facDet => facDet.CodiProd == tblResumen.Rows[i].Cells[0].Text).Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas)));

                _totalVendidas += _facturasMes.Sum(fac => fac.Detalles.Where(facDet => facDet.CodiProd == tblResumen.Rows[i].Cells[0].Text).Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas));
                _cajasVendidas += _facturasMes.Sum(fac => fac.Detalles.Where(facDet => facDet.CodiProd == tblResumen.Rows[i].Cells[0].Text).Sum(facDet => fac.TipoDocu == "DV" ? facDet.Cajas * -1 : facDet.Cajas));
            }
            else
                tblResumen.Rows[i].Cells[2].Text = "";

            //// diferencia
            tblResumen.Rows[i].Cells[3].Text = _cajasProducidas > 0 || _cajasVendidas > 0 ? string.Format("{0:n0}", _cajasProducidas - _cajasVendidas) : "";
            tblResumen.Rows[i].Cells[3].ForeColor = (_cajasProducidas > 0 || _cajasVendidas > 0) && _cajasProducidas - _cajasVendidas < 0 ? Color.Red : Color.Black;
        }

        //tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[1].Text = _totalProducidas > 0 ? string.Format("{0:n0}", _totalProducidas) : "";
        //tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[2].Text = _totalVendidas > 0 ? string.Format("{0:n0}", _totalVendidas) : "";
        //tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[3].Text = _totalProducidas > 0 || _totalVendidas > 0 ? string.Format("{0:n0}", _totalProducidas - _totalVendidas) : "";
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}