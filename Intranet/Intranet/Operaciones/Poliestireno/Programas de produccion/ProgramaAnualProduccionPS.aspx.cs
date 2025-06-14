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

public partial class Operaciones_Poliestireno_Programas_de_produccion_ProgramaAnualProduccionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private List<proProductoEspecificacion> _especificaciones = new List<proProductoEspecificacion>();
    private decimal[] _totalKgMesPS = new decimal[14];
    private decimal[] _totalKgMesJ600 = new decimal[14];

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa anual de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProgramaPS.Substring(0, 1) == "1")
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

        CrearPlantilla();
        _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla).OrderByDescending(esp => esp.FechaVigencia).ToList();
        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
        }
        else
        {
            
        }

        lblInfo.Text = "";
    }

    private void CargarDatos()
    {
        List<proProgramaProduccionAnual> _programaAnual = MetodosProgramaProduccionAnual.BuscarPorAnoPlanta(int.Parse(txtAno.Text), 1, conZupla);

        Table tblPrograma = (Table)tcPrograma.Controls[1];
        for (int _linea = 1; _linea < ((Table)tcPrograma.Controls[1]).Rows.Count - 7; _linea++)
        {
            for (int _columna = 1; _columna < ((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count - 2; _columna++)
            {
                if (((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 && _columna == 1)
                    continue;
                if (tblPrograma.Rows[_linea].Cells[(((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 ? 1 : 0)].ToolTip == "17")
                { }
                if (_programaAnual.Any(pro => pro.IdProducto.ToString() == tblPrograma.Rows[_linea].Cells[(((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 ? 1 : 0)].ToolTip &&
                                              pro.Mes == (((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 ? _columna - 1 : _columna)))
                {
                    ((LinkButton)tblPrograma.Rows[_linea].Cells[_columna].Controls[0]).Text =
                        _programaAnual.Where(pro => pro.IdProducto.ToString() == tblPrograma.Rows[_linea].Cells[(((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 ? 1 : 0)].ToolTip &&
                                                  pro.Mes == (((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count == 16 ? _columna - 1 : _columna))
                                      .Select(pro => pro.Cajas).First().ToString();
                }
                else
                    ((LinkButton)tblPrograma.Rows[_linea].Cells[_columna].Controls[0]).Text = "&nbsp;&nbsp;&nbsp;";

                TotalizarLinea(tblPrograma.Rows[_linea]);
                TotalizarColumna(_columna, (Table)tcPrograma.Controls[1], ((Table)tcPrograma.Controls[1]).Rows[_linea].Cells.Count);
            }
        }

        TotalizarVasosHeladeriaTapas((Table)tcPrograma.Controls[1]);
        TotalizarBultosPitillo((Table)tcPrograma.Controls[1]);
        TotalizarPrograma((Table)tcPrograma.Controls[1]);

        TotalizarKgRequeridos((Table)tcPrograma.Controls[1]);
    }

    private void CrearPlantilla()
    {

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
        

        Table tblPrograma = new Table { CellPadding = 0, CellSpacing = 0 };

        //// crea el encabezado
        TableRow tr = new TableRow { BackColor = Color.FromName("#00b0f0") };
        tr.Font.Size = new FontUnit(9);
        tr.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Producto", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = "Referencia", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        });
        for (int i = 1; i <= 12; i++)
        {
            tr.Cells.Add(new TableCell { Text = ((Mes)i + 100).ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(60) });
        }
        tr.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Resumen", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = "%<br />participación", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        });
        tblPrograma.Rows.Add(tr);

        bool _sombreadoCategoria = false;
        bool _sombreadoProducto = false;
        //// agregar productos
        foreach (proCategoria _categoria in _categorias)
        {
            List<proProducto> _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

            TableCell tcCategoria = new TableCell
            {
                Text = _categoria.CodigoCategoria,
                VerticalAlign = VerticalAlign.Middle,
                HorizontalAlign = HorizontalAlign.Center,
                RowSpan = _productosEnCategoria.Count, BorderWidth = new Unit(1),
                BorderColor = Color.Black,
                BackColor = _sombreadoCategoria ? Color.FromName("#e4edf6") : Color.FromName("#c8daee")
            };
            
            tcCategoria.Font.Size = new FontUnit(9);

            foreach (proProducto _producto in _productosEnCategoria)
            {
                //// tblProductos
                TableRow trProducto = new TableRow
                {
                    ToolTip = _categoria.CodigoCategoria,
                    BackColor = _sombreadoCategoria ? Color.FromName("#e4edf6") : Color.FromName("#c8daee")
                };

                //// tcProducto
                TableCell tcReferencia = new TableCell
                {
                    Text = _producto.CodigoProducto,
                    Wrap = false,
                    BorderWidth = new Unit(1),
                    ToolTip = _producto.Id.ToString()
                };
                _sombreadoProducto = !_sombreadoProducto;
                tcReferencia.Font.Size = new FontUnit(9);
                if (_productosEnCategoria.IndexOf(_producto) == 0)
                    trProducto.Cells.Add(tcCategoria);
                trProducto.Cells.Add(tcReferencia);
                TableCell tcEnero = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasEnero = new LinkButton { ID = "btnCajasEnero" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasEnero.Font.Size = new FontUnit(8);
                btnCajasEnero.Click += btnCajas_Click;
                tcEnero.Controls.Add(btnCajasEnero);
                trProducto.Cells.Add(tcEnero);
                TableCell tcFebrero = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasFebrero = new LinkButton { ID = "btnCajasFebrero" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasFebrero.Font.Size = new FontUnit(8);
                btnCajasFebrero.Click += btnCajas_Click;
                tcFebrero.Controls.Add(btnCajasFebrero);
                trProducto.Cells.Add(tcFebrero);
                TableCell tcMarzo = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasMarzo = new LinkButton { ID = "btnCajasMarzo" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasMarzo.Font.Size = new FontUnit(8);
                btnCajasMarzo.Click += btnCajas_Click;
                tcMarzo.Controls.Add(btnCajasMarzo);
                trProducto.Cells.Add(tcMarzo);
                TableCell tcAbril = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasAbril = new LinkButton { ID = "btnCajasAbril" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasAbril.Font.Size = new FontUnit(8);
                btnCajasAbril.Click += btnCajas_Click;
                tcAbril.Controls.Add(btnCajasAbril);
                trProducto.Cells.Add(tcAbril);
                TableCell tcMayo = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasMayo = new LinkButton { ID = "btnCajasMayo" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasMayo.Font.Size = new FontUnit(8);
                btnCajasMayo.Click += btnCajas_Click;
                tcMayo.Controls.Add(btnCajasMayo);
                trProducto.Cells.Add(tcMayo);
                TableCell tcJunio = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasJunio = new LinkButton { ID = "btnCajasJunio" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasJunio.Font.Size = new FontUnit(8);
                btnCajasJunio.Click += btnCajas_Click;
                tcJunio.Controls.Add(btnCajasJunio);
                trProducto.Cells.Add(tcJunio);
                TableCell tcJulio = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasJulio = new LinkButton { ID = "btnCajasJulio" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasJulio.Font.Size = new FontUnit(8);
                btnCajasJulio.Click += btnCajas_Click;
                tcJulio.Controls.Add(btnCajasJulio);
                trProducto.Cells.Add(tcJulio);
                TableCell tcAgosto = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasAgosto = new LinkButton { ID = "btnCajasAgosto" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasAgosto.Font.Size = new FontUnit(8);
                btnCajasAgosto.Click += btnCajas_Click;
                tcAgosto.Controls.Add(btnCajasAgosto);
                trProducto.Cells.Add(tcAgosto);
                TableCell tcSeptiembre = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasSeptiembre = new LinkButton { ID = "btnCajasSeptiembre" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasSeptiembre.Font.Size = new FontUnit(8);
                btnCajasSeptiembre.Click += btnCajas_Click;
                tcSeptiembre.Controls.Add(btnCajasSeptiembre);
                trProducto.Cells.Add(tcSeptiembre);
                TableCell tcOctubre = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasOctubre = new LinkButton { ID = "btnCajasOctubre" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasOctubre.Font.Size = new FontUnit(8);
                btnCajasOctubre.Click += btnCajas_Click;
                tcOctubre.Controls.Add(btnCajasOctubre);
                trProducto.Cells.Add(tcOctubre);
                TableCell tcNoviembre = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasNoviembre = new LinkButton { ID = "btnCajasNoviembre" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasNoviembre.Font.Size = new FontUnit(8);
                btnCajasNoviembre.Click += btnCajas_Click;
                tcNoviembre.Controls.Add(btnCajasNoviembre);
                trProducto.Cells.Add(tcNoviembre);
                TableCell tcDiciembre = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                LinkButton btnCajasDiciembre = new LinkButton { ID = "btnCajasDiciembre" + _producto.CodigoProducto, BorderStyle = BorderStyle.None, Text = "&nbsp;&nbsp;&nbsp;" };
                btnCajasDiciembre.Font.Size = new FontUnit(8);
                btnCajasDiciembre.Click += btnCajas_Click;
                tcDiciembre.Controls.Add(btnCajasDiciembre);
                trProducto.Cells.Add(tcDiciembre);
                TableCell tcResumen = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcResumen);
                TableCell tcParticipacion = new TableCell { Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcParticipacion);

                if (_maquinasProducto.Any(maq => maq.IdProducto == _producto.Id))
                    tblPrograma.Rows.Add(trProducto);
            }
            _sombreadoCategoria = !_sombreadoCategoria;
        }

        TableRow trTotalPS = new TableRow { BackColor = Color.FromArgb(147, 205, 221) };
        trTotalPS.Font.Size = new FontUnit(8);
        trTotalPS.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total Vasos-Heladeria-Tapas:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalPS);
        TableRow trTotalJ600 = new TableRow { BackColor = Color.FromArgb(147, 205, 221) };
        trTotalJ600.Font.Size = new FontUnit(8);
        trTotalJ600.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total Bultos Pitillo:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalJ600);
        TableRow trTotal = new TableRow { BackColor = Color.FromArgb(255, 255, 153) };
        trTotal.Font.Size = new FontUnit(8);
        trTotal.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotal);
        //// total Kg mes PS
        TableRow trTotalKgMesPS = new TableRow { BackColor = Color.FromArgb(255, 255, 153) };
        trTotalKgMesPS.Font.Size = new FontUnit(8);
        trTotalKgMesPS.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total Kg mes PS:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalKgMesPS);
        // Total Kg acumulado PS
        TableRow trTotalKgAcumuladoPS = new TableRow { BackColor = Color.FromArgb(255, 255, 153) };
        trTotalKgAcumuladoPS.Font.Size = new FontUnit(8);
        trTotalKgAcumuladoPS.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total acumulado Kg PS:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalKgAcumuladoPS);
        //// total Kg mes J600
        TableRow trTotalKgMesJ600 = new TableRow { BackColor = Color.FromArgb(255, 255, 153) };
        trTotalKgMesJ600.Font.Size = new FontUnit(8);
        trTotalKgMesJ600.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total Kg mes Polipropileno:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalKgMesJ600);
        // Total Kg acumulado J600
        TableRow trTotalKgAcumuladoJ600 = new TableRow { BackColor = Color.FromArgb(255, 255, 153) };
        trTotalKgAcumuladoJ600.Font.Size = new FontUnit(8);
        trTotalKgAcumuladoJ600.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total acumulado Kg Polipropileno:", ColumnSpan = 2, Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblPrograma.Rows.Add(trTotalKgAcumuladoJ600);

        tcPrograma.Controls.Add(tblPrograma);
    }

    void btnCajas_Click(object sender, EventArgs e)
    {
        bool _filaLarga = ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells.Count == 16;
        int _indiceDeColumna = ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells.GetCellIndex((TableCell)((LinkButton)sender).Parent);
        int _indiceDeFila = ((Table)((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Parent).Rows.GetRowIndex((TableRow)((TableCell)((LinkButton)sender).Parent).Parent);
        string _idProducto = _filaLarga ? ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[1].ToolTip : ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[0].ToolTip;
        string _codigoProducto = _filaLarga ? ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[1].Text : ((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Cells[0].Text;
        string _mesACalcular = _filaLarga ? ((Table)((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Parent).Rows[0].Cells[_indiceDeColumna].Text : ((Table)((TableRow)((TableCell)((LinkButton)sender).Parent).Parent).Parent).Rows[0].Cells[_indiceDeColumna + 1].Text;
        lblProducto.Text = _codigoProducto;
        lblMesACalcular.Text = _mesACalcular;

        ((LinkButton)sender).Text = "";
        txtDiasHabiles.Text = "";
        txtT1.Text = "0";
        txtT2.Text = "0";
        txtT3.Text = "0";
        txtTotalMes.Text = "";
        btnAceptar.CommandArgument = "";

        List<proMaquinaProductoPrograma> _maquinaProducto = MetodosMaquinaProductoPrograma.BuscarPorIdProducto(int.Parse(_idProducto), conZupla);
        if (_maquinaProducto[0].CapacidadT1 > 0)
            txtT1.Text = _maquinaProducto[0].CapacidadT1.ToString();
        if (_maquinaProducto[0].CapacidadT2 > 0)
            txtT2.Text = _maquinaProducto[0].CapacidadT2.ToString();
        if (_maquinaProducto[0].CapacidadT3 > 0)
            txtT3.Text = _maquinaProducto[0].CapacidadT3.ToString();
        btnAceptar.CommandArgument = _indiceDeFila.ToString() + "-" + _indiceDeColumna.ToString();

        txtDiasHabiles.Focus();
        modCalculoDeCajasAlMes.Show();
    }

    private void TotalizarLinea(TableRow pTr)
    {
        int _sumaLinea = 0;

        for (int i = 2; i <= 13; i++)
        {
            int _cajas = 0;
            int.TryParse(((LinkButton)pTr.Cells[pTr.Cells.Count > 15 ? i : i - 1].Controls[0]).Text.Replace(".", ""), out _cajas);
            if (_cajas > 0)
                _sumaLinea += _cajas;
        }
        pTr.Cells[pTr.Cells.Count > 15 ? 14 : 14 - 1].Text = _sumaLinea > 0 ? string.Format("{0:n0}", _sumaLinea) : "";
    }
    
    private void TotalizarColumna(int pIndiceDeColumna, Table pTbl, int pCantidadDeCeldas)
    {
        int _sumaColumnaPS = 0;
        int _sumaColumnaJ600 = 0;
        
        for (int i = 1; i < pTbl.Rows.Count - 7; i++)
        {
            int _cajas = 0;
            int.TryParse(((LinkButton)pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count - pCantidadDeCeldas == 0 ? pIndiceDeColumna : (pIndiceDeColumna + (pTbl.Rows[i].Cells.Count - pCantidadDeCeldas))].Controls[0]).Text.Replace(".", ""), out _cajas);
            if (_cajas > 0)
            {
                if (new string[] { "VASOS", "HELADERIA", "TAPAS" }.Contains(pTbl.Rows[i].ToolTip))
                {
                    _sumaColumnaPS += _cajas;
                }
                else
                {
                    _sumaColumnaJ600 += _cajas;
                }
            }
        }
        pTbl.Rows[pTbl.Rows.Count - 7].Cells[15 - pCantidadDeCeldas == 0 ? pIndiceDeColumna : pIndiceDeColumna - 1].Text = _sumaColumnaPS != 0 ? string.Format("{0:n0}", _sumaColumnaPS) : "";
        pTbl.Rows[pTbl.Rows.Count - 6].Cells[15 - pCantidadDeCeldas == 0 ? pIndiceDeColumna : pIndiceDeColumna - 1].Text = _sumaColumnaJ600 != 0 ? string.Format("{0:n0}", _sumaColumnaJ600) : "";
        pTbl.Rows[pTbl.Rows.Count - 5].Cells[15 - pCantidadDeCeldas == 0 ? pIndiceDeColumna : pIndiceDeColumna - 1].Text = _sumaColumnaPS != 0 || _sumaColumnaJ600 != 0 ? string.Format("{0:n0}", _sumaColumnaPS + _sumaColumnaJ600) : "";
    }

    private void TotalizarVasosHeladeriaTapas(Table pTbl)
    {
        int _sumaLinea = 0;

        for (int i = 1; i <= 12; i++)
        {
            int _cajas = 0;
            int.TryParse(pTbl.Rows[pTbl.Rows.Count - 7].Cells[i].Text.Replace(".", ""), out _cajas);
            if (_cajas > 0)
                _sumaLinea += _cajas;
        }
        pTbl.Rows[pTbl.Rows.Count - 7].Cells[pTbl.Rows[pTbl.Rows.Count - 7].Cells.Count - 2].Text = _sumaLinea > 0 ? string.Format("{0:n0}", _sumaLinea) : "";
    }

    private void TotalizarBultosPitillo(Table pTbl)
    {
        int _sumaLinea = 0;

        for (int i = 1; i <= 12; i++)
        {
            int _cajas = 0;
            int.TryParse(pTbl.Rows[pTbl.Rows.Count - 6].Cells[i].Text.Replace(".", ""), out _cajas);
            if (_cajas > 0)
                _sumaLinea += _cajas;
        }
        pTbl.Rows[pTbl.Rows.Count - 6].Cells[pTbl.Rows[pTbl.Rows.Count - 6].Cells.Count - 2].Text = _sumaLinea > 0 ? string.Format("{0:n0}", _sumaLinea) : "";
    }

    private void TotalizarPrograma(Table pTbl)
    {
        int _sumaVasosHeladeriaTapas = 0;
        int _sumaBultosPitillos = 0;
        int _sumaPrograma = 0;

        int.TryParse(pTbl.Rows[pTbl.Rows.Count - 7].Cells[pTbl.Rows[pTbl.Rows.Count - 7].Cells.Count - 2].Text.Replace(".", ""), out _sumaVasosHeladeriaTapas);
        int.TryParse(pTbl.Rows[pTbl.Rows.Count - 6].Cells[pTbl.Rows[pTbl.Rows.Count - 6].Cells.Count - 2].Text.Replace(".", ""), out _sumaBultosPitillos);

        _sumaPrograma = _sumaVasosHeladeriaTapas + _sumaBultosPitillos;

        for (int i = 1; i <= pTbl.Rows.Count - 6; i++)
        {
            int _cajas = 0;
            int.TryParse(pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count - 2].Text.Replace(".", ""), out _cajas);
            pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count - 1].Text = _cajas > 0 ? string.Format("{0:p}", (decimal)_cajas / (decimal)_sumaPrograma) : "";
        }
        for (int i = pTbl.Rows.Count - 6; i <= pTbl.Rows.Count - 6; i++)
        {
            int _cajas = 0;
            int.TryParse(pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count - 2].Text.Replace(".", ""), out _cajas);
            pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count - 1].Text = _cajas > 0 ? string.Format("{0:p}", (decimal)_cajas / (decimal)_sumaPrograma) : "";
        }

        pTbl.Rows[pTbl.Rows.Count - 5].Cells[pTbl.Rows[pTbl.Rows.Count - 5].Cells.Count - 2].Text = _sumaPrograma > 0 ? string.Format("{0:n0}", _sumaPrograma) : "";
    }

    private void TotalizarKgRequeridos(Table pTbl)
    {
        decimal _totalKgAcumuladoPS = 0;
        decimal _totalKgAcumuladoJ600 = 0;
        for (int _columna = 1; _columna <= 12; _columna++)
        {
            for (int i = 1; i < pTbl.Rows.Count - 7; i++)
            {
                int _cajas = 0;
                int.TryParse(((LinkButton)pTbl.Rows[i].Cells[pTbl.Rows[i].Cells.Count == 15 ? _columna : _columna + 1].Controls[0]).Text.Replace(".", ""), out _cajas);
                if (new string[] { "VASOS", "HELADERIA", "TAPAS" }.Contains(pTbl.Rows[i].ToolTip))
                {
                    _totalKgMesPS[_columna] += (decimal)_cajas *
                    (decimal)_especificaciones.Where(esp => esp.IdProducto.ToString() == pTbl.Rows[i].Cells[15 - pTbl.Rows[i].Cells.Count == 0 ? 0 : 1].ToolTip).Select(esp => esp.KgCaja.Value).First();
                }
                else
                {
                    _totalKgMesJ600[_columna] += (decimal)_cajas *
                    (decimal)_especificaciones.Where(esp => esp.IdProducto.ToString() == pTbl.Rows[i].Cells[15 - pTbl.Rows[i].Cells.Count == 0 ? 0 : 1].ToolTip).Select(esp => esp.KgCaja.Value).First();
                }
            }
            _totalKgAcumuladoPS += _totalKgMesPS[_columna];
            _totalKgAcumuladoJ600 += _totalKgMesJ600[_columna];
            
            pTbl.Rows[pTbl.Rows.Count - 4].Cells[_columna].Text = _totalKgMesPS[_columna] > 0 ? string.Format("{0:n2}", _totalKgMesPS[_columna]) : "";
            pTbl.Rows[pTbl.Rows.Count - 3].Cells[_columna].Text = _totalKgAcumuladoPS > 0 ? string.Format("{0:n2}", _totalKgAcumuladoPS) : "";
            pTbl.Rows[pTbl.Rows.Count - 2].Cells[_columna].Text = _totalKgMesJ600[_columna] > 0 ? string.Format("{0:n2}", _totalKgMesJ600[_columna]) : "";
            pTbl.Rows[pTbl.Rows.Count - 1].Cells[_columna].Text = _totalKgAcumuladoJ600 > 0 ? string.Format("{0:n2}", _totalKgAcumuladoJ600) : "";
        }
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        int _indiceDeColumna = int.Parse(btnAceptar.CommandArgument.Split('-').ElementAt(1));
        int _indiceDeFila = int.Parse(btnAceptar.CommandArgument.Split('-').ElementAt(0));;

        LinkButton btnSender = (LinkButton)((Table)tcPrograma.Controls[1]).Rows[_indiceDeFila].Cells[_indiceDeColumna].Controls[0];
        btnSender.Text = txtTotalMes.Text != "" ? txtTotalMes.Text : "&nbsp;&nbsp;&nbsp;";
        TotalizarLinea(((Table)tcPrograma.Controls[1]).Rows[_indiceDeFila]);
        TotalizarColumna(_indiceDeColumna, (Table)tcPrograma.Controls[1], ((Table)tcPrograma.Controls[1]).Rows[_indiceDeFila].Cells.Count);
        TotalizarVasosHeladeriaTapas((Table)tcPrograma.Controls[1]);
        TotalizarBultosPitillo((Table)tcPrograma.Controls[1]);
        TotalizarPrograma((Table)tcPrograma.Controls[1]);

        btnGuardarPrograma.Enabled = true;
    }

    private LinkButton BuscarControlQueSolicitoElCalculo(Control pControlPadre, string _idControl)
    {
        foreach (Control _ctrl in pControlPadre.Controls)
        {
            if (_ctrl.Controls.Count > 0)
                return BuscarControlQueSolicitoElCalculo(_ctrl, _idControl);
            else
            {
                LinkButton btnSender = (LinkButton)tcPrograma.FindControl(btn.CommandArgument);
                if (btnSender != null)
                    return btnSender;
            }
        }
        return null;
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        int _indiceDeColumna = int.Parse(btnAceptar.CommandArgument.Split('-').ElementAt(1));
        int _indiceDeFila = int.Parse(btnAceptar.CommandArgument.Split('-').ElementAt(0)); ;

        LinkButton btnSender = (LinkButton)((Table)tcPrograma.Controls[1]).Rows[_indiceDeFila].Cells[_indiceDeColumna].Controls[0];
        btnSender.Text = "&nbsp;&nbsp;&nbsp;";
    }

    protected void btnGuardarPrograma_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProgramaPS.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            MetodosProgramaProduccionAnual.BorrarPorAnoPlanta(int.Parse(txtAno.Text), 1, conZupla);

            for (int _linea = 1; _linea < ((Table)tcPrograma.Controls[1]).Rows.Count - 7; _linea++)
            {
                TableRow tr = ((Table)tcPrograma.Controls[1]).Rows[_linea];
                for (int _columna = 1; _columna < tr.Cells.Count - 2; _columna++)
                {
                    if (tr.Cells.Count == 16 && _columna == 1)
                        continue;

                    int _cajasMes = 0;
                    int.TryParse(((LinkButton)tr.Cells[_columna].Controls[0]).Text, out _cajasMes);
                    if (_cajasMes > 0)
                    {
                        proProgramaProduccionAnual _programa = new proProgramaProduccionAnual
                        {
                            Ano = int.Parse(txtAno.Text),
                            Mes = tr.Cells.Count == 16 ? _columna - 1 : _columna,
                            IdPlanta = 1,
                            IdProducto = int.Parse(tr.Cells.Count == 16 ? tr.Cells[1].ToolTip : tr.Cells[0].ToolTip),
                            Cajas = _cajasMes,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };
                        MetodosProgramaProduccionAnual.Insertar(_programa, conZupla);
                    }
                }
            }

            lblInfo.Text = "Registro ingresado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
}