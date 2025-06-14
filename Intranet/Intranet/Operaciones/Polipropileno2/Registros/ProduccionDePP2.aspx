<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionDePP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Registros_ProduccionDePP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">  
        .accordion {  
            /*width: 400px;*/
        }  
          
        .accordionHeader {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #5078B3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }  
          
        .accordionHeaderSelected {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #8db4e3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }  
          
        .accordionContent {  
            /*background-color: #D3DEEF;*/
            border: 1px dashed #2F4F4F;
            border-top: none;
            padding: 5px;
            padding-top: 10px;
        }  
    </style>
    <script type="text/javascript">
        function txtCantidad_Blur(sender) {
            CambiarPuntoPorComa(sender);
        }
        
        function txtCantidadEstuche_Blur(sender) {
            CambiarPuntoPorComa(sender);
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updProduccion" runat="server" >
        <ContentTemplate>
            <ajax:TabContainer ID="tabRegistroDiarioProducicon" runat="server" style="margin:auto;" >
                <ajax:TabPanel ID="tabProduccion" runat="server" HeaderText="Registro de producción" >
                    <ContentTemplate>
                        <asp:GridView ID="grvProduccionDePP2" runat="server"
                            HorizontalAlign="Center"
                            AutoGenerateColumns="false"
                            Font-Size="12px"
                            OnRowDataBound="grvProduccionDePP2_RowDataBound"
                            HeaderStyle-BackColor="#8db4e3"
                            ShowFooter="true"
                            BorderColor="Transparent"
                             >
                            <Columns>
                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" ItemStyle-HorizontalAlign="Center"
                                    FooterStyle-BorderColor="Transparent" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" ></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" 
                                    FooterText="Total cajas" FooterStyle-HorizontalAlign="Center" FooterStyle-BackColor="LightGray" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Black" >
                                    <ItemTemplate>
                                        <asp:Label ID="btnProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" ></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="T1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" 
                                    FooterStyle-HorizontalAlign="Center" FooterStyle-BackColor="LightGray" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Black" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCajasT1" runat="server" Font-Size="11px" Text='<%# Bind("cajasT1") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        <asp:Label ID="lblIdProduccionT1" runat="server" Text='<%# Bind("idProduccionT1") %>' Visible="false" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="T2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" 
                                    FooterStyle-HorizontalAlign="Center" FooterStyle-BackColor="LightGray" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Black" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCajasT2" runat="server" Font-Size="11px" Text='<%# Bind("cajasT2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        <asp:Label ID="lblIdProduccionT2" runat="server" Text='<%# Bind("idProduccionT2") %>' Visible="false" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="T3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" 
                                    FooterStyle-HorizontalAlign="Center" FooterStyle-BackColor="LightGray" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Black" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCajasT3" runat="server" Font-Size="11px" Text='<%# Bind("cajasT3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        <asp:Label ID="lblIdProduccionT3" runat="server" Text='<%# Bind("idProduccionT3") %>' Visible="false" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total cajas" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="Black"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Black" 
                                    FooterStyle-HorizontalAlign="Center" FooterStyle-BackColor="LightGray" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Black" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalCajas" runat="server" Font-Size="11px" style="text-align: center;" BorderStyle="None" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <asp:Button ID="btnAgregarProduccion" runat="server" Text="Agregar" OnClick="btnAgregarProduccion_Click" Font-Size="11px" />
                    </ContentTemplate>
                </ajax:TabPanel>
                <ajax:TabPanel ID="tabPeso" runat="server" HeaderText="Control de calidad (PESO Caja)" Visible="false" >
                    <ContentTemplate>
                        <ajax:Accordion ID="acoTurnos" runat="server" HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected" >
                            <Panes>
                                <ajax:AccordionPane ID="acoTurno1" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO I</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno1" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurno_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="1"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquina_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno1" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno1_Click" />
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno2" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO II</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno2" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurno_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="3"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquina_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno2" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno2_Click"/>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno3" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO III</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno3" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurno_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="4"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquina_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno3" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno3_Click" />
                                    </Content>
                                </ajax:AccordionPane>
                            </Panes>
                        </ajax:Accordion>
                        <br />
                        <asp:Button ID="btnGuardarPesosPromedio" runat="server" Text="Guardar pesos promedio" Font-Size="11px" BackColor="LightGreen" OnClick="btnGuardarPesosPromedio_Click" />
                    </ContentTemplate>
                </ajax:TabPanel>
                <ajax:TabPanel ID="tabPesoEstuche" runat="server" HeaderText="Control de calidad (PESO Estuche)" >
                    <ContentTemplate>
                        <ajax:Accordion ID="acoTurnosEstuche" runat="server" HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected" >
                            <Panes>
                                <ajax:AccordionPane ID="acoTurno1Esuche" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO I</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno1Estuche" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurnoEstuche_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="1"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquinaEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProductoEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 4" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso4" runat="server" Font-Size="11px" Text='<%# Bind("peso4") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 5" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso5" runat="server" Font-Size="11px" Text='<%# Bind("peso5") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 6" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso6" runat="server" Font-Size="11px" Text='<%# Bind("peso6") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 7" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso7" runat="server" Font-Size="11px" Text='<%# Bind("peso7") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 8" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso8" runat="server" Font-Size="11px" Text='<%# Bind("peso8") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 9" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso9" runat="server" Font-Size="11px" Text='<%# Bind("peso9") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 10" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso10" runat="server" Font-Size="11px" Text='<%# Bind("peso10") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno1Estuche" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno1Estuche_Click" />
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno2Esuche" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO II</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno2Estuche" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurnoEstuche_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="3"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquinaEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProductoEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 4" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso4" runat="server" Font-Size="11px" Text='<%# Bind("peso4") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 5" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso5" runat="server" Font-Size="11px" Text='<%# Bind("peso5") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 6" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso6" runat="server" Font-Size="11px" Text='<%# Bind("peso6") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 7" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso7" runat="server" Font-Size="11px" Text='<%# Bind("peso7") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 8" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso8" runat="server" Font-Size="11px" Text='<%# Bind("peso8") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 9" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso9" runat="server" Font-Size="11px" Text='<%# Bind("peso9") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 10" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso10" runat="server" Font-Size="11px" Text='<%# Bind("peso10") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno2Estuche" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno2Estuche_Click" />
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno3Esuche" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO III</div></Header>
                                    <Content>
                                        <asp:GridView ID="grvPesoPromTurno3Estuche" runat="server"
                                            HorizontalAlign="Center"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            OnRowDataBound="grvPesoPromTurnoEstuche_RowDataBound"
                                            HeaderStyle-BackColor="#d8d8d8"
                                            ToolTip="4"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Máquina" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderColor="Transparent" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnMaquina" runat="server" Font-Size="11px" OnClick="btnMaquina_Click" Text='<%# Bind("codigoMaquina") %>' ToolTip='<%# Bind("idMaquina") %>' ></asp:LinkButton>
                                                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpMaquinaEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Producto" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterText="Total cajas" FooterStyle-BackColor="LightGray" FooterStyle-HorizontalAlign="Center" FooterStyle-BorderWidth="1px" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProducto" runat="server" Font-Size="11px" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:Label>
                                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProductoEstuche_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 1" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso1" runat="server" Font-Size="11px" Text='<%# Bind("peso1") %>' ToolTip='<%# Bind("idProduccion") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 2" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso2" runat="server" Font-Size="11px" Text='<%# Bind("peso2") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 3" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso3" runat="server" Font-Size="11px" Text='<%# Bind("peso3") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 4" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso4" runat="server" Font-Size="11px" Text='<%# Bind("peso4") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 5" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso5" runat="server" Font-Size="11px" Text='<%# Bind("peso5") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 6" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso6" runat="server" Font-Size="11px" Text='<%# Bind("peso6") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 7" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso7" runat="server" Font-Size="11px" Text='<%# Bind("peso7") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 8" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso8" runat="server" Font-Size="11px" Text='<%# Bind("peso8") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 9" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso9" runat="server" Font-Size="11px" Text='<%# Bind("peso9") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso 10" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" 
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px"
                                                    FooterStyle-BorderWidth="1px" FooterStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPeso10" runat="server" Font-Size="11px" Text='<%# Bind("peso10") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidadEstuche_Blur(this)" Width="50px" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:Button ID="btnAgregarTurno3Estuche" runat="server" Text="Agregar peso" Font-Size="11px" OnClick="btnAgregarTurno3Estuche_Click" />
                                    </Content>
                                </ajax:AccordionPane>
                            </Panes>
                        </ajax:Accordion>
                        <br />
                        <asp:Button ID="btnGuardarPesosPromedioEstuche" runat="server" Text="Guardar pesos promedio" Font-Size="11px" BackColor="LightGreen" OnClick="btnGuardarPesosPromedioEstuche_Click" />
                    </ContentTemplate>
                </ajax:TabPanel>
            </ajax:TabContainer>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>