using Aplicacion.Inventario;
using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_Bobinas_Existencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<invAlmacen> _almacenes = new List<invAlmacen>();
    List<DTOBobinaExistencia> _existenciaDeBobinas = new List<DTOBobinaExistencia>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Existencia de bobinas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvExistencia.Substring(0, 1) == "1")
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

        _almacenes = MetodosAlmacen.BuscarPorTipoAlmacen(3, conZupla);
        CrearFormulario();
        
        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
        }

        CargarExistencia();
    }

    private void CargarExistencia()
    {
        List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla).OrderByDescending(esp => esp.FechaVigencia).ToList();
        _existenciaDeBobinas = ServicioInvBobina.ObtenerExistencias(DateTime.Parse(txtFecha.Text));
        if (Session["_existenciaDeBobinas"] != null)
            Session["_existenciaDeBobinas"] = _existenciaDeBobinas;
        else
            Session.Add("_existenciaDeBobinas", _existenciaDeBobinas);

        bool _lineaSombreada = false;
        decimal[] _totalAlmacen = new decimal[10];
        foreach (var _existenciaDeBobinasPorProducto in _existenciaDeBobinas.GroupBy(exi => exi.IdProducto))
        {
            string _idProducto = _existenciaDeBobinasPorProducto.First().IdProducto.ToString();
            string _codigoDeProducto = _existenciaDeBobinasPorProducto.First().CodigoDeProducto;
            int _cantidadEnPS = _existenciaDeBobinasPorProducto.Any(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[1].ToolTip) ?
                _existenciaDeBobinasPorProducto.Where(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[1].ToolTip).Sum(exi => exi.Cantidad) :
                0;
            decimal _pesoEnPS = _existenciaDeBobinasPorProducto.Any(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[1].ToolTip) ?
                _existenciaDeBobinasPorProducto.Where(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[1].ToolTip).Sum(exi => exi.Existencia) :
                0;
            int _cantidadEnPP = _existenciaDeBobinasPorProducto.Any(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[2].ToolTip) ?
                _existenciaDeBobinasPorProducto.Where(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[2].ToolTip).Sum(exi => exi.Cantidad) :
                0;
            decimal _pesoEnPP = _existenciaDeBobinasPorProducto.Any(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[2].ToolTip) ?
                _existenciaDeBobinasPorProducto.Where(exi => exi.IdAlmacen.ToString() == tblResumen.Rows[0].Cells[2].ToolTip).Sum(exi => exi.Existencia) :
                0;

            LinkButton lnkCantidadEnPS = new LinkButton { ID = "lnkCantidad" + tblResumen.Rows[0].Cells[1].ToolTip + "-" + _idProducto, Text = _cantidadEnPS > 0 ? string.Format("{0:n0}", _cantidadEnPS) : "", ToolTip = tblResumen.Rows[0].Cells[1].ToolTip + "-" + _idProducto };
            LinkButton lnkCantidadEnPP = new LinkButton { Text = _cantidadEnPP > 0 ? string.Format("{0:n0}", _cantidadEnPP) : "", ToolTip = tblResumen.Rows[0].Cells[2].ToolTip + "-" + _idProducto };
            lnkCantidadEnPS.Click += lnkCantidad_Click;
            lnkCantidadEnPP.Click += lnkCantidad_Click;

            TableRow _tr = new TableRow { BackColor = _lineaSombreada ? Color.LightGray : Color.Transparent };
            _tr.Cells.Add(new TableCell { Text = _codigoDeProducto, ToolTip = _idProducto, HorizontalAlign = HorizontalAlign.Left, BorderWidth = new Unit(1) });
            TableCell _tcCantidadEnPS = new TableCell { HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) };
            _tcCantidadEnPS.Controls.Add(lnkCantidadEnPS);
            _tr.Cells.Add(_tcCantidadEnPS);
            _tr.Cells.Add(new TableCell { Text = _pesoEnPS > 0 ? string.Format("{0:n2}", _pesoEnPS) : "", HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) });
            TableCell _tcCantidadEnPP = new TableCell { HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) };
            _tcCantidadEnPP.Controls.Add(lnkCantidadEnPP);
            _tr.Cells.Add(_tcCantidadEnPP);
            _tr.Cells.Add(new TableCell { Text = _pesoEnPP > 0 ? string.Format("{0:n2}", _pesoEnPP) : "", HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) });
            _tr.Cells.Add(new TableCell { Text = _pesoEnPS > 0 || _pesoEnPP > 0 ? string.Format("{0:n2}", _pesoEnPS + _pesoEnPP) : "", HorizontalAlign = HorizontalAlign.Right, BorderWidth = new Unit(1) });

            tblResumen.Rows.AddAt(tblResumen.Rows.Count, _tr);

            _lineaSombreada = !_lineaSombreada;
        }

        decimal _totalZupla = 0;
        //// totales
        TableRow trTotales = new TableRow { BackColor = Color.FromName("#8db4e3") };
        trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
        foreach (invAlmacen _almacen in _almacenes)
        {
            _totalZupla += _existenciaDeBobinas.Where(exi => exi.IdAlmacen == _almacen.Id).Sum(exi => exi.Existencia);
            trTotales.Cells.Add(
                new TableCell
                {
                    Text = _existenciaDeBobinas.Any(exi => exi.IdAlmacen == _almacen.Id) ? string.Format("{0:n2}", _existenciaDeBobinas.Where(exi => exi.IdAlmacen == _almacen.Id).Sum(exi => exi.Existencia)) : "",
                    BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right, ColumnSpan = 2
                });
        }
        trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = string.Format("{0:n2}", _totalZupla), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }
            });
        tblResumen.Rows.Add(trTotales);
    }

    private void lnkCantidad_Click(object sender, EventArgs e)
    {
        List<DTOBobinaExistencia> _existenciaDeBobinasPorProducto = ((List<DTOBobinaExistencia>)Session["_existenciaDeBobinas"])
            .Where(bob => bob.IdAlmacen.ToString() == ((LinkButton)sender).ToolTip.Split('-').ElementAt(0) && bob.IdProducto.ToString() == ((LinkButton)sender).ToolTip.Split('-').ElementAt(1)).ToList();

        DataTable _dt = new DataTable();
        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("fechaDeBobina"),
            new DataColumn("numeroDeBobina"),
            new DataColumn("peso")
        });

        foreach (DTOBobinaExistencia _bobina in _existenciaDeBobinasPorProducto.OrderBy(bob => bob.FechaDeBobina).ThenBy(bob => bob.NumeroDeBobina))
        {
            _dt.Rows.Add(_bobina.FechaDeBobina.ToShortDateString(), _bobina.NumeroDeBobina.HasValue ? _bobina.NumeroDeBobina.Value : (int?)null, string.Format("{0:n2}", _bobina.Existencia));
        }

        lblProducto.Text = MetodosProducto.Buscar(int.Parse(((LinkButton)sender).ToolTip.Split('-').ElementAt(1)), conZupla).CodigoProducto;

        grvDetalleDeBobinasPorProducto.DataSource = _dt;
        grvDetalleDeBobinasPorProducto.DataBind();

        modDetalleDeBobinasPorProducto.Show();
    }

    private void CrearFormulario()
    {
        TableRow trEncabezdo = new TableRow { BackColor = Color.FromName("#8db4e3") };
        trEncabezdo.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Referencia", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100), RowSpan = 2 }
            });
        foreach (invAlmacen _almacen in _almacenes)
        {
            trEncabezdo.Cells.Add(
                new TableCell
                {
                    Text = _almacen.CodigoAlmacen,
                    ToolTip = _almacen.Id.ToString(),
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Center,
                    Wrap = false,
                    ColumnSpan = 2
                });
        }
        trEncabezdo.Cells.Add(new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100), RowSpan = 2 });
        TableRow trEncabezdo2 = new TableRow { BackColor = Color.FromName("#8db4e3") };
        trEncabezdo2.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Cantidad", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Peso total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Cantidad", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Peso total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
            });
        tblResumen.Rows.Add(trEncabezdo);
        tblResumen.Rows.Add(trEncabezdo2);
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        
    }

    private void LimpiarTabla()
    {
        for (int i = tblResumen.Rows.Count - 2; i > 1; i--)
            tblResumen.Rows.RemoveAt(i);
    }
}