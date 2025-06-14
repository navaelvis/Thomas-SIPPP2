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

public partial class Operaciones_Polipropileno_Consultas_ProduccionAnualPorProductoPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen mensual de producción de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPP.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            //drpMes.SelectedIndex = hoy.Month - 1;
        }

        CrearPlantilla();
        CargarProduccion();
    }

    private void CargarProduccion()
    {
        //// busca la producción del mes /////
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(int.Parse(txtAno.Text), 1, 1), new DateTime(int.Parse(txtAno.Text), 12, 31), 4, conZupla);
        List<proProduccionFunparm> _produccionFunparm = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(int.Parse(txtAno.Text), 1, 1), new DateTime(int.Parse(txtAno.Text), 12, 31), 1, conZupla);
        List<proProgramaProduccionAnual> _programaAnual = MetodosProgramaProduccionAnual.BuscarPorAnoPlanta(new DateTime(int.Parse(txtAno.Text), 1, 1).Year, 4, conZupla);

        decimal _totalFabricadoPP = 0;
        decimal _totalFabricadoJ600 = 0;

        string _categoria = "";
        for (int i = 2; i < tblProductos.Rows.Count; i++)
        {
            bool _enLineaDeCategoria = tblProductos.Rows[i].Cells[0].ToolTip != "" ? false : true;

            if (_programaAnual.Any(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip))
                tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 2 : 1].Text =
                    string.Format("{0:n0}", _programaAnual.Where(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip)
                                                          .Sum(pro => pro.Cajas));
            else
                tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 2 : 1].Text = "";

            for (int j = _enLineaDeCategoria ? 3 : 2; j < tblProductos.Rows[i].Cells.Count - 2; j++)
            {
                if (_produccion.Any(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j: j + 1].ToolTip) ||
                    _produccionFunparm.Any(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j : j + 1].ToolTip))
                {
                    int _cajas = 0;
                    _cajas = _produccion.Any(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j: j + 1].ToolTip) ?
                        _produccion.Where(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j : j + 1].ToolTip).Sum(pro => pro.CajasBulto) :
                        0;
                    _cajas += _produccionFunparm.Any(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j : j + 1].ToolTip) ?
                        _produccionFunparm.Where(pro => pro.IdProducto.ToString() == tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 1 : 0].ToolTip &&
                        pro.Fecha.Month.ToString() == tblProductos.Rows[1].Cells[_enLineaDeCategoria ? j : j + 1].ToolTip).Sum(pro => pro.CajasProducidas) :
                        0;

                    tblProductos.Rows[i].Cells[j].Text = string.Format("{0:n0}", _cajas);

                    _categoria = _enLineaDeCategoria ? tblProductos.Rows[i].Cells[0].Text : _categoria;
                    _totalFabricadoPP += new string[] { "VASOS", "HELADERIA", "TAPAS" }.Contains(_categoria) ? _cajas : 0;
                    _totalFabricadoJ600 += new string[] { "PITILLOS" }.Contains(_categoria) ? _cajas : 0;
                }
                else
                {
                    tblProductos.Rows[i].Cells[j].Text = "";
                }
            }
        }

        lblAnoActual.Text = "Año " + txtAno.Text;

        TotalizarTabla();
    }

    private void TotalizarTabla()
    {
        decimal[] _sumaColumna = new decimal[12];
        decimal _sumaVasosHeladeria = 0;
        decimal _sumaBultosPitillo = 0;
        decimal _totalProducidas = 0;

        string _categoria = "";
        for (int i = 2; i < tblProductos.Rows.Count; i++)
        {
            decimal _sumaLinea = 0;
            bool _enLineaDeCategoria = tblProductos.Rows[i].Cells[0].ToolTip != "" ? false : true;
            _categoria = _enLineaDeCategoria ? tblProductos.Rows[i].Cells[0].Text : _categoria;

            for (int j = _enLineaDeCategoria ? 3 : 2; j < tblProductos.Rows[i].Cells.Count - 2; j++)
            {
                decimal _cajas = 0;
                decimal.TryParse(tblProductos.Rows[i].Cells[j].Text.Replace(".", ""), out _cajas);
                _sumaLinea += _cajas;
                _sumaColumna[_enLineaDeCategoria ? j - 3 : j - 2] += _cajas;
            }
            tblProductos.Rows[i].Cells[_enLineaDeCategoria ? 15 : 14].Text = _sumaLinea > 0 ? string.Format("{0:n0}", _sumaLinea) : "";

            switch (_categoria)
            {
                case "VASOS":
                case "HELADERIA":
                case "TAPAS":
                    _sumaVasosHeladeria += _sumaLinea;
                    break;
                default:
                    _sumaBultosPitillo += _sumaLinea;
                    break;
            }

            _totalProducidas += _sumaLinea;
        }

        //// calcula la participación por producto
        for (int i = 2; i < tblProductos.Rows.Count; i++)
        {
            decimal _totalProducto = 0;
            decimal.TryParse(tblProductos.Rows[i].Cells[tblProductos.Rows[i].Cells.Count - 2].Text.Replace(".", ""), out _totalProducto);
            tblProductos.Rows[i].Cells[tblProductos.Rows[i].Cells.Count - 1].Text = _totalProducto > 0 ? string.Format("{0:p}", _totalProducto / _totalProducidas) : "";
        }
    }

    private void CrearPlantilla()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);

        bool _sombreadoCategoria = false;

        foreach (proCategoria _categoria in _categorias)
        {
            List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
            List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
            var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

            TableCell tcCategoria = new TableCell { Text = _categoria.CodigoCategoria, VerticalAlign = VerticalAlign.Middle, HorizontalAlign = HorizontalAlign.Center, RowSpan = _productosEnCategoria.Count, BorderWidth = new Unit(1), BorderColor = Color.Black };

            foreach (proProducto _producto in _productosEnCategoria)
            {
                //// tblProductos
                TableRow trProducto = new TableRow { BackColor = _sombreadoCategoria ? Color.FromName("#e4edf6") : Color.FromName("#c8daee"), ToolTip = _categoria.CodigoCategoria };
                trProducto.Font.Size = new FontUnit(9);

                //// tcProducto
                TableCell tcReferencia = new TableCell { Text = _producto.CodigoProducto, Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, ToolTip = _producto.Id.ToString() };
                if (_productosEnCategoria.IndexOf(_producto) == 0)
                    trProducto.Cells.Add(tcCategoria);
                trProducto.Cells.Add(tcReferencia);
                TableCell tcProduccionAnualEstimada = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black };
                trProducto.Cells.Add(tcProduccionAnualEstimada);
                TableCell tcEnero = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcEnero);
                TableCell tcFebrero = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcFebrero);
                TableCell tcMarzo = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcMarzo);
                TableCell tcAbril = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcAbril);
                TableCell tcMayo = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcMayo);
                TableCell tcJunio = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcJunio);
                TableCell tcJulio = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcJulio);
                TableCell tcAgosto = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcAgosto);
                TableCell tcSeptiembre = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcSeptiembre);
                TableCell tcOctubre = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcOctubre);
                TableCell tcNoviembre = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcNoviembre);
                TableCell tcDiciembre = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                trProducto.Cells.Add(tcDiciembre);
                TableCell tcResumen = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                tcResumen.Style.Add("text-align", "right");
                trProducto.Cells.Add(tcResumen);
                TableCell tcParticipacion = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                tcParticipacion.Style.Add("text-align", "right");
                trProducto.Cells.Add(tcParticipacion);
                //TableCell tcCajasFabricadas = new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), BorderColor = Color.Black, HorizontalAlign = HorizontalAlign.Center };
                //trProducto.Cells.Add(tcCajasFabricadas);

                if (_maquinasProducto.Any(maq => maq.IdProducto == _producto.Id))
                    tblProductos.Rows.Add(trProducto);
            }
            _sombreadoCategoria = !_sombreadoCategoria;

            TableRow trTotalPP = new TableRow { };
            trTotalPP.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = "Total ", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });
            TableRow trTotalJ600 = new TableRow { BackColor = Color.FromArgb(147, 205, 221) };
            trTotalJ600.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = "", Wrap = false, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });
        }
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    
    protected void btnGuardarProgramaMensual_Click(object sender, EventArgs e)
    {

    }
    
    protected void lstMaquinas_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}