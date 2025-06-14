using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Registros_ProduccionDePS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtProduccion = new DataTable();
    private DataTable dtPesoPromedioT1 = new DataTable();
    private DataTable dtPesoPromedioT2 = new DataTable();
    private DataTable dtPesoPromedioT3 = new DataTable();
    private DataTable dtPesoPromedioFunparm = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPS.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\scoy" }.Contains(User.Identity.Name))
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

        dtProduccion.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("codigoMaquina"),
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("idProduccionT1"),
            new DataColumn("cajasT1"),
            new DataColumn("idProduccionT2"),
            new DataColumn("cajasT2"),
            new DataColumn("idProduccionT3"),
            new DataColumn("cajasT3"),
            new DataColumn("idProduccionFunparm"),
            new DataColumn("CajasFunparm")
        });

        dtPesoPromedioT1.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("codigoMaquina"),
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("peso1"),
            new DataColumn("peso2"),
            new DataColumn("peso3"),
            new DataColumn("peso4"),
            new DataColumn("peso5"),
            new DataColumn("peso6"),
            new DataColumn("peso7"),
            new DataColumn("peso8"),
            new DataColumn("peso9"),
            new DataColumn("peso10"),
            new DataColumn("idProduccion")
        });

        dtPesoPromedioT2.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("codigoMaquina"),
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("peso1"),
            new DataColumn("peso2"),
            new DataColumn("peso3"),
            new DataColumn("peso4"),
            new DataColumn("peso5"),
            new DataColumn("peso6"),
            new DataColumn("peso7"),
            new DataColumn("peso8"),
            new DataColumn("peso9"),
            new DataColumn("peso10"),
            new DataColumn("idProduccion")
        });

        dtPesoPromedioT3.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("codigoMaquina"),
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("peso1"),
            new DataColumn("peso2"),
            new DataColumn("peso3"),
            new DataColumn("peso4"),
            new DataColumn("peso5"),
            new DataColumn("peso6"),
            new DataColumn("peso7"),
            new DataColumn("peso8"),
            new DataColumn("peso9"),
            new DataColumn("peso10"),
            new DataColumn("idProduccion")
        });

        dtPesoPromedioFunparm.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("codigoMaquina"),
            new DataColumn("idProducto"),
            new DataColumn("codigoProducto"),
            new DataColumn("peso1"),
            new DataColumn("peso2"),
            new DataColumn("peso3"),
            new DataColumn("peso4"),
            new DataColumn("peso5"),
            new DataColumn("peso6"),
            new DataColumn("peso7"),
            new DataColumn("peso8"),
            new DataColumn("peso9"),
            new DataColumn("peso10"),
            new DataColumn("idProduccion")
        });

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.AddDays(-1).ToShortDateString();
            CargarProduccionDelDia();
        }

        lblInfo.Text = "";
    }

    protected void btnAgregarProduccion_Click(object sender, EventArgs e)
    {
        if (grvProduccionDePS.Rows.Count > 0)
            if (
            (((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
            ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0) ||
            (((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).Visible &&
            ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).SelectedIndex <= 0))
                return;

        foreach (GridViewRow _linea in grvProduccionDePS.Rows)
        {
            dtProduccion.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).SelectedValue,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).Text : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[2].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[4].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[5].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[5].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[5].Controls[1]).Text : null
                //((TextBox)_linea.Cells[6].Controls[1]).ToolTip,
                //((TextBox)_linea.Cells[6].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[6].Controls[1]).Text : null,
                //((TextBox)_linea.Cells[7].Controls[1]).ToolTip,
                //((TextBox)_linea.Cells[7].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[7].Controls[1]).Text : null,
                //((TextBox)_linea.Cells[8].Controls[1]).ToolTip,
                //((TextBox)_linea.Cells[8].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[8].Controls[1]).Text : null,
                //((TextBox)_linea.Cells[9].Controls[1]).ToolTip,
                //((TextBox)_linea.Cells[9].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[9].Controls[1]).Text : null,
                //((TextBox)_linea.Cells[10].Controls[1]).ToolTip,
                //((TextBox)_linea.Cells[10].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[10].Controls[1]).Text : null
                );
        }
        dtProduccion.Rows.Add(null, null);

        grvProduccionDePS.DataSource = dtProduccion;
        grvProduccionDePS.DataBind();

        TotalizarTabla();
    }

    protected void grvProduccionDePS_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        //List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla)
            .Select(maqPro => maqPro.IdProducto).Distinct().ToList();
        List<proProducto> _productosEnPlanta = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductosPlanta.Contains(pro.Id))
            .OrderBy(pro => pro.CodigoProducto).ToList();
        //_idsProductosPlanta.AddRange(new int[] { 78, 79, 80 });

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip == "")
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = true;
                ((Label)e.Row.Cells[1].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[1].Controls[3]).Visible = true;

                ((DropDownList)e.Row.Cells[0].Controls[3]).DataSource = _maquinasEnPlanta;
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataTextField = "nombre";
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataBind();
                ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, "Seleccione...");

                ((DropDownList)e.Row.Cells[1].Controls[3]).DataSource = _productosEnPlanta;
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataTextField = "codigoProducto";
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataBind();
                ((DropDownList)e.Row.Cells[1].Controls[3]).Items.Insert(0, "Seleccione...");
            }
            else
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
                ((Label)e.Row.Cells[1].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[1].Controls[3]).Visible = false;
            }
        }
    }

    protected void btnMaquina_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvProduccionDePS.Rows)
        {
            if (((LinkButton)sender).Text != ((LinkButton)_linea.Cells[0].Controls[1]).Text)
            {
                dtProduccion.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                    ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).SelectedValue,
                    ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).Text : ((DropDownList)grvProduccionDePS.Rows[grvProduccionDePS.Rows.Count - 1].Cells[1].Controls[3]).SelectedItem.Text,
                    ((TextBox)_linea.Cells[2].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[3].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[4].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[5].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[5].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[5].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[6].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[6].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[6].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[7].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[7].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[7].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[8].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[8].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[8].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[9].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[9].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[9].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[10].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[10].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[10].Controls[1]).Text : null
                    );
            }
        }

        grvProduccionDePS.DataSource = dtProduccion;
        grvProduccionDePS.DataBind();

        TotalizarTabla();
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        CargarProduccionDelDia();
    }

    protected void txtCajas_TextChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((TextBox)sender).Parent).Parent;
        int _indiceDeColumna = tr.Cells.GetCellIndex((TableCell)((TextBox)sender).Parent);
        int _indiceDeLinea = ((GridViewRow)((TextBox)sender).Parent.Parent).RowIndex;
        if (((TextBox)sender).Text != "")
            GuardarProduccion(
                ((Label)tr.Cells[_indiceDeColumna].Controls[3]).Text != "" ? int.Parse(((Label)tr.Cells[_indiceDeColumna].Controls[3]).Text) : 0, //((TextBox)sender).ToolTip != "" ? int.Parse(((TextBox)sender).ToolTip) : 0,
                1,
                DateTime.Parse(txtFecha.Text),
                ((LinkButton)tr.Cells[0].Controls[1]).Visible == true ? int.Parse(((LinkButton)tr.Cells[0].Controls[1]).ToolTip) : int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
                ((Label)tr.Cells[1].Controls[1]).Visible == true ? int.Parse(((Label)tr.Cells[1].Controls[1]).ToolTip) : int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue),
                _indiceDeColumna == 2 ? 1 : _indiceDeColumna,
                int.Parse(((TextBox)sender).Text),
                _indiceDeColumna == 5 ? true : false);

        CargarProduccionDelDia();

        TotalizarTabla();
        if (_indiceDeColumna >= 2 && _indiceDeColumna <= 4)
            grvProduccionDePS.Rows[_indiceDeLinea].Cells[_indiceDeColumna + 1].Controls[1].Focus();
        else if (_indiceDeColumna == 5)
            grvProduccionDePS.Rows[_indiceDeLinea].Cells[2].Controls[1].Focus();
    }

    private void GuardarProduccion(int pIdProduccion, int pIdPlanta, DateTime pFecha, int pIdMaquina, int pIdProducto, int pIdTurno, int pCajas, bool pFunparm)
    {
        if (!pFunparm)
        {
            proProduccion _produccion = pIdProduccion > 0 ?
                MetodosProduccion.Buscar(pIdProduccion, conZupla) :
                new proProduccion();

            _produccion.IdPlanta = pIdPlanta;
            _produccion.IdTurno = pIdTurno;
            _produccion.IdMaquina = pIdMaquina;
            _produccion.IdProducto = pIdProducto;
            _produccion.Fecha = pFecha;
            _produccion.RealPlan = true;
            _produccion.CajasBulto = pCajas;
            _produccion.CiclosMin = MetodosMaquinaProducto.BuscarPorIdProducto(pIdProducto, conZupla)
                .Where(maqP => maqP.IdMaquina == pIdMaquina && maqP.VelocidadTrabajo.HasValue)
                .Select(maqP => maqP.VelocidadTrabajo.Value).FirstOrDefault();
            _produccion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

            if (_produccion.Id == 0)
            {
                try
                {
                    if (MetodosProduccion.Insertar(_produccion, conZupla))
                    {
                        int _idProduccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, conZupla).Id;
                        if (_produccion.IdTurno == 1)
                        {
                        }
                        if (_produccion.IdTurno == 3)
                        {
                        }
                        if (_produccion.IdTurno == 4)
                        {
                        }
                    }
                    else
                    {
                        lblInfo.Text = "Falló el registro de la producción. Revise los datos y vuelva a intentar";
                        lblInfo.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                    lblInfo.ForeColor = Color.Red;
                }
            }
            else
            {
                try
                {
                    if (MetodosProduccion.Actualizar(_produccion, conZupla))
                    {
                        //MetodosPesoPromedio.BorrarPorProduccion(_produccion.Id, conZupla);
                        //MetodosPesoProm.BorrarPorProduccion(_produccion.Id, conZupla);
                        if (_produccion.IdTurno == 1)
                        {
                        }
                        if (_produccion.IdTurno == 3)
                        {
                        }
                        if (_produccion.IdTurno == 4)
                        {
                        }
                    }
                    else
                    {
                        lblInfo.Text = "Falló el registro de la producción. Revise los datos y vuelva a intentar";
                        lblInfo.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                    lblInfo.ForeColor = Color.Red;
                }
            }
        }
        else
        {
            proProduccionFunparm _produccionFunparm = pIdProduccion > 0 ?
                MetodosProduccionFunparm.Buscar(pIdProduccion, conZupla) :
                new proProduccionFunparm();

            _produccionFunparm.IdPlanta = pIdPlanta;
            _produccionFunparm.IdMaquina = pIdMaquina;
            _produccionFunparm.IdProducto = pIdProducto;
            _produccionFunparm.Fecha = pFecha;
            _produccionFunparm.CajasProducidas = pCajas;

            if (_produccionFunparm.Id == 0)
            {
                try
                {
                    if (MetodosProduccionFunparm.Insertar(_produccionFunparm, conZupla))
                    {
                    }
                    else
                    {
                        lblInfo.Text = "Falló el registro de la producción. Revise los datos y vuelva a intentar";
                        lblInfo.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                    lblInfo.ForeColor = Color.Red;
                }
            }
            else
            {
                try
                {
                    if (MetodosProduccionFunparm.Actualizar(_produccionFunparm, conZupla))
                    {
                    }
                    else
                    {
                        lblInfo.Text = "Falló el registro de la producción. Revise los datos y vuelva a intentar";
                        lblInfo.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblInfo.Text = "Comunique este error al Analista de sistemas. " + ex.Message;
                    lblInfo.ForeColor = Color.Red;
                }
            }
        }
    }

    private void TotalizarTabla()
    {
        long _totalTabla = 0;
        long[] _totalCajasColumna = new long[4];
        for (int _linea = 0; _linea < grvProduccionDePS.Rows.Count; _linea++)
        {

            long _totalLinea = 0;
            _totalLinea += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[2].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[2].Controls[1]).Text) : 0;
            _totalLinea += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[3].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[3].Controls[1]).Text) : 0;
            _totalLinea += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[4].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[4].Controls[1]).Text) : 0;
            _totalLinea += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[5].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[5].Controls[1]).Text) : 0;

            _totalCajasColumna[0] += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[2].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[2].Controls[1]).Text) : 0;
            _totalCajasColumna[1] += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[3].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[3].Controls[1]).Text) : 0;
            _totalCajasColumna[2] += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[4].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[4].Controls[1]).Text) : 0;
            _totalCajasColumna[3] += ((TextBox)grvProduccionDePS.Rows[_linea].Cells[5].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePS.Rows[_linea].Cells[5].Controls[1]).Text) : 0;

            grvProduccionDePS.Rows[_linea].Cells[6].Text = _totalLinea > 0 ? string.Format("{0:n0}", _totalLinea) : "";

            _totalTabla += _totalLinea;
        }

        grvProduccionDePS.FooterRow.Cells[2].Text = _totalCajasColumna[0] > 0 ? string.Format("{0:n0}", _totalCajasColumna[0]) : "";
        grvProduccionDePS.FooterRow.Cells[3].Text = _totalCajasColumna[1] > 0 ? string.Format("{0:n0}", _totalCajasColumna[1]) : "";
        grvProduccionDePS.FooterRow.Cells[4].Text = _totalCajasColumna[2] > 0 ? string.Format("{0:n0}", _totalCajasColumna[2]) : "";
        grvProduccionDePS.FooterRow.Cells[5].Text = _totalCajasColumna[3] > 0 ? string.Format("{0:n0}", _totalCajasColumna[3]) : "";

        grvProduccionDePS.FooterRow.Cells[6].Text = _totalTabla > 0 ? string.Format("{0:n0}", _totalTabla) : "";
    }

    private void CargarProduccionDelDia()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 1, conZupla);
        List<proProduccionFunparm> _produccionesFunparm = MetodosProduccionFunparm.BuscarPorFecha(DateTime.Parse(txtFecha.Text), conZupla).Where(pro => pro.IdPlanta == 1).ToList();
        var _produccionesPorMaquina = _producciones.GroupBy(pro => pro.IdMaquina);
        var _produccionesFunparmPorMaquina = _produccionesFunparm.GroupBy(pro => pro.IdMaquina);

        List<proPesoProm> _pesosPromedioT1 = MetodosPesoProm.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 1).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoProm _pesoPromedioT1 in _pesosPromedioT1)
        {
            dtPesoPromedioT1.Rows.Add(
                _producciones.Where(pro => pro.Id == _pesoPromedioT1.IdProduccion).First().IdMaquina,
                _maquinasEnPlanta.Where(maq => maq.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT1.IdProduccion).First().IdMaquina).First().Nombre,
                _producciones.Where(pro => pro.Id == _pesoPromedioT1.IdProduccion).First().IdProducto,
                _productos.Where(prod => prod.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT1.IdProduccion).First().IdProducto).First().CodigoProducto,
                _pesoPromedioT1.Pesaje1.HasValue ? _pesoPromedioT1.Pesaje1.Value.ToString() : null,
                _pesoPromedioT1.Pesaje2.HasValue ? _pesoPromedioT1.Pesaje2.Value.ToString() : null,
                _pesoPromedioT1.Pesaje3.HasValue ? _pesoPromedioT1.Pesaje3.Value.ToString() : null,
                _pesoPromedioT1.Pesaje4.HasValue ? _pesoPromedioT1.Pesaje4.Value.ToString() : null,
                _pesoPromedioT1.Pesaje5.HasValue ? _pesoPromedioT1.Pesaje5.Value.ToString() : null,
                _pesoPromedioT1.Pesaje6.HasValue ? _pesoPromedioT1.Pesaje6.Value.ToString() : null,
                _pesoPromedioT1.Pesaje7.HasValue ? _pesoPromedioT1.Pesaje7.Value.ToString() : null,
                _pesoPromedioT1.Pesaje8.HasValue ? _pesoPromedioT1.Pesaje8.Value.ToString() : null,
                _pesoPromedioT1.Pesaje9.HasValue ? _pesoPromedioT1.Pesaje9.Value.ToString() : null,
                _pesoPromedioT1.Pesaje10.HasValue ? _pesoPromedioT1.Pesaje10.Value.ToString() : null,
                _pesoPromedioT1.IdProduccion
                );
        }
        grvPesoPromTurno1.DataSource = dtPesoPromedioT1;
        grvPesoPromTurno1.DataBind();

        List<proPesoProm> _pesosPromedioT2 = MetodosPesoProm.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 3).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoProm _pesoPromedioT2 in _pesosPromedioT2)
        {
            dtPesoPromedioT2.Rows.Add(
                _producciones.Where(pro => pro.Id == _pesoPromedioT2.IdProduccion).First().IdMaquina,
                _maquinasEnPlanta.Where(maq => maq.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT2.IdProduccion).First().IdMaquina).First().Nombre,
                _producciones.Where(pro => pro.Id == _pesoPromedioT2.IdProduccion).First().IdProducto,
                _productos.Where(prod => prod.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT2.IdProduccion).First().IdProducto).First().CodigoProducto,
                _pesoPromedioT2.Pesaje1.HasValue ? _pesoPromedioT2.Pesaje1.Value.ToString() : null,
                _pesoPromedioT2.Pesaje2.HasValue ? _pesoPromedioT2.Pesaje2.Value.ToString() : null,
                _pesoPromedioT2.Pesaje3.HasValue ? _pesoPromedioT2.Pesaje3.Value.ToString() : null,
                _pesoPromedioT2.Pesaje4.HasValue ? _pesoPromedioT2.Pesaje4.Value.ToString() : null,
                _pesoPromedioT2.Pesaje5.HasValue ? _pesoPromedioT2.Pesaje5.Value.ToString() : null,
                _pesoPromedioT2.Pesaje6.HasValue ? _pesoPromedioT2.Pesaje6.Value.ToString() : null,
                _pesoPromedioT2.Pesaje7.HasValue ? _pesoPromedioT2.Pesaje7.Value.ToString() : null,
                _pesoPromedioT2.Pesaje8.HasValue ? _pesoPromedioT2.Pesaje8.Value.ToString() : null,
                _pesoPromedioT2.Pesaje9.HasValue ? _pesoPromedioT2.Pesaje9.Value.ToString() : null,
                _pesoPromedioT2.Pesaje10.HasValue ? _pesoPromedioT2.Pesaje10.Value.ToString() : null,
                _pesoPromedioT2.IdProduccion
                );
        }
        grvPesoPromTurno2.DataSource = dtPesoPromedioT2;
        grvPesoPromTurno2.DataBind();

        List<proPesoProm> _pesosPromedioT3 = MetodosPesoProm.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 4).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoProm _pesoPromedioT3 in _pesosPromedioT3)
        {
            dtPesoPromedioT3.Rows.Add(
                _producciones.Where(pro => pro.Id == _pesoPromedioT3.IdProduccion).First().IdMaquina,
                _maquinasEnPlanta.Where(maq => maq.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT3.IdProduccion).First().IdMaquina).First().Nombre,
                _producciones.Where(pro => pro.Id == _pesoPromedioT3.IdProduccion).First().IdProducto,
                _productos.Where(prod => prod.Id == _producciones.Where(pro => pro.Id == _pesoPromedioT3.IdProduccion).First().IdProducto).First().CodigoProducto,
                _pesoPromedioT3.Pesaje1.HasValue ? _pesoPromedioT3.Pesaje1.Value.ToString() : null,
                _pesoPromedioT3.Pesaje2.HasValue ? _pesoPromedioT3.Pesaje2.Value.ToString() : null,
                _pesoPromedioT3.Pesaje3.HasValue ? _pesoPromedioT3.Pesaje3.Value.ToString() : null,
                _pesoPromedioT3.Pesaje4.HasValue ? _pesoPromedioT3.Pesaje4.Value.ToString() : null,
                _pesoPromedioT3.Pesaje5.HasValue ? _pesoPromedioT3.Pesaje5.Value.ToString() : null,
                _pesoPromedioT3.Pesaje6.HasValue ? _pesoPromedioT3.Pesaje6.Value.ToString() : null,
                _pesoPromedioT3.Pesaje7.HasValue ? _pesoPromedioT3.Pesaje7.Value.ToString() : null,
                _pesoPromedioT3.Pesaje8.HasValue ? _pesoPromedioT3.Pesaje8.Value.ToString() : null,
                _pesoPromedioT3.Pesaje9.HasValue ? _pesoPromedioT3.Pesaje9.Value.ToString() : null,
                _pesoPromedioT3.Pesaje10.HasValue ? _pesoPromedioT3.Pesaje10.Value.ToString() : null,
                _pesoPromedioT3.IdProduccion
                );
        }
        grvPesoPromTurno3.DataSource = dtPesoPromedioT3;
        grvPesoPromTurno3.DataBind();

        List<proPesoProm> _pesosPromedioFunparm = MetodosPesoProm.BuscarPorIdsProduccionFunparm(_produccionesFunparm.Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoProm _pesoPromedioFunparm in _pesosPromedioFunparm)
        {
            dtPesoPromedioFunparm.Rows.Add(
                _produccionesFunparm.Where(pro => pro.Id == _pesoPromedioFunparm.IdProduccion).First().IdMaquina,
                _maquinasEnPlanta.Where(maq => maq.Id == _produccionesFunparm.Where(pro => pro.Id == _pesoPromedioFunparm.IdProduccion).First().IdMaquina).First().Nombre,
                _produccionesFunparm.Where(pro => pro.Id == _pesoPromedioFunparm.IdProduccion).First().IdProducto,
                _productos.Where(prod => prod.Id == _produccionesFunparm.Where(pro => pro.Id == _pesoPromedioFunparm.IdProduccion).First().IdProducto).First().CodigoProducto,
                _pesoPromedioFunparm.Pesaje1.HasValue ? _pesoPromedioFunparm.Pesaje1.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje2.HasValue ? _pesoPromedioFunparm.Pesaje2.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje3.HasValue ? _pesoPromedioFunparm.Pesaje3.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje4.HasValue ? _pesoPromedioFunparm.Pesaje4.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje5.HasValue ? _pesoPromedioFunparm.Pesaje5.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje6.HasValue ? _pesoPromedioFunparm.Pesaje6.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje7.HasValue ? _pesoPromedioFunparm.Pesaje7.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje8.HasValue ? _pesoPromedioFunparm.Pesaje8.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje9.HasValue ? _pesoPromedioFunparm.Pesaje9.Value.ToString() : null,
                _pesoPromedioFunparm.Pesaje10.HasValue ? _pesoPromedioFunparm.Pesaje10.Value.ToString() : null,
                _pesoPromedioFunparm.IdProduccion
                );
        }
        grvPesoPromFunparm.DataSource = dtPesoPromedioFunparm;
        grvPesoPromFunparm.DataBind();

        foreach (var _produccionPorMaquina in _produccionesPorMaquina)
        {
            foreach (var _produccionPorMaquinaPorProducto in _produccionPorMaquina.GroupBy(pro => pro.IdProducto))
            {
                dtProduccion.Rows.Add(
                    _produccionPorMaquina.Key,
                    _maquinasEnPlanta.Where(maq => maq.Id == _produccionPorMaquina.Key).First().Nombre,
                    _produccionPorMaquinaPorProducto.Key,
                    _productos.Where(pro => pro.Id == _produccionPorMaquinaPorProducto.Key).First().CodigoProducto,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 1) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 1).First().Id.ToString() : null,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 1) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 1).First().CajasBulto.ToString() : null,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 3) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 3).First().Id.ToString() : null,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 3) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 3).First().CajasBulto.ToString() : null,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4).First().Id.ToString() : null,
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4).First().CajasBulto.ToString() : null,
                    _produccionesFunparm.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key) ? _produccionesFunparm.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key).First().Id.ToString() : null,
                    _produccionesFunparm.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key) ? _produccionesFunparm.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key).First().CajasProducidas.ToString() : null
                );

                if (_produccionesFunparm.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key))
                    _produccionesFunparm.RemoveAll(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionPorMaquina.Key);
            }
        }

        foreach (var _produccionFunparmPorMaquina in _produccionesFunparmPorMaquina)
        {
            foreach (var _produccionFunparmPorMaquinaPorProducto in _produccionFunparmPorMaquina.GroupBy(pro => pro.IdProducto))
            {
                dtProduccion.Rows.Add(
                    _produccionFunparmPorMaquina.Key,
                    _maquinasEnPlanta.Where(maq => maq.Id == _produccionFunparmPorMaquina.Key).First().Nombre,
                    _produccionFunparmPorMaquinaPorProducto.Key,
                    _productos.Where(pro => pro.Id == _produccionFunparmPorMaquinaPorProducto.Key).First().CodigoProducto,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    _produccionesFunparm.Any(pro => pro.IdProducto == _produccionFunparmPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionFunparmPorMaquina.Key) ? _produccionesFunparm.Where(pro => pro.IdProducto == _produccionFunparmPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionFunparmPorMaquina.Key).First().Id.ToString() : null,
                    _produccionesFunparm.Any(pro => pro.IdProducto == _produccionFunparmPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionFunparmPorMaquina.Key) ? _produccionesFunparm.Where(pro => pro.IdProducto == _produccionFunparmPorMaquinaPorProducto.Key && pro.IdMaquina == _produccionFunparmPorMaquina.Key).First().CajasProducidas.ToString() : null
                );
            }
        }

        grvProduccionDePS.DataSource = dtProduccion;
        grvProduccionDePS.DataBind();

        if (_producciones.Count > 0) TotalizarTabla();
    }

    protected void btnGuardarPesosPromedio_Click(object sender, EventArgs e)
    {
        for (int _lineaPesoProm = 0; _lineaPesoProm < grvPesoPromTurno1.Rows.Count; _lineaPesoProm++)
        {
            if (true)//((LinkButton)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoProm
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                    Funparm = false
                };
                List<int> _ids = new List<int>();
                _ids.Add(_pesoProm.IdProduccion);
                proPesoProm _pesoActual = MetodosPesoProm.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                else
                    MetodosPesoProm.Insertar(_pesoProm, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;

        //////
        for (int _lineaPesoProm = 0; _lineaPesoProm < grvPesoPromTurno2.Rows.Count; _lineaPesoProm++)
        {
            if (true)//((LinkButton)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoProm
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                    Funparm = false
                };
                List<int> _ids = new List<int>();
                _ids.Add(_pesoProm.IdProduccion);
                proPesoProm _pesoActual = MetodosPesoProm.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                else
                    MetodosPesoProm.Insertar(_pesoProm, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;

        //////
        for (int _lineaPesoProm = 0; _lineaPesoProm < grvPesoPromTurno3.Rows.Count; _lineaPesoProm++)
        {
            if (true)//((LinkButton)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoProm
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                    Funparm = false
                };
                List<int> _ids = new List<int>();
                _ids.Add(_pesoProm.IdProduccion);
                proPesoProm _pesoActual = MetodosPesoProm.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                else
                    MetodosPesoProm.Insertar(_pesoProm, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;

        //////
        for (int _lineaPesoProm = 0; _lineaPesoProm < grvPesoPromFunparm.Rows.Count; _lineaPesoProm++)
        {
            if (true)//((LinkButton)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoProm
                decimal _pesaje1 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromFunparm.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,
                    Funparm = true
                };
                List<int> _ids = new List<int>();
                _ids.Add(_pesoProm.IdProduccion);
                proPesoProm _pesoActual = MetodosPesoProm.BuscarPorIdsProduccionFunparm(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                else
                    MetodosPesoProm.Insertar(_pesoProm, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;
    }

    protected void btnAgregarTurno1_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno1, dtPesoPromedioT1);
    }

    protected void btnAgregarTurno2_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno2, dtPesoPromedioT2);
    }

    protected void btnAgregarTurno3_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno3, dtPesoPromedioT3);
    }

    protected void btnAgregarFunparm_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromFunparm, dtPesoPromedioFunparm);
    }

    private void AgregaLineaDePeso(GridView pGrv, DataTable pDtPesoPromedio)
    {
        if (pGrv.Rows.Count > 0)
            if (
            (((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
            ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0) ||
            (((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[3]).Visible &&
            ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[3]).SelectedIndex <= 0))
                return;

        foreach (GridViewRow _linea in pGrv.Rows)
        {
            pDtPesoPromedio.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).ToolTip : ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[3]).SelectedValue,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).Text : ((DropDownList)pGrv.Rows[pGrv.Rows.Count - 1].Cells[1].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[5].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[5].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[6].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[6].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[7].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[7].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[8].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[8].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[9].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[9].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[10].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[10].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[11].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[10].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[2].Controls[1]).ToolTip
                );
        }
        pDtPesoPromedio.Rows.Add(null, null);

        pGrv.DataSource = pDtPesoPromedio;
        pGrv.DataBind();
    }

    protected void txtPeso_TextChanged(object sender, EventArgs e)
    {

    }

    protected void grvPesoPromTurno_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        //List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla)
            .Select(maqPro => maqPro.IdProducto).Distinct().ToList();
        List<proProducto> _productosEnPlanta = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductosPlanta.Contains(pro.Id))
            .OrderBy(pro => pro.CodigoProducto).ToList();
        //_idsProductosPlanta.AddRange(new int[] { 78, 79, 80 });

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip == "")
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = true;
                ((Label)e.Row.Cells[1].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[1].Controls[3]).Visible = true;

                ((DropDownList)e.Row.Cells[0].Controls[3]).DataSource = _maquinasEnPlanta;
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataTextField = "nombre";
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[0].Controls[3]).DataBind();
                ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, "Seleccione...");

                ((DropDownList)e.Row.Cells[1].Controls[3]).DataSource = _productosEnPlanta;
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataTextField = "codigoProducto";
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[1].Controls[3]).DataBind();
                ((DropDownList)e.Row.Cells[1].Controls[3]).Items.Insert(0, "Seleccione...");
            }
            else
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
                ((Label)e.Row.Cells[1].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[1].Controls[3]).Visible = false;
            }
        }
    }

    protected void drpMaquina_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        if (ValidadMaquinaProductoEnPesoPromedio(tr))
        {
            int _idProduccion = BuscarIdProduccion(
            DateTime.Parse(txtFecha.Text),
            1,
            int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
            int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
            int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue),
            ((GridView)tr.Parent.Parent).ID.Contains("Funparm"));
            ((TextBox)tr.Cells[2].Controls[1]).ToolTip = _idProduccion > 0 ? _idProduccion.ToString() : "";
            if (_idProduccion == 0)
            {
                ((DropDownList)tr.Cells[0].Controls[3]).BackColor = Color.Orange;
                ((DropDownList)tr.Cells[1].Controls[3]).BackColor = Color.Orange;
            }
            else
            {
                ((DropDownList)tr.Cells[0].Controls[3]).BackColor = Color.Transparent;
                ((DropDownList)tr.Cells[1].Controls[3]).BackColor = Color.Transparent;
            }
        }

        List<int> _ids = new List<int>();
        _ids.Add(int.Parse(((DropDownList)sender).SelectedValue));
        List<int> _idsProductosPorMaquina = MetodosMaquinaProducto.BuscarPorIdsMaquina(_ids, conZupla).Select(maqPro => maqPro.IdProducto).ToList();
        foreach (ListItem _item in ((DropDownList)tr.Cells[1].Controls[3]).Items)
        {
            if (_item.Value == "Seleccione...")
                continue;
            _item.Enabled = _idsProductosPorMaquina.Contains(int.Parse(_item.Value));
        }
    }

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        if (ValidadMaquinaProductoEnPesoPromedio(tr))
        {
            int _idProduccion = BuscarIdProduccion(
                DateTime.Parse(txtFecha.Text),
                1,
                int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
                int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
                int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue),
                ((GridView)tr.Parent.Parent).ID.Contains("Funparm"));
            ((TextBox)tr.Cells[2].Controls[1]).ToolTip = _idProduccion > 0 ? _idProduccion.ToString() : "";
            if (_idProduccion == 0)
            {
                ((DropDownList)tr.Cells[0].Controls[3]).BackColor = Color.Orange;
                ((DropDownList)tr.Cells[1].Controls[3]).BackColor = Color.Orange;
            }
            else
            {
                ((DropDownList)tr.Cells[0].Controls[3]).BackColor = Color.Transparent;
                ((DropDownList)tr.Cells[1].Controls[3]).BackColor = Color.Transparent;
            }
        }
    }

    private int BuscarIdProduccion(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, int pIdProducto, bool pFunparm)
    {
        try
        {
            if (!pFunparm)
                return MetodosProduccion.BuscarPorFechaPlantaMaquinaTurnoProducto(pFecha, pIdPlanta, pIdMaquina, pIdTurno, pIdProducto, conZupla).Id;
            else
                return MetodosProduccionFunparm.BuscarPorFechaPlanta(pFecha, pIdPlanta, conZupla).Where(pro => pro.IdMaquina == pIdMaquina && pro.IdProducto == pIdProducto).First().Id;
        }
        catch (Exception ex)
        {
            return 0;
        }

    }

    private bool ValidadMaquinaProductoEnPesoPromedio(TableRow pTr)
    {
        if (((DropDownList)pTr.Cells[0].Controls[3]).SelectedIndex > 0 &&
            ((DropDownList)pTr.Cells[1].Controls[3]).SelectedIndex > 0)
            return true;
        else
            return false;
    }
}