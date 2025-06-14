<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="TransferenciaEntreAlmacenes.aspx.cs" Inherits="Inventario_MateriaPrima_TransferenciaEntreAlmacenes" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updTransferenciaEntreAlmacenes" runat="server" >
        <ContentTemplate>
            <div >
                <table style="background-color: aliceblue; text-align: center; font-size: 11px; margin: auto;" >
                <tr>
                <td>
                <table style="margin: auto;" >
                    <tr>
                        <td style="text-align: left;">
                            Fecha: <asp:TextBox ID="txtFecha" runat="server" Font-Size="11px" Width="70px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender><br /><br />
                            Turno: <asp:DropDownList ID="drpTurno" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpTurno_SelectedIndexChanged" AutoPostBack="true" BackColor="Orange" ></asp:DropDownList>
                        </td>
                        <td style="width: 300px;" ></td>
                        <td style="text-align: right;" >
                            <table>
                                <tr>
                                    <td colspan="2">
                                        N° de control: 
                                        <asp:TextBox ID="txtNumeroDeControl" runat="server" Font-Size="15px" ForeColor="Green" BackColor="LightGray" style="text-align: center;" OnTextChanged="txtNumeroDeControl_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        <%--<asp:Label ID="lblNumeroDeControl" runat="server" Font-Size="15px" ForeColor="Green" BackColor="LightGray" ></asp:Label>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Planta solicitante: 
                                    </td>
                                    <td>
                                        <asp:RadioButtonList ID="radLstPlantas" runat="server" RepeatDirection="Horizontal" BackColor="Orange" OnSelectedIndexChanged="radLstPlantas_SelectedIndexChanged" AutoPostBack="true" ></asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" >
                            <table>
                                <tr>
                                    <td>
                                        Almacen origen: <asp:DropDownList ID="drpAlmacenOrigen" runat="server" Font-Size="11px" BackColor="Orange" OnSelectedIndexChanged="drpAlmacenOrigen_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </td>
                                    <td style="width: 200px;" ></td>
                                    <td>
                                        Almacen destino: <asp:DropDownList ID="drpAlmacenDestino" runat="server" Font-Size="11px" BackColor="Orange" OnSelectedIndexChanged="drpAlmacenDestino_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <br />
                <table id="tblReferencia" runat="server" style="background-color: white; text-align: center; font-size: 11px; margin: auto; border-spacing: 0px;" >
                    <tr>
                        <td colspan="4" style="border: groove; border-width: 1px; border-color: black;">
                            REFERENCIA
                        </td>
                    </tr>
                    <tr >
                        <td style="border: groove; border-width: 1px; border-color: black;">
                            <b>MATERIA PRIMA</b>
                        </td>
                        <td style="border: groove; border-width: 1px; border-color: black;">
                            <b>CARACTERISTICA  DEL EMPAQUE</b>
                        </td>
                        <td style="border: groove; border-width: 1px; border-color: black;">
                            <b>PESO SACO (Kg)</b>
                        </td>
                        <td style="border: groove; border-width: 1px; border-color: black;">
                            <b>PESO ESTIBA (Kg)</b>
                        </td>
                    </tr>
                </table>
                <br />
                <table style="background-color: aliceblue; text-align: center; font-size: 11px; margin: auto;" >
                    <tr>
                        <td>
                            <asp:GridView ID="grvCantidadesTrasladadas" runat="server" AutoGenerateColumns="false" Font-Size="11px" ShowHeaderWhenEmpty="true"
                                AlternatingRowStyle-BackColor="LightGray" HeaderStyle-BackColor="#8db4e3" 
                                OnRowDataBound="grvCantidadesTrasladadas_RowDataBound"
                                 >
                                <Columns>
                                    <asp:TemplateField HeaderText="Código" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnCodigo" runat="server" Text='<%# Bind("codigoTipoMateriaPrima") %>' ToolTip='<%# Bind("idTipoMateriaPrima") %>' Visible="false" ></asp:LinkButton>
                                            <asp:DropDownList ID="drpTipoMateriaPrima" runat="server" style="border: none;" Font-Size="11px" ></asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="N° de estibas" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumeroDeEstibas" runat="server" Font-Size="11px" Text='<%# Bind("NumeroDeEstibas") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cubig bag" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCubigBag" runat="server" Font-Size="11px" Text='<%# Bind("CubigBag") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sacos" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSacos" runat="server" Font-Size="11px" Text='<%# Bind("Sacos") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Peso (Kg)" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPeso" runat="server" Font-Size="11px" Text='<%# Bind("Peso") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Marca" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMarca" runat="server" Font-Size="11px" Text='<%# Bind("Marca") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="N° de lote" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumeroDeLote" runat="server" Font-Size="11px" Text='<%# Bind("NumeroDeLote") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:Button ID="btnAgregarTipoMateriaPrima" runat="server" Font-Size="11px" Text="Agregar" OnClick="btnAgregarTipoMateriaPrima_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                            <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar" OnClick="btnGuardar_Click" UseSubmitBehavior="false" />
                            <br />
                            <asp:Label ID="lblInfo" runat="server" Font-Size="12px" ></asp:Label>
                        </td>
                    </tr>
                </table>
                </td>
                </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>