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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Evaluaciones_EvaluarProveedorDeServicio : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<comProveedorTipoProveedor> _provedoresTipos;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluar proveedor de servicio" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComEvaluaciones.Substring(0, 1) == "1")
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

        _provedoresTipos = MetodosProveedorTipoProveedor.BuscarPorIdGrupoProveedor(2, conZupla);
        if (!IsPostBack)
        {
            drpProveedores.DataSource = MetodosProveedor.ObtenerActivos(conZupla)
                .Where(prov => _provedoresTipos.Any(pro => pro.IdProveedor == prov.Id))
                .OrderBy(prov => prov.NombreProveedor);
            drpProveedores.DataTextField = "NombreProveedor";
            drpProveedores.DataValueField = "id";
            drpProveedores.DataBind();
            drpProveedores.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComEvaluaciones.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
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
                        invArticulo _art = _articulos.First(art => art.Id.ToString() == _articulo.Cells[1].ToolTip);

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
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
            catch
            {

            }
        }
    }

    protected void drpProveedores_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarControles();
        if (drpProveedores.SelectedIndex <= 0)
            return;
        int _anoActual = DateTime.Today.Year;
        int _anoAnterior = _anoActual - 1;

        comOrdenCompra _ordenCompra = MetodosOrdenCompra.BuscarPorIdProveedor(int.Parse(drpProveedores.SelectedValue), conZupla);

        if (_ordenCompra == null || _ordenCompra.Fecha < new DateTime(_anoAnterior, 9, 1) || _ordenCompra.Fecha > new DateTime(_anoActual, 8, 31))
        {
            lblInfo.Text = "No se encontró alguna orden de compra aprobada para este proveedor";
            lblInfo.ForeColor = Color.Orange;
            return;
        }
        
        List<int> _articulosDeServicios = MetodosArticulo.BuscarPorTipoProveedor(new List<int> { 5, 6, 7, 8, 9, 10, 11, 12, 13 }, conZupla)
            .Select(art => art.Id).ToList();
        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla)
            .Where(det => _articulosDeServicios.Contains(det.IdArticulo))
            .OrderBy(oc => oc.NumeroItem).ToList();
        if (_detalles.Count == 0)
        {
            lblInfo.Text = "No se encontró alguna orden de compra aprobada para este proveedor";
            lblInfo.ForeColor = Color.Orange;
            return;
        }
        pnlDetalle.ToolTip = _ordenCompra.Id.ToString();
        //List<comRecepcion> _detallesRecibidos = MetodosRecepcion.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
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
                //_detallesRecibidos.Any(detRec => detRec.NumeroItem == _detalle.NumeroItem) ? _detallesRecibidos.Where(detRec => detRec.NumeroItem == _detalle.NumeroItem).Sum(detRec => detRec.Cantidad).ToString() : ""
                null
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

    private void LimpiarControles()
    {
        grvDetalleOrdenCompra.DataSource = null;
        grvDetalleOrdenCompra.DataBind();
        lblInfo.Text = "";
    }
}