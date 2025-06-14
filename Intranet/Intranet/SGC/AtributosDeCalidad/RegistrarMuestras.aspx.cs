using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.SGC;
using Dominio.General;
using Dominio.Produccion;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_AtributosDeCalidad_RegistrarMuestras : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Atributos de la calidad del producto" });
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

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();

            foreach (proPlanta _planta in MetodosPlanta.ObtenerTodos(conZupla))
                drpPlanta.Items.Add(new ListItem(_planta.Nombre, _planta.Id.ToString()));
            drpPlanta.Items.Insert(0, "Seleccione...");

            foreach (proTurno _turno in MetodosTurno.ObtenerTodos(conZupla))
                drpTurno.Items.Add(new ListItem(_turno.CodigoTurno, _turno.Id.ToString()));
            drpTurno.Items.Insert(0, "Seleccione...");

            drpPlanta.BackColor = Color.Orange;
            drpProducto.BackColor = Color.Orange;
            drpTurno.BackColor = Color.Orange;
        }
        else
        {
            if (drpPlanta.SelectedIndex > 0)
                drpPlanta.BackColor = Color.White;
            if (drpProducto.SelectedIndex > 0)
                drpProducto.BackColor = Color.White;
            if (drpTurno.SelectedIndex > 0)
                drpTurno.BackColor = Color.White;
        }
    }

    protected void btnBuscarMuestras_Click(object sender, EventArgs e)
    {
        DateTime _fecha;
        //// valida los parametros
        if (DateTime.TryParse(txtFecha.Text, out _fecha) &&
            drpPlanta.SelectedIndex > 0 &&
            drpProducto.SelectedIndex > 0 &&
            drpTurno.SelectedIndex > 0)
        {
            lblInfo.Text = "";

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("NumeroDeMuestra"),
                new DataColumn("VasosEnEstuche"),
                new DataColumn("Peso1"),
                new DataColumn("Peso2"),
                new DataColumn("Peso3"),
                new DataColumn("Peso4"),
                new DataColumn("PesoEstuche"),
                new DataColumn("Filtracion"),
                new DataColumn("DeformacionDeFondoBorde"),
                new DataColumn("Bloqueo"),
                new DataColumn("ContaminacionApreciable"),
                new DataColumn("EspesorDeParedFondo"),
                new DataColumn("ManchasDeMaterialQuemado"),
                new DataColumn("DefectosSuperficiales"),
                new DataColumn("VetasDeColor"),
                new DataColumn("PuntosNegros"),
                new DataColumn("id")
            });
            try
            {
                foreach (sgcAtributosDeCalidad _muestra in MetodosAtributosDeCalidad.BuscarPorFechaPlantaProductoTurno(_fecha,
                    int.Parse(drpPlanta.SelectedValue),
                    int.Parse(drpProducto.SelectedValue),
                    int.Parse(drpTurno.SelectedValue), conZupla))
                {
                    dt.Rows.Add(
                        _muestra.NumeroDeMuestra,
                        _muestra.VasosEnEstuche,
                        _muestra.Peso1, _muestra.Peso2, _muestra.Peso3, _muestra.Peso4,
                        _muestra.PesoEstuche,
                        _muestra.Filtracion,
                        _muestra.DeformacionDeFondoBorde,
                        _muestra.Bloqueo,
                        _muestra.ContaminacionApreciable,
                        _muestra.EspesorDeParedFondo,
                        _muestra.ManchasDeMaterialQuemado,
                        _muestra.DefectosSuperficiales,
                        _muestra.VetasDeColor,
                        _muestra.PuntosNegros,
                        _muestra.Id
                        );
                }
                dt.Rows.Add();
                grvMuestras.DataSource = dt;
                grvMuestras.DataBind();
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = Color.Red;
            }
        }
        else
        {
            lblInfo.Text = "Verifique los parametros de busqueda.";
            lblInfo.ForeColor = Color.Red;
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcAtributosDeCalidad.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha) ||
            drpPlanta.SelectedIndex == 0 ||
            drpProducto.SelectedIndex == 0 ||
            drpTurno.SelectedIndex == 0)
        {
            try
            {
                for (int _linea = 0; _linea < grvMuestras.Rows.Count; _linea++)
                {
                    if (((LinkButton)grvMuestras.Rows[_linea].Cells[0].Controls[1]).Text == "")
                    {
                        if (((TextBox)grvMuestras.Rows[_linea].Cells[2].Controls[1]).Text == "" &&
                            ((TextBox)grvMuestras.Rows[_linea].Cells[3].Controls[1]).Text == "" &&
                            ((TextBox)grvMuestras.Rows[_linea].Cells[4].Controls[1]).Text == "" &&
                            ((TextBox)grvMuestras.Rows[_linea].Cells[5].Controls[1]).Text == "")
                            continue;

                        sgcAtributosDeCalidad _atributos = new sgcAtributosDeCalidad
                        {
                            Fecha = _fecha,
                            IdPlanta = int.Parse(drpPlanta.SelectedValue),
                            IdProducto = int.Parse(drpProducto.SelectedValue),
                            IdTurno = int.Parse(drpTurno.SelectedValue),
                            NumeroDeMuestra = _linea + 1,
                            VasosSegunEstuche = lblVasosEnEstucheValor.Text != "" ? int.Parse(lblVasosEnEstucheValor.Text) : 0,
                            VasosEnEstuche = ((TextBox)grvMuestras.Rows[_linea].Cells[1].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[1].Controls[1]).Text) : 0,
                            Peso1 = ((TextBox)grvMuestras.Rows[_linea].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[2].Controls[1]).Text) : (decimal?)null,
                            Peso2 = ((TextBox)grvMuestras.Rows[_linea].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[3].Controls[1]).Text) : (decimal?)null,
                            Peso3 = ((TextBox)grvMuestras.Rows[_linea].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[4].Controls[1]).Text) : (decimal?)null,
                            Peso4 = ((TextBox)grvMuestras.Rows[_linea].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[5].Controls[1]).Text) : (decimal?)null,
                            PesoEstuche = ((TextBox)grvMuestras.Rows[_linea].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[6].Controls[1]).Text) : (decimal?)null,
                            Filtracion = ((TextBox)grvMuestras.Rows[_linea].Cells[7].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[7].Controls[1]).Text) : (int?)null,
                            DeformacionDeFondoBorde = ((TextBox)grvMuestras.Rows[_linea].Cells[8].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[8].Controls[1]).Text) : (int?)null,
                            Bloqueo = ((TextBox)grvMuestras.Rows[_linea].Cells[9].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[9].Controls[1]).Text) : (int?)null,
                            ContaminacionApreciable = ((TextBox)grvMuestras.Rows[_linea].Cells[10].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[10].Controls[1]).Text) : (int?)null,
                            EspesorDeParedFondo = ((TextBox)grvMuestras.Rows[_linea].Cells[11].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[11].Controls[1]).Text) : (int?)null,
                            ManchasDeMaterialQuemado = ((TextBox)grvMuestras.Rows[_linea].Cells[12].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[12].Controls[1]).Text) : (int?)null,
                            DefectosSuperficiales = ((TextBox)grvMuestras.Rows[_linea].Cells[13].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[13].Controls[1]).Text) : (int?)null,
                            VetasDeColor = ((TextBox)grvMuestras.Rows[_linea].Cells[14].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[14].Controls[1]).Text) : (int?)null,
                            PuntosNegros = ((TextBox)grvMuestras.Rows[_linea].Cells[15].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[15].Controls[1]).Text) : (int?)null,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };


                        if (MetodosAtributosDeCalidad.Insertar(_atributos, conZupla))
                        {
                            lblInfo.Text = "Registro insertado con éxito.";
                            lblInfo.ForeColor = Color.Green;

                            

                        }
                    }
                    else
                    {
                        sgcAtributosDeCalidad _atributos = MetodosAtributosDeCalidad.Buscar(int.Parse(((LinkButton)grvMuestras.Rows[_linea].Cells[0].Controls[1]).ToolTip), conZupla);

                        if (_atributos != null)
                        {
                            _atributos.Fecha = _fecha;
                            _atributos.IdPlanta = int.Parse(drpPlanta.SelectedValue);
                            _atributos.IdProducto = int.Parse(drpProducto.SelectedValue);
                            _atributos.IdTurno = int.Parse(drpTurno.SelectedValue);
                            _atributos.NumeroDeMuestra = _linea + 1;
                            _atributos.VasosSegunEstuche = lblVasosEnEstucheValor.Text != "" ? int.Parse(lblVasosEnEstucheValor.Text) : 0;
                            _atributos.VasosEnEstuche = ((TextBox)grvMuestras.Rows[_linea].Cells[1].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[1].Controls[1]).Text) : 0;
                            _atributos.Peso1 = ((TextBox)grvMuestras.Rows[_linea].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[2].Controls[1]).Text) : (decimal?)null;
                            _atributos.Peso2 = ((TextBox)grvMuestras.Rows[_linea].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[3].Controls[1]).Text) : (decimal?)null;
                            _atributos.Peso3 = ((TextBox)grvMuestras.Rows[_linea].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[4].Controls[1]).Text) : (decimal?)null;
                            _atributos.Peso4 = ((TextBox)grvMuestras.Rows[_linea].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[5].Controls[1]).Text) : (decimal?)null;
                            _atributos.PesoEstuche = ((TextBox)grvMuestras.Rows[_linea].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[6].Controls[1]).Text) : (decimal?)null;
                            _atributos.Filtracion = ((TextBox)grvMuestras.Rows[_linea].Cells[7].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[7].Controls[1]).Text) : (int?)null;
                            _atributos.DeformacionDeFondoBorde = ((TextBox)grvMuestras.Rows[_linea].Cells[8].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[8].Controls[1]).Text) : (int?)null;
                            _atributos.Bloqueo = ((TextBox)grvMuestras.Rows[_linea].Cells[9].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[9].Controls[1]).Text) : (int?)null;
                            _atributos.ContaminacionApreciable = ((TextBox)grvMuestras.Rows[_linea].Cells[10].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[10].Controls[1]).Text) : (int?)null;
                            _atributos.EspesorDeParedFondo = ((TextBox)grvMuestras.Rows[_linea].Cells[11].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[11].Controls[1]).Text) : (int?)null;
                            _atributos.ManchasDeMaterialQuemado = ((TextBox)grvMuestras.Rows[_linea].Cells[12].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[12].Controls[1]).Text) : (int?)null;
                            _atributos.DefectosSuperficiales = ((TextBox)grvMuestras.Rows[_linea].Cells[13].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[13].Controls[1]).Text) : (int?)null;
                            _atributos.VetasDeColor = ((TextBox)grvMuestras.Rows[_linea].Cells[14].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[14].Controls[1]).Text) : (int?)null;
                            _atributos.PuntosNegros = ((TextBox)grvMuestras.Rows[_linea].Cells[15].Controls[1]).Text != "" ? int.Parse(((TextBox)grvMuestras.Rows[_linea].Cells[15].Controls[1]).Text) : (int?)null;
                            _atributos.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

                            if (MetodosAtributosDeCalidad.Actualizar(_atributos, conZupla))
                            {
                                lblInfo.Text = "Registro actualizado con éxito.";
                                lblInfo.ForeColor = Color.Green;
                            }
                        }
                    }
                }

                btnBuscarMuestras_Click(sender, e);
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = Color.Red;
            }
        }
    }

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProducto.SelectedIndex > 0)
        {
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(int.Parse(drpProducto.SelectedValue), conZupla)
                .OrderByDescending(esp => esp.FechaVigencia).FirstOrDefault();
            lblVasosEnEstucheValor.Text = _especificacion.ProductoEstuche.ToString();
        }
        else
        {
            drpProducto.BackColor = Color.Orange;
            lblVasosEnEstucheValor.Text = "";
        }
    }

    protected void drpPlanta_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPlanta.SelectedIndex <= 0)
            return;

        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value.ToString() == drpPlanta.SelectedValue).ToList();
        List<int> _idsDeProductosEnPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinas.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).ToList();

        drpProducto.Items.Clear();

        foreach (proProducto _producto in MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsDeProductosEnPlanta.Contains(pro.Id)))
            drpProducto.Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
        drpProducto.Items.Insert(0, "Seleccione...");

        
    }

    protected void btnNumeroDeMuestra_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcAtributosDeCalidad.Substring(2, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        MetodosAtributosDeCalidad.Borrar(int.Parse(((LinkButton)sender).ToolTip), conZupla);

        btnBuscarMuestras_Click(sender, e);
    }
}