using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_ProduccionSemanalPorProductoPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro semanal de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPS.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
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
            txtDesde.Text = DateTime.Now.AddDays(-(int)DateTime.Today.DayOfWeek + 1).ToShortDateString();
            txtHasta.Text = DateTime.Parse(txtDesde.Text).AddDays(4).ToShortDateString();
        }
        else
        {
            pnlDia1.Visible = false;
            pnlDia2.Visible = false;
            pnlDia3.Visible = false;
            pnlDia4.Visible = false;
            pnlDia5.Visible = false;

            if (!Request.Form["__EVENTTARGET"].Contains("txt"))
                CargarProduccion();
        }
    }

    protected void txtDesde_TextChanged(object sender, EventArgs e)
    {
        DateTime _fechaDesde = DateTime.Parse(txtDesde.Text);
        if (_fechaDesde.DayOfWeek == DayOfWeek.Sunday)
            _fechaDesde = _fechaDesde.AddDays(1);
        else if (_fechaDesde.DayOfWeek == DayOfWeek.Saturday)
            _fechaDesde = _fechaDesde.AddDays(2);

        txtDesde.Text = _fechaDesde.ToShortDateString();
        txtHasta.Text = _fechaDesde.AddDays(4).ToShortDateString();

        CargarProduccion();
        div.Visible = true;
    }

    protected void txtHasta_TextChanged(object sender, EventArgs e)
    {
        DateTime _fechaHasta = DateTime.Parse(txtHasta.Text);
        if (_fechaHasta.DayOfWeek == DayOfWeek.Sunday)
            _fechaHasta = _fechaHasta.AddDays(-2);
        else if (_fechaHasta.DayOfWeek == DayOfWeek.Saturday)
            _fechaHasta = _fechaHasta.AddDays(-1);

        txtDesde.Text = _fechaHasta.AddDays(-4).ToShortDateString();
        txtHasta.Text = _fechaHasta.ToShortDateString();

        CargarProduccion();
        div.Visible = true;
    }

    private void CargarProduccion()
    {
        if (txtDesde.Text != "")
        {
            List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).Select(maq => maq.Id).ToList();
            List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductos.Any(maq => maq.IdProducto == pro.Id)).ToList();
            List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
            List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);

            foreach (proCategoria _categoria in _categorias)
            {
                var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id).ToList();

                TableCell tcCategoria = new TableCell { Text = _categoria.CodigoCategoria, VerticalAlign = VerticalAlign.Middle, HorizontalAlign = HorizontalAlign.Center, RowSpan = _productosEnCategoria.Count, BorderWidth = new Unit(1), BorderColor = Color.Black };

                foreach (proProducto _producto in _productosEnCategoria)
                {
                    //// variables locales
                    int _cajasFabricadas = 0;
                    proProductoEspecificacion _especificacion = _especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                        .OrderBy(esp => esp.FechaVigencia).Last();

                    //// tblProductos
                    TableCell tcReferencia = new TableCell { Text = _producto.CodigoProducto, Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trProducto = new TableRow();
                    if (_productosEnCategoria.IndexOf(_producto) == 0)
                        trProducto.Cells.Add(tcCategoria);
                    trProducto.Cells.Add(tcReferencia);
                    tblProductos.Rows.Add(trProducto);

                    //// tblCaracteristicas
                    TableCell tcPesoRef = new TableCell { ID = "tcPesoRef" + _producto.CodigoProducto, Text = string.Format("{0:f2}", _especificacion.KgCaja), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoRefEstuche = new TableCell { ID = "tcPesoRefEstuche" + _producto.CodigoProducto, Text = string.Format("{0:f1}", _especificacion.GrEstuche), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoCajaBolsa = new TableCell { ID = "tcPesoCajaBolsa" + _producto.CodigoProducto, Text = _especificacion.KgCajaBolsa.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcProductosEstuche = new TableCell { ID = "tcProductosEstuche" + _producto.CodigoProducto, Text = _especificacion.ProductoEstuche.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcEstuchesCaja = new TableCell { ID = "tcEstuchesCaja" + _producto.CodigoProducto, Text = _especificacion.EstucheCaja.ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcProductosCaja = new TableCell { ID = "tcProductosCaja" + _producto.CodigoProducto, Text = (_especificacion.ProductoEstuche * _especificacion.EstucheCaja).ToString(), BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trCaracteristicas = new TableRow();
                    trCaracteristicas.Cells.AddRange(new TableCell[] { tcPesoRef, tcPesoRefEstuche, tcPesoCajaBolsa, tcProductosEstuche, tcEstuchesCaja, tcProductosCaja });
                    tblCaracteristicas.Rows.Add(trCaracteristicas);

                    //// buscar la producción de la semana /////
                    List<proProduccion> _produccion = new List<proProduccion>();
                    List<proProduccionFunparm> _produccionFunparm = new List<proProduccionFunparm>();
                    for (int i = 0; i < 5; i++)
                    {
                        _produccion.AddRange(MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtDesde.Text).AddDays(i), 1, conZupla));
                        _produccionFunparm.AddRange(MetodosProduccionFunparm.BuscarPorFechaPlanta(DateTime.Parse(txtDesde.Text).AddDays(i), 1, conZupla));
                    }

                    List<proProduccion> _prods = new List<proProduccion>();
                    List<proProduccionFunparm> _prodsFunparm = new List<proProduccionFunparm>();
                    if (DateTime.Parse(txtDesde.Text).DayOfWeek <= DayOfWeek.Friday)
                    {
                        _prods = _produccion.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(0)).ToList();
                        _prodsFunparm = _produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(0)).ToList();
                    }
                    //// tblDia1
                    foreach (int _id in _prods.Select(pro => pro.Id))
                    {
                        //_pesoPromedio.AddRange(MetodosPesoPromedio.BuscarPorProduccion(_id, conZupla));
                        //_pesoProm.AddRange(MetodosPesoProm.BuscarPorProduccion(_id, conZupla));
                    }
                    _cajasFabricadas = (_prods.Sum(pro => pro.CajasBulto) > 0 ? _prods.Sum(pro => pro.CajasBulto) : 0) + (_prodsFunparm.Sum(pro => pro.CajasProducidas) > 0 ? _prodsFunparm.Sum(pro => pro.CajasProducidas) : 0);
                    TableCell tcCajasFabDia1 = new TableCell { ID = "tcCajasFabDia1" + _producto.CodigoProducto, Text = _cajasFabricadas > 0 ? _cajasFabricadas.ToString() : "", BackColor = System.Drawing.Color.FromArgb(219, 238, 243), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    decimal a1 = ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList());
                    decimal b1 = ServicioProPesoProm.CalcularPesoPromedioFunparmPorJornada(_prodsFunparm.Select(pro => pro.Id).ToList());
                    TableCell tcPesoPromCajaDia1 = new TableCell
                    {
                        ID = "tcPesoPromCajaDia1" + _producto.CodigoProducto,
                        Text = tcCajasFabDia1.Text != "" ?
                               string.Format("{0:f2}", ((a1 + b1) / (a1 == 0 ? (b1 == 0 ? 1 : 1) : (b1 == 0 ? 1 : 2))) - (_especificacion.KgCajaBolsa.HasValue ? decimal.Parse(_especificacion.KgCajaBolsa.ToString()) : 0)) :
                               "",
                        BorderWidth = new Unit(1),
                        BorderColor = Color.Black
                    };
                    //TableCell tcPesoPromCajaDia1 = new TableCell { ID = "tcPesoPromCajaDia1" + _producto.CodigoProducto, Text = tcCajasFabDia1.Text != "" ? string.Format("{0:f2}", ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList()) - (_producto.KgCajaBolsa.HasValue ? decimal.Parse(_producto.KgCajaBolsa.ToString()) : 0)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalProductoDia1 = new TableCell { ID = "tcPesoTotalProductoDia1" + _producto.CodigoProducto, Text = tcPesoPromCajaDia1.Text != "" ? string.Format("{0:n2}", int.Parse(tcCajasFabDia1.Text) * decimal.Parse(tcPesoPromCajaDia1.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalReferenciaDia1 = new TableCell { ID = "tcPesoTotalReferenciaDia1" + _producto.CodigoProducto, Text = tcCajasFabDia1.Text != "" ? string.Format("{0:n2}", decimal.Parse(tcPesoRef.Text) * (_prods.Sum(pro => pro.CajasBulto) + _prodsFunparm.Sum(pro => pro.CajasProducidas))) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcDesviacionDia1 = new TableCell { ID = "tcDesviacionDia1" + _producto.CodigoProducto, Text = tcPesoTotalProductoDia1.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoTotalProductoDia1.Text) - decimal.Parse(tcPesoTotalReferenciaDia1.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, ForeColor = Color.Red };
                    TableCell tcPesoTotalCajaBolsaDia1 = new TableCell { ID = "tcPesoTotalCajaBolsaDia1" + _producto.CodigoProducto, Text = tcCajasFabDia1.Text != "" && tcPesoCajaBolsa.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoCajaBolsa.Text) * decimal.Parse(tcCajasFabDia1.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trDia1 = new TableRow();
                    trDia1.Cells.AddRange(new TableCell[] { tcCajasFabDia1, tcPesoPromCajaDia1, tcPesoTotalProductoDia1, tcPesoTotalReferenciaDia1, tcDesviacionDia1, tcPesoTotalCajaBolsaDia1 });
                    tblDia1.Rows.Add(trDia1);
                    lnkDia1.Text = DateTime.Parse(txtDesde.Text).AddDays(0).Day.ToString();

                    _prods.Clear();
                    _prodsFunparm.Clear();
                    if (DateTime.Parse(txtDesde.Text).DayOfWeek <= DayOfWeek.Thursday)
                    {
                        if (DateTime.Parse(txtDesde.Text).Month == DateTime.Parse(txtDesde.Text).AddDays(1).Month)
                        {
                            _prods = _produccion.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(1)).ToList();
                            _prodsFunparm = _produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(1)).ToList();
                        }
                    }
                    //// tblDia2
                    foreach (int _id in _prods.Select(pro => pro.Id))
                    {
                        //_pesoPromedio.AddRange(MetodosPesoPromedio.BuscarPorProduccion(_id, conZupla));
                    }
                    _cajasFabricadas = (_prods.Sum(pro => pro.CajasBulto) > 0 ? _prods.Sum(pro => pro.CajasBulto) : 0) + (_prodsFunparm.Sum(pro => pro.CajasProducidas) > 0 ? _prodsFunparm.Sum(pro => pro.CajasProducidas) : 0);
                    TableCell tcCajasFabDia2 = new TableCell { ID = "tcCajasFabDia2" + _producto.CodigoProducto, Text = _cajasFabricadas > 0 ? _cajasFabricadas.ToString() : "", BackColor = System.Drawing.Color.FromArgb(219, 238, 243), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    decimal a2 = ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList());
                    decimal b2 = ServicioProPesoProm.CalcularPesoPromedioFunparmPorJornada(_prodsFunparm.Select(pro => pro.Id).ToList());
                    TableCell tcPesoPromCajaDia2 = new TableCell
                    {
                        ID = "tcPesoPromCajaDia2" + _producto.CodigoProducto,
                        Text = tcCajasFabDia2.Text != "" ?
                               string.Format("{0:f2}", ((a2 + b2) / (a2 == 0 ? (b2 == 0 ? 1 : 1) : (b2 == 0 ? 1 : 2))) - (_especificacion.KgCajaBolsa.HasValue ? decimal.Parse(_especificacion.KgCajaBolsa.ToString()) : 0)) :
                               "",
                        BorderWidth = new Unit(1),
                        BorderColor = Color.Black
                    };
                    TableCell tcPesoTotalProductoDia2 = new TableCell { ID = "tcPesoTotalProductoDia2" + _producto.CodigoProducto, Text = tcPesoPromCajaDia2.Text != "" ? string.Format("{0:n2}", int.Parse(tcCajasFabDia2.Text) * decimal.Parse(tcPesoPromCajaDia2.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalReferenciaDia2 = new TableCell { ID = "tcPesoTotalReferenciaDia2" + _producto.CodigoProducto, Text = tcCajasFabDia2.Text != "" ? string.Format("{0:n2}", decimal.Parse(tcPesoRef.Text) * (_prods.Sum(pro => pro.CajasBulto) + _prodsFunparm.Sum(pro => pro.CajasProducidas))) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcDesviacionDia2 = new TableCell { ID = "tcDesviacionDia2" + _producto.CodigoProducto, Text = tcPesoTotalProductoDia2.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoTotalProductoDia2.Text) - decimal.Parse(tcPesoTotalReferenciaDia2.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, ForeColor = Color.Red };
                    TableCell tcPesoTotalCajaBolsaDia2 = new TableCell { ID = "tcPesoTotalCajaBolsaDia2" + _producto.CodigoProducto, Text = tcCajasFabDia2.Text != "" && tcPesoCajaBolsa.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoCajaBolsa.Text) * decimal.Parse(tcCajasFabDia2.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trDia2 = new TableRow();
                    trDia2.Cells.AddRange(new TableCell[] { tcCajasFabDia2, tcPesoPromCajaDia2, tcPesoTotalProductoDia2, tcPesoTotalReferenciaDia2, tcDesviacionDia2, tcPesoTotalCajaBolsaDia2 });
                    tblDia2.Rows.Add(trDia2);
                    lnkDia2.Text = DateTime.Parse(txtDesde.Text).AddDays(1).Day.ToString();

                    _prods.Clear();
                    _prodsFunparm.Clear();
                    if (DateTime.Parse(txtDesde.Text).DayOfWeek <= DayOfWeek.Wednesday)
                    {
                        if (DateTime.Parse(txtDesde.Text).Month == DateTime.Parse(txtDesde.Text).AddDays(2).Month)
                        {
                            _prods = _produccion.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(2)).ToList();
                            _prodsFunparm = _produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(2)).ToList();
                        }
                    }
                    //// tblDia3
                    foreach (int _id in _prods.Select(pro => pro.Id))
                    {
                        //_pesoPromedio.AddRange(MetodosPesoPromedio.BuscarPorProduccion(_id, conZupla));
                    }
                    _cajasFabricadas = (_prods.Sum(pro => pro.CajasBulto) > 0 ? _prods.Sum(pro => pro.CajasBulto) : 0) + (_prodsFunparm.Sum(pro => pro.CajasProducidas) > 0 ? _prodsFunparm.Sum(pro => pro.CajasProducidas) : 0);
                    TableCell tcCajasFabDia3 = new TableCell { ID = "tcCajasFabDia3" + _producto.CodigoProducto, Text = _cajasFabricadas > 0 ? _cajasFabricadas.ToString() : "", BackColor = System.Drawing.Color.FromArgb(219, 238, 243), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    decimal a3 = ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList());
                    decimal b3 = ServicioProPesoProm.CalcularPesoPromedioFunparmPorJornada(_prodsFunparm.Select(pro => pro.Id).ToList());
                    TableCell tcPesoPromCajaDia3 = new TableCell
                    {
                        ID = "tcPesoPromCajaDia3" + _producto.CodigoProducto,
                        Text = tcCajasFabDia3.Text != "" ?
                               string.Format("{0:f2}", ((a3 + b3) / (a3 == 0 ? (b3 == 0 ? 1 : 1) : (b3 == 0 ? 1 : 2))) - (_especificacion.KgCajaBolsa.HasValue ? decimal.Parse(_especificacion.KgCajaBolsa.ToString()) : 0)) :
                               "",
                        BorderWidth = new Unit(1),
                        BorderColor = Color.Black
                    };
                    //TableCell tcPesoPromCajaDia3 = new TableCell { ID = "tcPesoPromCajaDia3" + _producto.CodigoProducto, Text = tcCajasFabDia3.Text != "" ? string.Format("{0:f2}", ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList()) - (_producto.KgCajaBolsa.HasValue ? decimal.Parse(_producto.KgCajaBolsa.ToString()) : 0)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalProductoDia3 = new TableCell { ID = "tcPesoTotalProductoDia3" + _producto.CodigoProducto, Text = tcPesoPromCajaDia3.Text != "" ? string.Format("{0:n2}", int.Parse(tcCajasFabDia3.Text) * decimal.Parse(tcPesoPromCajaDia3.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalReferenciaDia3 = new TableCell { ID = "tcPesoTotalReferenciaDia3" + _producto.CodigoProducto, Text = tcCajasFabDia3.Text != "" ? string.Format("{0:n2}", decimal.Parse(tcPesoRef.Text) * (_prods.Sum(pro => pro.CajasBulto) + _prodsFunparm.Sum(pro => pro.CajasProducidas))) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcDesviacionDia3 = new TableCell { ID = "tcDesviacionDia3" + _producto.CodigoProducto, Text = tcPesoTotalProductoDia3.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoTotalProductoDia3.Text) - decimal.Parse(tcPesoTotalReferenciaDia3.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, ForeColor = Color.Red };
                    TableCell tcPesoTotalCajaBolsaDia3 = new TableCell { ID = "tcPesoTotalCajaBolsaDia3" + _producto.CodigoProducto, Text = tcCajasFabDia3.Text != "" && tcPesoCajaBolsa.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoCajaBolsa.Text) * decimal.Parse(tcCajasFabDia3.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trDia3 = new TableRow();
                    trDia3.Cells.AddRange(new TableCell[] { tcCajasFabDia3, tcPesoPromCajaDia3, tcPesoTotalProductoDia3, tcPesoTotalReferenciaDia3, tcDesviacionDia3, tcPesoTotalCajaBolsaDia3 });
                    tblDia3.Rows.Add(trDia3);
                    lnkDia3.Text = DateTime.Parse(txtDesde.Text).AddDays(2).Day.ToString();

                    _prods.Clear();
                    _prodsFunparm.Clear();
                    if (DateTime.Parse(txtDesde.Text).DayOfWeek <= DayOfWeek.Tuesday)
                    {
                        if (DateTime.Parse(txtDesde.Text).Month == DateTime.Parse(txtDesde.Text).AddDays(3).Month)
                        {
                            _prods = _produccion.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(3)).ToList();
                            _prodsFunparm = _produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(3)).ToList();
                        }
                    }
                    //// tblDia4
                    foreach (int _id in _prods.Select(pro => pro.Id))
                    {
                        //_pesoPromedio.AddRange(MetodosPesoPromedio.BuscarPorProduccion(_id, conZupla));
                    }
                    _cajasFabricadas = (_prods.Sum(pro => pro.CajasBulto) > 0 ? _prods.Sum(pro => pro.CajasBulto) : 0) + (_prodsFunparm.Sum(pro => pro.CajasProducidas) > 0 ? _prodsFunparm.Sum(pro => pro.CajasProducidas) : 0);
                    TableCell tcCajasFabDia4 = new TableCell { ID = "tcCajasFabDia4" + _producto.CodigoProducto, Text = _cajasFabricadas > 0 ? _cajasFabricadas.ToString() : "", BackColor = System.Drawing.Color.FromArgb(219, 238, 243), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    decimal a4 = ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList());
                    decimal b4 = ServicioProPesoProm.CalcularPesoPromedioFunparmPorJornada(_prodsFunparm.Select(pro => pro.Id).ToList());
                    TableCell tcPesoPromCajaDia4 = new TableCell
                    {
                        ID = "tcPesoPromCajaDia4" + _producto.CodigoProducto,
                        Text = tcCajasFabDia4.Text != "" ?
                               string.Format("{0:f2}", ((a4 + b4) / (a4 == 0 ? (b4 == 0 ? 1 : 1) : (b4 == 0 ? 1 : 2))) - (_especificacion.KgCajaBolsa.HasValue ? decimal.Parse(_especificacion.KgCajaBolsa.ToString()) : 0)) :
                               "",
                        BorderWidth = new Unit(1),
                        BorderColor = Color.Black
                    };
                    //TableCell tcPesoPromCajaDia4 = new TableCell { ID = "tcPesoPromCajaDia4" + _producto.CodigoProducto, Text = tcCajasFabDia4.Text != "" ? string.Format("{0:f2}", ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList()) - (_producto.KgCajaBolsa.HasValue ? decimal.Parse(_producto.KgCajaBolsa.ToString()) : 0)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalProductoDia4 = new TableCell { ID = "tcPesoTotalProductoDia4" + _producto.CodigoProducto, Text = tcPesoPromCajaDia4.Text != "" ? string.Format("{0:n2}", int.Parse(tcCajasFabDia4.Text) * decimal.Parse(tcPesoPromCajaDia4.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalReferenciaDia4 = new TableCell { ID = "tcPesoTotalReferenciaDia4" + _producto.CodigoProducto, Text = tcCajasFabDia4.Text != "" ? string.Format("{0:n2}", decimal.Parse(tcPesoRef.Text) * (_prods.Sum(pro => pro.CajasBulto) + _prodsFunparm.Sum(pro => pro.CajasProducidas))) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcDesviacionDia4 = new TableCell { ID = "tcDesviacionDia4" + _producto.CodigoProducto, Text = tcPesoTotalProductoDia4.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoTotalProductoDia4.Text) - decimal.Parse(tcPesoTotalReferenciaDia4.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, ForeColor = Color.Red };
                    TableCell tcPesoTotalCajaBolsaDia4 = new TableCell { ID = "tcPesoTotalCajaBolsaDia4" + _producto.CodigoProducto, Text = tcCajasFabDia4.Text != "" && tcPesoCajaBolsa.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoCajaBolsa.Text) * decimal.Parse(tcCajasFabDia4.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trDia4 = new TableRow();
                    trDia4.Cells.AddRange(new TableCell[] { tcCajasFabDia4, tcPesoPromCajaDia4, tcPesoTotalProductoDia4, tcPesoTotalReferenciaDia4, tcDesviacionDia4, tcPesoTotalCajaBolsaDia4 });
                    tblDia4.Rows.Add(trDia4);
                    lnkDia4.Text = DateTime.Parse(txtDesde.Text).AddDays(3).Day.ToString();

                    _prods.Clear();
                    _prodsFunparm.Clear();
                    if (DateTime.Parse(txtDesde.Text).DayOfWeek == DayOfWeek.Monday)
                    {
                        if (DateTime.Parse(txtDesde.Text).Month == DateTime.Parse(txtDesde.Text).AddDays(4).Month)
                        {
                            _prods = _produccion.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(4)).ToList();
                            _prodsFunparm = _produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == DateTime.Parse(txtDesde.Text).AddDays(4)).ToList();
                        }
                    }
                    //// tblDia5
                    foreach (int _id in _prods.Select(pro => pro.Id))
                    {
                        //_pesoPromedio.AddRange(MetodosPesoPromedio.BuscarPorProduccion(_id, conZupla));
                    }
                    _cajasFabricadas = (_prods.Sum(pro => pro.CajasBulto) > 0 ? _prods.Sum(pro => pro.CajasBulto) : 0) + (_prodsFunparm.Sum(pro => pro.CajasProducidas) > 0 ? _prodsFunparm.Sum(pro => pro.CajasProducidas) : 0);
                    TableCell tcCajasFabDia5 = new TableCell { ID = "tcCajasFabDia5" + _producto.CodigoProducto, Text = _cajasFabricadas > 0 ? _cajasFabricadas.ToString() : "", BackColor = System.Drawing.Color.FromArgb(219, 238, 243), BorderWidth = new Unit(1), BorderColor = Color.Black };
                    decimal a5 = ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList());
                    decimal b5 = ServicioProPesoProm.CalcularPesoPromedioFunparmPorJornada(_prodsFunparm.Select(pro => pro.Id).ToList());
                    TableCell tcPesoPromCajaDia5 = new TableCell
                    {
                        ID = "tcPesoPromCajaDia5" + _producto.CodigoProducto,
                        Text = tcCajasFabDia5.Text != "" ?
                               string.Format("{0:f2}", ((a5 + b5) / (a5 == 0 ? (b5 == 0 ? 1 : 1) : (b5 == 0 ? 1 : 2))) - (_especificacion.KgCajaBolsa.HasValue ? decimal.Parse(_especificacion.KgCajaBolsa.ToString()) : 0)) :
                               "",
                        BorderWidth = new Unit(1),
                        BorderColor = Color.Black
                    };
                    //TableCell tcPesoPromCajaDia5 = new TableCell { ID = "tcPesoPromCajaDia5" + _producto.CodigoProducto, Text = tcCajasFabDia5.Text != "" ? string.Format("{0:f2}", ServicioProPesoProm.CalcularPesoPromedioPorJornada(_prods.Select(pro => pro.Id).ToList()) - (_producto.KgCajaBolsa.HasValue ? decimal.Parse(_producto.KgCajaBolsa.ToString()) : 0)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalProductoDia5 = new TableCell { ID = "tcPesoTotalProductoDia5" + _producto.CodigoProducto, Text = tcPesoPromCajaDia5.Text != "" ? string.Format("{0:n2}", int.Parse(tcCajasFabDia5.Text) * decimal.Parse(tcPesoPromCajaDia5.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcPesoTotalReferenciaDia5 = new TableCell { ID = "tcPesoTotalReferenciaDia5" + _producto.CodigoProducto, Text = tcCajasFabDia5.Text != "" ? string.Format("{0:n2}", decimal.Parse(tcPesoRef.Text) * (_prods.Sum(pro => pro.CajasBulto) + _prodsFunparm.Sum(pro => pro.CajasProducidas))) : "", BorderWidth = new Unit(1), BorderColor = Color.Black };
                    TableCell tcDesviacionDia5 = new TableCell { ID = "tcDesviacionDia5" + _producto.CodigoProducto, Text = tcPesoTotalProductoDia5.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoTotalProductoDia5.Text) - decimal.Parse(tcPesoTotalReferenciaDia5.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, ForeColor = Color.Red };
                    TableCell tcPesoTotalCajaBolsaDia5 = new TableCell { ID = "tcPesoTotalCajaBolsaDia5" + _producto.CodigoProducto, Text = tcCajasFabDia5.Text != "" && tcPesoCajaBolsa.Text != "" ? string.Format("{0:f2}", decimal.Parse(tcPesoCajaBolsa.Text) * decimal.Parse(tcCajasFabDia5.Text)) : "", BorderWidth = new Unit(1), BorderColor = Color.Black, Height = new Unit(16) };
                    TableRow trDia5 = new TableRow();
                    trDia5.Cells.AddRange(new TableCell[] { tcCajasFabDia5, tcPesoPromCajaDia5, tcPesoTotalProductoDia5, tcPesoTotalReferenciaDia5, tcDesviacionDia5, tcPesoTotalCajaBolsaDia5 });
                    tblDia5.Rows.Add(trDia5);
                    lnkDia5.Text = DateTime.Parse(txtDesde.Text).AddDays(4).Day.ToString();
                    ////////////////////////////////////////////

                    //// tblResumenSemana
                    TableCell tcTotalCajas = new TableCell { ID = "tcTotalCajas" + _producto.CodigoProducto,
                                                             Text = tcCajasFabDia1.Text != "" || tcCajasFabDia2.Text != "" || tcCajasFabDia3.Text != "" || tcCajasFabDia4.Text != "" || tcCajasFabDia5.Text != "" ?
                                                                    ((tcCajasFabDia1.Text != "" ? Int32.Parse(tcCajasFabDia1.Text) : 0) +
                                                                     (tcCajasFabDia2.Text != "" ? Int32.Parse(tcCajasFabDia2.Text) : 0) +
                                                                     (tcCajasFabDia3.Text != "" ? Int32.Parse(tcCajasFabDia3.Text) : 0) +
                                                                     (tcCajasFabDia4.Text != "" ? Int32.Parse(tcCajasFabDia4.Text) : 0) +
                                                                     (tcCajasFabDia5.Text != "" ? Int32.Parse(tcCajasFabDia5.Text) : 0)).ToString() : "",
                                                             BorderWidth = new Unit(1),
                                                             BorderColor = Color.Black };
                    TableCell tcPesoTotalProducto = new TableCell { ID = "tcPesoTotalProducto" + _producto.CodigoProducto,
                                                                    Text = tcTotalCajas.Text != "" ? string.Format("{0:n2}", (tcPesoTotalProductoDia1.Text != "" ? decimal.Parse(tcPesoTotalProductoDia1.Text) : 0) +
                                                                                                                             (tcPesoTotalProductoDia2.Text != "" ? decimal.Parse(tcPesoTotalProductoDia2.Text) : 0) +
                                                                                                                             (tcPesoTotalProductoDia3.Text != "" ? decimal.Parse(tcPesoTotalProductoDia3.Text) : 0) +
                                                                                                                             (tcPesoTotalProductoDia4.Text != "" ? decimal.Parse(tcPesoTotalProductoDia4.Text) : 0) +
                                                                                                                             (tcPesoTotalProductoDia5.Text != "" ? decimal.Parse(tcPesoTotalProductoDia5.Text) : 0)) : "",
                                                                    BorderWidth = new Unit(1),
                                                                    BorderColor = Color.Black
                    };
                    TableCell tcPesoTotalReferencia = new TableCell { ID = "tcPesoTotalReferencia" + _producto.CodigoProducto,
                                                                      Text = tcTotalCajas.Text != "" ? string.Format("{0:n2}", (tcPesoTotalReferenciaDia1.Text != "" ? decimal.Parse(tcPesoTotalReferenciaDia1.Text) : 0) +
                                                                                                                               (tcPesoTotalReferenciaDia2.Text != "" ? decimal.Parse(tcPesoTotalReferenciaDia2.Text) : 0) +
                                                                                                                               (tcPesoTotalReferenciaDia3.Text != "" ? decimal.Parse(tcPesoTotalReferenciaDia3.Text) : 0) +
                                                                                                                               (tcPesoTotalReferenciaDia4.Text != "" ? decimal.Parse(tcPesoTotalReferenciaDia4.Text) : 0) +
                                                                                                                               (tcPesoTotalReferenciaDia5.Text != "" ? decimal.Parse(tcPesoTotalReferenciaDia5.Text) : 0)) : "",
                                                                      BorderWidth = new Unit(1),
                                                                      BorderColor = Color.Black };
                    TableCell tcTotalDesviacion = new TableCell { ID = "tcTotalDesviacion" + _producto.CodigoProducto,
                                                                  Text = tcTotalCajas.Text != "" ? (decimal.Parse(tcPesoTotalProducto.Text) - decimal.Parse(tcPesoTotalReferencia.Text)).ToString() : "",
                                                                  BorderWidth = new Unit(1),
                                                                  BorderColor = Color.Black,
                                                                  Height = new Unit(16)
                    };
                    TableRow trResumenSemanal = new TableRow();
                    trResumenSemanal.Cells.AddRange(new TableCell[] { tcTotalCajas, tcPesoTotalProducto, tcPesoTotalReferencia, tcTotalDesviacion });
                    tblResumenSemana.Rows.Add(trResumenSemanal);
                }

                if (_productosEnCategoria.Count > 0)
                {
                    TableRow tr1 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr1.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell() });
                    tblProductos.Rows.Add(tr1);

                    TableRow tr2 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr2.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblCaracteristicas.Rows.Add(tr2);

                    TableRow tr3 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr3.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblDia1.Rows.Add(tr3);

                    TableRow tr4 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr4.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblDia2.Rows.Add(tr4);

                    TableRow tr5 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr5.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblDia3.Rows.Add(tr5);

                    TableRow tr6 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr6.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblDia4.Rows.Add(tr6);

                    TableRow tr7 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr7.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell(), new TableCell(), new TableCell() });
                    tblDia5.Rows.Add(tr7);

                    TableRow tr8 = new TableRow { BorderWidth = new Unit(1), BorderColor = Color.Black, BackColor = Color.FromName("#00b0f0") };
                    tr8.Cells.AddRange(new TableCell[] { new TableCell { Height = new Unit(10) }, new TableCell(), new TableCell(), new TableCell() });
                    tblResumenSemana.Rows.Add(tr8);
                }
            }

            DateTime _fechaDesde = DateTime.Parse(txtDesde.Text);
            if (_fechaDesde.DayOfWeek > DayOfWeek.Friday)
                pnlDia1.Visible = false;
            else
                pnlDia1.Visible = true;

            if (_fechaDesde.DayOfWeek > DayOfWeek.Thursday)
                pnlDia2.Visible = false;
            else
            {
                if (_fechaDesde.Month == _fechaDesde.AddDays(1).Month)
                    pnlDia2.Visible = true;
            }

            if (_fechaDesde.DayOfWeek > DayOfWeek.Wednesday)
                pnlDia3.Visible = false;
            else
            {
                if (_fechaDesde.Month == _fechaDesde.AddDays(2).Month)
                    pnlDia3.Visible = true;
            }

            if (_fechaDesde.DayOfWeek > DayOfWeek.Tuesday)
                pnlDia4.Visible = false;
            else
            {
                if (_fechaDesde.Month == _fechaDesde.AddDays(3).Month)
                    pnlDia4.Visible = true;
            }

            if (_fechaDesde.DayOfWeek > DayOfWeek.Monday)
                pnlDia5.Visible = false;
            else
            {
                if (_fechaDesde.Month == _fechaDesde.AddDays(4).Month)
                    pnlDia5.Visible = true;
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        //CargarProduccion();
        div.Visible = true;
    }
}