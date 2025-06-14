using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.SGC;
using Dominio.General;
using Dominio.Produccion;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_AtributosDeCalidad_ReporteDeRegistro : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de atributos de la calidad del producto" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAtributosDeCalidad.Substring(0, 1) == "1")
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
            drpMes.Items.Insert(0, "Seleccione...");
            drpMes.SelectedIndex = DateTime.Now.Month;

            for (int _ano = DateTime.Now.Year; _ano >= 2015; _ano--)
            {
                drpAno.Items.Add(new ListItem(_ano.ToString()));
            }
            
            //DateTime _hoy = DateTime.Today;
            //txtHasta.Text = _hoy.ToShortDateString();
            //txtDesde.Text = _hoy.AddDays(-1 * ((int)_hoy.DayOfWeek - 1)).ToShortDateString();

            drpProducto.DataSource = MetodosProducto.ObtenerTodos(conZupla).OrderBy(prov => prov.CodigoProducto);
            drpProducto.DataTextField = "codigoProducto";
            drpProducto.DataValueField = "id";
            drpProducto.DataBind();
            drpProducto.Items.Insert(0, "Todos...");

            drpPlanta.DataSource = MetodosPlanta.ObtenerTodos(conZupla);
            drpPlanta.DataTextField = "nombre";
            drpPlanta.DataValueField = "id";
            drpPlanta.DataBind();
            drpPlanta.Items.Insert(0, "Todas...");
        }
    }

    //protected void txtDesde_TextChanged(object sender, EventArgs e)
    //{
    //    if (txtHasta.Text != "")
    //        return;
    //    DateTime _fechaDesde;
    //    if (DateTime.TryParse(txtDesde.Text, out _fechaDesde))
    //    {
    //        txtDesde.Text = _fechaDesde.ToShortDateString();
    //        txtHasta.Text = _fechaDesde.AddDays(4).ToShortDateString();
    //    }
    //}

    //protected void txtHasta_TextChanged(object sender, EventArgs e)
    //{
    //    if (txtDesde.Text != "")
    //        return;
    //    DateTime _fechaHasta;
    //    if (DateTime.TryParse(txtHasta.Text, out _fechaHasta))
    //    {
    //        txtDesde.Text = _fechaHasta.AddDays(-4).ToShortDateString();
    //        txtHasta.Text = _fechaHasta.ToShortDateString();
    //    }
    //}

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<proMaquina> _maquinas = new List<proMaquina>();
        List<int> _idsDeProductosEnPlanta = new List<int>();
        List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);

        List<sgcAtributosDeCalidad> _registros = MetodosAtributosDeCalidad.BuscarPorMes(int.Parse(drpMes.SelectedValue), int.Parse(drpAno.Text), conZupla).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

        if (drpPlanta.SelectedIndex > 0)
        {
            _maquinas = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value.ToString() == drpPlanta.SelectedValue).ToList();
            _idsDeProductosEnPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinas.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).ToList();

            _productos = _productos.Where(pro => _idsDeProductosEnPlanta.Contains(pro.Id)).ToList();
        }

        if (drpProducto.SelectedIndex > 0)
            _productos = _productos.Where(pro => pro.Id.ToString() == drpProducto.SelectedValue).ToList();

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de registro de atributos de calidad" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 14px;\" >Mes: <b>" + (Mes)(100 + int.Parse(drpMes.SelectedValue)) + " de " + drpAno.Text + "</b></p>" });

        Table tblReporte = new Table { CellSpacing = 0 };

        foreach (proProducto _producto in _productos)
        {
            if (!_registros.Any(reg => reg.IdProducto == _producto.Id))
                continue;

            foreach (var _registrosPorFecha in _registros.Where(reg => reg.IdProducto == _producto.Id).GroupBy(reg => reg.Fecha))
            {
                TableRow trProducto = new TableRow { };
                trProducto.Style.Add("border-bottom-style", "double");
                trProducto.Style.Add("border-bottom-width", "3px");
                trProducto.Cells.Add(new TableCell { Text = "Producto: ", HorizontalAlign = HorizontalAlign.Left });
                trProducto.Cells.Add(new TableCell { Text = "<b>" + _producto.CodigoProducto + "</b>", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(150) });
                trProducto.Cells.Add(new TableCell { Text = "Fecha: ", HorizontalAlign = HorizontalAlign.Left });
                trProducto.Cells.Add(new TableCell { Text = "<b>" + _registrosPorFecha.Key.ToShortDateString() + "</b>", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(150) });
                trProducto.Cells.Add(new TableCell { Text = "Planta: ", HorizontalAlign = HorizontalAlign.Left });
                trProducto.Cells.Add(new TableCell { Text = "<b>" + _plantas.First(pla => pla.Id == _registrosPorFecha.First().IdPlanta).Nombre + "</b>", HorizontalAlign = HorizontalAlign.Left });
                tblReporte.Rows.Add(trProducto);

                TableRow _tr = new TableRow { };
                _tr.Style.Add("border-bottom-style", "double");
                _tr.Style.Add("border-bottom-width", "1px");
                _tr.Cells.Add(new TableCell { ColumnSpan = 15 });
                tblReporte.Rows.Add(_tr);

                Table _tblRegistro = new Table { CellSpacing = 0 };
                _tblRegistro.Font.Size = new FontUnit(11);
                _tr.Cells[0].Controls.Add(_tblRegistro);

                _tblRegistro.Rows.Add(new TableRow{});
                _tblRegistro.Rows[0].Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = "Vasos en estuche", HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray },
                    new TableCell { Text = "Peso 1", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Peso 2", HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray, Width = new Unit(70) },
                    new TableCell { Text = "Peso 3", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Peso 4", HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray, Width = new Unit(70) },
                    new TableCell { Text = "Peso estuche", HorizontalAlign = HorizontalAlign.Center }
                });

                foreach (var _regsitro in _registrosPorFecha)
                {
                    TableRow _trRegistro = new TableRow { };
                    _trRegistro.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = _regsitro.VasosEnEstuche.ToString(), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray },
                        new TableCell { Text = string.Format("{0:n2}", _regsitro.Peso1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                        new TableCell { Text = string.Format("{0:n2}", _regsitro.Peso2), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray, Width = new Unit(70) },
                        new TableCell { Text = string.Format("{0:n2}", _regsitro.Peso3), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                        new TableCell { Text = string.Format("{0:n2}", _regsitro.Peso4), HorizontalAlign = HorizontalAlign.Center, BackColor = Color.LightGray, Width = new Unit(70) },
                        new TableCell { Text = _regsitro.PesoEstuche.HasValue ? string.Format("{0:n2}", _regsitro.PesoEstuche.Value.ToString()) : "", HorizontalAlign = HorizontalAlign.Right }

                    });
                    _tblRegistro.Rows.Add(_trRegistro);


                }
            }

            
        }

        divReporte.Controls.Add(tblReporte);
    }
}