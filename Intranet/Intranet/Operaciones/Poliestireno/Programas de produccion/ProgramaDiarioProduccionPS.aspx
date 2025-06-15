<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaDiarioProduccionPS.aspx.cs" Inherits="Operaciones_Poliestireno_Programas_de_produccion_ProgramaDiarioProduccionPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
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
    </style>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" CellPadding="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" AutoPostBack="true" >
                    <asp:ListItem>Enero</asp:ListItem>
                    <asp:ListItem>Febrero</asp:ListItem>
                    <asp:ListItem>Marzo</asp:ListItem>
                    <asp:ListItem>Abril</asp:ListItem>
                    <asp:ListItem>Mayo</asp:ListItem>
                    <asp:ListItem>Junio</asp:ListItem>
                    <asp:ListItem>Julio</asp:ListItem>
                    <asp:ListItem>Agosto</asp:ListItem>
                    <asp:ListItem>Septiembre</asp:ListItem>
                    <asp:ListItem>Octubre</asp:ListItem>
                    <asp:ListItem>Noviembre</asp:ListItem>
                    <asp:ListItem>Diciembre</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
            <asp:TableCell>
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="11px" OnClick="btnConsultar_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    
    <div style="text-align: center;" >
        <%--<asp:CheckBox ID="chkAprobado" runat="server" Text="Aprobado:" TextAlign="Left" Font-Size="12px" AutoPostBack="true" OnCheckedChanged="chkAprobado_CheckedChanged" />--%>
        <asp:Button ID="btnAprobar" runat="server" OnClick="btnAprobar_Click" BorderStyle="OutSet" BackColor="Orange" Text="Aprobar" style="border-radius: 4px;" />
        <ajax:Accordion ID="acoSemanas" runat="server"
            HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected"
             >
            <Panes>
                <ajax:AccordionPane ID="acoSemana1" runat="server" >
                    <Header>Semana 1</Header>
                    <Content>
                        <asp:UpdatePanel ID="updSemana1" runat="server" >
                            <ContentTemplate>
                                <table style="margin: auto; background-color: aliceblue;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkTurno1Semana1" runat="server" Text="T1" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno2Semana1" runat="server" Text="T2" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno3Semana1" runat="server" Text="T3" TextAlign="Left" Font-Size="12px" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvSemana1" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" BorderStyle="None" 
                                    Font-Size="12px" ShowHeaderWhenEmpty="true" ShowFooter="true"
                                    OnRowDataBound="grvSemana_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a" >
                                            <HeaderTemplate >
                                                <asp:Table runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMaquinaSemana1" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" OnClick="btnMaquinaSemana1_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Lun</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaLunes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosLunes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasLunes" runat="server" Text='<%# Bind("cajasLunes") %>' Width="40px" Font-Size="12px" ToolTip='<%# Bind("idLunes") %>' Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoLunes" runat="server" Text='<%# Bind("idProductoLunes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalLunes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mar</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMartes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMartes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMartes" runat="server" Text='<%# Bind("cajasMartes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMartes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMartes" runat="server" Text='<%# Bind("idProductoMartes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMartes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMiercoles" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMiercoles" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMiercoles" runat="server" Text='<%# Bind("cajasMiercoles") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMiercoles") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMiercoles" runat="server" Text='<%# Bind("idProductoMiercoles") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMiercoles" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Jue</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaJueves" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosJueves" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasJueves" runat="server" Text='<%# Bind("cajasJueves") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idJueves") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoJueves" runat="server" Text='<%# Bind("idProductoJueves") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalJueves" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Vie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaViernes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosViernes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasViernes" runat="server" Text='<%# Bind("cajasViernes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idViernes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoViernes" runat="server" Text='<%# Bind("idProductoViernes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalViernes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a"
                                            FooterStyle-BackColor="#5a5a5a"
                                             >
                                            <HeaderTemplate >
                                                <asp:Table runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMaquinaSemana1" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemanaTexto" runat="server" Text="Total semana:" ForeColor="White" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table1" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblKgRequeridos" runat="server" Text="Kg. requeridos" Font-Size="12px" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalKgMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalKgSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btnAgregarMaquinaSemana1" runat="server" Text="Agregar maquina" Font-Size="12px" />
                                <ajax:ModalPopupExtender ID="modMaquinasSemana1" runat="server" PopupControlID="pnlMquinasSemana1" TargetControlID="btnAgregarMaquinaSemana1" CancelControlID="lstMaquinasSemana1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                <asp:Panel ID="pnlMquinasSemana1" runat="server" BackColor="White" >
                                    <asp:ListBox ID="lstMaquinasSemana1" runat="server" Height="200" OnSelectedIndexChanged="lstMaquinasSemana1_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Content>
                </ajax:AccordionPane>
                <ajax:AccordionPane ID="acoSemana2" runat="server" >
                    <Header>Semana 2</Header>
                    <Content>
                        <asp:UpdatePanel ID="updSemana2" runat="server" >
                            <ContentTemplate>
                                <table style="margin: auto; background-color: aliceblue;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkTurno1Semana2" runat="server" Text="T1" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno2Semana2" runat="server" Text="T2" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno3Semana2" runat="server" Text="T3" TextAlign="Left" Font-Size="12px" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvSemana2" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" BorderStyle="None" 
                                    Font-Size="12px" ShowHeaderWhenEmpty="true" ShowFooter="true"
                                    OnRowDataBound="grvSemana_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table2" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMaquinaSemana2" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" OnClick="btnMaquinaSemana2_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Lun</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaLunes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosLunes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasLunes" runat="server" Text='<%# Bind("cajasLunes") %>' Width="40px" Font-Size="12px" ToolTip='<%# Bind("idLunes") %>' Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoLunes" runat="server" Text='<%# Bind("idProductoLunes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalLunes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mar</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMartes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMartes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMartes" runat="server" Text='<%# Bind("cajasMartes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMartes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMartes" runat="server" Text='<%# Bind("idProductoMartes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMartes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMiercoles" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMiercoles" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMiercoles" runat="server" Text='<%# Bind("cajasMiercoles") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMiercoles") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMiercoles" runat="server" Text='<%# Bind("idProductoMiercoles") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMiercoles" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Jue</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaJueves" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosJueves" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasJueves" runat="server" Text='<%# Bind("cajasJueves") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idJueves") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoJueves" runat="server" Text='<%# Bind("idProductoJueves") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalJueves" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Vie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaViernes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosViernes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasViernes" runat="server" Text='<%# Bind("cajasViernes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idViernes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoViernes" runat="server" Text='<%# Bind("idProductoViernes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalViernes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a"
                                            FooterStyle-BackColor="#5a5a5a"
                                             >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table3" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMaquinaSemana2" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemanaTexto" runat="server" Text="Total semana:" ForeColor="White" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table1" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblKgRequeridos" runat="server" Text="Kg. requeridos" Font-Size="12px" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalKgMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalKgSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btnAgregarMaquinaSemana2" runat="server" Text="Agregar maquina" Font-Size="12px" />
                                <ajax:ModalPopupExtender ID="modMaquinasSemana2" runat="server" PopupControlID="pnlMquinasSemana2" TargetControlID="btnAgregarMaquinaSemana2" CancelControlID="lstMaquinasSemana2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                <asp:Panel ID="pnlMquinasSemana2" runat="server" BackColor="White" >
                                    <asp:ListBox ID="lstMaquinasSemana2" runat="server" Height="200" OnSelectedIndexChanged="lstMaquinasSemana2_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Content>
                </ajax:AccordionPane>
                <ajax:AccordionPane ID="acoSemana3" runat="server" >
                    <Header>Semana 3</Header>
                    <Content>
                        <asp:UpdatePanel ID="updSemana3" runat="server" >
                            <ContentTemplate>
                                <table style="margin: auto; background-color: aliceblue;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkTurno1Semana3" runat="server" Text="T1" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno2Semana3" runat="server" Text="T2" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno3Semana3" runat="server" Text="T3" TextAlign="Left" Font-Size="12px" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvSemana3" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" BorderStyle="None" 
                                    Font-Size="12px" ShowHeaderWhenEmpty="true" ShowFooter="true"
                                    OnRowDataBound="grvSemana_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table4" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMaquinaSemana3" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" OnClick="btnMaquinaSemana3_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Lun</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaLunes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosLunes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasLunes" runat="server" Text='<%# Bind("cajasLunes") %>' Width="40px" Font-Size="12px" ToolTip='<%# Bind("idLunes") %>' Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoLunes" runat="server" Text='<%# Bind("idProductoLunes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalLunes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mar</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMartes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMartes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMartes" runat="server" Text='<%# Bind("cajasMartes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMartes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMartes" runat="server" Text='<%# Bind("idProductoMartes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMartes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMiercoles" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMiercoles" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMiercoles" runat="server" Text='<%# Bind("cajasMiercoles") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMiercoles") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMiercoles" runat="server" Text='<%# Bind("idProductoMiercoles") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMiercoles" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Jue</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaJueves" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosJueves" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasJueves" runat="server" Text='<%# Bind("cajasJueves") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idJueves") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoJueves" runat="server" Text='<%# Bind("idProductoJueves") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalJueves" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Vie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaViernes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosViernes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasViernes" runat="server" Text='<%# Bind("cajasViernes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idViernes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoViernes" runat="server" Text='<%# Bind("idProductoViernes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalViernes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a"
                                            FooterStyle-BackColor="#5a5a5a"
                                             >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table5" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMaquinaSemana3" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemanaTexto" runat="server" Text="Total semana:" ForeColor="White" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table1" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblKgRequeridos" runat="server" Text="Kg. requeridos" Font-Size="12px" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalKgMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalKgSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btnAgregarMaquinaSemana3" runat="server" Text="Agregar maquina" Font-Size="12px" />
                                <ajax:ModalPopupExtender ID="modMaquinasSemana3" runat="server" PopupControlID="pnlMquinasSemana3" TargetControlID="btnAgregarMaquinaSemana3" CancelControlID="lstMaquinasSemana3" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                <asp:Panel ID="pnlMquinasSemana3" runat="server" BackColor="White" >
                                    <asp:ListBox ID="lstMaquinasSemana3" runat="server" Height="200" OnSelectedIndexChanged="lstMaquinasSemana3_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Content>
                </ajax:AccordionPane>
                <ajax:AccordionPane ID="acoSemana4" runat="server" >
                    <Header>Semana 4</Header>
                    <Content>
                        <asp:UpdatePanel ID="updSemana4" runat="server" >
                            <ContentTemplate>
                                <table style="margin: auto; background-color: aliceblue;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkTurno1Semana4" runat="server" Text="T1" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno2Semana4" runat="server" Text="T2" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno3Semana4" runat="server" Text="T3" TextAlign="Left" Font-Size="12px" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvSemana4" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" BorderStyle="None" 
                                    Font-Size="12px" ShowHeaderWhenEmpty="true" ShowFooter="true"
                                    OnRowDataBound="grvSemana_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table6" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMaquinaSemana4" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" OnClick="btnMaquinaSemana4_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Lun</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaLunes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosLunes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasLunes" runat="server" Text='<%# Bind("cajasLunes") %>' Width="40px" Font-Size="12px" ToolTip='<%# Bind("idLunes") %>' Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoLunes" runat="server" Text='<%# Bind("idProductoLunes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalLunes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mar</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMartes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMartes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMartes" runat="server" Text='<%# Bind("cajasMartes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMartes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMartes" runat="server" Text='<%# Bind("idProductoMartes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMartes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMiercoles" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMiercoles" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMiercoles" runat="server" Text='<%# Bind("cajasMiercoles") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMiercoles") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMiercoles" runat="server" Text='<%# Bind("idProductoMiercoles") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMiercoles" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Jue</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaJueves" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosJueves" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasJueves" runat="server" Text='<%# Bind("cajasJueves") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idJueves") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoJueves" runat="server" Text='<%# Bind("idProductoJueves") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalJueves" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Vie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaViernes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosViernes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasViernes" runat="server" Text='<%# Bind("cajasViernes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idViernes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoViernes" runat="server" Text='<%# Bind("idProductoViernes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalViernes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a"
                                            FooterStyle-BackColor="#5a5a5a"
                                             >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table7" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMaquinaSemana4" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemanaTexto" runat="server" Text="Total semana:" ForeColor="White" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table1" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblKgRequeridos" runat="server" Text="Kg. requeridos" Font-Size="12px" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalKgMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalKgSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btnAgregarMaquinaSemana4" runat="server" Text="Agregar maquina" Font-Size="12px" />
                                <ajax:ModalPopupExtender ID="modMaquinasSemana4" runat="server" PopupControlID="pnlMquinasSemana4" TargetControlID="btnAgregarMaquinaSemana4" CancelControlID="lstMaquinasSemana4" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                <asp:Panel ID="pnlMquinasSemana4" runat="server" BackColor="White" >
                                    <asp:ListBox ID="lstMaquinasSemana4" runat="server" Height="200" OnSelectedIndexChanged="lstMaquinasSemana4_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Content>
                </ajax:AccordionPane>
                <ajax:AccordionPane ID="acoSemana5" runat="server" >
                    <Header>Semana 5</Header>
                    <Content>
                        <asp:UpdatePanel ID="updSemana5" runat="server" >
                            <ContentTemplate>
                                <table style="margin: auto; background-color: aliceblue;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkTurno1Semana5" runat="server" Text="T1" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno2Semana5" runat="server" Text="T2" TextAlign="Left" Font-Size="12px" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkTurno3Semana5" runat="server" Text="T3" TextAlign="Left" Font-Size="12px" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvSemana5" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" BorderStyle="None" 
                                    Font-Size="12px" ShowHeaderWhenEmpty="true" ShowFooter="true"
                                    OnRowDataBound="grvSemana_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table8" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnMaquinaSemana5" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" OnClick="btnMaquinaSemana5_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Lun</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaLunes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosLunes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasLunes" runat="server" Text='<%# Bind("cajasLunes") %>' Width="40px" Font-Size="12px" ToolTip='<%# Bind("idLunes") %>' Enabled='<%# Eval("lunesEditable").ToString() == "0" ? false : true %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoLunes" runat="server" Text='<%# Bind("idProductoLunes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalLunes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mar</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMartes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMartes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMartes" runat="server" Text='<%# Bind("cajasMartes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("martesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMartes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMartes" runat="server" Text='<%# Bind("idProductoMartes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMartes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Mie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaMiercoles" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosMiercoles" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasMiercoles" runat="server" Text='<%# Bind("cajasMiercoles") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("miercolesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idMiercoles") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoMiercoles" runat="server" Text='<%# Bind("idProductoMiercoles") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalMiercoles" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Jue</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaJueves" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosJueves" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasJueves" runat="server" Text='<%# Bind("cajasJueves") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("juevesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idJueves") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoJueves" runat="server" Text='<%# Bind("idProductoJueves") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalJueves" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderWidth="1px" HeaderStyle-BackColor="#eeece1" ItemStyle-BorderWidth="1px"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <table style="border-spacing: 0px; padding: 0px; margin: auto;" >
                                                    <tr>
                                                        <td style="border-bottom-width: 1px; border-bottom-color: black; border-bottom-style: solid;">Vie</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="" >
                                                            <asp:Label ID="lblDiaViernes" runat="server" Text="" ></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProductosViernes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ></asp:DropDownList><asp:TextBox ID="txtCajasViernes" runat="server" Text='<%# Bind("cajasViernes") %>' Width="40px" Font-Size="12px" Enabled='<%# Eval("viernesEditable").ToString() == "0" ? false : true %>' ToolTip='<%# Bind("idViernes") %>' style="text-align: right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:Label ID="lblIdProductoViernes" runat="server" Text='<%# Bind("idProductoViernes") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalViernes" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom" 
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#5a5a5a"
                                            FooterStyle-BackColor="#5a5a5a"
                                             >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table9" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblTermoformadora" runat="server" Text="Termf. N°" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMaquinaSemana5" runat="server" Text='<%# Bind("maquina") %>' ToolTip='<%# Bind("idMaquina") %>' ForeColor="White" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemanaTexto" runat="server" Text="Total semana:" ForeColor="White" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-BorderStyle="None" HeaderStyle-VerticalAlign="Bottom"
                                            ItemStyle-BorderWidth="1px" ItemStyle-BackColor="#eeece1" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            FooterStyle-BorderWidth="1px" FooterStyle-BackColor="#eeece1" FooterStyle-HorizontalAlign="Right" >
                                            <HeaderTemplate >
                                                <asp:Table ID="Table1" runat="server" CellSpacing="0" CellPadding="0" >
                                                    <asp:TableRow></asp:TableRow>
                                                    <asp:TableRow>
                                                        <asp:TableCell BackColor="#5a5a5a" BorderWidth="1px" Width="85px" >
                                                            <asp:Label ID="lblKgRequeridos" runat="server" Text="Kg. requeridos" Font-Size="12px" ForeColor="White"></asp:Label>
                                                        </asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalKgMaquina" runat="server" Font-Size="12px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalKgSemana" runat="server" Font-Size="12px" ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Button ID="btnAgregarMaquinaSemana5" runat="server" Text="Agregar maquina" Font-Size="12px" />
                                <ajax:ModalPopupExtender ID="modMaquinasSemana5" runat="server" PopupControlID="pnlMquinasSemana5" TargetControlID="btnAgregarMaquinaSemana5" CancelControlID="lstMaquinasSemana5" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                <asp:Panel ID="pnlMquinasSemana5" runat="server" BackColor="White" >
                                    <asp:ListBox ID="lstMaquinasSemana5" runat="server" Height="200" OnSelectedIndexChanged="lstMaquinasSemana5_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Content>
                </ajax:AccordionPane>
            </Panes>
        </ajax:Accordion>
    </div>
    <br />
    <asp:UpdatePanel ID="updTotales" runat="server" >
        <ContentTemplate>
            <asp:Label ID="lblTotalCajasMesTexto" runat="server" Text="Total cajas mes:" Font-Bold="true" Font-Size="12px" ></asp:Label>
            <asp:Label ID="lblTotalCajasMes" runat="server" ></asp:Label>
            <br />
            <asp:Label ID="lblTotalKgMesTexto" runat="server" Text="Total kg requeridos mes:" Font-Bold="true" Font-Size="12px" ></asp:Label>
            <asp:Label ID="lblTotalKgMes" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <br />
    <asp:Button ID="btnGuardarPrograma" runat="server" Text="Guardar programa" OnClick="btnGuardarPrograma_Click" />&nbsp;
    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
</asp:Content>

