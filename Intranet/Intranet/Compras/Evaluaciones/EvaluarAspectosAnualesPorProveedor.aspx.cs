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

public partial class Compras_Evaluaciones_Evaluar_aspectos_anuales : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable dt = new DataTable { };
    List<comProveedorTipoProveedor> _proveedoresTipo;
    List<comGrupoProveedor> _grupos;
    List<comEvaluacion> _evaluaciones;
    List<comProveedor> _proveedores;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluar aspectos anuales a proveedores Críticos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComEvaluaciones.Substring(0, 1) == "1")
            {
                ((Label)Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)Master.FindControl("btnSesion")).Text = "Cerrar sesión";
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

        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idProveedor"),
            new DataColumn("proveedor"),
            new DataColumn("idTipoProveedor"),
            new DataColumn("tipoProveedor"),
            new DataColumn("documentacionLegal"),
            new DataColumn("servicioPostVenta")
        });
        _proveedoresTipo = MetodosProveedorTipoProveedor.ObtenerTodos(conZupla);
        _grupos = MetodosGrupoProveedor.ObtenerTodos(conZupla);

        _proveedores = MetodosProveedor.ObtenerActivos(conZupla)
                .Where(prov => prov.Critico)
                .OrderBy(prov => prov.NombreProveedor)
                .ToList();
        DateTime _hoy = DateTime.Today;
        lblDesde.Text = "septiembre " + (_hoy.Year - 1).ToString();
        lblHasta.Text = "agosto " + _hoy.Year.ToString();
        lblHasta.Text = _hoy.Year.ToString();
        _evaluaciones = MetodosEvaluacion.BuscarPorAno(_hoy.Year, conZupla);

        if (!IsPostBack)
        {
            CargarDatos(_hoy);

            foreach (GridViewRow _row in grvProveedores.Rows)
            {
                comProveedor _proveedor = MetodosProveedor.Buscar(int.Parse(((Label)_row.Cells[0].Controls[1]).Text), conZupla);
                comProveedorTipoProveedor _proveedorGrupo = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla).First();
                comTipoProveedor _tipoProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).First(tip => tip.IdGrupoProveedor.HasValue && tip.IdGrupoProveedor == _proveedorGrupo.IdGrupoProveedor);
                comAspectoTipoProveedor _aspectoTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla).First(asp => asp.IdAspecto == 1 && asp.IdTipoProveedor == _tipoProveedor.Id);
                if (_aspectoTipoProveedor == null)
                    continue;

                if (((DropDownList)_row.Cells[4].Controls[1]).SelectedIndex > 0)
                {
                    try
                    {
                        //// Documentación legal
                        if (((DropDownList)_row.Cells[4].Controls[1]).SelectedIndex > 0)
                        {
                            comEvaluacion _evaluacion = _evaluaciones.FirstOrDefault(eva => eva.IdProveedor.HasValue &&
                                                                                            eva.IdProveedor.Value == int.Parse(((Label)_row.Cells[0].Controls[1]).Text) &&
                                                                                            eva.IdGrupoProveedor.HasValue &&
                                                                                            eva.IdGrupoProveedor.Value == int.Parse(((Label)_row.Cells[2].Controls[1]).Text) &&
                                                                                            eva.IdAspecto == 1);
                            if (_evaluacion == null)
                            {
                                _evaluacion = new comEvaluacion
                                {
                                    IdProveedor = int.Parse(((Label)_row.Cells[0].Controls[1]).Text),
                                    IdGrupoProveedor = int.Parse(((Label)_row.Cells[2].Controls[1]).Text),
                                    IdAspecto = 1,
                                    IdOrdenCompra = null,
                                    NumeroItem = 0,
                                    Calificacion = int.Parse(((DropDownList)_row.Cells[4].Controls[1]).SelectedValue),
                                    PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico,
                                    AnoDeEvaluacion = DateTime.Now.Year,
                                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                                };
                                MetodosEvaluacion.Insertar(_evaluacion, conZupla, false);
                            }
                            else
                            {
                                _evaluacion.Calificacion = int.Parse(((DropDownList)_row.Cells[4].Controls[1]).SelectedValue);
                                _evaluacion.PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico;
                                _evaluacion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
                                MetodosEvaluacion.Actualizar(_evaluacion, conZupla, false);
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }
        }
    }

    protected void grvProveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((Label)e.Row.Cells[2].Controls[1]).Text == "1")
                    e.Row.Cells[5].Controls.Clear();

                if (((Label)e.Row.Cells[4].Controls[3]).Text != "0")
                {
                    ((DropDownList)e.Row.Cells[4].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[4].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[4].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[4].Controls[3]).Text));
                }
                if (e.Row.Cells[5].Controls.Count > 0 && ((Label)e.Row.Cells[5].Controls[3]).Text != "0")
                {
                    ((DropDownList)e.Row.Cells[5].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[5].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[5].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[5].Controls[3]).Text));
                }
            }
        }
        catch
        {
        }
    }

    protected void drpDocumentacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        // verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        GridViewRow _row = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        comProveedor _proveedor = MetodosProveedor.Buscar(int.Parse(((Label)_row.Cells[0].Controls[1]).Text), conZupla);
        comProveedorTipoProveedor _proveedorGrupo = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla).First();
        comTipoProveedor _tipoProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).First(tip => tip.IdGrupoProveedor.HasValue && tip.IdGrupoProveedor == _proveedorGrupo.IdGrupoProveedor);
        comAspectoTipoProveedor _aspectoTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla).First(asp => asp.IdAspecto == 1 && asp.IdTipoProveedor == _tipoProveedor.Id);

        if (((DropDownList)_row.Cells[4].Controls[1]).SelectedIndex > 0)
        {
            try
            {
                //// Documentación legal
                if (((DropDownList)_row.Cells[4].Controls[1]).SelectedIndex > 0)
                {
                    comEvaluacion _evaluacion = _evaluaciones.FirstOrDefault(eva => eva.IdProveedor.HasValue &&
                                                                                    eva.IdProveedor.Value == int.Parse(((Label)_row.Cells[0].Controls[1]).Text) &&
                                                                                    eva.IdGrupoProveedor.HasValue &&
                                                                                    eva.IdGrupoProveedor.Value == int.Parse(((Label)_row.Cells[2].Controls[1]).Text) &&
                                                                                    eva.IdAspecto == 1);
                    if (_evaluacion == null)
                    {
                        _evaluacion = new comEvaluacion
                        {
                            IdProveedor = int.Parse(((Label)_row.Cells[0].Controls[1]).Text),
                            IdGrupoProveedor = int.Parse(((Label)_row.Cells[2].Controls[1]).Text),
                            IdAspecto = 1,
                            IdOrdenCompra = null,
                            NumeroItem = 0,
                            Calificacion = int.Parse(((DropDownList)_row.Cells[4].Controls[1]).SelectedValue),
                            PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico,
                            AnoDeEvaluacion = DateTime.Now.Year,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };
                        MetodosEvaluacion.Insertar(_evaluacion, conZupla, false);
                    }
                    else
                    {
                        _evaluacion.Calificacion = int.Parse(((DropDownList)_row.Cells[4].Controls[1]).SelectedValue);
                        _evaluacion.PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico;
                        _evaluacion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
                        MetodosEvaluacion.Actualizar(_evaluacion, conZupla, false);
                    }
                }

                CargarDatos(DateTime.Today);
                /*foreach (comProveedor _proveedor in _proveedores)
                {
                    foreach (comProveedorTipoProveedor _proveedorTipo in _proveedoresTipo.Where(prov => prov.IdProveedor == _proveedor.Id))
                    {
                        dt.Rows.Add(
                            _proveedor.Id,
                            _proveedor.NombreProveedor,
                            _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id,
                            _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().CodigoGrupoProveedor,
                            _evaluaciones.Any(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                                _evaluaciones.Where(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                                0,
                            _evaluaciones.Any(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                                _evaluaciones.Where(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                                0
                           );
                    }
                }
                grvProveedores.DataSource = dt;
                grvProveedores.DataBind();*/

                ((Label)_row.Cells[6].Controls[1]).Text = "Registro actualizado con éxito.";
                ((Label)_row.Cells[6].Controls[1]).ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                ((Label)_row.Cells[6].Controls[1]).Text = ex.Message;
                ((Label)_row.Cells[6].Controls[1]).ForeColor = System.Drawing.Color.Red;
            }
        }

        grvProveedores.SelectedIndex = _row.RowIndex;
        grvProveedores.SelectedRow.Focus();
    }

    protected void drpServicioPostVenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        // verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        GridViewRow _row = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        comProveedor _proveedor = MetodosProveedor.Buscar(int.Parse(((Label)_row.Cells[0].Controls[1]).Text), conZupla);
        comProveedorTipoProveedor _proveedorGrupo = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla).First();
        comTipoProveedor _tipoProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).First(tip => tip.IdGrupoProveedor.HasValue && tip.IdGrupoProveedor == _proveedorGrupo.IdGrupoProveedor);
        comAspectoTipoProveedor _aspectoTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla).First(asp => asp.IdAspecto == 8 && asp.IdTipoProveedor == _tipoProveedor.Id);

        if (((DropDownList)_row.Cells[5].Controls[1]).SelectedIndex > 0)
        {
            try
            {
                //// Servicio post-venta
                if (_row.Cells[5].Controls.Count > 0 && ((DropDownList)_row.Cells[5].Controls[1]).SelectedIndex > 0)
                {
                    comEvaluacion _evaluacion = _evaluaciones.FirstOrDefault(eva => eva.IdProveedor.HasValue &&
                                                                                    eva.IdProveedor.Value == int.Parse(((Label)_row.Cells[0].Controls[1]).Text) &&
                                                                                    eva.IdGrupoProveedor.HasValue &&
                                                                                    eva.IdGrupoProveedor.Value == int.Parse(((Label)_row.Cells[2].Controls[1]).Text) &&
                                                                                    eva.IdAspecto == 8);
                    if (_evaluacion == null)
                    {
                        _evaluacion = new comEvaluacion
                        {
                            IdProveedor = int.Parse(((Label)_row.Cells[0].Controls[1]).Text),
                            IdGrupoProveedor = int.Parse(((Label)_row.Cells[2].Controls[1]).Text),
                            IdAspecto = 8,
                            IdOrdenCompra = null,
                            NumeroItem = 0,
                            Calificacion = int.Parse(((DropDownList)_row.Cells[5].Controls[1]).SelectedValue),
                            PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico,
                            AnoDeEvaluacion = DateTime.Now.Year,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };
                        MetodosEvaluacion.Insertar(_evaluacion, conZupla, false);
                    }
                    else
                    {
                        _evaluacion.Calificacion = int.Parse(((DropDownList)_row.Cells[5].Controls[1]).SelectedValue);
                        _evaluacion.PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico;
                        _evaluacion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
                        MetodosEvaluacion.Actualizar(_evaluacion, conZupla, false);
                    }
                }

                CargarDatos(DateTime.Today);
                /*foreach (comProveedor _proveedor in _proveedores)
                {
                    foreach (comProveedorTipoProveedor _proveedorTipo in _proveedoresTipo.Where(prov => prov.IdProveedor == _proveedor.Id))
                    {
                        dt.Rows.Add(
                            _proveedor.Id,
                            _proveedor.NombreProveedor,
                            _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id,
                            _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().CodigoGrupoProveedor,
                            _evaluaciones.Any(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                                _evaluaciones.Where(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                                0,
                            _evaluaciones.Any(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                                _evaluaciones.Where(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                                0
                           );
                    }
                }
                grvProveedores.DataSource = dt;
                grvProveedores.DataBind();*/


                ((Label)_row.Cells[6].Controls[1]).Text = "Registro actualizado con éxito.";
                ((Label)_row.Cells[6].Controls[1]).ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                ((Label)_row.Cells[6].Controls[1]).Text = ex.Message;
                ((Label)_row.Cells[6].Controls[1]).ForeColor = System.Drawing.Color.Red;
            }
        }

        grvProveedores.SelectedIndex = _row.RowIndex;
        grvProveedores.SelectedRow.Focus();
    }

    private void CargarDatos(DateTime pHoy)
    {
        foreach (comProveedor _proveedor in _proveedores)
        {
            foreach (comProveedorTipoProveedor _proveedorTipo in _proveedoresTipo.Where(prov => prov.IdProveedor == _proveedor.Id))
            {

                dt.Rows.Add(
                    _proveedor.Id,
                    _proveedor.NombreProveedor,
                    _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id,
                    _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().CodigoGrupoProveedor,
                    _evaluaciones.Any(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                        _evaluaciones.Where(eva => eva.IdAspecto == 1 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                        0,
                    _evaluaciones.Any(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor) ?
                        _evaluaciones.Where(eva => eva.IdAspecto == 8 && _proveedor.Id == eva.IdProveedor && _grupos.Where(gru => gru.Id == _proveedorTipo.IdGrupoProveedor).First().Id == eva.IdGrupoProveedor).First().Calificacion :
                        0
                   );
            }
        }
        grvProveedores.DataSource = dt;
        grvProveedores.DataBind();
    }
}