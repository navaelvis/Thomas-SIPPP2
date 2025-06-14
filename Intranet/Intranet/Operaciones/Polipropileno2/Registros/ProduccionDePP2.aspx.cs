using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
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

public partial class Operaciones_Polipropileno2_Registros_ProduccionDePP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtProduccion = new DataTable();
    private DataTable dtPesoPromedioT1 = new DataTable();
    private DataTable dtPesoPromedioT2 = new DataTable();
    private DataTable dtPesoPromedioT3 = new DataTable();
    private DataTable dtPesoPromedioT1Estuche = new DataTable();
    private DataTable dtPesoPromedioT2Estuche = new DataTable();
    private DataTable dtPesoPromedioT3Estuche = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de producción de PP2" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPP2.Substring(0, 1) == "1")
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
            new DataColumn("cajasT3")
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
            new DataColumn("idProduccion")
        });

        dtPesoPromedioT1Estuche.Columns.AddRange(new DataColumn[]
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

        dtPesoPromedioT2Estuche.Columns.AddRange(new DataColumn[]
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

        dtPesoPromedioT3Estuche.Columns.AddRange(new DataColumn[]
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
        if (grvProduccionDePP2.Rows.Count > 0)
            if (
            (((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
            ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0) ||
            (((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).Visible &&
            ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).SelectedIndex <= 0))
                return;

        foreach (GridViewRow _linea in grvProduccionDePP2.Rows)
        {
            dtProduccion.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).SelectedValue,
                ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).Text : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[2].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[4].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null
                );
        }
        dtProduccion.Rows.Add(null, null);

        grvProduccionDePP2.DataSource = dtProduccion;
        grvProduccionDePP2.DataBind();

        TotalizarTabla();
    }

    protected void grvProduccionDePP2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        //List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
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
        foreach (GridViewRow _linea in grvProduccionDePP2.Rows)
        {
            if (((LinkButton)sender).Text != ((LinkButton)_linea.Cells[0].Controls[1]).Text)
            {
                dtProduccion.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                    ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).ToolTip : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).SelectedValue,
                    ((Label)_linea.Cells[1].Controls[1]).Visible ? ((Label)_linea.Cells[1].Controls[1]).Text : ((DropDownList)grvProduccionDePP2.Rows[grvProduccionDePP2.Rows.Count - 1].Cells[1].Controls[3]).SelectedItem.Text,
                    ((TextBox)_linea.Cells[2].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[3].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                    ((TextBox)_linea.Cells[4].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null
                    );
            }
        }

        grvProduccionDePP2.DataSource = dtProduccion;
        grvProduccionDePP2.DataBind();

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
                5,
                DateTime.Parse(txtFecha.Text),
                ((LinkButton)tr.Cells[0].Controls[1]).Visible == true ? int.Parse(((LinkButton)tr.Cells[0].Controls[1]).ToolTip) : int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
                ((Label)tr.Cells[1].Controls[1]).Visible == true ? int.Parse(((Label)tr.Cells[1].Controls[1]).ToolTip) : int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue),
                _indiceDeColumna == 2 ? 1 : _indiceDeColumna,
                int.Parse(((TextBox)sender).Text));

        CargarProduccionDelDia();

        TotalizarTabla();
        if (_indiceDeColumna >= 2 && _indiceDeColumna <= 3)
            grvProduccionDePP2.Rows[_indiceDeLinea].Cells[_indiceDeColumna + 1].Controls[1].Focus();
        else if (_indiceDeColumna == 4)
            grvProduccionDePP2.Rows[_indiceDeLinea].Cells[2].Controls[1].Focus();
    }

    private void GuardarProduccion(int pIdProduccion, int pIdPlanta, DateTime pFecha, int pIdMaquina, int pIdProducto, int pIdTurno, int pCajas)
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
                    lblInfo.Text = "Felló el registro de la producción. Revise los datos y vuelva a intentar";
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
                    lblInfo.Text = "Felló el registro de la producción. Revise los datos y vuelva a intentar";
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

    private void TotalizarTabla()
    {
        long _totalTabla = 0;
        long[] _totalCajasColumna = new long[3];
        for (int _linea = 0; _linea < grvProduccionDePP2.Rows.Count; _linea++)
        {

            long _totalLinea = 0;
            _totalLinea += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[2].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[2].Controls[1]).Text) : 0;
            _totalLinea += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[3].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[3].Controls[1]).Text) : 0;
            _totalLinea += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[4].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[4].Controls[1]).Text) : 0;

            _totalCajasColumna[0] += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[2].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[2].Controls[1]).Text) : 0;
            _totalCajasColumna[1] += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[3].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[3].Controls[1]).Text) : 0;
            _totalCajasColumna[2] += ((TextBox)grvProduccionDePP2.Rows[_linea].Cells[4].Controls[1]).Text != "" ? long.Parse(((TextBox)grvProduccionDePP2.Rows[_linea].Cells[4].Controls[1]).Text) : 0;

            grvProduccionDePP2.Rows[_linea].Cells[5].Text = _totalLinea > 0 ? string.Format("{0:n0}", _totalLinea) : "";

            _totalTabla += _totalLinea;
        }

        grvProduccionDePP2.FooterRow.Cells[2].Text = _totalCajasColumna[0] > 0 ? string.Format("{0:n0}", _totalCajasColumna[0]) : "";
        grvProduccionDePP2.FooterRow.Cells[3].Text = _totalCajasColumna[1] > 0 ? string.Format("{0:n0}", _totalCajasColumna[1]) : "";
        grvProduccionDePP2.FooterRow.Cells[4].Text = _totalCajasColumna[2] > 0 ? string.Format("{0:n0}", _totalCajasColumna[2]) : "";

        grvProduccionDePP2.FooterRow.Cells[5].Text = _totalTabla > 0 ? string.Format("{0:n0}", _totalTabla) : "";
    }

    private void CargarProduccionDelDia()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlanta(DateTime.Parse(txtFecha.Text), 5, conZupla);
        var _produccionesPorMaquina = _producciones.GroupBy(pro => pro.IdMaquina);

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
                    _produccionPorMaquina.Any(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4) ? _produccionPorMaquina.Where(pro => pro.IdProducto == _produccionPorMaquinaPorProducto.Key && pro.IdTurno == 4).First().CajasBulto.ToString() : null
                );
            }
        }

        grvProduccionDePP2.DataSource = dtProduccion;
        grvProduccionDePP2.DataBind();

        if (_producciones.Count > 0) TotalizarTabla();

        //var x1 = _producciones.Where(pro => pro.IdTurno == 1).Select(pro => pro.Id).ToList();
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
                _pesoPromedioT3.IdProduccion
                );
        }
        grvPesoPromTurno3.DataSource = dtPesoPromedioT3;
        grvPesoPromTurno3.DataBind();

        #region Peso promedio estuche
        List<proPesoPromEstuche> _pesosPromedioT1Estuche = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 1).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoPromEstuche _pesoPromedioT1 in _pesosPromedioT1Estuche)
        {
            dtPesoPromedioT1Estuche.Rows.Add(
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
        grvPesoPromTurno1Estuche.DataSource = dtPesoPromedioT1Estuche;
        grvPesoPromTurno1Estuche.DataBind();

        List<proPesoPromEstuche> _pesosPromedioT2Estuche = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 3).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoPromEstuche _pesoPromedioT2 in _pesosPromedioT2Estuche)
        {
            dtPesoPromedioT2Estuche.Rows.Add(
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
        grvPesoPromTurno2Estuche.DataSource = dtPesoPromedioT2Estuche;
        grvPesoPromTurno2Estuche.DataBind();

        List<proPesoPromEstuche> _pesosPromedioT3Estuche = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_producciones.Where(pro => pro.IdTurno == 4).Select(pro => pro.Id).ToList(), conZupla);
        foreach (proPesoPromEstuche _pesoPromedioT3 in _pesosPromedioT3Estuche)
        {
            dtPesoPromedioT3Estuche.Rows.Add(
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
        grvPesoPromTurno3Estuche.DataSource = dtPesoPromedioT3Estuche;
        grvPesoPromTurno3Estuche.DataBind();
        #endregion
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
                /*decimal _pesaje4 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;*/

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno1.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    /*Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,*/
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
                /*decimal _pesaje4 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;*/

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno2.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    /*Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,*/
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
                /*decimal _pesaje4 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[11].Controls[1]).Text) : 0;*/

                proPesoProm _pesoProm = new proPesoProm
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno3.Rows[_lineaPesoProm].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    /*Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,*/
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
    }

    protected void btnGuardarPesosPromedioEstuche_Click(object sender, EventArgs e)
    {
        for (int _lineaPesoPromEstuche = 0; _lineaPesoPromEstuche < grvPesoPromTurno1Estuche.Rows.Count; _lineaPesoPromEstuche++)
        {
            if (true)//((LinkButton)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoPromEstuche
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text) : 0;

                proPesoPromEstuche _pesoPromEstuche = new proPesoPromEstuche
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno1Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).ToolTip),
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
                _ids.Add(_pesoPromEstuche.IdProduccion);
                proPesoPromEstuche _pesoActual = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoPromEstuche.Actualizar(_pesoPromEstuche, conZupla);
                else
                    MetodosPesoPromEstuche.Insertar(_pesoPromEstuche, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;

        //////
        for (int _lineaPesoPromEstuche = 0; _lineaPesoPromEstuche < grvPesoPromTurno2Estuche.Rows.Count; _lineaPesoPromEstuche++)
        {
            if (true)//((LinkButton)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoPromEstuche
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text) : 0;
                decimal _pesaje4 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text) : 0;

                proPesoPromEstuche _pesoPromEstuche = new proPesoPromEstuche
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno2Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).ToolTip),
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
                _ids.Add(_pesoPromEstuche.IdProduccion);
                proPesoPromEstuche _pesoActual = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoPromEstuche.Actualizar(_pesoPromEstuche, conZupla);
                else
                    MetodosPesoPromEstuche.Insertar(_pesoPromEstuche, conZupla);
            }
        }

        lblInfo.Text = "Registro ingresado con éxito";
        lblInfo.ForeColor = Color.Green;

        //////
        for (int _lineaPesoPromEstuche = 0; _lineaPesoPromEstuche < grvPesoPromTurno3Estuche.Rows.Count; _lineaPesoPromEstuche++)
        {
            if (true)//((LinkButton)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[0].Controls[0]).ToolTip == _produccion.IdMaquina.ToString())
            {
                //// proPesoPromEstuche
                decimal _pesaje1 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).Text) : 0;
                decimal _pesaje2 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[3].Controls[1]).Text) : 0;
                decimal _pesaje3 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[4].Controls[1]).Text) : 0;
                /*decimal _pesaje4 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[5].Controls[1]).Text) : 0;
                decimal _pesaje5 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[6].Controls[1]).Text) : 0;
                decimal _pesaje6 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[7].Controls[1]).Text) : 0;
                decimal _pesaje7 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[8].Controls[1]).Text) : 0;
                decimal _pesaje8 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[9].Controls[1]).Text) : 0;
                decimal _pesaje9 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[10].Controls[1]).Text) : 0;
                decimal _pesaje10 = ((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text != "" ? decimal.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[11].Controls[1]).Text) : 0;*/

                proPesoPromEstuche _pesoPromEstuche = new proPesoPromEstuche
                {
                    IdProduccion = int.Parse(((TextBox)grvPesoPromTurno3Estuche.Rows[_lineaPesoPromEstuche].Cells[2].Controls[1]).ToolTip),
                    Pesaje1 = _pesaje1 > 0 ? _pesaje1 : (decimal?)null,
                    Pesaje2 = _pesaje2 > 0 ? _pesaje2 : (decimal?)null,
                    Pesaje3 = _pesaje3 > 0 ? _pesaje3 : (decimal?)null,
                    /*Pesaje4 = _pesaje4 > 0 ? _pesaje4 : (decimal?)null,
                    Pesaje5 = _pesaje5 > 0 ? _pesaje5 : (decimal?)null,
                    Pesaje6 = _pesaje6 > 0 ? _pesaje6 : (decimal?)null,
                    Pesaje7 = _pesaje7 > 0 ? _pesaje7 : (decimal?)null,
                    Pesaje8 = _pesaje8 > 0 ? _pesaje8 : (decimal?)null,
                    Pesaje9 = _pesaje9 > 0 ? _pesaje9 : (decimal?)null,
                    Pesaje10 = _pesaje10 > 0 ? _pesaje10 : (decimal?)null,*/
                    Funparm = false
                };
                List<int> _ids = new List<int>();
                _ids.Add(_pesoPromEstuche.IdProduccion);
                proPesoPromEstuche _pesoActual = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_ids, conZupla).FirstOrDefault();
                if (_pesoActual != null)
                    MetodosPesoPromEstuche.Actualizar(_pesoPromEstuche, conZupla);
                else
                    MetodosPesoPromEstuche.Insertar(_pesoPromEstuche, conZupla);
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

    protected void btnAgregarTurno1Estuche_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno1Estuche, dtPesoPromedioT1Estuche);
    }

    protected void btnAgregarTurno2Estuche_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno2Estuche, dtPesoPromedioT2Estuche);
    }

    protected void btnAgregarTurno3Estuche_Click(object sender, EventArgs e)
    {
        AgregaLineaDePeso(grvPesoPromTurno3Estuche, dtPesoPromedioT3Estuche);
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
                ((TextBox)_linea.Cells[11].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[11].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[2].Controls[1]).ToolTip != "" ? ((TextBox)_linea.Cells[2].Controls[1]).ToolTip : ""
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
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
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

    protected void grvPesoPromTurnoEstuche_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        //List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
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
            5,
            int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
            int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
            int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue));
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

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        if (ValidadMaquinaProductoEnPesoPromedio(tr))
        {
            int _idProduccion = BuscarIdProduccion(
                DateTime.Parse(txtFecha.Text),
                5,
                int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
                int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
                int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue));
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

    protected void drpMaquinaEstuche_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        if (ValidadMaquinaProductoEnPesoPromedio(tr))
        {
            int _idProduccion = BuscarIdProduccion(
            DateTime.Parse(txtFecha.Text),
            5,
            int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
            int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
            int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue));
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

    protected void drpProductoEstuche_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        if (ValidadMaquinaProductoEnPesoPromedio(tr))
        {
            int _idProduccion = BuscarIdProduccion(
                DateTime.Parse(txtFecha.Text),
                5,
                int.Parse(((DropDownList)tr.Cells[0].Controls[3]).SelectedValue),
                int.Parse(((GridView)((Control)tr.Parent).Parent).ToolTip),
                int.Parse(((DropDownList)tr.Cells[1].Controls[3]).SelectedValue));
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

    private int BuscarIdProduccion(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, int pIdProducto)
    {
        try
        {
            return MetodosProduccion.BuscarPorFechaPlantaMaquinaTurnoProducto(pFecha, pIdPlanta, pIdMaquina, pIdTurno, pIdProducto, conZupla).Id;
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