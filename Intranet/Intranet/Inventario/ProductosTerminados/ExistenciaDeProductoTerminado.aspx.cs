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
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_ExistenciaDeProductoTerminado : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private List<Color> _colores = new List<Color>();
    List<proProducto> _productos = new List<proProducto>();

    protected void Page_Load(object sender, EventArgs e)
    {
        lblModulo.Text = "Inventario";
        pnlPageHeader.Controls.Add(new Label { Text = "Existencia de producto terminado" });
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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        _productos = MetodosProducto.ObtenerTodos(conZupla);
        if (!Page.IsPostBack)
        {
            drpProductos.DataSource = _productos;
            drpProductos.DataTextField = "codigoProducto";
            drpProductos.DataValueField = "id";
            drpProductos.DataBind();
            drpProductos.Items.Insert(0, "Todos...");
        }

        LlenarListaDeColor();

        for (int i = 0; i < 35; i++)
        {
            TableRow _tr = new TableRow { };
            TableCell _tcProducto1 = new TableCell { Text = _productos.ElementAt(i).CodigoProducto, BorderWidth = new Unit(1) };
            TableCell _tcColor1 = new TableCell { BackColor = _colores.ElementAt(i), BorderWidth = new Unit(1), Width = new Unit(20) };

            TableCell _tcProducto2 = new TableCell { Text = i + 35 < _productos.Count ? _productos.ElementAt(i + 35).CodigoProducto : "", BorderWidth = new Unit(1) };
            TableCell _tcColor2 = new TableCell { BackColor = i + 35 < _productos.Count ? _colores.ElementAt(i + 35) : Color.Transparent, BorderWidth = new Unit(1), Width = new Unit(20) };

            _tr.Cells.Add(_tcProducto1);
            _tr.Cells.Add(_tcColor1);
            if (i + 35 < _productos.Count)
            {
                _tr.Cells.Add(_tcProducto2);
                _tr.Cells.Add(_tcColor2);
            }
            tblColores.Rows.Add(_tr);
        }

        for (int _pasillo = 1; _pasillo < 61; _pasillo++)
        {
            for (int _nivel = 1; _nivel < 3; _nivel++)
            {
                for (int _posicion = 1; _posicion < 10; _posicion++)
                {
                    Panel _pnl = (Panel)tblAlmacen01.FindControl("pnlP" + _pasillo.ToString().PadLeft(2, '0') + "N" + _nivel.ToString() + "E" + _posicion.ToString().PadLeft(2, '0'));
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

    private void DibujarPasillosDePP2(List<invExistencia> pExistenciaProductoTerminado)
    {
        int _pasillosDePP2 = 51;
        int _cantidadDePasillosPorLado = 24;

        for (int _pasillo = 1; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho
            if(_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion
        }

        _pasillosDePP2 = 99;
        _cantidadDePasillosPorLado = 75;
        for (int _pasillo = 52; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho posterior
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 690).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 690).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion
            
            #region Lado izquierdo posterior
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 1410).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 1410).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistenciaProductoTerminado.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                _pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion
        }

        DibujarBolsasCartones();
    }

    private void DibujarPasillosPlantaDePP2(List<invExistencia> pExistencia)
    {
        int _pasillosDePP2 = 51;
        int _cantidadDePasillosPorLado = 24;

        for (int _pasillo = 1; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen03.Controls.Add(_pnlPasillo);
                pnlAlmacen03.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 6) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() == 0)
                    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen03.Controls.Add(_pnlPasillo);
                pnlAlmacen03.Controls.Add(_lblPasillo);

                IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 6) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasParaElPasilloActual.Count() == 0)
                    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1 = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2 = pExistencia.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion
        }
    }

    private void DibujarPasillosDePP2Filtrados(List<invExistencia> pExistenciasEnFiltro, List<invExistencia> pExistenciasFueraDeFiltro)
    {
        int _pasillosDePP2 = 51;
        int _cantidadDePasillosPorLado = 24;

        for (int _pasillo = 1; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                //IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                //if (_existenciasParaElPasilloActual.Count() == 0)
                //    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel1FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel2FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                //IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                //if (_existenciasParaElPasilloActual.Count() == 0)
                //    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel1FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel2FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion
        }

        DibujarBolsasCartones();
    }

    private void DibujarPasillosDePlantaDePP2Filtrados(List<invExistencia> pExistenciasEnFiltro, List<invExistencia> pExistenciasFueraDeFiltro)
    {
        int _pasillosDePP2 = 51;
        int _cantidadDePasillosPorLado = 24;

        for (int _pasillo = 1; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen03.Controls.Add(_pnlPasillo);
                pnlAlmacen03.Controls.Add(_lblPasillo);

                //IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 6) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                //if (_existenciasParaElPasilloActual.Count() == 0)
                //    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel1FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel2FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen03.Controls.Add(_pnlPasillo);
                pnlAlmacen03.Controls.Add(_lblPasillo);

                //IEnumerable<invExistencia> _existenciasParaElPasilloActual = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 6) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                //if (_existenciasParaElPasilloActual.Count() == 0)
                //    continue;

                // nivel1
                IEnumerable<invExistencia> _existenciasParaElNivel1EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel1FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                if (_existenciasParaElNivel1FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel1FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                // nivel2
                IEnumerable<invExistencia> _existenciasParaElNivel2EnFiltro = pExistenciasEnFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2EnFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2EnFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }

                IEnumerable<invExistencia> _existenciasParaElNivel2FueraDeFiltro = pExistenciasFueraDeFiltro.Where(exi => exi.Ubicacion.Substring(0, 8) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                if (_existenciasParaElNivel2FueraDeFiltro.Count() > 0)
                {
                    for (int _estiba = 1; _estiba <= 10; _estiba++)
                    {
                        invExistencia _existenciaParaEstibaActual = _existenciasParaElNivel2FueraDeFiltro.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                        if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                        {
                            proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                            Panel _pnl = new Panel
                            {
                                ID = "pnlA03" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                Height = new Unit(16),
                                Width = new Unit(16),
                                BorderColor = Color.Black,
                                BorderWidth = new Unit(1)
                            };
                            _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                            _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                            _pnl.BackColor = Color.Transparent;
                            _pnl.ToolTip = _producto.CodigoProducto;
                            _pnlPasillo.Controls.Add(_pnl);
                        }
                    }
                }
            }
            #endregion
        }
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

    private void CargarExistencia()
    {
        List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);

        #region Almacen01
        foreach (invExistencia _existencia in _existencias.Where(exi => exi.Ubicacion.Contains("A01") && exi.Cantidad > 0))
        {
            Panel _pnl = (Panel)tblAlmacen01.FindControl("pnlP" + _existencia.Ubicacion.Substring(4, 7));

            if (_pnl != null)
            {
                proProducto _producto = _productos.First(pro => pro.Id == _existencia.IdProducto);

                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                _pnl.BorderColor = Color.Black;
                _pnl.ToolTip = _producto.CodigoProducto;
            }
            else
                _pnl.ToolTip = "";
        }
        #endregion
        #region Almacen02
        DibujarPasillosDePP2(_existencias);
        #endregion
        #region Almacen03
        DibujarPasillosPlantaDePP2(_existencias);
        #endregion

        CargarLotes(_existencias);
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        if (drpProductos.SelectedIndex > 0 || txtNumeroDeLote.Text != "")
            CargarExistencia(drpProductos.SelectedIndex > 0 ? int.Parse(drpProductos.SelectedValue) : 0, txtNumeroDeLote.Text);
        else
            CargarExistencia();
    }

    private void CargarExistencia(int pIdProducto, string pNumeroDeLote)
    {
        List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);

        List<invExistencia> _existenciasEnFiltro = new List<invExistencia>();

        if (pIdProducto > 0 && pNumeroDeLote == "")
            _existenciasEnFiltro = _existencias.Where(exi => exi.IdProducto == pIdProducto).ToList();
        else if (pIdProducto == 0 && pNumeroDeLote != "")
            _existenciasEnFiltro.Where(exi => exi.NumeroDeLote == pNumeroDeLote).ToList();
        else if (pIdProducto > 0 && pNumeroDeLote != "")
            _existenciasEnFiltro = _existencias.Where(exi => exi.IdProducto == pIdProducto && exi.NumeroDeLote == pNumeroDeLote).ToList();

        List<invExistencia> _existenciasFueraDeFiltro = _existencias.Where(exi => !_existenciasEnFiltro.Select(exis => exis.Id).Contains(exi.Id)).ToList();

        #region Almacen01
        //foreach (invExistencia _existencia in _existenciasEnFiltro.Where(exi => exi.Cantidad > 0))
        foreach (invExistencia _existencia in _existenciasEnFiltro.Where(exi => exi.Ubicacion.StartsWith("A01") && exi.Cantidad > 0)
            )
        {
            Panel _pnl = (Panel)tblAlmacen01.FindControl("pnlP" + _existencia.Ubicacion.Substring(4, 7));

            if (_pnl != null)
            {
                proProducto _producto = _productos.First(pro => pro.Id == _existencia.IdProducto);

                _pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                _pnl.BorderColor = Color.Black;
                _pnl.ToolTip = _producto.CodigoProducto;
            }
            else
                _pnl.ToolTip = "";
        }

        //foreach (invExistencia _existencia in _existenciasFueraDeFiltro.Where(exi => exi.Cantidad > 0))
        foreach (invExistencia _existencia in _existenciasFueraDeFiltro.Where(exi => exi.Ubicacion.StartsWith("A01") && exi.Cantidad > 0)
            )
        {
            Panel _pnl = (Panel)tblAlmacen01.FindControl("pnlP" + _existencia.Ubicacion.Substring(4, 7));

            if (_pnl != null)
            {
                proProducto _producto = _productos.First(pro => pro.Id == _existencia.IdProducto);

                _pnl.BackColor = Color.Transparent;
                _pnl.BorderColor = Color.Black;
                _pnl.ToolTip = _producto.CodigoProducto;
            }
            else
                _pnl.ToolTip = "";
        }
        #endregion
        #region Almacen02
        DibujarPasillosDePP2Filtrados(
            _existenciasEnFiltro,
            _existenciasFueraDeFiltro);
        #endregion
        #region Almacen03
        DibujarPasillosDePlantaDePP2Filtrados(
            _existenciasEnFiltro,
            _existenciasFueraDeFiltro);
        #endregion

        lstLotes.Items.Clear();
        if(pIdProducto > 0 && txtNumeroDeLote.Text == "")
            //CargarLotes(_existencias);
            CargarLotes(_existenciasEnFiltro.OrderBy
                (exi => exi.NumeroDeLote).ToList());
    }

    private void CargarLotes(List<invExistencia> pExistencias)
    {
        invExistencia[] _existencias = pExistencias.ToArray();
        ComparadorDeLotes _comparadorDeLotes = new ComparadorDeLotes();
        Array.Sort(_existencias, _comparadorDeLotes);

        int _totalDeCajas = 0;
        foreach (invExistencia _existencia in _existencias)
        {
            lstLotes.Items.Add(new ListItem { Text = _existencia.Ubicacion + " -- " + _existencia.NumeroDeLote + " -- " + _existencia.Cantidad });
            _totalDeCajas += _existencia.Cantidad;
        }

        lblTotalDeCajas.Text = string.Format("{0:n0}", _totalDeCajas);
    }

    private void DibujarBolsasCartones()
    {
        List<invExistenciaBolsaCarton> _existenciasBolsasCartones = MetodosExistenciaBolsaCarton.ObtenerTodos(conZupla);

        int _pasillosDePP2 = 51;
        int _cantidadDePasillosPorLado = 24;

        for (int _pasillo = 1; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, (_pasillo * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistenciaBolsaCarton> _existenciasBolsasCaronesParaElPasilloActual = _existenciasBolsasCartones.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasBolsasCaronesParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel1 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel2 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo - _cantidadDePasillosPorLado) * 30).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistenciaBolsaCarton> _existenciasBolsasCaronesParaElPasilloActual = _existenciasBolsasCartones.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasBolsasCaronesParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel1 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel2 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion
        }

        _pasillosDePP2 = 99;
        _cantidadDePasillosPorLado = 75;
        for (int _pasillo = 52; _pasillo <= _pasillosDePP2; _pasillo++)
        {
            #region Lado derecho posterior
            if (_pasillo <= _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 690).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (1).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 690).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (180).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistenciaBolsaCarton> _existenciasBolsasCaronesParaElPasilloActual = _existenciasBolsasCartones.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasBolsasCaronesParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel1 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel2 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (1 + (_estiba * 17) - 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion

            #region Lado izquierdo posterior
            if (_pasillo > _cantidadDePasillosPorLado)
            {
                Panel _pnlPasillo = new Panel
                {
                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0'),
                    Height = new Unit(29),
                    Width = new Unit(175),
                    BorderColor = Color.Black,
                    BorderWidth = new Unit(1)
                };
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 1410).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Left, (260).ToString() + "px");
                _pnlPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                Label _lblPasillo = new Label { Text = "P" + _pasillo.ToString().PadLeft(2, '0') };
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Top, ((_pasillo * 30) - 1410).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Left, (230).ToString() + "px");
                _lblPasillo.Style.Add(HtmlTextWriterStyle.Position, "absolute");

                pnlAlmacen02.Controls.Add(_pnlPasillo);
                pnlAlmacen02.Controls.Add(_lblPasillo);

                IEnumerable<invExistenciaBolsaCarton> _existenciasBolsasCaronesParaElPasilloActual = _existenciasBolsasCartones.Where(exi => exi.Ubicacion.Substring(0, 6) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0'));
                if (_existenciasBolsasCaronesParaElPasilloActual.Count() > 0)
                {
                    // nivel1
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel1 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1");
                    if (_existenciasParaElNivel1.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel1.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N1" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (1).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }

                    // nivel2
                    IEnumerable<invExistenciaBolsaCarton> _existenciasParaElNivel2 = _existenciasBolsasCaronesParaElPasilloActual.Where(exi => exi.Ubicacion.Substring(0, 8) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2");
                    if (_existenciasParaElNivel2.Count() > 0)
                    {
                        for (int _estiba = 1; _estiba <= 10; _estiba++)
                        {
                            invExistenciaBolsaCarton _existenciaParaEstibaActual = _existenciasParaElNivel2.FirstOrDefault(exi => exi.Ubicacion.Substring(0, 11) == "A02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'));
                            if (_existenciaParaEstibaActual != null && _existenciaParaEstibaActual.Cantidad > 0)
                            {
                                //proProducto _producto = _productos.First(pro => pro.Id == _existenciaParaEstibaActual.IdProducto);

                                Panel _pnl = new Panel
                                {
                                    ID = "pnlA02" + "P" + _pasillo.ToString().PadLeft(2, '0') + "N2" + "E" + _estiba.ToString().PadLeft(2, '0'),
                                    Height = new Unit(16),
                                    Width = new Unit(16),
                                    BorderColor = Color.Black,
                                    BorderWidth = new Unit(1)
                                };
                                _pnl.Style.Add(HtmlTextWriterStyle.Top, (9).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Left, (155 - (_estiba * 17) + 17).ToString() + "px");
                                _pnl.Style.Add(HtmlTextWriterStyle.Position, "absolute");
                                //_pnl.BackColor = _colores.ElementAt(_productos.IndexOf(_producto));
                                //_pnl.ToolTip = _producto.CodigoProducto;
                                _pnlPasillo.Controls.Add(_pnl);
                            }
                        }
                    }
                }
            }
            #endregion
        }
    }

    class ComparadorDeLotes : IComparer<invExistencia>
    {
        public int Compare(invExistencia pExistencia1, invExistencia pExistencia2)
        {
            string _lote1 = pExistencia1.NumeroDeLote.Substring(4, 2) + pExistencia1.NumeroDeLote.Substring(2, 2) + pExistencia1.NumeroDeLote.Substring(0, 2);
            string _lote2 = pExistencia2.NumeroDeLote.Substring(4, 2) + pExistencia2.NumeroDeLote.Substring(2, 2) + pExistencia2.NumeroDeLote.Substring(0, 2);

            return _lote1.CompareTo(_lote2);
        }
    }
}