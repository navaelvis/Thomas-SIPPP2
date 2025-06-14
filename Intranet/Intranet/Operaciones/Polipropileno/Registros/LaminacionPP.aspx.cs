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

public partial class Operaciones_Polipropileno_Registros_LaminacionPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de laminación de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.LaminacionPP.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.AddDays(-1).ToShortDateString();
            CargarListasDeLaminadorasYOperadores();

            drpLaminadoras.SelectedIndex = 1;
        }
        CrearLineasDeBobinas();

        lblInfo.Text = "";
        acoTurno1.HeaderContainer.BackColor = Color.FromName("0");
        acoTurno2.HeaderContainer.BackColor = Color.FromName("0");
        acoTurno3.HeaderContainer.BackColor = Color.FromName("0");
    }

    private void CargarListasDeLaminadorasYOperadores()
    {
        List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla).Where(lam => lam.IdPlanta == 4).ToList();
        foreach (proLaminadora _laminadora in _laminadoras)
        {
            drpLaminadoras.Items.Add(new ListItem { Text = _laminadora.CodigoLaminadora, Value = _laminadora.Id.ToString() });
        }
        drpLaminadoras.Items.Insert(0, new ListItem("Seleccione..."));
        
        DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
        foreach (DataRow linea in dtTrabajadores.Rows)
        {
            if (linea["idRol"].ToString() == "2" && linea["idPlanta"].ToString() == "4")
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
        List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _productosPorMaquina = MetodosMaquinaProducto.BuscarPorIdsMaquina(_idsMaquinasEnPlanta, conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _productosPorMaquina.Select(maqPro => maqPro.IdProducto).Contains(pro.Id))
                                                      .ToList();
        for (int i = 0; i < 15; i++)
        {
            #region tblLaminacionTurno1
            TableRow tr1 = new TableRow { Height = new Unit(21) };
            //// tcNumeroBobinaT1
            TextBox txtNumeroBobinaT1 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 3 };
            txtNumeroBobinaT1.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaT1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaT1.Controls.Add(txtNumeroBobinaT1);
            //// tcProductoT1
            DropDownList drpProductoT1 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoT1.Font.Size = new FontUnit(8);
            drpProductoT1.DataSource = _productos;
            drpProductoT1.DataTextField = "codigoProducto";
            drpProductoT1.DataValueField = "id";
            drpProductoT1.DataBind();
            drpProductoT1.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoT1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoT1.Controls.Add(drpProductoT1);
            //// tcHoraInicioT1
            TextBox txtHoraInicioT1 = new TextBox { ID = "txtHoraInicioT1" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioT1.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioT1 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioT1" + i,
                                                                                                              Mask = "99:99",
                                                                                                              MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioT1" + i
            };
            RegularExpressionValidator valHoraInicioT1 = new RegularExpressionValidator
            {
                ID = "valHoraInicioT1" + i,
                ControlToValidate = "txtHoraInicioT1" + i,
                                                                                        ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                                                                                        ErrorMessage = "*",
                                                                                        SetFocusOnError = true };
            TableCell tcHoraInicioT1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioT1.Controls.Add(txtHoraInicioT1);
            tcHoraInicioT1.Controls.Add(mskHoraInicioT1);
            tcHoraInicioT1.Controls.Add(valHoraInicioT1);
            //// tcHoraFinT1
            TextBox txtHoraFinT1 = new TextBox { ID = "txtHoraFinT1" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinT1.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinT1 = new AjaxControlToolkit.MaskedEditExtender {
                ID = "mskHoraFinT1" + i,
                                                                                                           Mask = "99:99",
                                                                                                           MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinT1" + i
            };
            RegularExpressionValidator valHoraFinT1 = new RegularExpressionValidator
            {
                ID = "valHoraFinT1" + i,
                ControlToValidate = "txtHoraFinT1" + i,
                                                                                     ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                                                                                     ErrorMessage = "*",
                                                                                     SetFocusOnError = true };
            TableCell tcHoraFinT1 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinT1.Controls.Add(txtHoraFinT1);
            tcHoraFinT1.Controls.Add(mskHoraFinT1);
            tcHoraFinT1.Controls.Add(valHoraFinT1);
            //// tcMedicion1T1
            TextBox txtMedicion1T1 = new TextBox { ID = "txtMedicion1T1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion1T1.Style.Add("text-align", "center");
            txtMedicion1T1.Attributes.Add("OnKeyPress", "txtT1_KeyPress('" + txtMedicion1T1.ID + "')");
            txtMedicion1T1.Attributes.Add("onblur", "txtT1_Blur('" + txtMedicion1T1.ID + "')");
            //txtMedicion1T1.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion1T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion1T1.Controls.Add(txtMedicion1T1);
            //// tcMedicion2T1
            TextBox txtMedicion2T1 = new TextBox { ID = "txtMedicion2T1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion2T1.Style.Add("text-align", "center");
            txtMedicion2T1.Attributes.Add("OnKeyPress", "txtT1_KeyPress('" + txtMedicion2T1.ID + "')");
            txtMedicion2T1.Attributes.Add("onblur", "txtT1_Blur('" + txtMedicion2T1.ID + "')");
            //txtMedicion2T1.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion2T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion2T1.Controls.Add(txtMedicion2T1);
            //// tcMedicion3T1
            TextBox txtMedicion3T1 = new TextBox { ID = "txtMedicion3T1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion3T1.Style.Add("text-align", "center");
            txtMedicion3T1.Attributes.Add("OnKeyPress", "txtT1_KeyPress('" + txtMedicion3T1.ID + "')");
            txtMedicion3T1.Attributes.Add("onblur", "txtT1_Blur('" + txtMedicion3T1.ID + "')");
            //txtMedicion3T1.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion3T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion3T1.Controls.Add(txtMedicion3T1);
            //// tcMedicion4T1
            TextBox txtMedicion4T1 = new TextBox { ID = "txtMedicion4T1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion4T1.Style.Add("text-align", "center");
            txtMedicion4T1.Attributes.Add("OnKeyPress", "txtT1_KeyPress('" + txtMedicion4T1.ID + "')");
            txtMedicion4T1.Attributes.Add("onblur", "txtT1_Blur('" + txtMedicion4T1.ID + "')");
            //txtMedicion4T1.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion4T1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion4T1.Controls.Add(txtMedicion4T1);
            //// tcEspesorPromedioT1
            TextBox txtEspesorPromedioT1 = new TextBox { ID = "txtEspesorPromedioT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None, ReadOnly = true };
            txtEspesorPromedioT1.Style.Add("text-align", "center");
            TableCell tcEspesorPromedioT1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorPromedioT1.Controls.Add(txtEspesorPromedioT1);
            //// tcAnchoT1
            TextBox txtAnchoT1 = new TextBox { ID = "txtAnchoT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoT1.Style.Add("text-align", "center");
            txtAnchoT1.Attributes.Add("onblur", "txtAnchoT1_Blur('" + txtAnchoT1.ID + "')");
            TableCell tcAnchoT1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoT1.Controls.Add(txtAnchoT1);
            //// tcVelocidadPromedioT1
            TextBox txtVelocidadPromedioT1 = new TextBox { ID = "txtVelocidadPromedioT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtVelocidadPromedioT1.Style.Add("text-align", "center");
            txtVelocidadPromedioT1.Attributes.Add("onblur", "txtVelocidadPromedioT1_Blur('" + txtVelocidadPromedioT1.ID + "')");
            TableCell tcVelocidadPromedioT1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcVelocidadPromedioT1.Controls.Add(txtVelocidadPromedioT1);
            //// tcDiametroT1
            TextBox txtDiametroT1 = new TextBox { ID = "txtDiametroT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtDiametroT1.Style.Add("text-align", "center");
            txtDiametroT1.Attributes.Add("onblur", "txtDiametroT1_Blur('" + txtDiametroT1.ID + "')");
            TableCell tcDiametroT1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcDiametroT1.Controls.Add(txtDiametroT1);
            //// tcTiempoDeFabricacionT1
            TextBox txtTiempoDeFabricacionT1 = new TextBox { ID = "txtTiempoDeFabricacionT1" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtTiempoDeFabricacionT1.Style.Add("text-align", "center");
            txtTiempoDeFabricacionT1.Attributes.Add("onblur", "txtTiempoDeFabricacionT1_Blur('" + txtTiempoDeFabricacionT1.ID + "')");
            TableCell tcTiempoDeFabricacionT1 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcTiempoDeFabricacionT1.Controls.Add(txtTiempoDeFabricacionT1);
            
            tr1.Cells.AddRange(new TableCell[] { tcNumeroBobinaT1,
                                                 tcProductoT1,
                                                 tcHoraInicioT1,
                                                 tcHoraFinT1,
                                                 tcMedicion1T1,
                                                 tcMedicion2T1,
                                                 tcMedicion3T1,
                                                 tcMedicion4T1,
                                                 tcEspesorPromedioT1,
                                                 tcAnchoT1,
                                                 tcVelocidadPromedioT1,
                                                 tcDiametroT1,
                                                 tcTiempoDeFabricacionT1
                                                  });
            tblLaminacionTurno1.Rows.Add(tr1);
            #endregion
            #region tblLaminacionTurno2
            TableRow tr2 = new TableRow { Height = new Unit(21) };
            //// tcNumeroBobinaT2
            TextBox txtNumeroBobinaT2 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 3 };
            txtNumeroBobinaT2.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaT2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaT2.Controls.Add(txtNumeroBobinaT2);
            //// tcProductoT2
            DropDownList drpProductoT2 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoT2.Font.Size = new FontUnit(8);
            drpProductoT2.DataSource = _productos;
            drpProductoT2.DataTextField = "codigoProducto";
            drpProductoT2.DataValueField = "id";
            drpProductoT2.DataBind();
            drpProductoT2.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoT2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoT2.Controls.Add(drpProductoT2);
            //// tcHoraInicioT2
            TextBox txtHoraInicioT2 = new TextBox { ID = "txtHoraInicioT2" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioT2.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioT2 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioT2" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioT2" + i
            };
            RegularExpressionValidator valHoraInicioT2 = new RegularExpressionValidator
            {
                ID = "valHoraInicioT2" + i,
                ControlToValidate = "txtHoraInicioT2" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraInicioT2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioT2.Controls.Add(txtHoraInicioT2);
            tcHoraInicioT2.Controls.Add(mskHoraInicioT2);
            tcHoraInicioT2.Controls.Add(valHoraInicioT2);
            //// tcHoraFinT2
            TextBox txtHoraFinT2 = new TextBox { ID = "txtHoraFinT2" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinT2.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinT2 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraFinT2" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinT2" + i
            };
            RegularExpressionValidator valHoraFinT2 = new RegularExpressionValidator
            {
                ID = "valHoraFinT2" + i,
                ControlToValidate = "txtHoraFinT2" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraFinT2 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinT2.Controls.Add(txtHoraFinT2);
            tcHoraFinT2.Controls.Add(mskHoraFinT2);
            tcHoraFinT2.Controls.Add(valHoraFinT2);
            //// tcMedicion1T2
            TextBox txtMedicion1T2 = new TextBox { ID = "txtMedicion1T2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion1T2.Style.Add("text-align", "center");
            txtMedicion1T2.Attributes.Add("OnKeyPress", "txtT2_KeyPress('" + txtMedicion1T2.ID + "')");
            txtMedicion1T2.Attributes.Add("onblur", "txtT2_Blur('" + txtMedicion1T2.ID + "')");
            //txtMedicion1T2.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion1T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion1T2.Controls.Add(txtMedicion1T2);
            //// tcMedicion2T2
            TextBox txtMedicion2T2 = new TextBox { ID = "txtMedicion2T2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion2T2.Style.Add("text-align", "center");
            txtMedicion2T2.Attributes.Add("OnKeyPress", "txtT2_KeyPress('" + txtMedicion2T2.ID + "')");
            txtMedicion2T2.Attributes.Add("onblur", "txtT2_Blur('" + txtMedicion2T2.ID + "')");
            //txtMedicion2T2.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion2T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion2T2.Controls.Add(txtMedicion2T2);
            //// tcMedicion3T2
            TextBox txtMedicion3T2 = new TextBox { ID = "txtMedicion3T2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion3T2.Style.Add("text-align", "center");
            txtMedicion3T2.Attributes.Add("OnKeyPress", "txtT2_KeyPress('" + txtMedicion3T2.ID + "')");
            txtMedicion3T2.Attributes.Add("onblur", "txtT2_Blur('" + txtMedicion3T2.ID + "')");
            //txtMedicion3T2.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion3T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion3T2.Controls.Add(txtMedicion3T2);
            //// tcMedicion4T2
            TextBox txtMedicion4T2 = new TextBox { ID = "txtMedicion4T2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion4T2.Style.Add("text-align", "center");
            txtMedicion4T2.Attributes.Add("OnKeyPress", "txtT2_KeyPress('" + txtMedicion4T2.ID + "')");
            txtMedicion4T2.Attributes.Add("onblur", "txtT2_Blur('" + txtMedicion4T2.ID + "')");
            //txtMedicion4T2.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion4T2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion4T2.Controls.Add(txtMedicion4T2);
            //// tcEspesorPromedioT2
            TextBox txtEspesorPromedioT2 = new TextBox { ID = "txtEspesorPromedioT2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None, ReadOnly = true };
            txtEspesorPromedioT2.Style.Add("text-align", "center");
            TableCell tcEspesorPromedioT2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorPromedioT2.Controls.Add(txtEspesorPromedioT2);
            //// tcAnchoT2
            TextBox txtAnchoT2 = new TextBox { ID = "txtAnchoT2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoT2.Style.Add("text-align", "center");
            txtAnchoT2.Attributes.Add("onblur", "txtAnchoT2_Blur('" + txtAnchoT2.ID + "')");
            TableCell tcAnchoT2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoT2.Controls.Add(txtAnchoT2);
            //// tcVelocidadPromedioT2
            TextBox txtVelocidadPromedioT2 = new TextBox { ID = "txtVelocidadPromedioT2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtVelocidadPromedioT2.Style.Add("text-align", "center");
            txtVelocidadPromedioT2.Attributes.Add("onblur", "txtVelocidadPromedioT2_Blur('" + txtVelocidadPromedioT2.ID + "')");
            TableCell tcVelocidadPromedioT2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcVelocidadPromedioT2.Controls.Add(txtVelocidadPromedioT2);
            //// tcDiametroT2
            TextBox txtDiametroT2 = new TextBox { ID = "txtDiametroT2" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtDiametroT2.Style.Add("text-align", "center");
            txtDiametroT2.Attributes.Add("OnKeyPress", "txtT2_KeyPress('" + txtDiametroT2.ID + "')");
            TableCell tcDiametroT2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcDiametroT2.Controls.Add(txtDiametroT2);
            //// tcTiempoDeFabricacionT2
            TextBox txtTiempoDeFabricacionT2 = new TextBox { Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtTiempoDeFabricacionT2.Style.Add("text-align", "center");
            TableCell tcTiempoDeFabricacionT2 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcTiempoDeFabricacionT2.Controls.Add(txtTiempoDeFabricacionT2);

            tr2.Cells.AddRange(new TableCell[] { tcNumeroBobinaT2,
                                                 tcProductoT2,
                                                 tcHoraInicioT2,
                                                 tcHoraFinT2,
                                                 tcMedicion1T2,
                                                 tcMedicion2T2,
                                                 tcMedicion3T2,
                                                 tcMedicion4T2,
                                                 tcEspesorPromedioT2,
                                                 tcAnchoT2,
                                                 tcVelocidadPromedioT2,
                                                 tcDiametroT2,
                                                 tcTiempoDeFabricacionT2
                                                  });
            tblLaminacionTurno2.Rows.Add(tr2);
            #endregion
            #region tblLaminacionTurno3
            TableRow tr3 = new TableRow { Height = new Unit(21) };
            //// tcNumeroBobinaT3
            TextBox txtNumeroBobinaT3 = new TextBox { Width = new Unit(25), BorderStyle = BorderStyle.None, MaxLength = 3 };
            txtNumeroBobinaT3.Style.Add("text-align", "center");
            TableCell tcNumeroBobinaT3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcNumeroBobinaT3.Controls.Add(txtNumeroBobinaT3);
            //// tcProductoT3
            DropDownList drpProductoT3 = new DropDownList { BorderStyle = BorderStyle.None };
            drpProductoT3.Font.Size = new FontUnit(8);
            drpProductoT3.DataSource = _productos;
            drpProductoT3.DataTextField = "codigoProducto";
            drpProductoT3.DataValueField = "id";
            drpProductoT3.DataBind();
            drpProductoT3.Items.Insert(0, new ListItem("Seleccione..."));
            TableCell tcProductoT3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcProductoT3.Controls.Add(drpProductoT3);
            //// tcHoraInicioT3
            TextBox txtHoraInicioT3 = new TextBox { ID = "txtHoraInicioT3" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraInicioT3.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraInicioT3 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraInicioT3" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraInicioT3" + i
            };
            RegularExpressionValidator valHoraInicioT3 = new RegularExpressionValidator
            {
                ID = "valHoraInicioT3" + i,
                ControlToValidate = "txtHoraInicioT3" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraInicioT3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraInicioT3.Controls.Add(txtHoraInicioT3);
            tcHoraInicioT3.Controls.Add(mskHoraInicioT3);
            tcHoraInicioT3.Controls.Add(valHoraInicioT3);
            //// tcHoraFinT3
            TextBox txtHoraFinT3 = new TextBox { ID = "txtHoraFinT3" + i, Width = new Unit(35), BorderStyle = BorderStyle.None };
            txtHoraFinT3.Style.Add("text-align", "center");
            AjaxControlToolkit.MaskedEditExtender mskHoraFinT3 = new AjaxControlToolkit.MaskedEditExtender
            {
                ID = "mskHoraFinT3" + i,
                Mask = "99:99",
                MaskType = AjaxControlToolkit.MaskedEditType.Time,
                TargetControlID = "txtHoraFinT3" + i
            };
            RegularExpressionValidator valHoraFinT3 = new RegularExpressionValidator
            {
                ID = "valHoraFinT3" + i,
                ControlToValidate = "txtHoraFinT3" + i,
                ValidationExpression = "([01]?[0-9]|2[0-3]):[0-5][0-9]",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcHoraFinT3 = new TableCell { BorderWidth = new Unit(1), Wrap = false };
            tcHoraFinT3.Controls.Add(txtHoraFinT3);
            tcHoraFinT3.Controls.Add(mskHoraFinT3);
            tcHoraFinT3.Controls.Add(valHoraFinT3);
            //// tcMedicion1T3
            TextBox txtMedicion1T3 = new TextBox { ID = "txtMedicion1T3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion1T3.Style.Add("text-align", "center");
            txtMedicion1T3.Attributes.Add("OnKeyPress", "txtT3_KeyPress('" + txtMedicion1T3.ID + "')");
            txtMedicion1T3.Attributes.Add("onblur", "txtT3_Blur('" + txtMedicion1T3.ID + "')");
            //txtMedicion1T3.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion1T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion1T3.Controls.Add(txtMedicion1T3);
            //// tcMedicion2T3
            TextBox txtMedicion2T3 = new TextBox { ID = "txtMedicion2T3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion2T3.Style.Add("text-align", "center");
            txtMedicion2T3.Attributes.Add("OnKeyPress", "txtT3_KeyPress('" + txtMedicion2T3.ID + "')");
            txtMedicion2T3.Attributes.Add("onblur", "txtT3_Blur('" + txtMedicion2T3.ID + "')");
            //txtMedicion2T3.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion2T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion2T3.Controls.Add(txtMedicion2T3);
            //// tcMedicion3T3
            TextBox txtMedicion3T3 = new TextBox { ID = "txtMedicion3T3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion3T3.Style.Add("text-align", "center");
            txtMedicion3T3.Attributes.Add("OnKeyPress", "txtT3_KeyPress('" + txtMedicion3T3.ID + "')");
            txtMedicion3T3.Attributes.Add("onblur", "txtT3_Blur('" + txtMedicion3T3.ID + "')");
            //txtMedicion3T3.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion3T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion3T3.Controls.Add(txtMedicion3T3);
            //// tcMedicion4T3
            TextBox txtMedicion4T3 = new TextBox { ID = "txtMedicion4T3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtMedicion4T3.Style.Add("text-align", "center");
            txtMedicion4T3.Attributes.Add("OnKeyPress", "txtT3_KeyPress('" + txtMedicion4T3.ID + "')");
            txtMedicion4T3.Attributes.Add("onblur", "txtT3_Blur('" + txtMedicion4T3.ID + "')");
            //txtMedicion4T3.TextChanged += txtMedicion_TextChanged;
            TableCell tcMedicion4T3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcMedicion4T3.Controls.Add(txtMedicion4T3);
            //// tcEspesorPromedioT3
            TextBox txtEspesorPromedioT3 = new TextBox { ID = "txtEspesorPromedioT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None, AutoPostBack = true };
            txtEspesorPromedioT3.Style.Add("text-align", "center");
            TableCell tcEspesorPromedioT3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcEspesorPromedioT3.Controls.Add(txtEspesorPromedioT3);
            //// tcAnchoT3
            TextBox txtAnchoT3 = new TextBox { ID = "txtAnchoT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtAnchoT3.Style.Add("text-align", "center");
            txtAnchoT3.Attributes.Add("onblur", "txtAnchoT3_Blur('" + txtAnchoT3.ID + "')");
            TableCell tcAnchoT3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcAnchoT3.Controls.Add(txtAnchoT3);
            //// tcVelocidadPromedioT3
            TextBox txtVelocidadPromedioT3 = new TextBox { ID = "txtVelocidadPromedioT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtVelocidadPromedioT3.Style.Add("text-align", "center");
            txtVelocidadPromedioT3.Attributes.Add("onblur", "txtVelocidadPromedioT3_Blur('" + txtVelocidadPromedioT3.ID + "')");
            TableCell tcVelocidadPromedioT3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcVelocidadPromedioT3.Controls.Add(txtVelocidadPromedioT3);
            //// tcDiametroT3
            TextBox txtDiametroT3 = new TextBox { ID = "txtDiametroT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtDiametroT3.Style.Add("text-align", "center");
            txtDiametroT1.Attributes.Add("onblur", "txtDiametroT1_Blur('" + txtDiametroT1.ID + "')");
            TableCell tcDiametroT3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcDiametroT3.Controls.Add(txtDiametroT3);
            //// tcTiempoDeFabricacionT3
            TextBox txtTiempoDeFabricacionT3 = new TextBox { ID = "txtTiempoDeFabricacionT3" + i.ToString(), Width = new Unit(50), BorderStyle = BorderStyle.None };
            txtTiempoDeFabricacionT3.Style.Add("text-align", "center");
            txtTiempoDeFabricacionT3.Attributes.Add("onblur", "txtTiempoDeFabricacionT3_Blur('" + txtTiempoDeFabricacionT3.ID + "')");
            TableCell tcTiempoDeFabricacionT3 = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false };
            tcTiempoDeFabricacionT3.Controls.Add(txtTiempoDeFabricacionT3);

            tr3.Cells.AddRange(new TableCell[] { tcNumeroBobinaT3,
                                                 tcProductoT3,
                                                 tcHoraInicioT3,
                                                 tcHoraFinT3,
                                                 tcMedicion1T3,
                                                 tcMedicion2T3,
                                                 tcMedicion3T3,
                                                 tcMedicion4T3,
                                                 tcEspesorPromedioT3,
                                                 tcAnchoT3,
                                                 tcVelocidadPromedioT3,
                                                 tcDiametroT3,
                                                 tcTiempoDeFabricacionT3
                                                  });
            tblLaminacionTurno3.Rows.Add(tr3);
            #endregion
        }

        //List<proMateriaPrima> _materiasPrima = MetodosMateriaPrima.ObtenerTodos(conZupla);
        List<invTipoMateriaPrima> _materiasPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        #region tblMateriaPrimaT1
        for (int i = 0; i < 15; i++)
        {
            //// tcMateriaPrimaT1
            DropDownList drpMateriaPrimaT1 = new DropDownList { BorderStyle = BorderStyle.None };
            drpMateriaPrimaT1.Font.Size = new FontUnit(8);
            drpMateriaPrimaT1.Items.Add("Seleccione...");
            CargarTiposDeMateriaPrima(ref drpMateriaPrimaT1, _materiasPrima);
            //foreach (proMateriaPrima _materiaPrima in _materiasPrima)
            //{
            //    drpMateriaPrimaT1.Items.Add(new ListItem { Text = _materiaPrima.CodigoMateriaPrima, Value = _materiaPrima.Id.ToString() });
            //}
            TableCell tcMateriaPrimaT1 = new TableCell { BorderWidth = new Unit(1) };
            tcMateriaPrimaT1.Controls.Add(drpMateriaPrimaT1);
            //// tcNLoteT1
            TextBox txtNLoteT1 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(105) };
            txtNLoteT1.Font.Size = new FontUnit(8);
            txtNLoteT1.Style.Add("text-align", "center");
            TableCell tcNLoteT1 = new TableCell { BorderWidth = new Unit(1) };
            tcNLoteT1.Controls.Add(txtNLoteT1);
            //// tcSacosT1
            TextBox txtSacosT1 = new TextBox { ID = "txtSacosT1" + i.ToString(), BorderStyle = BorderStyle.None, Width = new Unit(20) };
            txtSacosT1.Font.Size = new FontUnit(8);
            txtSacosT1.Style.Add("text-align", "center");
            RegularExpressionValidator valSacosT1 = new RegularExpressionValidator
            {
                ID = "valSacosT1" + i.ToString(),
                ControlToValidate = "txtSacosT1" + i.ToString(),
                ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcSacosT1 = new TableCell { BorderWidth = new Unit(1) };
            tcSacosT1.Controls.Add(txtSacosT1);
            tcSacosT1.Controls.Add(valSacosT1);

            TableRow trSacosT1 = new TableRow { Height = new Unit(21) };
            trSacosT1.Cells.AddRange(new TableCell[] { tcMateriaPrimaT1,
                                                       tcNLoteT1,
                                                       tcSacosT1
            });
            tblMateriaPrimaT1.Rows.Add(trSacosT1);
        }
        #endregion
        #region tblMateriaPrimaT2
        for (int i = 0; i < 15; i++)
        {
            //// tcMateriaPrimaT2
            DropDownList drpMateriaPrimaT2 = new DropDownList { BorderStyle = BorderStyle.None };
            drpMateriaPrimaT2.Font.Size = new FontUnit(8);
            drpMateriaPrimaT2.Items.Add("Seleccione...");
            CargarTiposDeMateriaPrima(ref drpMateriaPrimaT2, _materiasPrima);
            TableCell tcMateriaPrimaT2 = new TableCell { BorderWidth = new Unit(1) };
            tcMateriaPrimaT2.Controls.Add(drpMateriaPrimaT2);
            //// tcNLoteT2
            TextBox txtNLoteT2 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(105) };
            txtNLoteT2.Font.Size = new FontUnit(8);
            txtNLoteT2.Style.Add("text-align", "center");
            TableCell tcNLoteT2 = new TableCell { BorderWidth = new Unit(1) };
            tcNLoteT2.Controls.Add(txtNLoteT2);
            //// tcSacosT2
            TextBox txtSacosT2 = new TextBox { ID = "txtSacosT2" + i.ToString(), BorderStyle = BorderStyle.None, Width = new Unit(20) };
            txtSacosT2.Font.Size = new FontUnit(8);
            txtSacosT2.Style.Add("text-align", "center");
            RegularExpressionValidator valSacosT2 = new RegularExpressionValidator
            {
                ID = "valSacosT2" + i.ToString(),
                ControlToValidate = "txtSacosT2" + i.ToString(),
                ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcSacosT2 = new TableCell { BorderWidth = new Unit(1) };
            tcSacosT2.Controls.Add(txtSacosT2);
            tcSacosT2.Controls.Add(valSacosT2);

            TableRow trSacosT2 = new TableRow { Height = new Unit(21) };
            trSacosT2.Cells.AddRange(new TableCell[] { tcMateriaPrimaT2,
                                                       tcNLoteT2,
                                                       tcSacosT2
            });
            tblMateriaPrimaT2.Rows.Add(trSacosT2);
        }
        #endregion
        #region tblMateriaPrimaT3
        for (int i = 0; i < 15; i++)
        {
            //// tcMateriaPrimaT3
            DropDownList drpMateriaPrimaT3 = new DropDownList { BorderStyle = BorderStyle.None };
            drpMateriaPrimaT3.Font.Size = new FontUnit(8);
            drpMateriaPrimaT3.Items.Add("Seleccione...");
            CargarTiposDeMateriaPrima(ref drpMateriaPrimaT3, _materiasPrima);
            TableCell tcMateriaPrimaT3 = new TableCell { BorderWidth = new Unit(1) };
            tcMateriaPrimaT3.Controls.Add(drpMateriaPrimaT3);
            //// tcNLoteT3
            TextBox txtNLoteT3 = new TextBox { BorderStyle = BorderStyle.None, Width = new Unit(105) };
            txtNLoteT3.Font.Size = new FontUnit(8);
            txtNLoteT3.Style.Add("text-align", "center");
            TableCell tcNLoteT3 = new TableCell { BorderWidth = new Unit(1) };
            tcNLoteT3.Controls.Add(txtNLoteT3);
            //// tcSacosT3
            TextBox txtSacosT3 = new TextBox { ID = "txtSacosT3" + i.ToString(), BorderStyle = BorderStyle.None, Width = new Unit(20) };
            txtSacosT3.Font.Size = new FontUnit(8);
            txtSacosT3.Style.Add("text-align", "center");
            RegularExpressionValidator valSacosT3 = new RegularExpressionValidator
            {
                ID = "valSacosT3" + i.ToString(),
                ControlToValidate = "txtSacosT3" + i.ToString(),
                ValidationExpression = @"[0-9]?[0-9](\,[0-9][0-9]?)?",
                ErrorMessage = "*",
                SetFocusOnError = true
            };
            TableCell tcSacosT3 = new TableCell { BorderWidth = new Unit(1) };
            tcSacosT3.Controls.Add(txtSacosT3);
            tcSacosT3.Controls.Add(valSacosT3);

            TableRow trSacosT3 = new TableRow { Height = new Unit(21) };
            trSacosT3.Cells.AddRange(new TableCell[] { tcMateriaPrimaT3,
                                                       tcNLoteT3,
                                                       tcSacosT3
            });
            tblMateriaPrimaT3.Rows.Add(trSacosT3);
        }
        #endregion
    }

    private void CargarTiposDeMateriaPrima(ref DropDownList pDrpMateriaPrima, List<invTipoMateriaPrima> pMateriasPrima)
    {
        foreach (invTipoMateriaPrima _materiaPrima in pMateriasPrima)
        {
            pDrpMateriaPrima.Items.Add(new ListItem { Text = _materiaPrima.CodigoTipoMateriaPrima, Value = _materiaPrima.Id.ToString() });
        }
    }

    void txtMedicion_TextChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TextBox)sender).Parent.Parent;
        int _indiceDeColumna = tr.Cells.GetCellIndex((TableCell)((Control)sender).Parent);
        if (((TextBox)sender).ID.Contains("txtMedicion1T"))
        {
            ((TextBox)tr.Cells[5].Controls[0]).Text = ((TextBox)tr.Cells[4].Controls[0]).Text;
            ((TextBox)tr.Cells[6].Controls[0]).Text = ((TextBox)tr.Cells[4].Controls[0]).Text;
            ((TextBox)tr.Cells[7].Controls[0]).Text = ((TextBox)tr.Cells[4].Controls[0]).Text;
        }

        ((TextBox)tr.Cells[8].Controls[0]).Text = string.Format("{0:n2}", CalcularEspesorPromedio(tr));
        ((TextBox)tr.Cells[_indiceDeColumna + 1].Controls[0]).Focus();
    }

    private decimal CalcularEspesorPromedio(TableRow pTr)
    {
        decimal _cantidadDeMediciones = (((TextBox)pTr.Cells[4].Controls[0]).Text != "" ? 1 : 0) +
                                        (((TextBox)pTr.Cells[5].Controls[0]).Text != "" ? 1 : 0) +
                                        (((TextBox)pTr.Cells[6].Controls[0]).Text != "" ? 1 : 0) +
                                        (((TextBox)pTr.Cells[7].Controls[0]).Text != "" ? 1 : 0);
        decimal _sumaDeMediciones = (((TextBox)pTr.Cells[4].Controls[0]).Text != "" ? decimal.Parse(((TextBox)pTr.Cells[4].Controls[0]).Text) : 0) +
                                    (((TextBox)pTr.Cells[5].Controls[0]).Text != "" ? decimal.Parse(((TextBox)pTr.Cells[5].Controls[0]).Text) : 0) +
                                    (((TextBox)pTr.Cells[6].Controls[0]).Text != "" ? decimal.Parse(((TextBox)pTr.Cells[6].Controls[0]).Text) : 0) +
                                    (((TextBox)pTr.Cells[7].Controls[0]).Text != "" ? decimal.Parse(((TextBox)pTr.Cells[7].Controls[0]).Text) : 0);

        return _cantidadDeMediciones > 0 ? _sumaDeMediciones / _cantidadDeMediciones : 0;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            //// verifica si tiene permisos para eliminar
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
            if (_usuario != null && _usuario.LaminacionPP.Substring(1, 1) != "1")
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

            if(_produccionBobinasT1.Usuario  == "" || _produccionBobinasT2.Usuario == "" || _produccionBobinasT3.Usuario == "")
            {
                lblInfo.Text = "No se puede actualizar la información. Informe de este error al Analista de Sistemas. [Presentación]";
                lblInfo.ForeColor = Color.Red;

                return;
            }

            if (_produccionBobinasT1.Id == 0)
            {
                _produccionBobinasT1.Molido = txtMolidoT1.Text != "" ? decimal.Parse(txtMolidoT1.Text) : (decimal?)null;
                _produccionBobinasT1.Virgen = txtVirgenT1.Text != "" ? decimal.Parse(txtVirgenT1.Text) : (decimal?)null;
                if (drpOperadorT1.SelectedIndex > 0)
                {
                    _produccionBobinasT1.IdOperador = int.Parse(drpOperadorT1.SelectedValue);
                    if (MetodosProduccionBobinas.Insertar(_produccionBobinasT1, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno1, tblMateriaPrimaT1, _produccionBobinasT1);
                        _algunTurnoGuardado = true;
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
                _produccionBobinasT2.Molido = txtMolidoT2.Text != "" ? decimal.Parse(txtMolidoT2.Text) : (decimal?)null;
                _produccionBobinasT2.Virgen = txtVirgenT2.Text != "" ? decimal.Parse(txtVirgenT2.Text) : (decimal?)null;
                if (drpOperadorT2.SelectedIndex > 0)
                {
                    _produccionBobinasT2.IdOperador = int.Parse(drpOperadorT2.SelectedValue);
                    if (MetodosProduccionBobinas.Insertar(_produccionBobinasT2, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno2, tblMateriaPrimaT2, _produccionBobinasT2);
                        _algunTurnoGuardado = true;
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
                _produccionBobinasT3.Molido = txtMolidoT3.Text != "" ? decimal.Parse(txtMolidoT3.Text) : (decimal?)null;
                _produccionBobinasT3.Virgen = txtVirgenT3.Text != "" ? decimal.Parse(txtVirgenT3.Text) : (decimal?)null;
                if (drpOperadorT3.SelectedIndex > 0)
                {
                    _produccionBobinasT3.IdOperador = int.Parse(drpOperadorT3.SelectedValue);
                    if (MetodosProduccionBobinas.Insertar(_produccionBobinasT3, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno3, tblMateriaPrimaT3, _produccionBobinasT3);
                        _algunTurnoGuardado = true;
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
                MetodosProduccionBobinasDetalle.BorrarPorIdProduccionBobina(_produccionBobinasT1.Id, conZupla);

                if (drpOperadorT1.SelectedIndex > 0)
                {
                    _produccionBobinasT1.IdOperador = int.Parse(drpOperadorT1.SelectedValue);
                    _produccionBobinasT1.Molido = txtMolidoT1.Text != "" ? decimal.Parse(txtMolidoT1.Text) : (decimal?)null;
                    _produccionBobinasT1.Virgen = txtVirgenT1.Text != "" ? decimal.Parse(txtVirgenT1.Text) : (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT1, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno1, tblMateriaPrimaT1, _produccionBobinasT1);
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
                MetodosProduccionBobinasDetalle.BorrarPorIdProduccionBobina(_produccionBobinasT2.Id, conZupla);

                if (drpOperadorT2.SelectedIndex > 0)
                {
                    _produccionBobinasT2.IdOperador = int.Parse(drpOperadorT2.SelectedValue);
                    _produccionBobinasT2.Molido = txtMolidoT2.Text != "" ? decimal.Parse(txtMolidoT2.Text) : (decimal?)null;
                    _produccionBobinasT2.Virgen = txtVirgenT2.Text != "" ? decimal.Parse(txtVirgenT2.Text) : (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT2, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno2, tblMateriaPrimaT2, _produccionBobinasT2);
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
                MetodosProduccionBobinasDetalle.BorrarPorIdProduccionBobina(_produccionBobinasT3.Id, conZupla);

                if (drpOperadorT3.SelectedIndex > 0)
                {
                    _produccionBobinasT3.IdOperador = int.Parse(drpOperadorT3.SelectedValue);
                    _produccionBobinasT3.Molido = txtMolidoT3.Text != "" ? decimal.Parse(txtMolidoT3.Text) : (decimal?)null;
                    _produccionBobinasT3.Virgen = txtVirgenT3.Text != "" ? decimal.Parse(txtVirgenT3.Text) : (decimal?)null;
                    if (MetodosProduccionBobinas.Actualizar(_produccionBobinasT3, conZupla))
                    {
                        GuardarTurno(tblLaminacionTurno3, tblMateriaPrimaT3, _produccionBobinasT3);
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
        }
        catch (Exception ex)
        {
            lblInfo.Text = "Por favor envíe este mensaje al Analista de Sistemas. [" + ex.Message + "]";
            lblInfo.ForeColor = Color.Red;
        }
    }

    private void GuardarTurno(Table pTablaLaminacion, Table pTablaMateriaPrima, proProduccionBobinas pProduccionBobinas)
    {
        pProduccionBobinas.Id = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(pProduccionBobinas, conZupla).Id;

        for (int i = 1; i < pTablaLaminacion.Rows.Count; i++)
        {
            if (((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text != "" &&
                ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedIndex > 0)
            {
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
                    EspesorLamina1 = ((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text != "" ?
                                       decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text) :
                                       (decimal?)null,
                    EspesorLamina2 = ((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text != "" ?
                                           decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text) :
                                           (decimal?)null,
                    EspesorLamina3 = ((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text) :
                                               (decimal?)null,
                    EspesorLamina4 = ((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text) :
                                               (decimal?)null,
                    Ancho = ((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text != "" ?
                            decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text) :
                            (decimal?)null,
                    VelocidadPromedio = ((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text) :
                                               (decimal?)null,
                    Diametro = ((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text) :
                                               (decimal?)null,
                    TiempoFabricacion = ((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text != "" ?
                                               decimal.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text) :
                                               (decimal?)null,
                    CodigoBobina = DateTime.Now.ToString("yyyyMMddHHmmssff")
                    //CodigoBobina = string.Format("{0}-{1}-{2}-{3}",
                    //                                pProduccionBobinas.Id,
                    //                                int.Parse(((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedValue),
                    //                                int.Parse(((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text),
                    //                                "")
                };

                MetodosProduccionBobinasDetalle.Insertar(_produccionBobinasDetalle, conZupla);
            }
        }

        MetodosProduccionBobinasMateriaPrima.BorrarPorIdProduccionBobina(pProduccionBobinas.Id, conZupla);
        for (int i = 2; i < pTablaMateriaPrima.Rows.Count; i++)
        {
            if (((DropDownList)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).SelectedIndex > 0)
            {
                invLote _lote = MetodosLote.BuscarPorNumero(((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text, conZupla);

                if (_lote == null)
                    MetodosLote.Insertar(
                        new invLote
                        {
                            NumeroLote = ((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        },
                        conZupla);

                proProduccionBobinasMateriaPrima _produccionMateriaPrima = new proProduccionBobinasMateriaPrima
                {
                    IdProduccionBobina = pProduccionBobinas.Id,
                    IdMateriaPrima = int.Parse(((DropDownList)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).SelectedValue),
                    IdLote = MetodosLote.BuscarPorNumero(((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text, conZupla).Id,
                    NumeroDeLote = ((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text,
                    Sacos = decimal.Parse(((TextBox)pTablaMateriaPrima.Rows[i].Cells[2].Controls[0]).Text)
                };

                MetodosProduccionBobinasMateriaPrima.Insertar(_produccionMateriaPrima, conZupla);
            }
        }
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
                CargarAcordeonTurno(acoTurno1, tblLaminacionTurno1, tblMateriaPrimaT1, _produccion, drpOperadorT1);
            else if (_produccion.IdTurno == 3)
                CargarAcordeonTurno(acoTurno2, tblLaminacionTurno2, tblMateriaPrimaT2, _produccion, drpOperadorT2);
            else if (_produccion.IdTurno == 4)
                CargarAcordeonTurno(acoTurno3, tblLaminacionTurno3, tblMateriaPrimaT3, _produccion, drpOperadorT3);
        }
    }

    private void CargarAcordeonTurno(AjaxControlToolkit.AccordionPane pAcoTurno, Table pTablaLaminacion, Table pTablaMateriaPrima, proProduccionBobinas _produccion, DropDownList pDrpOperador)
    {
        pAcoTurno.ToolTip = _produccion.Id.ToString();
        pDrpOperador.SelectedIndex = _produccion.IdOperador > 0 ?
            pDrpOperador.Items.IndexOf(pDrpOperador.Items.FindByValue(_produccion.IdOperador.ToString())) :
            0;
        pDrpOperador.BackColor = _produccion.IdOperador > 0 ? Color.FromName("0") : Color.LightSalmon;
        if (pTablaMateriaPrima.ID.Contains("T1"))
        {
            txtMolidoT1.Text = _produccion.Molido.HasValue ? _produccion.Molido.Value.ToString() : "";
            txtVirgenT1.Text = _produccion.Virgen.HasValue ? _produccion.Virgen.Value.ToString() : "";
        }
        else if (pTablaMateriaPrima.ID.Contains("T2"))
        {
            txtMolidoT2.Text = _produccion.Molido.HasValue ? _produccion.Molido.Value.ToString() : "";
            txtVirgenT2.Text = _produccion.Virgen.HasValue ? _produccion.Virgen.Value.ToString() : "";
        }
        else if (pTablaMateriaPrima.ID.Contains("T3"))
        {
            txtMolidoT3.Text = _produccion.Molido.HasValue ? _produccion.Molido.Value.ToString() : "";
            txtVirgenT3.Text = _produccion.Virgen.HasValue ? _produccion.Virgen.Value.ToString() : "";
        }

        List<proProduccionBobinasDetalle> _produccionBobinaDetalles = MetodosProduccionBobinasDetalle.Buscar(_produccion.Id, conZupla).OrderBy(pro => pro.NumeroBobina).ToList();

        int i = 1;
        foreach (proProduccionBobinasDetalle _detalle in _produccionBobinaDetalles)
        {
            ((TextBox)pTablaLaminacion.Rows[i].Cells[0].Controls[0]).Text = _detalle.NumeroBobina.Value.ToString();
            ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).Items.IndexOf(
                                                                                       ((DropDownList)pTablaLaminacion.Rows[i].Cells[1].Controls[0]).Items.FindByValue(
                                                                                             _detalle.IdProducto.Value.ToString()));
            ((TextBox)pTablaLaminacion.Rows[i].Cells[2].Controls[0]).Text = _detalle.HoraInicio.HasValue ? _detalle.HoraInicio.Value.ToString("HH:mm") : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[3].Controls[0]).Text = _detalle.HoraFin.HasValue ? _detalle.HoraFin.Value.ToString("HH:mm") : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[4].Controls[0]).Text = _detalle.EspesorLamina1.HasValue ? _detalle.EspesorLamina1.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[5].Controls[0]).Text = _detalle.EspesorLamina2.HasValue ? _detalle.EspesorLamina2.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[6].Controls[0]).Text = _detalle.EspesorLamina3.HasValue ? _detalle.EspesorLamina3.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[7].Controls[0]).Text = _detalle.EspesorLamina4.HasValue ? _detalle.EspesorLamina4.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[8].Controls[0]).Text = _detalle.EspesorLamina1.HasValue || _detalle.EspesorLamina2.HasValue ||
                                                                            _detalle.EspesorLamina3.HasValue || _detalle.EspesorLamina4.HasValue ? 
                                                                            string.Format("{0:n2}", CalcularEspesorPromedio(pTablaLaminacion.Rows[i])) : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[9].Controls[0]).Text = _detalle.Ancho.HasValue ? _detalle.Ancho.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[10].Controls[0]).Text = _detalle.VelocidadPromedio.HasValue ? _detalle.VelocidadPromedio.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[11].Controls[0]).Text = _detalle.Diametro.HasValue ? _detalle.Diametro.Value.ToString() : "";
            ((TextBox)pTablaLaminacion.Rows[i].Cells[12].Controls[0]).Text = _detalle.TiempoFabricacion.HasValue ? _detalle.TiempoFabricacion.Value.ToString() : "";

            i++;
        }

        List<proProduccionBobinasMateriaPrima> _produccionBobinaMateriaPrima = MetodosProduccionBobinasMateriaPrima.Buscar(_produccion.Id, conZupla);

        i = 2;
        foreach (proProduccionBobinasMateriaPrima _materiaPrima in _produccionBobinaMateriaPrima)//.Where(mat => mat.IdMateriaPrima == 1))
        {
            ((DropDownList)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).SelectedIndex = ((DropDownList)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).Items.IndexOf(
                                                                                                ((DropDownList)pTablaMateriaPrima.Rows[i].Cells[0].Controls[0]).Items.FindByValue(_materiaPrima.IdMateriaPrima.ToString()));
            ((TextBox)pTablaMateriaPrima.Rows[i].Cells[1].Controls[0]).Text = _materiaPrima.NumeroDeLote.ToString();
            ((TextBox)pTablaMateriaPrima.Rows[i].Cells[2].Controls[0]).Text = _materiaPrima.Sacos.ToString();

            i++;
        }
    }

    private void LimpiarControles()
    {
        drpOperadorT1.SelectedIndex = 0;
        drpOperadorT1.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno1, tblMateriaPrimaT1);
        drpOperadorT2.SelectedIndex = 0;
        drpOperadorT2.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno2, tblMateriaPrimaT2);
        drpOperadorT3.SelectedIndex = 0;
        drpOperadorT3.BackColor = Color.LightSalmon;
        LimpiarTablas(tblLaminacionTurno3, tblMateriaPrimaT3);
    }

    private void LimpiarTablas(Table pTableLaminacion, Table pTableMateriaPrima)
    {
        for (int i = 1; i < tblLaminacionTurno1.Rows.Count; i++)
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
        }

        foreach (Control _ctrl in pTableMateriaPrima.Rows[0].Cells[0].Controls)
        {
            if (_ctrl is TextBox)
                ((TextBox)_ctrl).Text = "";
        }
        for (int i = 2; i < pTableMateriaPrima.Rows.Count; i++)
        {
            ((DropDownList)pTableMateriaPrima.Rows[i].Cells[0].Controls[0]).SelectedIndex = 0;
            ((TextBox)pTableMateriaPrima.Rows[i].Cells[1].Controls[0]).Text = "";
            ((TextBox)pTableMateriaPrima.Rows[i].Cells[2].Controls[0]).Text = "";
        }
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