using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_CancelarOrdenDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cancelar Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComOrdenCompra.Substring(0, 1) == "1")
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
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAprobadasSinCancelar(conZupla).Where(oc => !oc.Cerrada))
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

    protected void btnFecha_Click(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((Control)sender).Parent).Parent;

        lblOrdenCompra.Text = tr.Cells[1].Text;
        lblOrdenCompra.ToolTip = ((LinkButton)sender).ToolTip;
        modConfirmarCancelar.Show();
    }

    protected void btnBuscarOrden_Click(object sender, EventArgs e)
    {
        DateTime _fecha;
        DateTime? _fechaConsulta;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))
            _fechaConsulta = _fecha;
        else
            _fechaConsulta = (DateTime?)null;

        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<comOrdenCompra> _ordenes = new List<comOrdenCompra>();
        if (!_fechaConsulta.HasValue && txtNumeroOrdenCompra.Text == "" && txtProveedor.Text == "")
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertas(conZupla).ToList();
        else
        {
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertas(conZupla).Where(oc => !oc.Cancelada).ToList();
            if (_fechaConsulta.HasValue)
                _ordenes = _ordenes.Where(oc => oc.Fecha == _fechaConsulta.Value).ToList();
            if (txtNumeroOrdenCompra.Text != "")
                _ordenes = _ordenes.Where(oc => oc.NumeroOrdenCompra.Contains(txtNumeroOrdenCompra.Text)).ToList();
            if(txtProveedor.Text != "")
                _ordenes = _ordenes.Where(oc => _proveedores.Where(pro => pro.NombreProveedor.Contains(txtProveedor.Text)).Select(pro => pro.Id).Contains(oc.IdProveedor)).ToList();

            //_ordenes = MetodosOrdenCompra.BuscarAprobadasSinCancelarPorFechaNumeroProveedor(_fechaConsulta, txtNumeroOrdenCompra.Text, txtProveedor.Text, conZupla)
            //    .Where(oc => !oc.Cerrada).ToList();
        }

        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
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

    protected void btnConfirmarCancelar_Click(object sender, EventArgs e)
    {
        MetodosOrdenCompra.Cancelar(lblOrdenCompra.ToolTip, txtMotivo.Text, User.Identity.Name.Split('\\').ElementAt(1),  conZupla);

        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAprobadasSinCancelar(conZupla))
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