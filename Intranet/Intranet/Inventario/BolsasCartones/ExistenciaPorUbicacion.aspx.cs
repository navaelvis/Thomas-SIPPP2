using AjaxControlToolkit;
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
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_BolsasCartones_ExistenciaPorUbicacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private List<Color> _colores = new List<Color>();
    private List<invArticulo> _articulos = new List<invArticulo>();
    private List<proProducto> _productos = new List<proProducto>();

    protected void Page_Load(object sender, EventArgs e)
    {
        lblModulo.Text = "Inventario";
        pnlPageHeader.Controls.Add(new Label { Text = "Existencia de bobinas y cartones por ubicación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoExistencia.Substring(0, 1) == "1")
            {
                lblUsuarioLogeado.Text = User.Identity.Name;
                btnSesion.Text = "Cerrar sesión";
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

        _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 5).ToList();
        List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).Distinct().ToList();
        _idsProductosPlanta.AddRange(new int[] { 11, 14, 37, 39, 40, 42, 78, 79, 80 });
        _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductosPlanta.Contains(pro.Id)).ToList();
        List<invProductoCartonBolsa> _productosCartonBolsa = MetodosProductoCartonBolsa.BuscarPorIdsProductos(_productos.Select(pro => pro.Id).ToList(), conZupla);
        List<int> _idsArticulos = _productosCartonBolsa.Select(pro => pro.IdBolsa).ToList();
        _idsArticulos.AddRange(_productosCartonBolsa.Select(pro => pro.IdCarton).ToList());
        _articulos = _articulos.Where(art => _idsArticulos.Contains(art.Id)).ToList();

        if (!Page.IsPostBack)
        {
            drpArticulo.DataSource = _articulos.OrderBy(art => art.CodigoArticulo);
            drpArticulo.DataTextField = "codigoArticulo";
            drpArticulo.DataValueField = "id";
            drpArticulo.DataBind();
            drpArticulo.Items.Insert(0, "Todos...");
        }

        LlenarListaDeColor();

        for (int i = 0; i < _articulos.Count; i++)
        {
            TableRow _tr = new TableRow { };
            TableCell _tcProducto1 = new TableCell { Text = _articulos.ElementAt(i).CodigoArticulo, BorderWidth = new Unit(1) };
            TableCell _tcColor1 = new TableCell { BackColor = _colores.ElementAt(i), BorderWidth = new Unit(1), Width = new Unit(20) };

            TableCell _tcProducto2 = new TableCell { Text = i + 35 < _articulos.Count ? _articulos.ElementAt(i + 35).CodigoArticulo : "", BorderWidth = new Unit(1) };
            TableCell _tcColor2 = new TableCell { BackColor = i + 35 < _articulos.Count ? _colores.ElementAt(i + 35) : Color.Transparent, BorderWidth = new Unit(1), Width = new Unit(20) };

            _tr.Cells.Add(_tcProducto1);
            _tr.Cells.Add(_tcColor1);
            if (i + 35 < _articulos.Count)
            {
                _tr.Cells.Add(_tcProducto2);
                _tr.Cells.Add(_tcColor2);
            }
            tblColores.Rows.Add(_tr);
        }

        for (int _pasillo = 1; _pasillo <= 99; _pasillo++)
        {
            for (int _nivel = 1; _nivel < 3; _nivel++)
            {
                for (int _posicion = 1; _posicion < 10; _posicion++)
                {
                    Panel _pnl = (Panel)tabAlmacen02.FindControl("pnlA02P" + _pasillo.ToString().PadLeft(2, '0') + "N" + _nivel.ToString() + "E" + _posicion.ToString().PadLeft(2, '0'));
                    if (_pnl != null)
                    {
                        _pnl.BackColor = Color.Transparent;
                        _pnl.BorderColor = Color.Transparent;
                        _pnl.ToolTip = "";
                    }
                }
            }
        }

        if (!IsPostBack)
            CargarExistencia();
    }

    private void CargarExistencia()
    {
        List<invExistenciaBolsaCarton> _existencias = MetodosExistenciaBolsaCarton.ObtenerTodos(conZupla);
        List<invExistencia> _existenciasProductoTerminado = MetodosExistencia.ObtenerTodos(conZupla);

        #region Almacen02
        #region Cartones y Bolsas
        foreach (invExistenciaBolsaCarton _existencia in _existencias.Where(exi => exi.Ubicacion.Contains("A02") && exi.Cantidad > 0))
        {
            int _numeroDePasillo = int.Parse(_existencia.Ubicacion.Substring(4, 2));
            Panel _pnl = null;
            if(_numeroDePasillo <= 24)
                _pnl = (Panel)tblAlmacen02IzquierdaIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 51)
                _pnl = (Panel)tblAlmacen02DerechaIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 75)
                _pnl = (Panel)tblAlmacen02IzquierdaIIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 99)
                _pnl = (Panel)tblAlmacen02DerechaIIEtapa.FindControl("pnl" + _existencia.Ubicacion);

            if (_pnl != null)
            {
                invArticulo _articulo = _articulos.First(pro => pro.Id == _existencia.IdArticulo);

                _pnl.BackColor = _colores.ElementAt(_articulos.IndexOf(_articulo));
                _pnl.BorderColor = Color.Black;
                _pnl.ToolTip = _articulo.CodigoArticulo;

                UbicarEstibaSegunExplorador(_pnl);
            }
            else
                _pnl.ToolTip = "";
        }
        #endregion
        #region Producto Terminado
        foreach (invExistencia _existenciaProductoTerminado in _existenciasProductoTerminado.Where(exi => exi.Ubicacion.Contains("A02") && exi.Cantidad > 0))
        {
            if(_existenciaProductoTerminado.Ubicacion.Contains("P24"))
            {

            }
            int _numeroDePasillo = int.Parse(_existenciaProductoTerminado.Ubicacion.Substring(4, 2));
            Panel _pnl = null;
            if (_numeroDePasillo <= 24)
                _pnl = (Panel)tblAlmacen02IzquierdaIEtapa.FindControl("pnl" + _existenciaProductoTerminado.Ubicacion);
            else if (_numeroDePasillo <= 51)
                _pnl = (Panel)tblAlmacen02DerechaIEtapa.FindControl("pnl" + _existenciaProductoTerminado.Ubicacion);
            else if (_numeroDePasillo <= 75)
                _pnl = (Panel)tblAlmacen02IzquierdaIIEtapa.FindControl("pnl" + _existenciaProductoTerminado.Ubicacion);
            else if (_numeroDePasillo <= 99)
                _pnl = (Panel)tblAlmacen02DerechaIIEtapa.FindControl("pnl" + _existenciaProductoTerminado.Ubicacion);

            if (_pnl != null)
            {
                _pnl.BackColor = Color.Transparent;
                _pnl.BorderColor = Color.Black;

                UbicarEstibaSegunExplorador(_pnl);
            }
        }
        #endregion
        #endregion

        CargarLotes(_existencias);
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        if (drpArticulo.SelectedIndex > 0 || txtNumeroDeLote.Text != "")
            CargarExistencia(drpArticulo.SelectedIndex > 0 ? int.Parse(drpArticulo.SelectedValue) : 0, txtNumeroDeLote.Text);
        else
            CargarExistencia();
    }

    private void LlenarListaDeColor()
    {
        _colores.AddRange(new Color[]
        {
            Color.AliceBlue,
            Color.AntiqueWhite,
            Color.Aqua,
            Color.Aquamarine,
            Color.Azure,
            Color.Beige,
            Color.Bisque,
            Color.Black,
            Color.BlanchedAlmond,
            Color.Blue,
            Color.BlueViolet,
            Color.Brown,
            Color.BurlyWood,
            Color.CadetBlue,
            Color.Chartreuse,
            Color.Chocolate,
            Color.Coral,
            Color.CornflowerBlue,
            Color.Cornsilk,
            Color.Crimson,
            Color.Cyan,
            Color.DarkBlue,
            Color.DarkCyan,
            Color.DarkGoldenrod,
            Color.DarkGray,
            Color.DarkGreen,
            Color.DarkKhaki,
            Color.DarkMagenta,
            Color.DarkOliveGreen,
            Color.DarkOrange,
            Color.DarkOrchid,
            Color.DarkRed,
            Color.DeepPink,
            Color.DarkSalmon,
            Color.DarkSeaGreen,
            Color.DarkSlateBlue,
            Color.DarkSlateGray,
            Color.DarkTurquoise,
            Color.DarkViolet,
            Color.DeepPink,
            Color.DeepSkyBlue,
            Color.DimGray,
            Color.DodgerBlue,
            Color.Firebrick,
            Color.FloralWhite,
            Color.ForestGreen,
            Color.Fuchsia,
            Color.Gainsboro,
            Color.GhostWhite,
            Color.Gold,
            Color.Goldenrod,
            Color.Gray,
            Color.Green,
            Color.GreenYellow,
            Color.Honeydew,
            Color.HotPink,
            Color.IndianRed,
            Color.Indigo,
            Color.Ivory,
            Color.Khaki,
            Color.Lavender,
            Color.LavenderBlush,
            Color.LawnGreen,
            Color.LemonChiffon,
            Color.LightBlue,
            Color.LightCoral,
            Color.LightCyan,
            Color.LightGoldenrodYellow,
            Color.LightGray,
            Color.LightGreen,
            Color.LightPink,
            Color.LightSalmon,
            Color.LightSeaGreen,
            Color.LightSkyBlue,
            Color.LightSlateGray,
            Color.LightSteelBlue,
            Color.LightYellow,
            Color.Lime,
            Color.LimeGreen,
            Color.Linen,
            Color.Magenta,
            Color.Maroon,
            Color.MediumAquamarine,
            Color.MediumBlue,
            Color.MediumOrchid,
            Color.MediumPurple,
            Color.MediumSeaGreen,
            Color.MediumSlateBlue,
            Color.MediumSpringGreen,
            Color.MediumTurquoise,
            Color.MediumVioletRed,
            Color.MidnightBlue,
            Color.MintCream,
            Color.MistyRose,
            Color.Moccasin,
            Color.NavajoWhite,
            Color.Navy,
            Color.OldLace,
            Color.Olive,
            Color.OliveDrab,
            Color.Orange,
            Color.OrangeRed,
            Color.Orchid,
            Color.PaleGoldenrod,
            Color.PaleGreen,
            Color.PaleTurquoise,
            Color.PaleVioletRed,
            Color.PapayaWhip,
            Color.PeachPuff,
            Color.Peru,
            Color.Pink,
            Color.Plum,
            Color.PowderBlue,
            Color.Purple,
            Color.Red,
            Color.RosyBrown,
            Color.RoyalBlue,
            Color.SaddleBrown,
            Color.Salmon,
            Color.SandyBrown,
            Color.SeaGreen,
            Color.SeaShell,
            Color.Sienna,
            Color.Silver,
            Color.SkyBlue,
            Color.SlateBlue,
            Color.SlateGray,
            Color.Snow,
            Color.SpringGreen,
            Color.SteelBlue,
            Color.Tan,
            Color.Teal,
            Color.Thistle,
            Color.Tomato,
            Color.Turquoise,
            Color.Violet,
            Color.Wheat,
            Color.White,
            Color.WhiteSmoke,
            Color.Yellow,
            Color.YellowGreen
        });
    }

    private void CargarLotes(List<invExistenciaBolsaCarton> pExistencias)
    {
        decimal _totalDeCajas = 0;
        foreach (var _item in pExistencias.OrderBy(exi => exi.NumeroDeLote).ThenByDescending(exi => exi.Ubicacion.Substring(0, 6)).GroupBy(exi => exi.Ubicacion.Substring(0, 6)))
        {
            foreach (var _existencia in _item.OrderByDescending(exi => exi.Ubicacion.Substring(8, 3)).ThenByDescending(exi => exi.Ubicacion.Substring(6, 2)))
            {
                lstLotes.Items.Add(new ListItem { Text = _existencia.Ubicacion + " -- " + _existencia.NumeroDeLote + " -- " + _existencia.Cantidad });
                _totalDeCajas += _existencia.Cantidad;
            }
        }

        lblTotalDeCajas.Text = string.Format("{0:n2}", _totalDeCajas);
    }

    private void CargarExistencia(int pIdArticulo, string pNumeroDeLote)
    {
        List<invExistenciaBolsaCarton> _existencias = MetodosExistenciaBolsaCarton.ObtenerTodos(conZupla);

        _existencias = pIdArticulo > 0 ? _existencias.Where(exi => exi.IdArticulo == pIdArticulo).ToList() : _existencias;
        _existencias = pNumeroDeLote != "" ? _existencias.Where(exi => exi.NumeroDeLote == pNumeroDeLote).ToList() : _existencias;

        #region Almacen02
        foreach (invExistenciaBolsaCarton _existencia in _existencias.Where(exi => exi.Ubicacion.Contains("A02") && exi.Cantidad > 0))
        {
            int _numeroDePasillo = int.Parse(_existencia.Ubicacion.Substring(4, 2));
            Panel _pnl = null;
            if (_numeroDePasillo <= 24)
                _pnl = (Panel)tblAlmacen02IzquierdaIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 51)
                _pnl = (Panel)tblAlmacen02DerechaIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 75)
                _pnl = (Panel)tblAlmacen02IzquierdaIIEtapa.FindControl("pnl" + _existencia.Ubicacion);
            else if (_numeroDePasillo <= 99)
                _pnl = (Panel)tblAlmacen02DerechaIIEtapa.FindControl("pnl" + _existencia.Ubicacion);

            if (_pnl != null)
            {
                invArticulo _articulo = _articulos.First(pro => pro.Id == _existencia.IdArticulo);

                _pnl.BackColor = _colores.ElementAt(_articulos.IndexOf(_articulo));
                _pnl.BorderColor = Color.Black;
                _pnl.ToolTip = _articulo.CodigoArticulo;

                if(Request.UserAgent != "")
                {

                }
            }
            else
                _pnl.ToolTip = "";
        }
        #endregion

        lstLotes.Items.Clear();
        if (pIdArticulo > 0 && txtNumeroDeLote.Text == "")
            CargarLotes(_existencias);
    }

    private void UbicarEstibaSegunExplorador(Panel pEstiba)
    {
        string _explorador = Request.UserAgent;

        if(_explorador.Contains("Firefox"))
        {
            pEstiba.Style["top"] = (int.Parse(pEstiba.Style["top"].Replace("px", "")) + 5).ToString() + "px";
            pEstiba.Style["left"] = (int.Parse(pEstiba.Style["left"].Replace("px", "")) + 2).ToString() + "px";
        }
        else if (_explorador.Contains("Chrome"))
        {
            pEstiba.Style["top"] = (int.Parse(pEstiba.Style["top"].Replace("px", "")) + 3).ToString() + "px";
            pEstiba.Style["left"] = (int.Parse(pEstiba.Style["left"].Replace("px", "")) + 3).ToString() + "px";
        }
        else
        {
            pEstiba.Style["top"] = (int.Parse(pEstiba.Style["top"].Replace("px", "")) + 0).ToString() + "px";
            pEstiba.Style["left"] = (int.Parse(pEstiba.Style["left"].Replace("px", "")) + 4).ToString() + "px";
        }
    }
}