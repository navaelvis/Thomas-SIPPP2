using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_InventarioFisico_ListadosParaCoteo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Listado para conteo" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoMovimiento.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            drpAlmacenes.DataSource = MetodosAlmacen.ObtenerTodos(conZupla).Where(alm => alm.IdTipoAlmacen == 4);
            drpAlmacenes.DataValueField = "id";
            drpAlmacenes.DataTextField = "codigoAlmacen";
            drpAlmacenes.DataBind();
            drpAlmacenes.Items.Insert(0, "Seleccione...");
        }
    }

    private void GenerarReporte()
    {
        List<int> _pasillos = new List<int>();
        if (txtPasillos.Text.Contains(','))
        {
            foreach (string _pasillo in txtPasillos.Text.Split(','))
                _pasillos.Add(int.Parse(_pasillo));
        }
        else if (txtPasillos.Text != "")
            _pasillos.Add(int.Parse(txtPasillos.Text));
        else
            _pasillos.AddRange(
                MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.CodigoDePasillo.StartsWith(drpAlmacenes.SelectedItem.Text))
                .Select(pas => int.Parse(pas.CodigoDePasillo.Substring(4, 2))).Distinct() .ToList());

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);
        //List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

        ////// escribe la cabecera del reporte
        //divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        //divReporte.Controls.Add(new LiteralControl { Text = "Reporte de inventario teórico<br />" });
        //divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Fecha: " + System.DateTime.Now.ToShortDateString() + "</p><br /><br />" });

        Table tblExistenciaPorProducto = new Table { ID="tblExistencia", HorizontalAlign = HorizontalAlign.Center, CellSpacing = 0 };
        tblExistenciaPorProducto.Font.Size = new FontUnit(9);

        

        bool _colorDeFondo = false;
        //// escribe el detalle por artículo
        //     for (int _pasillo = 1; _pasillo <= 60; _pasillo++)
        //     {
        //         List<invExistencia> _existenciasParaPasilloNivel1 = _existencias.Where(pas => pas.Ubicacion.Contains("P" + _pasillo.ToString().PadLeft(2, '0') + "N1")).ToList();
        //         List<invExistencia> _existenciasParaPasilloNivel2 = _existencias.Where(pas => pas.Ubicacion.Contains("P" + _pasillo.ToString().PadLeft(2, '0') + "N2")).ToList();
        //         for (int _estiba = 1; _estiba <= 8; _estiba++)
        //{
        //             if (
        //                 !_existenciasParaPasilloNivel1.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))) &&
        //                 !_existenciasParaPasilloNivel2.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0')))
        //                 )
        //                 continue;

        //             TableRow trExistencia = new TableRow { Height = new Unit(25) };
        //             trExistencia.Cells.AddRange(new TableCell[]
        //             {
        //                 new TableCell { Text = _existenciasParaPasilloNivel1.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))) ? _existenciasParaPasilloNivel1.First(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))).Ubicacion : "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
        //                 new TableCell { Text = _existenciasParaPasilloNivel1.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))) ? _productos.First(pro => pro.Id == _existenciasParaPasilloNivel1.First(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))).IdProducto).CodigoProducto : "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
        //                 new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
        //                 new TableCell { Text = _existenciasParaPasilloNivel2.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))) ? _existenciasParaPasilloNivel2.First(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))).Ubicacion : "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
        //                 new TableCell { Text = _existenciasParaPasilloNivel2.Any(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))) ? _productos.First(pro => pro.Id == _existenciasParaPasilloNivel2.First(exi => exi.Ubicacion.Contains("E" + _estiba.ToString().PadLeft(2, '0'))).IdProducto).CodigoProducto : "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
        //                 new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
        //             });
        //             tblExistenciaPorProducto.Rows.Add(trExistencia);
        //}
        //         _colorDeFondo = !_colorDeFondo;
        //     }

        for (int _pasillo = _pasillos.First(); _pasillo <= _pasillos.Last(); _pasillo++)
        {
            TableRow trCabecera = new TableRow { BackColor = Color.LightGray };
            //trCabecera.Style.Add("border-bottom-style", "double");
            //trCabecera.Style.Add("border-bottom-width", "1px");
            trCabecera.Cells.AddRange(new TableCell[]
                {
                new TableCell { Text = "Ubicación", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                new TableCell { Text = "Producto", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                new TableCell { Text = "Cantidad física", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100), BorderWidth = new Unit(1) },
                new TableCell { Text = "Lote", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                new TableCell { Text = "", Width = new Unit(25), BackColor = Color.White },
                new TableCell { Text = "Ubicación", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                new TableCell { Text = "Producto", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                new TableCell { Text = "Cantidad física", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100), BorderWidth = new Unit(1) },
                new TableCell { Text = "Lote", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200), BorderWidth = new Unit(1) },
                    //new TableCell { Text = "Lote", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100), BorderWidth = new Unit(1) }
                });
            tblExistenciaPorProducto.Rows.Add(trCabecera);

            for (int _estiba = 1; _estiba <= 10; _estiba++)
            {
                TableRow trExistencia = new TableRow { Height = new Unit(25) };
                trExistencia.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = drpAlmacenes.SelectedItem.Text + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1E" + _estiba.ToString().PadLeft(2, '0'), BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = _colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "" },
                    new TableCell { Text = drpAlmacenes.SelectedItem.Text + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2E" + _estiba.ToString().PadLeft(2, '0'), BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
                    new TableCell { Text = "", BorderWidth = new Unit(1), BackColor = !_colorDeFondo ? Color.LightGray : Color.Transparent },
                });
                tblExistenciaPorProducto.Rows.Add(trExistencia);
            }
            tblExistenciaPorProducto.Rows.Add(new TableRow { Height = new Unit(46) });

            _colorDeFondo = !_colorDeFondo;
        }

        pnlReporte.Controls.Add(tblExistenciaPorProducto);
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        GenerarReporte();
    }
}