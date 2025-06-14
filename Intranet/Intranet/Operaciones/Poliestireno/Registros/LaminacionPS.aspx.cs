using Aplicacion.Produccion;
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
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Registros_LaminacionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de laminación de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.LaminacionPS.Substring(0, 1) == "1")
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
            txtFecha.Text = DateTime.Now.AddDays(-1).ToShortDateString();
            CargarListasDeLaminadorasYOperadores();

            //drpLaminadoras.SelectedIndex = 1;
        }
        CrearLineasDeBobinas();

        lblInfo.Text = "";
        acoTurno1.HeaderContainer.BackColor = Color.FromName("0");
        acoTurno2.HeaderContainer.BackColor = Color.FromName("0");
        acoTurno3.HeaderContainer.BackColor = Color.FromName("0");
    }

    private void CargarListasDeLaminadorasYOperadores()
    {
        List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla).Where(lam => lam.IdPlanta == 1).ToList();
        foreach (proLaminadora _laminadora in _laminadoras)
        {
            drpLaminadoras.Items.Add(new ListItem { Text = _laminadora.CodigoLaminadora, Value = _laminadora.Id.ToString() });
        }
        drpLaminadoras.Items.Insert(0, new ListItem("Seleccione..."));
        
        DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
        foreach (DataRow linea in dtTrabajadores.Rows)
        {
            if (linea["idRol"].ToString() == "2" && linea["idPlanta"].ToString() == "1")
            {
                drpOperadorT1.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                drpOperadorT2.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
                drpOperadorT3.Items.Add(new ListItem(linea["nombre"].ToString(), linea["id"].ToString()));
            }
        }
        drpOperadorT1.Items.Insert(0, new ListItem("Seleccione..."));
        drpOperadorT2.Items.Insert(0, new ListItem("Seleccione..."));
        drpOperadorT3.Items.Insert(0, new ListItem("Seleccione..."));
    }

    private void CrearLineasDeBobinas()
    {
        List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _productosPorMaquina = MetodosMaquinaProducto.BuscarPorIdsMaquina(_idsMaquinasEnPlanta, conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _productosPorMaquina.Select(maqPro => maqPro.IdProducto).Contains(pro.Id))
                                                      .ToList();
        //System.Diagnostics.Debug.WriteLine(DateTime.Now.ToLongTimeString());
        for (int i = 0; i < 30; i++)
        {
            #region tblLaminacionTurno1
            TableRow tr1 = new TableRow { Height = new Unit(18) };
            //// tcNumeroBobina
            TextBox txtNumeroBobinaTurno1 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 2 };
            txtNumeroBobinaTurno1.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaTurno1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaTurno1.Controls.Add(txtNumeroBobinaTurno1);
            //// tcProducto
            DropDownList drpProductoTurno1 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoTurno1.Font.Size = new FontUnit(8);
            drpProductoTurno1.DataSource = _productos;
            drpProductoTurno1.DataTextField = "codigoProducto";
            drpProductoTurno1.DataValueField = "id";
            drpProductoTurno1.DataBind();
            drpProductoTurno1.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoTurno1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoTurno1.Controls.Add(drpProductoTurno1);
            //// tcHoraInicio
            TextBox txtHoraInicioTurno1 = new TextBox { ID = "txtHoraInicioTurno1" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioTurno1.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioTurno1 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioTurno1" + i,
                                                                                                              Mask = "99:99",
                                                                                                              MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioTurno1" + i
            };
            RegularExpressionValidator valHoraInicioTurno1 = new RegularExpressionValidator
            {
                ID = "valHoraInicioTurno1" + i,
                ControlToValidate = "txtHoraInicioTurno1" + i,
                                                                                        ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                                                                                        ErrorMessage = "*",
                                                                                        SetFocusOnError = true };
            TableCell tcHoraInicioTurno1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioTurno1.Controls.Add(txtHoraInicioTurno1);
            tcHoraInicioTurno1.Controls.Add(mskHoraInicioTurno1);
            tcHoraInicioTurno1.Controls.Add(valHoraInicioTurno1);
            //// tcHoraFin
            TextBox txtHoraFinTurno1 = new TextBox { ID = "txtHoraFinTurno1" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinTurno1.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinTurno1 = new AjaxControlToolkit.MaskedEditExtender {
                ID = "mskHoraFinTurno1" + i,
                                                                                                           Mask = "99:99",
                                                                                                           MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinTurno1" + i
            };
            RegularExpressionValidator valHoraFinTurno1 = new RegularExpressionValidator
            {
                ID = "valHoraFinTurno1" + i,
                ControlToValidate = "txtHoraFinTurno1" + i,
                                                                                     ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                                                                                     ErrorMessage = "*",
                                                                                     SetFocusOnError = true };
            TableCell tcHoraFinTurno1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinTurno1.Controls.Add(txtHoraFinTurno1);
            tcHoraFinTurno1.Controls.Add(mskHoraFinTurno1);
            tcHoraFinTurno1.Controls.Add(valHoraFinTurno1);
            //// tcAncho
            TextBox txtAnchoTurno1 = new TextBox { ID = "txtAnchoT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoTurno1.Style.Add("text-align", "center");
            txtAnchoTurno1.Attributes.Add("OnKeyPress", "txtAnchoTurno1_KeyPress('" + txtAnchoTurno1.ID + "')");
            TableCell tcAnchoTurno1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoTurno1.Controls.Add(txtAnchoTurno1);
            //// tcEspesorLaminaExtremoIzq1T1
            TextBox txtEspesorLaminaExtremoIzq1T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq1T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq1T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq1T1.Controls.Add(txtEspesorLaminaExtremoIzq1T1);
            //// tcEspesorLaminaCentro1T1
            TextBox txtEspesorLaminaCentro1T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro1T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro1T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro1T1.Controls.Add(txtEspesorLaminaCentro1T1);
            //// tcEspesorLaminaExtremoDer1T1
            TextBox txtEspesorLaminaExtremoDer1T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer1T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer1T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer1T1.Controls.Add(txtEspesorLaminaExtremoDer1T1);
            //// tcEspesorLaminaExtremoIzq2T1
            TextBox txtEspesorLaminaExtremoIzq2T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq2T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq2T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq2T1.Controls.Add(txtEspesorLaminaExtremoIzq2T1);
            //// tcEspesorLaminaCentro2T1
            TextBox txtEspesorLaminaCentro2T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro2T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro2T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro2T1.Controls.Add(txtEspesorLaminaCentro2T1);
            //// tcEspesorLaminaExtremoDer2T1
            TextBox txtEspesorLaminaExtremoDer2T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer2T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer2T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer2T1.Controls.Add(txtEspesorLaminaExtremoDer2T1);
            //// tcEspesorLaminaExtremoIzq3T1
            TextBox txtEspesorLaminaExtremoIzq3T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq3T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq3T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq3T1.Controls.Add(txtEspesorLaminaExtremoIzq3T1);
            //// tcEspesorLaminaCentro3T1
            TextBox txtEspesorLaminaCentro3T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro3T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro3T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro3T1.Controls.Add(txtEspesorLaminaCentro3T1);
            //// tcEspesorLaminaExtremoDer3T1
            TextBox txtEspesorLaminaExtremoDer3T1 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer3T1.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer3T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer3T1.Controls.Add(txtEspesorLaminaExtremoDer3T1);

            //// tcPesoBobina
            TextBox txtPesoBobinaTurno1 = new TextBox { ID = "txtPesoBobinaTurno1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtPesoBobinaTurno1.Style.Add("text-align", "center");
            txtPesoBobinaTurno1.Attributes.Add("OnKeyPress", "txtPesoBobinaTurno1_KeyPress('" + txtPesoBobinaTurno1.ID + "')");
            RegularExpressionValidator valPesoBobinaTurno1 = new RegularExpressionValidator
            {
                ID = "valPesoBobinaTurno1" + i.ToString(),
                ControlToValidate = "txtPesoBobinaTurno1" + i,
                ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcPesoBobinaTurno1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcPesoBobinaTurno1.Controls.Add(txtPesoBobinaTurno1);
            tcPesoBobinaTurno1.Controls.Add(valPesoBobinaTurno1);
            tr1.Cells.AddRange(new TableCell[] { tcNumeroBobinaTurno1,
                                                 tcProductoTurno1,
                                                 tcHoraInicioTurno1,
                                                 tcHoraFinTurno1,
                                                 tcAnchoTurno1,
                                                 tcEspesorLaminaExtremoIzq1T1,
                                                 tcEspesorLaminaCentro1T1,
                                                 tcEspesorLaminaExtremoDer1T1,
                                                 tcEspesorLaminaExtremoIzq2T1,
                                                 tcEspesorLaminaCentro2T1,
                                                 tcEspesorLaminaExtremoDer2T1,
                                                 tcEspesorLaminaExtremoIzq3T1,
                                                 tcEspesorLaminaCentro3T1,
                                                 tcEspesorLaminaExtremoDer3T1,
                                                 tcPesoBobinaTurno1 });
            tblLaminacionTurno1.Rows.Add(tr1);
            #endregion
            #region tblLaminacionTurno2
            TableRow tr2 = new TableRow { };
            //// tcNumeroBobina
            TextBox txtNumeroBobinaTurno2 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 2 };
            txtNumeroBobinaTurno2.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaTurno2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaTurno2.Controls.Add(txtNumeroBobinaTurno2);
            //// tcProducto
            DropDownList drpProductoTurno2 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoTurno2.Font.Size = new FontUnit(8);
            drpProductoTurno2.DataSource = _productos;
            drpProductoTurno2.DataTextField = "codigoProducto";
            drpProductoTurno2.DataValueField = "id";
            drpProductoTurno2.DataBind();
            drpProductoTurno2.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoTurno2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoTurno2.Controls.Add(drpProductoTurno2);
            //// tcHoraInicio
            TextBox txtHoraInicioTurno2 = new TextBox { ID = "txtHoraInicioTurno2" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioTurno2.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioTurno2 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioTurno2" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioTurno2" + i
            };
            RegularExpressionValidator valHoraInicioTurno2 = new RegularExpressionValidator
            {
                ID = "valHoraInicioTurno2" + i,
                ControlToValidate = "txtHoraInicioTurno2" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraInicioTurno2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioTurno2.Controls.Add(txtHoraInicioTurno2);
            tcHoraInicioTurno2.Controls.Add(mskHoraInicioTurno2);
            tcHoraInicioTurno2.Controls.Add(valHoraInicioTurno2);
            //// tcHoraFin
            TextBox txtHoraFinTurno2 = new TextBox { ID = "txtHoraFinTurno2" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinTurno2.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinTurno2 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraFinTurno2" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinTurno2" + i
            };
            RegularExpressionValidator valHoraFinTurno2 = new RegularExpressionValidator
            {
                ID = "valHoraFinTurno2" + i,
                ControlToValidate = "txtHoraFinTurno2" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraFinTurno2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinTurno2.Controls.Add(txtHoraFinTurno2);
            tcHoraFinTurno2.Controls.Add(mskHoraFinTurno2);
            tcHoraFinTurno2.Controls.Add(valHoraFinTurno2);
            //// tcAncho
            TextBox txtAnchoTurno2 = new TextBox { ID = "txtAnchoT2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoTurno2.Style.Add("text-align", "center");
            txtAnchoTurno2.Attributes.Add("OnKeyPress", "txtAnchoTurno2_KeyPress('" + txtAnchoTurno2.ID + "')");
            TableCell tcAnchoTurno2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoTurno2.Controls.Add(txtAnchoTurno2);
            //// tcPesoBobina
            TextBox txtPesoBobinaTurno2 = new TextBox { ID = "txtPesoBobinaTurno2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtPesoBobinaTurno2.Style.Add("text-align", "center");
            txtPesoBobinaTurno2.Attributes.Add("OnKeyPress", "txtPesoBobinaTurno2_KeyPress('" + txtPesoBobinaTurno2.ID + "')");
            RegularExpressionValidator valPesoBobinaTurno2 = new RegularExpressionValidator
            {
                ID = "valPesoBobinaTurno2" + i.ToString(),
                ControlToValidate = "txtPesoBobinaTurno2" + i,
                ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcPesoBobinaTurno2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcPesoBobinaTurno2.Controls.Add(txtPesoBobinaTurno2);
            tcPesoBobinaTurno2.Controls.Add(valPesoBobinaTurno2);
            //// tcEspesorLaminaExtremoIzq1T2
            TextBox txtEspesorLaminaExtremoIzq1T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq1T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq1T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq1T2.Controls.Add(txtEspesorLaminaExtremoIzq1T2);
            //// tcEspesorLaminaCentro1T2
            TextBox txtEspesorLaminaCentro1T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro1T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro1T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro1T2.Controls.Add(txtEspesorLaminaCentro1T2);
            //// tcEspesorLaminaExtremoDer1T2
            TextBox txtEspesorLaminaExtremoDer1T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer1T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer1T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer1T2.Controls.Add(txtEspesorLaminaExtremoDer1T2);
            //// tcEspesorLaminaExtremoIzq2T2
            TextBox txtEspesorLaminaExtremoIzq2T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq2T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq2T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq2T2.Controls.Add(txtEspesorLaminaExtremoIzq2T2);
            //// tcEspesorLaminaCentro2T2
            TextBox txtEspesorLaminaCentro2T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro2T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro2T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro2T2.Controls.Add(txtEspesorLaminaCentro2T2);
            //// tcEspesorLaminaExtremoDer2T2
            TextBox txtEspesorLaminaExtremoDer2T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer2T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer2T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer2T2.Controls.Add(txtEspesorLaminaExtremoDer2T2);
            //// tcEspesorLaminaExtremoIzq3T2
            TextBox txtEspesorLaminaExtremoIzq3T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq3T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq3T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq3T2.Controls.Add(txtEspesorLaminaExtremoIzq3T2);
            //// tcEspesorLaminaCentro3T2
            TextBox txtEspesorLaminaCentro3T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro3T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro3T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro3T2.Controls.Add(txtEspesorLaminaCentro3T2);
            //// tcEspesorLaminaExtremoDer3T2
            TextBox txtEspesorLaminaExtremoDer3T2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer3T2.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer3T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer3T2.Controls.Add(txtEspesorLaminaExtremoDer3T2);

            tr2.Cells.AddRange(new TableCell[] { tcNumeroBobinaTurno2,
                                                 tcProductoTurno2,
                                                 tcHoraInicioTurno2,
                                                 tcHoraFinTurno2,
                                                 tcAnchoTurno2,
                                                 tcEspesorLaminaExtremoIzq1T2,
                                                 tcEspesorLaminaCentro1T2,
                                                 tcEspesorLaminaExtremoDer1T2,
                                                 tcEspesorLaminaExtremoIzq2T2,
                                                 tcEspesorLaminaCentro2T2,
                                                 tcEspesorLaminaExtremoDer2T2,
                                                 tcEspesorLaminaExtremoIzq3T2,
                                                 tcEspesorLaminaCentro3T2,
                                                 tcEspesorLaminaExtremoDer3T2,
                                                 tcPesoBobinaTurno2 });
            tblLaminacionTurno2.Rows.Add(tr2);
            #endregion
            #region tblLaminacionTurno3
            TableRow tr3 = new TableRow { };
            //// tcNumeroBobina
            TextBox txtNumeroBobinaTurno3 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 2 };
            txtNumeroBobinaTurno3.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaTurno3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaTurno3.Controls.Add(txtNumeroBobinaTurno3);
            //// tcProducto
            DropDownList drpProductoTurno3 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoTurno3.Font.Size = new FontUnit(8);
            drpProductoTurno3.DataSource = _productos;
            drpProductoTurno3.DataTextField = "codigoProducto";
            drpProductoTurno3.DataValueField = "id";
            drpProductoTurno3.DataBind();
            drpProductoTurno3.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoTurno3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoTurno3.Controls.Add(drpProductoTurno3);
            //// tcHoraInicio
            TextBox txtHoraInicioTurno3 = new TextBox { ID = "txtHoraInicioTurno3" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioTurno3.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioTurno3 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioTurno3" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioTurno3" + i
            };
            RegularExpressionValidator valHoraInicioTurno3 = new RegularExpressionValidator
            {
                ID = "valHoraInicioTurno3" + i,
                ControlToValidate = "txtHoraInicioTurno3" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraInicioTurno3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioTurno3.Controls.Add(txtHoraInicioTurno3);
            tcHoraInicioTurno3.Controls.Add(mskHoraInicioTurno3);
            tcHoraInicioTurno3.Controls.Add(valHoraInicioTurno3);
            //// tcHoraFin
            TextBox txtHoraFinTurno3 = new TextBox { ID = "txtHoraFinTurno3" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinTurno3.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinTurno3 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraFinTurno3" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinTurno3" + i
            };
            RegularExpressionValidator valHoraFinTurno3 = new RegularExpressionValidator
            {
                ID = "valHoraFinTurno3" + i,
                ControlToValidate = "txtHoraFinTurno3" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraFinTurno3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinTurno3.Controls.Add(txtHoraFinTurno3);
            tcHoraFinTurno3.Controls.Add(mskHoraFinTurno3);
            tcHoraFinTurno3.Controls.Add(valHoraFinTurno3);
            //// tcAncho
            TextBox txtAnchoTurno3 = new TextBox { ID = "txtAnchoT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoTurno3.Style.Add("text-align", "center");
            txtAnchoTurno3.Attributes.Add("OnKeyPress", "txtAnchoTurno3_KeyPress('" + txtAnchoTurno3.ID + "')");
            TableCell tcAnchoTurno3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoTurno3.Controls.Add(txtAnchoTurno3);
            //// tcPesoBobina
            TextBox txtPesoBobinaTurno3 = new TextBox { ID = "txtPesoBobinaTurno3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtPesoBobinaTurno3.Style.Add("text-align", "center");
            txtPesoBobinaTurno3.Attributes.Add("OnKeyPress", "txtPesoBobinaTurno3_KeyPress('" + txtPesoBobinaTurno3.ID + "')");
            RegularExpressionValidator valPesoBobinaTurno3 = new RegularExpressionValidator
            {
                ID = "valPesoBobinaTurno3" + i.ToString(),
                ControlToValidate = "txtPesoBobinaTurno3" + i,
                ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcPesoBobinaTurno3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcPesoBobinaTurno3.Controls.Add(txtPesoBobinaTurno3);
            tcPesoBobinaTurno3.Controls.Add(valPesoBobinaTurno3);
            //// tcEspesorLaminaExtremoIzq1T3
            TextBox txtEspesorLaminaExtremoIzq1T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq1T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq1T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq1T3.Controls.Add(txtEspesorLaminaExtremoIzq1T3);
            //// tcEspesorLaminaCentro1T3
            TextBox txtEspesorLaminaCentro1T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro1T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro1T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro1T3.Controls.Add(txtEspesorLaminaCentro1T3);
            //// tcEspesorLaminaExtremoDer1T3
            TextBox txtEspesorLaminaExtremoDer1T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer1T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer1T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer1T3.Controls.Add(txtEspesorLaminaExtremoDer1T3);
            //// tcEspesorLaminaExtremoIzq2T3
            TextBox txtEspesorLaminaExtremoIzq2T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq2T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq2T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq2T3.Controls.Add(txtEspesorLaminaExtremoIzq2T3);
            //// tcEspesorLaminaCentro2T3
            TextBox txtEspesorLaminaCentro2T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro2T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro2T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro2T3.Controls.Add(txtEspesorLaminaCentro2T3);
            //// tcEspesorLaminaExtremoDer2T3
            TextBox txtEspesorLaminaExtremoDer2T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer2T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer2T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer2T3.Controls.Add(txtEspesorLaminaExtremoDer2T3);
            //// tcEspesorLaminaExtremoIzq3T3
            TextBox txtEspesorLaminaExtremoIzq3T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoIzq3T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoIzq3T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoIzq3T3.Controls.Add(txtEspesorLaminaExtremoIzq3T3);
            //// tcEspesorLaminaCentro3T3
            TextBox txtEspesorLaminaCentro3T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaCentro3T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaCentro3T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaCentro3T3.Controls.Add(txtEspesorLaminaCentro3T3);
            //// tcEspesorLaminaExtremoDer3T3
            TextBox txtEspesorLaminaExtremoDer3T3 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtEspesorLaminaExtremoDer3T3.Style.Add("text-align", "center");
            TableCell tcEspesorLaminaExtremoDer3T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorLaminaExtremoDer3T3.Controls.Add(txtEspesorLaminaExtremoDer3T3);

            tr3.Cells.AddRange(new TableCell[] { tcNumeroBobinaTurno3,
                                                 tcProductoTurno3,
                                                 tcHoraInicioTurno3,
                                                 tcHoraFinTurno3,
                                                 tcAnchoTurno3,
                                                 tcEspesorLaminaExtremoIzq1T3,
                                                 tcEspesorLaminaCentro1T3,
                                                 tcEspesorLaminaExtremoDer1T3,
                                                 tcEspesorLaminaExtremoIzq2T3,
                                                 tcEspesorLaminaCentro2T3,
                                                 tcEspesorLaminaExtremoDer2T3,
                                                 tcEspesorLaminaExtremoIzq3T3,
                                                 tcEspesorLaminaCentro3T3,
                                                 tcEspesorLaminaExtremoDer3T3,
                                                 tcPesoBobinaTurno3 });
            tblLaminacionTurno3.Rows.Add(tr3);
            #endregion
        }

        #region tblMateriaPrimaT1
        //// tcEstibasSacadasT1
        TextBox txtEstibasSacadasT1 = new TextBox { ID = "txtEstibasSacadasT1", BorderStyle = BorderStyle.None };
        txtEstibasSacadasT1.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasSacadasT1 = new RegularExpressionValidator
        {
            ID = "valEstibasSacadasT1",
            ControlToValidate = "txtEstibasSacadasT1",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasSacadasT1 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcEstibasSacadasT1.Controls.Add(txtEstibasSacadasT1);
        tcEstibasSacadasT1.Controls.Add(valEstibasSacadasT1);
        //// tcSacosUtilizadosT1
        TextBox txtSacosUtilizadasT1 = new TextBox { ID = "txtSacosUtilizadasT1", BorderStyle = BorderStyle.None };
        txtSacosUtilizadasT1.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosUtilizadasT1 = new RegularExpressionValidator
        {
            ID = "valSacosUtilizadasT1",
            ControlToValidate = "txtSacosUtilizadasT1",
            ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosUtilizadasT1 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosUtilizadasT1.Controls.Add(txtSacosUtilizadasT1);
        tcSacosUtilizadasT1.Controls.Add(valSacosUtilizadasT1);
        TableRow trSacosUtilizadasT1 = new TableRow { };
        trSacosUtilizadasT1.Cells.Add(tcSacosUtilizadasT1);
        //// tcEstibasUtilizadas1T1
        TextBox txtEstibasUtilizadas1T1 = new TextBox { ID = "txtEstibasUtilizadas1T1", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas1T1.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas1T1 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas1T1",
            ControlToValidate = "txtEstibasUtilizadas1T1",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas1T1 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas1T1.Controls.Add(txtEstibasUtilizadas1T1);
        tcEstibasUtilizadas1T1.Controls.Add(valEstibasUtilizadas1T1);
        //// tcNLotePS1T1
        TextBox txtNLotePS1T1 = new TextBox { ID = "txtNLotePS1T1", BorderStyle = BorderStyle.None };
        txtNLotePS1T1.Style.Add("text-align", "center");
        TableCell tcNLotePS1T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS1T1.Controls.Add(txtNLotePS1T1);

        TableRow trEstibasUtilizadas1T1 = new TableRow { };
        trEstibasUtilizadas1T1.Cells.AddRange(new TableCell[] { tcEstibasSacadasT1,
                                                                tcSacosUtilizadasT1,
                                                                tcEstibasUtilizadas1T1,
                                                                tcNLotePS1T1 });

        //// tcEstibasUtilizadas2T1
        TextBox txtEstibasUtilizadas2T1 = new TextBox { ID = "txtEstibasUtilizadas2T1", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas2T1.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas2T1 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas2T1",
            ControlToValidate = "txtEstibasUtilizadas2T1",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas2T1 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas2T1.Controls.Add(txtEstibasUtilizadas2T1);
        tcEstibasUtilizadas2T1.Controls.Add(valEstibasUtilizadas2T1);
        //// tcNLotePS2T1
        TextBox txtNLotePS2T1 = new TextBox { ID = "txtNLotePS2T1", BorderStyle = BorderStyle.None };
        txtNLotePS2T1.Style.Add("text-align", "center");
        TableCell tcNLotePS2T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS2T1.Controls.Add(txtNLotePS2T1);

        TableRow trEstibasUtilizadas2T1 = new TableRow { };
        trEstibasUtilizadas2T1.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas2T1,
                                                                tcNLotePS2T1 });

        //// tcEstibasUtilizadas3T1
        TextBox txtEstibasUtilizadas3T1 = new TextBox { ID = "txtEstibasUtilizadas3T1", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas3T1.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas3T1 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas3T1",
            ControlToValidate = "txtEstibasUtilizadas3T1",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas3T1 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas3T1.Controls.Add(txtEstibasUtilizadas3T1);
        tcEstibasUtilizadas3T1.Controls.Add(valEstibasUtilizadas3T1);
        //// tcNLotePS3T1
        TextBox txtNLotePS3T1 = new TextBox { ID = "txtNLotePS3T1", BorderStyle = BorderStyle.None };
        txtNLotePS3T1.Style.Add("text-align", "center");
        TableCell tcNLotePS3T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS3T1.Controls.Add(txtNLotePS3T1);

        TableRow trEstibasUtilizadas3T1 = new TableRow { };
        trEstibasUtilizadas3T1.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas3T1,
                                                                tcNLotePS3T1 });

        tblMateriaPrimaT1.Rows.Add(trEstibasUtilizadas1T1);
        tblMateriaPrimaT1.Rows.Add(trEstibasUtilizadas2T1);
        tblMateriaPrimaT1.Rows.Add(trEstibasUtilizadas3T1);
        #endregion
        #region tblMateriaPrimaT2
        //// tcEstibasSacadasT2
        TextBox txtEstibasSacadasT2 = new TextBox { ID = "txtEstibasSacadasT2", BorderStyle = BorderStyle.None };
        txtEstibasSacadasT2.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasSacadasT2 = new RegularExpressionValidator
        {
            ID = "valEstibasSacadasT2",
            ControlToValidate = "txtEstibasSacadasT2",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasSacadasT2 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcEstibasSacadasT2.Controls.Add(txtEstibasSacadasT2);
        tcEstibasSacadasT2.Controls.Add(valEstibasSacadasT2);
        //// tcSacosUtilizadosT2
        TextBox txtSacosUtilizadasT2 = new TextBox { ID = "txtSacosUtilizadasT2", BorderStyle = BorderStyle.None };
        txtSacosUtilizadasT2.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosUtilizadasT2 = new RegularExpressionValidator
        {
            ID = "valSacosUtilizadasT2",
            ControlToValidate = "txtSacosUtilizadasT2",
            ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosUtilizadasT2 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosUtilizadasT2.Controls.Add(txtSacosUtilizadasT2);
        tcSacosUtilizadasT2.Controls.Add(valSacosUtilizadasT2);
        TableRow trSacosUtilizadasT2 = new TableRow { };
        trSacosUtilizadasT2.Cells.Add(tcSacosUtilizadasT2);
        //// tcEstibasUtilizadas1T2
        TextBox txtEstibasUtilizadas1T2 = new TextBox { ID = "txtEstibasUtilizadas1T2", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas1T2.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas1T2 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas1T2",
            ControlToValidate = "txtEstibasUtilizadas1T2",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas1T2 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas1T2.Controls.Add(txtEstibasUtilizadas1T2);
        tcEstibasUtilizadas1T2.Controls.Add(valEstibasUtilizadas1T2);
        //// tcNLotePS1T2
        TextBox txtNLotePS1T2 = new TextBox { ID = "txtNLotePS1T2", BorderStyle = BorderStyle.None };
        txtNLotePS1T2.Style.Add("text-align", "center");
        TableCell tcNLotePS1T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS1T2.Controls.Add(txtNLotePS1T2);

        TableRow trEstibasUtilizadas1T2 = new TableRow { };
        trEstibasUtilizadas1T2.Cells.AddRange(new TableCell[] { tcEstibasSacadasT2,
                                                                tcSacosUtilizadasT2,
                                                                tcEstibasUtilizadas1T2,
                                                                tcNLotePS1T2 });

        //// tcEstibasUtilizadas2T2
        TextBox txtEstibasUtilizadas2T2 = new TextBox { ID = "txtEstibasUtilizadas2T2", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas2T2.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas2T2 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas2T2",
            ControlToValidate = "txtEstibasUtilizadas2T2",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas2T2 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas2T2.Controls.Add(txtEstibasUtilizadas2T2);
        tcEstibasUtilizadas2T2.Controls.Add(valEstibasUtilizadas2T2);
        //// tcNLotePS2T2
        TextBox txtNLotePS2T2 = new TextBox { ID = "txtNLotePS2T2", BorderStyle = BorderStyle.None };
        txtNLotePS2T2.Style.Add("text-align", "center");
        TableCell tcNLotePS2T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS2T2.Controls.Add(txtNLotePS2T2);

        TableRow trEstibasUtilizadas2T2 = new TableRow { };
        trEstibasUtilizadas2T2.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas2T2,
                                                                tcNLotePS2T2 });

        //// tcEstibasUtilizadas3T2
        TextBox txtEstibasUtilizadas3T2 = new TextBox { ID = "txtEstibasUtilizadas3T2", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas3T2.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas3T2 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas3T2",
            ControlToValidate = "txtEstibasUtilizadas3T2",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas3T2 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas3T2.Controls.Add(txtEstibasUtilizadas3T2);
        tcEstibasUtilizadas3T2.Controls.Add(valEstibasUtilizadas3T2);
        //// tcNLotePS3T2
        TextBox txtNLotePS3T2 = new TextBox { ID = "txtNLotePS3T2", BorderStyle = BorderStyle.None };
        txtNLotePS3T2.Style.Add("text-align", "center");
        TableCell tcNLotePS3T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS3T2.Controls.Add(txtNLotePS3T2);

        TableRow trEstibasUtilizadas3T2 = new TableRow { };
        trEstibasUtilizadas3T2.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas3T2,
                                                                tcNLotePS3T2 });

        tblMateriaPrimaT2.Rows.Add(trEstibasUtilizadas1T2);
        tblMateriaPrimaT2.Rows.Add(trEstibasUtilizadas2T2);
        tblMateriaPrimaT2.Rows.Add(trEstibasUtilizadas3T2);
        #endregion
        #region tblMateriaPrimaT3
        //// tcEstibasSacadasT3
        TextBox txtEstibasSacadasT3 = new TextBox { ID = "txtEstibasSacadasT3", BorderStyle = BorderStyle.None };
        txtEstibasSacadasT3.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasSacadasT3 = new RegularExpressionValidator
        {
            ID = "valEstibasSacadasT3",
            ControlToValidate = "txtEstibasSacadasT3",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasSacadasT3 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcEstibasSacadasT3.Controls.Add(txtEstibasSacadasT3);
        tcEstibasSacadasT3.Controls.Add(valEstibasSacadasT3);
        //// tcSacosUtilizadosT3
        TextBox txtSacosUtilizadasT3 = new TextBox { ID = "txtSacosUtilizadasT3", BorderStyle = BorderStyle.None };
        txtSacosUtilizadasT3.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosUtilizadasT3 = new RegularExpressionValidator
        {
            ID = "valSacosUtilizadasT3",
            ControlToValidate = "txtSacosUtilizadasT3",
            ValidationExpression = @"[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosUtilizadasT3 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosUtilizadasT3.Controls.Add(txtSacosUtilizadasT3);
        tcSacosUtilizadasT3.Controls.Add(valSacosUtilizadasT3);
        TableRow trSacosUtilizadasT3 = new TableRow { };
        trSacosUtilizadasT3.Cells.Add(tcSacosUtilizadasT3);
        //// tcEstibasUtilizadas1T3
        TextBox txtEstibasUtilizadas1T3 = new TextBox { ID = "txtEstibasUtilizadas1T3", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas1T3.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas1T3 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas1T3",
            ControlToValidate = "txtEstibasUtilizadas1T3",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas1T3 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas1T3.Controls.Add(txtEstibasUtilizadas1T3);
        tcEstibasUtilizadas1T3.Controls.Add(valEstibasUtilizadas1T3);
        //// tcNLotePS1T3
        TextBox txtNLotePS1T3 = new TextBox { ID = "txtNLotePS1T3", BorderStyle = BorderStyle.None };
        txtNLotePS1T3.Style.Add("text-align", "center");
        TableCell tcNLotePS1T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS1T3.Controls.Add(txtNLotePS1T3);

        TableRow trEstibasUtilizadas1T3 = new TableRow { };
        trEstibasUtilizadas1T3.Cells.AddRange(new TableCell[] { tcEstibasSacadasT3,
                                                                tcSacosUtilizadasT3,
                                                                tcEstibasUtilizadas1T3,
                                                                tcNLotePS1T3 });

        //// tcEstibasUtilizadas2T3
        TextBox txtEstibasUtilizadas2T3 = new TextBox { ID = "txtEstibasUtilizadas2T3", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas2T3.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas2T3 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas2T3",
            ControlToValidate = "txtEstibasUtilizadas2T3",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas2T3 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas2T3.Controls.Add(txtEstibasUtilizadas2T3);
        tcEstibasUtilizadas2T3.Controls.Add(valEstibasUtilizadas2T3);
        //// tcNLotePS2T3
        TextBox txtNLotePS2T3 = new TextBox { ID = "txtNLotePS2T3", BorderStyle = BorderStyle.None };
        txtNLotePS2T3.Style.Add("text-align", "center");
        TableCell tcNLotePS2T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS2T3.Controls.Add(txtNLotePS2T3);

        TableRow trEstibasUtilizadas2T3 = new TableRow { };
        trEstibasUtilizadas2T3.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas2T3,
                                                                tcNLotePS2T3 });

        //// tcEstibasUtilizadas3T3
        TextBox txtEstibasUtilizadas3T3 = new TextBox { ID = "txtEstibasUtilizadas3T3", BorderStyle = BorderStyle.None };
        txtEstibasUtilizadas3T3.Style.Add("text-align", "center");
        RegularExpressionValidator valEstibasUtilizadas3T3 = new RegularExpressionValidator
        {
            ID = "valEstibasUtilizadas3T3",
            ControlToValidate = "txtEstibasUtilizadas3T3",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcEstibasUtilizadas3T3 = new TableCell { BorderWidth = new Unit(1) };
        tcEstibasUtilizadas3T3.Controls.Add(txtEstibasUtilizadas3T3);
        tcEstibasUtilizadas3T3.Controls.Add(valEstibasUtilizadas3T3);
        //// tcNLotePS3T3
        TextBox txtNLotePS3T3 = new TextBox { ID = "txtNLotePS3T3", BorderStyle = BorderStyle.None };
        txtNLotePS3T3.Style.Add("text-align", "center");
        TableCell tcNLotePS3T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLotePS3T3.Controls.Add(txtNLotePS3T3);

        TableRow trEstibasUtilizadas3T3 = new TableRow { };
        trEstibasUtilizadas3T3.Cells.AddRange(new TableCell[] { tcEstibasUtilizadas3T3,
                                                                tcNLotePS3T3 });

        tblMateriaPrimaT3.Rows.Add(trEstibasUtilizadas1T3);
        tblMateriaPrimaT3.Rows.Add(trEstibasUtilizadas2T3);
        tblMateriaPrimaT3.Rows.Add(trEstibasUtilizadas3T3);
        #endregion

        #region tblColoranteT1
        //// tcSacosColoranteT1
        TextBox txtSacosColoranteT1 = new TextBox { ID = "txtSacosColoranteT1", BorderStyle = BorderStyle.None };
        txtSacosColoranteT1.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosColoranteT1 = new RegularExpressionValidator
        {
            ID = "valSacosColoranteT1",
            ControlToValidate = "txtSacosColoranteT1",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosColoranteT1 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosColoranteT1.Controls.Add(txtSacosColoranteT1);
        tcSacosColoranteT1.Controls.Add(valSacosColoranteT1);
        //// tcNLoteColorante1T1
        TextBox txtNLoteColorante1T1 = new TextBox { ID = "txtNLoteColorante1T1", BorderStyle = BorderStyle.None };
        txtNLoteColorante1T1.Style.Add("text-align", "center");
        TableCell tcNLoteColorante1T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante1T1.Controls.Add(txtNLoteColorante1T1);

        TableRow trSacosColoranteT1 = new TableRow { };
        trSacosColoranteT1.Cells.AddRange(new TableCell[] { tcSacosColoranteT1,
                                                            tcNLoteColorante1T1 });

        //// tcNLoteColorante2T1
        TextBox txtNLoteColorante2T1 = new TextBox { ID = "txtNLoteColorante2T1", BorderStyle = BorderStyle.None };
        txtNLoteColorante2T1.Style.Add("text-align", "center");
        TableCell tcNLoteColorante2T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante2T1.Controls.Add(txtNLoteColorante2T1);

        TableRow trNLoteColorante2T1 = new TableRow { };
        trNLoteColorante2T1.Cells.AddRange(new TableCell[] { tcNLoteColorante2T1,
                                                                });

        //// tcNLoteColorante3T1
        TextBox txtNLoteColorante3T1 = new TextBox { ID = "txtNLoteColorante3T1", BorderStyle = BorderStyle.None };
        txtNLoteColorante3T1.Style.Add("text-align", "center");
        TableCell tcNLoteColorante3T1 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante3T1.Controls.Add(txtNLoteColorante3T1);

        TableRow trNLoteColorante3T1 = new TableRow { };
        trNLoteColorante3T1.Cells.AddRange(new TableCell[] { tcNLoteColorante3T1,
                                                                });

        tblColoranteT1.Rows.Add(trSacosColoranteT1);
        tblColoranteT1.Rows.Add(trNLoteColorante2T1);
        tblColoranteT1.Rows.Add(trNLoteColorante3T1);
        #endregion
        #region tblColoranteT2
        //// tcSacosColoranteT2
        TextBox txtSacosColoranteT2 = new TextBox { ID = "txtSacosColoranteT2", BorderStyle = BorderStyle.None };
        txtSacosColoranteT2.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosColoranteT2 = new RegularExpressionValidator
        {
            ID = "valSacosColoranteT2",
            ControlToValidate = "txtSacosColoranteT2",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosColoranteT2 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosColoranteT2.Controls.Add(txtSacosColoranteT2);
        tcSacosColoranteT2.Controls.Add(valSacosColoranteT2);
        //// tcNLoteColorante1T2
        TextBox txtNLoteColorante1T2 = new TextBox { ID = "txtNLoteColorante1T2", BorderStyle = BorderStyle.None };
        txtNLoteColorante1T2.Style.Add("text-align", "center");
        TableCell tcNLoteColorante1T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante1T2.Controls.Add(txtNLoteColorante1T2);

        TableRow trSacosColoranteT2 = new TableRow { };
        trSacosColoranteT2.Cells.AddRange(new TableCell[] { tcSacosColoranteT2,
                                                            tcNLoteColorante1T2 });

        //// tcNLoteColorante2T2
        TextBox txtNLoteColorante2T2 = new TextBox { ID = "txtNLoteColorante2T2", BorderStyle = BorderStyle.None };
        txtNLoteColorante2T2.Style.Add("text-align", "center");
        TableCell tcNLoteColorante2T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante2T2.Controls.Add(txtNLoteColorante2T2);

        TableRow trNLoteColorante2T2 = new TableRow { };
        trNLoteColorante2T2.Cells.AddRange(new TableCell[] { tcNLoteColorante2T2,
                                                                });

        //// tcNLoteColorante3T2
        TextBox txtNLoteColorante3T2 = new TextBox { ID = "txtNLoteColorante3T2", BorderStyle = BorderStyle.None };
        txtNLoteColorante3T2.Style.Add("text-align", "center");
        TableCell tcNLoteColorante3T2 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante3T2.Controls.Add(txtNLoteColorante3T2);

        TableRow trNLoteColorante3T2 = new TableRow { };
        trNLoteColorante3T2.Cells.AddRange(new TableCell[] { tcNLoteColorante3T2,
                                                                });

        tblColoranteT2.Rows.Add(trSacosColoranteT2);
        tblColoranteT2.Rows.Add(trNLoteColorante2T2);
        tblColoranteT2.Rows.Add(trNLoteColorante3T2);
        #endregion
        #region tblColoranteT3
        //// tcSacosColoranteT3
        TextBox txtSacosColoranteT3 = new TextBox { ID = "txtSacosColoranteT3", BorderStyle = BorderStyle.None };
        txtSacosColoranteT3.Style.Add("text-align", "center");
        RegularExpressionValidator valSacosColoranteT3 = new RegularExpressionValidator
        {
            ID = "valSacosColoranteT3",
            ControlToValidate = "txtSacosColoranteT3",
            ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
            ErrorMessage = "*",
            SetFocusOnError = true
        };
        TableCell tcSacosColoranteT3 = new TableCell { RowSpan = 3, BorderWidth = new Unit(1) };
        tcSacosColoranteT3.Controls.Add(txtSacosColoranteT3);
        tcSacosColoranteT3.Controls.Add(valSacosColoranteT3);
        //// tcNLoteColorante1T3
        TextBox txtNLoteColorante1T3 = new TextBox { ID = "txtNLoteColorante1T3", BorderStyle = BorderStyle.None };
        txtNLoteColorante1T3.Style.Add("text-align", "center");
        TableCell tcNLoteColorante1T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante1T3.Controls.Add(txtNLoteColorante1T3);

        TableRow trSacosColoranteT3 = new TableRow { };
        trSacosColoranteT3.Cells.AddRange(new TableCell[] { tcSacosColoranteT3,
                                                            tcNLoteColorante1T3 });

        //// tcNLoteColorante2T3
        TextBox txtNLoteColorante2T3 = new TextBox { ID = "txtNLoteColorante2T3", BorderStyle = BorderStyle.None };
        txtNLoteColorante2T3.Style.Add("text-align", "center");
        TableCell tcNLoteColorante2T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante2T3.Controls.Add(txtNLoteColorante2T3);

        TableRow trNLoteColorante2T3 = new TableRow { };
        trNLoteColorante2T3.Cells.AddRange(new TableCell[] { tcNLoteColorante2T3,
                                                                });

        //// tcNLoteColorante3T3
        TextBox txtNLoteColorante3T3 = new TextBox { ID = "txtNLoteColorante3T3", BorderStyle = BorderStyle.None };
        txtNLoteColorante3T3.Style.Add("text-align", "center");
        TableCell tcNLoteColorante3T3 = new TableCell { BorderWidth = new Unit(1) };
        tcNLoteColorante3T3.Controls.Add(txtNLoteColorante3T3);

        TableRow trNLoteColorante3T3 = new TableRow { };
        trNLoteColorante3T3.Cells.AddRange(new TableCell[] { tcNLoteColorante3T3,
                                                                });

        tblColoranteT3.Rows.Add(trSacosColoranteT3);
        tblColoranteT3.Rows.Add(trNLoteColorante2T3);
        tblColoranteT3.Rows.Add(trNLoteColorante3T3);
        #endregion
        //System.Diagnostics.Debug.WriteLine(DateTime.Now.ToLongTimeString());
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.LaminacionPS.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        DateTime _temp = new DateTime();
        if (!DateTime.TryParse(txtFecha.Text, out _temp) || drpLaminadoras.SelectedIndex <= 0)
        {
            lblInfo.Text = "Verifique los datos de encabezado.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        bool _algunTurnoGuardado = false;
        bool _algunTunoSinGuardar = true;

        proProduccionBobinas _produccionBobinasT1 = new proProduccionBobinas
        {
            Id = acoTurno1.ToolTip != "" ? int.Parse(acoTurno1.ToolTip) : 0,
            Fecha = DateTime.Parse(txtFecha.Text),
            IdLaminadora = int.Parse(drpLaminadoras.SelectedValue),
            Usuario = User.Identity.Name.Split('\\').ElementAt(1),
            IdTurno = 1
        };
        proProduccionBobinas _produccionBobinasT2 = new proProduccionBobinas
        {
            Id = acoTurno2.ToolTip != "" ? int.Parse(acoTurno2.ToolTip) : 0,
            Fecha = DateTime.Parse(txtFecha.Text),
            IdLaminadora = int.Parse(drpLaminadoras.SelectedValue),
            Usuario = User.Identity.Name.Split('\\').ElementAt(1),
            IdTurno = 3
        };
        proProduccionBobinas _produccionBobinasT3 = new proProduccionBobinas
        {
            Id = acoTurno3.ToolTip != "" ? int.Parse(acoTurno3.ToolTip) : 0,
            Fecha = DateTime.Parse(txtFecha.Text),
            IdLaminadora = int.Parse(drpLaminadoras.SelectedValue),
            Usuario = User.Identity.Name.Split('\\').ElementAt(1),
            IdTurno = 4
        };

        try
        {
            if (_produccionBobinasT1.Id == 0)
            {
                if (drpOperadorT1.SelectedIndex > 0)
                {
                    try
                    {
                        _produccionBobinasT1.IdOperador = int.Parse(drpOperadorT1.SelectedValue);
                        _produccionBobinasT1.EstibasSacadas = ((TextBox)tblMateriaPrimaT1.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                             decimal.Parse(((TextBox)tblMateriaPrimaT1.Rows[1].Cells[0].Controls[0]).Text) :
                                             (decimal?)null;
                        _produccionBobinasT1.SacosUtilizados = ((TextBox)tblMateriaPrimaT1.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblMateriaPrimaT1.Rows[1].Cells[1].Controls[0]).Text) :
                                              (decimal?)null;
                        _produccionBobinasT1.SacosColorante = ((TextBox)tblColoranteT1.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblColoranteT1.Rows[1].Cells[0].Controls[0]).Text) :
                                              (decimal?)null;
                        if (MetodosProduccionBobinas.Insertar(_produccionBobinasT1, conZupla))
                        {
                            GuardarTurno(tblLaminacionTurno1, tblMateriaPrimaT1, tblColoranteT1, _produccionBobinasT1);
                            _algunTurnoGuardado = true;
                        }
                        lblInfoT1.Text = "";
                    }
                    catch (Exception ex)
                    {
                        lblInfoT1.Text = ex.Message;
                        lblInfoT1.ForeColor = Color.Red;
                    }
                }
                else
                {
                    acoTurno1.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }
            if (_produccionBobinasT2.Id == 0)
            {
                if (drpOperadorT2.SelectedIndex > 0)
                {
                    try
                    {
                        _produccionBobinasT2.IdOperador = int.Parse(drpOperadorT2.SelectedValue);
                        _produccionBobinasT2.EstibasSacadas = ((TextBox)tblMateriaPrimaT2.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                             decimal.Parse(((TextBox)tblMateriaPrimaT2.Rows[1].Cells[0].Controls[0]).Text) :
                                             (decimal?)null;
                        _produccionBobinasT2.SacosUtilizados = ((TextBox)tblMateriaPrimaT2.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblMateriaPrimaT2.Rows[1].Cells[1].Controls[0]).Text) :
                                              (decimal?)null;
                        _produccionBobinasT2.SacosColorante = ((TextBox)tblColoranteT2.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblColoranteT2.Rows[1].Cells[0].Controls[0]).Text) :
                                              (decimal?)null;
                        if (MetodosProduccionBobinas.Insertar(_produccionBobinasT2, conZupla))
                        {
                            GuardarTurno(tblLaminacionTurno2, tblMateriaPrimaT2, tblColoranteT2, _produccionBobinasT2);
                            _algunTurnoGuardado = true;
                        }
                        lblInfoT2.Text = "";
                    }
                    catch (Exception ex)
                    {
                        lblInfoT2.Text = ex.Message;
                        lblInfoT2.ForeColor = Color.Red;
                    }
                }
                else
                {
                    acoTurno2.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }
            if (_produccionBobinasT3.Id == 0)
            {
                if (drpOperadorT3.SelectedIndex > 0)
                {
                    try
                    {
                        _produccionBobinasT3.IdOperador = int.Parse(drpOperadorT3.SelectedValue);
                        _produccionBobinasT3.EstibasSacadas = ((TextBox)tblMateriaPrimaT3.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                             decimal.Parse(((TextBox)tblMateriaPrimaT3.Rows[1].Cells[0].Controls[0]).Text) :
                                             (decimal?)null;
                        _produccionBobinasT3.SacosUtilizados = ((TextBox)tblMateriaPrimaT3.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblMateriaPrimaT3.Rows[1].Cells[1].Controls[0]).Text) :
                                              (decimal?)null;
                        _produccionBobinasT3.SacosColorante = ((TextBox)tblColoranteT3.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                              decimal.Parse(((TextBox)tblColoranteT3.Rows[1].Cells[0].Controls[0]).Text) :
                                              (decimal?)null;
                        if (MetodosProduccionBobinas.Insertar(_produccionBobinasT3, conZupla))
                        {
                            GuardarTurno(tblLaminacionTurno3, tblMateriaPrimaT3, tblColoranteT3, _produccionBobinasT3);
                            _algunTurnoGuardado = true;
                        }
                        lblInfoT3.Text = "";
                    }
                    catch (Exception ex)
                    {
                        lblInfoT3.Text = ex.Message;
                        lblInfoT3.ForeColor = Color.Red;
                    }
                }
                else
                {
                    acoTurno3.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }

            if (_produccionBobinasT1.Id != 0)
            {
                ServicioProProduccion.BorrarDetalleDeProduccionDeBobina(_produccionBobinasT1.Id, true);

                if (drpOperadorT1.SelectedIndex > 0)
                {
                    _produccionBobinasT1.IdOperador = int.Parse(drpOperadorT1.SelectedValue);
                    _produccionBobinasT1.EstibasSacadas = ((TextBox)tblMateriaPrimaT1.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                         decimal.Parse(((TextBox)tblMateriaPrimaT1.Rows[1].Cells[0].Controls[0]).Text) :
                                         (decimal?)null;
                    _produccionBobinasT1.SacosUtilizados = ((TextBox)tblMateriaPrimaT1.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblMateriaPrimaT1.Rows[1].Cells[1].Controls[0]).Text) :
                                          (decimal?)null;
                    _produccionBobinasT1.SacosColorante = ((TextBox)tblColoranteT1.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblColoranteT1.Rows[1].Cells[0].Controls[0]).Text) :
                                          (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT1, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno1, tblMateriaPrimaT1, tblColoranteT1, _produccionBobinasT1);
                        _algunTurnoGuardado = true;
                    }
                }
                else
                {
                    acoTurno1.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }
            if (_produccionBobinasT2.Id != 0)
            {
                ServicioProProduccion.BorrarDetalleDeProduccionDeBobina(_produccionBobinasT2.Id, true);

                if (drpOperadorT2.SelectedIndex > 0)
                {
                    _produccionBobinasT2.IdOperador = int.Parse(drpOperadorT2.SelectedValue);
                    _produccionBobinasT2.EstibasSacadas = ((TextBox)tblMateriaPrimaT2.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                         decimal.Parse(((TextBox)tblMateriaPrimaT2.Rows[1].Cells[0].Controls[0]).Text) :
                                         (decimal?)null;
                    _produccionBobinasT2.SacosUtilizados = ((TextBox)tblMateriaPrimaT2.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblMateriaPrimaT2.Rows[1].Cells[1].Controls[0]).Text) :
                                          (decimal?)null;
                    _produccionBobinasT2.SacosColorante = ((TextBox)tblColoranteT2.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblColoranteT2.Rows[1].Cells[0].Controls[0]).Text) :
                                          (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT2, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno2, tblMateriaPrimaT2, tblColoranteT2, _produccionBobinasT2);
                        _algunTurnoGuardado = true;
                    }
                }
                else
                {
                    acoTurno2.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }
            if (_produccionBobinasT3.Id != 0)
            {
                ServicioProProduccion.BorrarDetalleDeProduccionDeBobina(_produccionBobinasT3.Id, true);

                if (drpOperadorT3.SelectedIndex > 0)
                {
                    _produccionBobinasT3.IdOperador = int.Parse(drpOperadorT3.SelectedValue);
                    _produccionBobinasT3.EstibasSacadas = ((TextBox)tblMateriaPrimaT3.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                         decimal.Parse(((TextBox)tblMateriaPrimaT3.Rows[1].Cells[0].Controls[0]).Text) :
                                         (decimal?)null;
                    _produccionBobinasT3.SacosUtilizados = ((TextBox)tblMateriaPrimaT3.Rows[1].Cells[1].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblMateriaPrimaT3.Rows[1].Cells[1].Controls[0]).Text) :
                                          (decimal?)null;
                    _produccionBobinasT3.SacosColorante = ((TextBox)tblColoranteT3.Rows[1].Cells[0].Controls[0]).Text != "" ?
                                          decimal.Parse(((TextBox)tblColoranteT3.Rows[1].Cells[0].Controls[0]).Text) :
                                          (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT3, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno3, tblMateriaPrimaT3, tblColoranteT3, _produccionBobinasT3);
                        _algunTurnoGuardado = true;
                    }
                }
                else
                {
                    acoTurno3.HeaderContainer.BackColor = Color.Orange;
                    _algunTunoSinGuardar = true;
                }
            }

            if (_algunTurnoGuardado == false)
            {
                lblInfo.Text = "No pudo procesar ningún turno, revise los datos y vuelva a intentar.";
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
            else if (_algunTunoSinGuardar == false)
            {
                lblInfo.Text = "Registro guardado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
            else if (_algunTurnoGuardado == true && _algunTunoSinGuardar == true)
            {
                lblInfo.Text = "Se guardaron los turnos con información completa, revise el título de cada turno para verificar.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }

            btnConsultar_Click(sender, e);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Duplicate"))
            {
                lblInfo.Text = Recursos.ImposibleInsertarDuplicado;
                lblInfo.ForeColor = Color.Red;
            }
        }
    }

    private void GuardarTurno(Table pTablaLaminacion, Table pTablaMateriaPrima, Table pTablaColorante, proProduccionBobinas pProduccionBobinas)
    {
        pProduccionBobinas.Id = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(pProduccionBobinas, conZupla).Id;

        for (int i = 2; i < pTablaLaminacion.Rows.Count; i++)
        {
            if (((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text != "" &&
                ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedIndex > 0)
            {
                #region proProduccionBobinasDetalle
                proProduccionBobinasDetalle _produccionBobinasDetalle = new proProduccionBobinasDetalle
                {
                    IdProduccionBobina = pProduccionBobinas.Id,
                    NumeroBobina = int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text),
                    IdProducto = int.Parse(((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                    HoraInicio = ((TextBox)pTablaLaminacion.Rows[i].Cells[2].Controls[0]).Text != "" ?
                                 new DateTime(1, 1, 1, int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[2].Controls[0]).Text.Substring(0, 2)), int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[2].Controls[0]).Text.Substring(3, 2)), 0) : 
                                 (DateTime?)null,
                    HoraFin = ((TextBox)pTablaLaminacion.Rows[i].Cells[3].Controls[0]).Text != "" ?
                              new DateTime(1, 1, 1, int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[3].Controls[0]).Text.Substring(0, 2)), int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[3].Controls[0]).Text.Substring(3, 2)), 0) :
                              (DateTime?)null,
                    Ancho = ((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text != "" ?
                            decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text) :
                            (decimal?)null,
                    EspesorLaminaExtremoIzq1 = ((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text) : 
                                               (decimal?)null,
                    EspesorLaminaCentro1 = ((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text != "" ?
                                           decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text) :
                                           (decimal?)null,
                    EspesorLaminaExtremoDer1 = ((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text) :
                                               (decimal?)null,
                    EspesorLaminaExtremoIzq2 = ((TextBox)pTablaLaminacion.Rows[i].Cells[8].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[8].Controls[0]).Text) :
                                               (decimal?)null,
                    EspesorLaminaCentro2 = ((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text != "" ?
                                           decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text) :
                                           (decimal?)null,
                    EspesorLaminaExtremoDer2 = ((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text) :
                                               (decimal?)null,
                    EspesorLaminaExtremoIzq3 = ((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text) :
                                               (decimal?)null,
                    EspesorLaminaCentro3 = ((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text != "" ?
                                           decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text) :
                                           (decimal?)null,
                    EspesorLaminaExtremoDer3 = ((TextBox)pTablaLaminacion.Rows[i].Cells[13].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[13].Controls[0]).Text) :
                                               (decimal?)null,
                    Peso = ((TextBox)pTablaLaminacion.Rows[i].Cells[14].Controls[0]).Text != "" ?
                           decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[14].Controls[0]).Text) :
                           (decimal?)null,
                    CodigoBobina = DateTime.Now.ToString("yyyyMMddHHmmssff")
                    //CodigoBobina = string.Format("{0}-{1}-{2}-{3}",
                    //                                pProduccionBobinas.Id,
                    //                                int.Parse(((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                    //                                int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text),
                    //                                (((TextBox)pTablaLaminacion.Rows[i].Cells[14].Controls[0]).Text != "" ?
                    //                                 ((TextBox)pTablaLaminacion.Rows[i].Cells[14].Controls[0]).Text :
                    //                                 "")) + "-" + DateTime.Now.ToString("ff")
                };

                MetodosProduccionBobinasDetalle.Insertar(_produccionBobinasDetalle, conZupla);
                #endregion

                #region registra el movimiento de inventario de bobinas
                invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina
                {
                    IdAlmacen = 10,
                    IdTipoMovimiento = 15,
                    IdProducto = _produccionBobinasDetalle.IdProducto.Value,
                    CodigoDeBobina = _produccionBobinasDetalle.CodigoBobina,
                    Cantidad = _produccionBobinasDetalle.Peso.Value,
                    Fecha = pProduccionBobinas.Fecha,
                    Aprobado = true,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1),
                    UsuarioQueAprueba = User.Identity.Name.Split('\\').ElementAt(1)
                };
                MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);
                #endregion
            }
        }

        #region registra el uso de la materia prima
        MetodosProduccionBobinasMateriaPrima.BorrarPorIdProduccionBobina(pProduccionBobinas.Id, conZupla);
        for (int i = 1; i < pTablaMateriaPrima.Rows.Count; i++)
        {
            if ((i > 1 && ((TextBox)pTablaMateriaPrima.Rows[i].Cells[2 - 2].Controls[0]).Text != "") ||
                (i == 1 && ((TextBox)pTablaMateriaPrima.Rows[i].Cells[2].Controls[0]).Text != ""))
            {
                proProduccionBobinasMateriaPrima _produccionMateriaPrima = new proProduccionBobinasMateriaPrima
                {
                    IdProduccionBobina = pProduccionBobinas.Id,
                    IdMateriaPrima = 1,
                    EstibasUtilizadas = i > 1 ?
                                        decimal.Parse(((TextBox)pTablaMateriaPrima.Rows[i].Cells[2 - 2].Controls[0]).Text) :
                                        decimal.Parse(((TextBox)pTablaMateriaPrima.Rows[i].Cells[2].Controls[0]).Text),
                    NumeroDeLote = i > 1 ?
                                   ((TextBox)pTablaMateriaPrima.Rows[i].Cells[3 - 2].Controls[0]).Text :
                                   ((TextBox)pTablaMateriaPrima.Rows[i].Cells[3].Controls[0]).Text
                };

                if (_produccionMateriaPrima.NumeroDeLote != "")
                {
                    invLote _lote = MetodosLote.BuscarPorNumero(_produccionMateriaPrima.NumeroDeLote, conZupla);
                    if (_lote != null)
                        _produccionMateriaPrima.IdLote = _lote.Id;
                    else
                    {
                        _lote.NumeroLote = _produccionMateriaPrima.NumeroDeLote;
                        _lote.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

                        MetodosLote.Insertar(_lote, conZupla);
                        _produccionMateriaPrima.IdLote = MetodosLote.BuscarPorNumero(_lote.NumeroLote, conZupla).Id;
                    }
                }

                MetodosProduccionBobinasMateriaPrima.Insertar(_produccionMateriaPrima, conZupla);
            }
        }

        for (int i = 1; i < pTablaColorante.Rows.Count; i++)
        {
            proProduccionBobinasMateriaPrima _produccionMateriaPrima = new proProduccionBobinasMateriaPrima
            {
                IdProduccionBobina = pProduccionBobinas.Id,
                IdMateriaPrima = 2,
                NumeroDeLote = i > 1 ?
                               ((TextBox)pTablaColorante.Rows[i].Cells[1 - 1].Controls[0]).Text :
                               ((TextBox)pTablaColorante.Rows[i].Cells[1].Controls[0]).Text
            };

            if (_produccionMateriaPrima.NumeroDeLote != "")
            {
                invLote _lote = MetodosLote.BuscarPorNumero(_produccionMateriaPrima.NumeroDeLote, conZupla);
                if (_lote != null)
                    _produccionMateriaPrima.IdLote = _lote.Id;
                else
                {
                    _lote.NumeroLote = _produccionMateriaPrima.NumeroDeLote;
                    _lote.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

                    MetodosLote.Insertar(_lote, conZupla);
                    _produccionMateriaPrima.IdLote = MetodosLote.BuscarPorNumero(_lote.NumeroLote, conZupla).Id;
                }
            }

            MetodosProduccionBobinasMateriaPrima.Insertar(_produccionMateriaPrima, conZupla);
        }
        #endregion
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        DateTime _fecha;
        if (!DateTime.TryParse(txtFecha.Text, out _fecha))
            return;
    }

    protected void drpLaminadoras_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        LimpiarControles();
        DateTime _fecha;
        if (!DateTime.TryParse(txtFecha.Text, out _fecha) || drpLaminadoras.SelectedIndex == 0)
            return;

        acoTurno1.ToolTip = "";
        acoTurno2.ToolTip = "";
        acoTurno3.ToolTip = "";

        CargarProduccionBobinas();
    }

    private void CargarProduccionBobinas()
    {
        List<proProduccionBobinas> _produccionBobinas = MetodosProduccionBobinas.BuscarPorFechaLaminadora(DateTime.Parse(txtFecha.Text), int.Parse(drpLaminadoras.SelectedValue), conZupla);

        foreach (proProduccionBobinas _produccion in _produccionBobinas)
        {
            if (_produccion.IdTurno == 1)
                CargarAcordeonTurno(acoTurno1, tblLaminacionTurno1, tblMateriaPrimaT1, tblColoranteT1, _produccion, drpOperadorT1);
            else if (_produccion.IdTurno == 3)
                CargarAcordeonTurno(acoTurno2, tblLaminacionTurno2, tblMateriaPrimaT2, tblColoranteT2, _produccion, drpOperadorT2);
            else if (_produccion.IdTurno == 4)
                CargarAcordeonTurno(acoTurno3, tblLaminacionTurno3, tblMateriaPrimaT3, tblColoranteT3, _produccion, drpOperadorT3);
        }
    }

    private void CargarAcordeonTurno(AjaxControlToolkit.AccordionPane pAcoTurno, Table pTablaLaminacion, Table pTablaMateriaPrima, Table pTablaColorante, proProduccionBobinas _produccion, DropDownList pDrpOperador)
    {
        pAcoTurno.ToolTip = _produccion.Id.ToString();
        pDrpOperador.SelectedIndex = _produccion.IdOperador > 0 ?
            pDrpOperador.Items.IndexOf(pDrpOperador.Items.FindByValue(_produccion.IdOperador.ToString())) :
            0;
        pDrpOperador.BackColor = _produccion.IdOperador > 0 ? Color.FromName("0") : Color.LightSalmon;
        ((TextBox)pTablaMateriaPrima.Rows[1].Cells[0].Controls[0]).Text = _produccion.EstibasSacadas.ToString();
        ((TextBox)pTablaMateriaPrima.Rows[1].Cells[1].Controls[0]).Text = _produccion.SacosUtilizados.ToString();
        ((TextBox)pTablaColorante.Rows[1].Cells[0].Controls[0]).Text = _produccion.SacosColorante.ToString();

        List<proProduccionBobinasDetalle> _produccionBobinaDetalles = MetodosProduccionBobinasDetalle.Buscar(_produccion.Id, conZupla);

        int i = 2;
        foreach (proProduccionBobinasDetalle _detalle in _produccionBobinaDetalles.OrderBy(pro => pro.HoraFin).ThenBy(pro => pro.NumeroBobina))
        {
            ((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text = _detalle.NumeroBobina.Value.ToString();
            ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).Items.IndexOf(
                                                                                       ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).Items.FindByValue(
                                                                                             _detalle.IdProducto.Value.ToString()));
            ((TextBox)pTablaLaminacion.Rows[i].Cells[2].Controls[0]).Text = _detalle.HoraInicio.HasValue ? _detalle.HoraInicio.Value.ToString("HH:mm") : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[3].Controls[0]).Text = _detalle.HoraFin.HasValue ? _detalle.HoraFin.Value.ToString("HH:mm") : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text = _detalle.Ancho.HasValue ? _detalle.Ancho.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text = _detalle.EspesorLaminaExtremoIzq1.HasValue ? _detalle.EspesorLaminaExtremoIzq1.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text = _detalle.EspesorLaminaCentro1.HasValue ? _detalle.EspesorLaminaCentro1.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text = _detalle.EspesorLaminaExtremoDer1.HasValue ? _detalle.EspesorLaminaExtremoDer1.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[8].Controls[0]).Text = _detalle.EspesorLaminaExtremoIzq2.HasValue ? _detalle.EspesorLaminaExtremoIzq2.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text = _detalle.EspesorLaminaCentro2.HasValue ? _detalle.EspesorLaminaCentro2.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text = _detalle.EspesorLaminaExtremoDer2.HasValue ? _detalle.EspesorLaminaExtremoDer2.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text = _detalle.EspesorLaminaExtremoIzq3.HasValue ? _detalle.EspesorLaminaExtremoIzq3.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text = _detalle.EspesorLaminaCentro3.HasValue ? _detalle.EspesorLaminaCentro3.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[13].Controls[0]).Text = _detalle.EspesorLaminaExtremoDer3.HasValue ? _detalle.EspesorLaminaExtremoDer3.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[14].Controls[0]).Text = _detalle.Peso.HasValue ? _detalle.Peso.Value.ToString() : "";

            i++;
        }

        List<proProduccionBobinasMateriaPrima> _produccionBobinaMateriaPrima = MetodosProduccionBobinasMateriaPrima.Buscar(_produccion.Id, conZupla);

        i = 1;
        foreach (proProduccionBobinasMateriaPrima _materiaPrima in _produccionBobinaMateriaPrima.Where(mat => mat.IdMateriaPrima == 1))
        {
            if (i == 1)
            {
                ((TextBox)pTablaMateriaPrima.Rows[i].Cells[2].Controls[0]).Text = _materiaPrima.EstibasUtilizadas.ToString();
                ((TextBox)pTablaMateriaPrima.Rows[i].Cells[3].Controls[0]).Text = _materiaPrima.NumeroDeLote.ToString();
            }
            else
            {
                ((TextBox)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).Text = _materiaPrima.EstibasUtilizadas.ToString();
                ((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text = _materiaPrima.NumeroDeLote.ToString();
            }

            i++;
        }

        i = 1;
        foreach (proProduccionBobinasMateriaPrima _materiaPrima in _produccionBobinaMateriaPrima.Where(mat => mat.IdMateriaPrima == 2))
        {
            if (i == 1)
            {
                ((TextBox)pTablaColorante.Rows[i].Cells[1].Controls[0]).Text = _materiaPrima.NumeroDeLote.ToString();
            }
            else
            {
                ((TextBox)pTablaColorante.Rows[i].Cells[0].Controls[0]).Text = _materiaPrima.NumeroDeLote.ToString();
            }

            i++;
        }
    }

    private void LimpiarControles()
    {
        drpOperadorT1.SelectedIndex = 0;
        drpOperadorT1.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno1, tblMateriaPrimaT1, tblColoranteT1);
        drpOperadorT2.SelectedIndex = 0;
        drpOperadorT2.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno2, tblMateriaPrimaT2, tblColoranteT2);
        drpOperadorT3.SelectedIndex = 0;
        drpOperadorT3.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno3, tblMateriaPrimaT3, tblColoranteT3);
    }

    private void LimpiarTablas(Table pTableLaminacion, Table pTableMateriaPrima, Table pTableColorante)
    {
        for (int i = 2; i < tblLaminacionTurno1.Rows.Count; i++)
        {
            ((TextBox)pTableLaminacion.Rows[i].Cells[0].Controls[0]).Text = "";
            ((DropDownList)pTableLaminacion.Rows[i].Cells[1].Controls[0]).SelectedIndex = 0;
            ((TextBox)pTableLaminacion.Rows[i].Cells[2].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[3].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[4].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[5].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[6].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[7].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[8].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[9].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[10].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[11].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[12].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[13].Controls[0]).Text = "";
            ((TextBox)pTableLaminacion.Rows[i].Cells[14].Controls[0]).Text = "";
        }

        ((TextBox)pTableMateriaPrima.Rows[1].Cells[0].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[1].Cells[1].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[1].Cells[2].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[1].Cells[3].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[2].Cells[0].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[2].Cells[1].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[3].Cells[0].Controls[0]).Text = "";
        ((TextBox)pTableMateriaPrima.Rows[3].Cells[1].Controls[0]).Text = "";

        ((TextBox)pTableColorante.Rows[1].Cells[0].Controls[0]).Text = "";
        ((TextBox)pTableColorante.Rows[1].Cells[1].Controls[0]).Text = "";
        ((TextBox)pTableColorante.Rows[2].Cells[0].Controls[0]).Text = "";
        ((TextBox)pTableColorante.Rows[3].Cells[0].Controls[0]).Text = "";
    }

    protected void drpOperadorT1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOperadorT1.SelectedIndex == 0)
            drpOperadorT1.BackColor = Color.LightSalmon;
        else
            drpOperadorT1.BackColor = Color.FromName("0");
    }

    protected void drpOperadorT2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOperadorT2.SelectedIndex == 0)
            drpOperadorT2.BackColor = Color.LightSalmon;
        else
            drpOperadorT2.BackColor = Color.FromName("0");
    }

    protected void drpOperadorT3_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOperadorT3.SelectedIndex == 0)
            drpOperadorT3.BackColor = Color.LightSalmon;
        else
            drpOperadorT3.BackColor = Color.FromName("0");
    }
}