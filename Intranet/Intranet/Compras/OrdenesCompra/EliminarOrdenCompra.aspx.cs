using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_EliminarOrdenCompra : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Eliminar Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComEliminarOrdenCompra.Substring(0, 1) == "1")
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
        if (!Page.IsPostBack)
        {
            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobar(conZupla))
            {
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single());
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
        }
    }

    protected void btnOrden_Click(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((Control)sender).Parent).Parent;

        lblOrdenCompra.Text = tr.Cells[1].Text;
        lblOrdenCompra.ToolTip = ((LinkButton)sender).ToolTip;
        modConfirmarEliminar.Show();
    }

    protected void btnBuscarOrden_Click(object sender, EventArgs e)
    {
        DateTime _fecha;
        DateTime? _fechaConsulta;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))
            _fechaConsulta = _fecha;
        else
            _fechaConsulta = (DateTime?)null;

        List<comOrdenCompra> _ordenes = new List<comOrdenCompra>();
        if (!_fechaConsulta.HasValue && txtNumeroOrdenCompra.Text == "" && txtProveedor.Text == "")
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobar(conZupla);
        else
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobarPorFechaNumeroProveedor(_fechaConsulta, txtNumeroOrdenCompra.Text, txtProveedor.Text, conZupla);


        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in _ordenes)
        {
            dtOrdenesAbiertas.Rows.Add(
                _orden.Id,
                _orden.Fecha.ToShortDateString(),
                _orden.NumeroOrdenCompra,
                _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single());
        }
        grvOrdenes.DataSource = dtOrdenesAbiertas;
        grvOrdenes.DataBind();
    }

    private void LimpiarFormulario()
    {

    }

    private void MarcarLineaComoSeleccionada(string pId)
    {

    }

    protected void btnConfirmarEliminar_Click(object sender, EventArgs e)
    {
        MetodosOrdenCompra.Eliminar(int.Parse(lblOrdenCompra.ToolTip), conZupla);

        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobar(conZupla))
        {
            dtOrdenesAbiertas.Rows.Add(
                _orden.Id,
                _orden.Fecha.ToShortDateString(),
                _orden.NumeroOrdenCompra,
                _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single());
        }
        grvOrdenes.DataSource = dtOrdenesAbiertas;
        grvOrdenes.DataBind();
    }
}