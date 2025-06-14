using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class Compras_Evaluaciones_EvaluarOrdenCompra : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluar Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRecepcion.Substring(0, 1) == "1")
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

        }
    }

    protected void btnBuscarDetalle_Click(object sender, EventArgs e)
    {
        LimipiarControles();
        if (txtNumeroOrdenCompra.Text == "")
            return;

        string _numeroOrdenCompra = txtNumeroOrdenCompra.Text;

        comOrdenCompra _ordenCompra = MetodosOrdenCompra.BuscarAprobadaPorNumeroOrdenCompra(_numeroOrdenCompra, conZupla);

        if (_ordenCompra == null || _ordenCompra.Cancelada || _ordenCompra.Cerrada)
        {
            lblInfo.Text = "No se encontró alguna orden de compra aprobada con el número especificado.";
            lblInfo.ForeColor = Color.Orange;
            return;
        }

        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla).OrderBy(oc => oc.NumeroItem).ToList();
        pnlDetalle.ToolTip = _ordenCompra.Id.ToString();
        List<comRecepcion> _detallesRecibidos = MetodosRecepcion.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        DataTable dtDetalles = new DataTable();
        dtDetalles.Columns.AddRange(new DataColumn[]
        {
            new DataColumn { ColumnName = "numeroItem" },
            new DataColumn { ColumnName = "idTipoProveedor" },
            new DataColumn { ColumnName = "articulo" },
            new DataColumn { ColumnName = "cantidad" },
            new DataColumn { ColumnName = "cantidadRecibida" }
        });

        List<int> _idsTiposProveedorQueHayEnLosArticulosARecibir = new List<int>();
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        foreach (comOrdenCompraDetalle _detalle in _detalles)
        {
            dtDetalles.Rows.Add(
                _detalle.NumeroItem,
                _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.IdTipoProveedor.Value).SingleOrDefault(),
                _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.CodigoArticulo).Single(),
                _detalle.Cantidad,
                _detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad).ToString() : ""
                );
            _idsTiposProveedorQueHayEnLosArticulosARecibir.Add(_articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.IdTipoProveedor.Value).FirstOrDefault());
        }
        grvDetalleOrdenCompra.DataSource = dtDetalles;
        grvDetalleOrdenCompra.DataBind();

        List<comAspectoTipoProveedor> _aspectosTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);
        List<int> _idsAspectosAUtilizarEnLaEvaluacion = _aspectosTipoProveedor
            .Where(asp => _idsTiposProveedorQueHayEnLosArticulosARecibir.Contains(asp.IdTipoProveedor))
            .Select(asp => asp.IdAspecto)
            .ToList();

        foreach (DataControlField _columna in grvDetalleOrdenCompra.Columns)
        {
            if (_columna.AccessibleHeaderText != "")
            {
                if (!_idsAspectosAUtilizarEnLaEvaluacion.Contains(int.Parse(_columna.AccessibleHeaderText)))
                    _columna.Visible = false;
                else
                    _columna.Visible = true;
            }
        }

        foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
        {
            for (int _columnaParaEvaluacion = 4; _columnaParaEvaluacion < _linea.Cells.Count; _columnaParaEvaluacion++)
            {
                if (!((DropDownList)_linea.Cells[_columnaParaEvaluacion].Controls[1]).ToolTip.Split('-').Contains(((Label)_linea.Cells[3].Controls[1]).ToolTip))
                    ((DropDownList)_linea.Cells[_columnaParaEvaluacion].Controls[1]).Visible = false;
            }
        }

        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        if (_evaluaciones.Count > 0)
        {
            foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
            {
                for (int _columnaDeEvaluacion = 4; _columnaDeEvaluacion < _linea.Cells.Count; _columnaDeEvaluacion++)
                {
                    ((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).SelectedIndex =
                        _evaluaciones.Any(eva => eva.NumeroItem.ToString() == _linea.Cells[0].Text &&
                                                 eva.IdAspecto.ToString() == grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText) ?
                        (((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).Items.IndexOf(
                            ((DropDownList)_linea.Cells[_columnaDeEvaluacion].Controls[1]).Items.FindByValue(_evaluaciones.Where(eva => eva.NumeroItem.ToString() == _linea.Cells[0].Text &&
                                                                                                                                        eva.IdAspecto.ToString() == grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText)
                                                                                                                          .Select(eva => eva.Calificacion)
                                                                                                                          .Single().ToString()))) :
                        -1;
                }
            }
        }
    }

    private void CrearColumnasDeParaEvaluacion()
    {
        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla).Where(asp => asp.Id != 1).ToList();
        List<comAspectoTipoProveedor> _aspectosGrupoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla).Where(aspTip => aspTip.IdAspecto != 1).ToList();
        foreach (comAspecto _aspecto in _aspectos)
        {
            string _nombreDeColumna = _aspecto.CodigoAspecto;
            string _idsTiposProveedorQueAplican = "";
            foreach (comAspectoTipoProveedor _asp in _aspectosGrupoProveedor.Where(aspTip => aspTip.IdAspecto == _aspecto.Id))
            {
                _idsTiposProveedorQueAplican += _asp.IdTipoProveedor + "-";
            }
            _idsTiposProveedorQueAplican = _idsTiposProveedorQueAplican.Trim('-');
            TemplateField colAspecto = new TemplateField { };
            colAspecto.ItemTemplate = new ColumnaParaEvaluarArticuloRecibido(_nombreDeColumna.Replace(" ", ""), _idsTiposProveedorQueAplican);
            colAspecto.HeaderText = char.ToUpper(_nombreDeColumna[0]) + _nombreDeColumna.Substring(1);
            colAspecto.AccessibleHeaderText = _aspecto.Id.ToString();
            colAspecto.HeaderStyle.Width = new Unit(90);
            colAspecto.HeaderStyle.Font.Size = new FontUnit(8);
            colAspecto.HeaderStyle.BackColor = Color.FromArgb(217, 108, 0);
            //colAspecto.ItemStyle.BackColor = Color.FromName("#cccccc");

            grvDetalleOrdenCompra.Columns.Add(colAspecto);
        }
    }

    private void LimipiarControles()
    {
        chkMarcarComoCerrada.Checked = false;
        grvDetalleOrdenCompra.DataSource = null;
        grvDetalleOrdenCompra.DataBind();
        pnlDetalle.ToolTip = "";
        lblInfo.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComRecepcion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = Color.Red;
            return;
        }

        string _idOrdenCompra = pnlDetalle.ToolTip;
        DateTime _hoy = DateTime.Now;
        MetodosEvaluacion.BorrarPorIdOrdenCompra(int.Parse(_idOrdenCompra), conZupla);

        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<comAspectoTipoProveedor> _aspectoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);

        foreach (GridViewRow _articulo in grvDetalleOrdenCompra.Rows)
        {
            try
            {
                for (int _columnaDeEvaluacion = 4; _columnaDeEvaluacion < _articulo.Cells.Count; _columnaDeEvaluacion++)
                {
                    if (((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).Enabled &&
                        ((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).SelectedIndex > 0)
                    {
                        //invArticulo _art = _articulos.First(art => art.CodigoArticulo.ToString() == _articulo.Cells[1].Text);
                        //invArticulo _art = _articulos.First(art => art.CodigoArticulo.ToString() == ReplaceAcute(_articulo.Cells[1].Text));
                        invArticulo _art = _articulos.First(art => art.CodigoArticulo.ToString() == Utilidades.TraducirHTML(_articulo.Cells[1].Text));

                        comEvaluacion _evaluacion = new comEvaluacion
                        {
                            IdAspecto = int.Parse(grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText),
                            Calificacion = int.Parse(((DropDownList)_articulo.Cells[_columnaDeEvaluacion].Controls[1]).SelectedValue),
                            PesoEspecifico = _aspectoProveedor.First(asp => asp.IdAspecto == int.Parse(grvDetalleOrdenCompra.Columns[_columnaDeEvaluacion].AccessibleHeaderText) && asp.IdTipoProveedor == _art.IdTipoProveedor).PesoEspecifico,
                            IdOrdenCompra = int.Parse(_idOrdenCompra),
                            NumeroItem = int.Parse(_articulo.Cells[0].Text),
                            FechaCreacion = DateTime.Now,
                            AnoDeEvaluacion = DateTime.Now.Year,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };

                        MetodosEvaluacion.Insertar(_evaluacion, conZupla, false);
                    }
                }

                lblInfo.Text = "Registro ingresado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                
            }
        }

        if (chkMarcarComoCerrada.Checked)
        {
            MetodosOrdenCompra.Cerrar(_idOrdenCompra, "evaluada", User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        }
    }

    protected string ReplaceAcute(string pCadena)
    {
        return pCadena.Replace('á', 'a').Replace('é', 'e').Replace('í', 'i').Replace('ó', 'o').Replace('ú', 'u');
    }

    protected void drpHeader_SelectedIndexChanged(object sender, EventArgs e)
    {
        int _indiceSeleccionado = ((DropDownList)sender).SelectedIndex;
        int _columnaSeleccionada = ((GridViewRow)((DropDownList)sender).Parent.Parent).Cells.GetCellIndex(((DataControlFieldHeaderCell)((DropDownList)sender).Parent));

        foreach (GridViewRow _linea in grvDetalleOrdenCompra.Rows)
        {
            ((DropDownList)_linea.Cells[_columnaSeleccionada].Controls[1]).SelectedIndex = _indiceSeleccionado;
        }
    }
}

class ColumnaParaEvaluarArticuloRecibido : ITemplate
{
    private string _idsTiposProveedorQueAplican = "";

    public ColumnaParaEvaluarArticuloRecibido(string pNombreDeColumna)
    {

    }

    public ColumnaParaEvaluarArticuloRecibido(string pNombreDeColumna, string pIdsTiposProveedorQueAplican)
    {
        _idsTiposProveedorQueAplican = pIdsTiposProveedorQueAplican;
    }

    public void InstantiateIn(Control container)
    {
        DropDownList drpCalificacion = new DropDownList { Enabled = false, BorderStyle = BorderStyle.None };
        drpCalificacion.ToolTip = _idsTiposProveedorQueAplican != "" ? _idsTiposProveedorQueAplican.ToString() : "";
        drpCalificacion.Font.Size = new FontUnit(8);
        drpCalificacion.Items.AddRange(new ListItem[]
        {
            new ListItem(""),
            new ListItem("EXCELENTE", "5"),
            new ListItem("MUY BUENO", "4"),
            new ListItem("BUENO", "3"),
            new ListItem("REGULAR", "2"),
            new ListItem("DEFICIENTE", "1")
        });

        container.Controls.Add(drpCalificacion);
    }
}