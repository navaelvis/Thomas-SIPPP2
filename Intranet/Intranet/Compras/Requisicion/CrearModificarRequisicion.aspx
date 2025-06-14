<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CrearModificarRequisicion.aspx.cs" Inherits="Compras_Requisicion_CrearModificarRequisicion" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
        <ProgressTemplate>
            <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                <img alt="" src="../../Images/progress_bar.gif" />
            </asp:Panel>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:Panel ID="pnlRequisicion" runat="server" Font-Size="12" HorizontalAlign="Center" BackColor="AliceBlue" >
        <table style="border: thin solid #000000; font-size: 12px; " align="center">
            <tr>
                <td >
                    <asp:UpdatePanel ID="updCabecera" runat="server" >
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td style="vertical-align: top; text-align: right;">Solicitante:</td><td style="vertical-align: top; text-align: left;"><asp:DropDownList ID="drpSolicitante" runat="server" OnSelectedIndexChanged="drpSolicitante_SelectedIndexChanged" AutoPostBack="true" BackColor="Orange" ></asp:DropDownList></td>
                                    <td style="text-align: right">Prioridad:</td><td style="text-align: left"><asp:DropDownList ID="drpPrioridad" runat="server" OnSelectedIndexChanged="drpPrioridad_SelectedIndexChanged" AutoPostBack="true" BackColor="Orange" ></asp:DropDownList></td>
                                    <td style="width: 120px;" rowspan="3"></td>
                                    <td style="text-align:right; width: 150px;">N°</td>
                                    <td style="vertical-align: top; text-align: left;">
                                        <asp:TextBox ID="txtNumeroDeRequisicion" runat="server" ToolTip="Ingrese el número de O/C. Ej.: 000001" style="text-align:center;" Width="70px" ></asp:TextBox>
                                        <asp:LinkButton ID="lnkNumeroDeRequisicion" runat="server" Font-Size="15px" ForeColor="Blue" OnClick="lnkNumeroDeRequisicion_Click" Font-Names="Calibri" Visible="false" BackColor="White" ></asp:LinkButton>
                                        <asp:ImageButton ID="btnBuscarRequisicionDeCompra" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarRequisicionDeCompra_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: right">Proceso:</td><td style="text-align: left"><asp:DropDownList ID="drpProceso" runat="server" OnSelectedIndexChanged="drpProceso_SelectedIndexChanged" AutoPostBack="true" BackColor="Orange" ></asp:DropDownList></td>
                                    <td colspan="2"></td>
                            
                                    <td style="vertical-align: top; text-align: right;">Fecha:</td>
                                    <td style="vertical-align: top; text-align: left;"><asp:TextBox ID="txtFecha" runat="server" ReadOnly="true" Width="70px" ></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td style="text-align: right" >Uso:</td>
                                    <td style="text-align: left" colspan="3" ><asp:TextBox ID="txtUso" runat="server" Width="320px" TextMode="MultiLine" Height="45px" ></asp:TextBox></td>
                                </tr>
                            </table>
                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td style="text-align: left; background-color: lightgray;">
                    <asp:UpdatePanel ID="updDetalles" runat="server" >
                        <ContentTemplate>
                            <asp:GridView ID="grvItems" runat="server"
                                AutoGenerateColumns="false" CellPadding="0" CellSpacing="0"
                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Referencia" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtReferencia" runat="server" Font-Size="12px" BorderStyle="None" Width="100px" Text='<%# Bind("referencia") %>' ToolTip='<%# Bind("id") %>' style="text-align: center;" ></asp:TextBox>
                                            <%--<ajax:AutoCompleteExtender ID="autoArticulo" runat="server" ServiceMethod="BuscarCoincidenciaDeArticulo"
                                                MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtArticulo"
                                                FirstRowSelected="false" OnClientShown="resetPositionArticulo" ></ajax:AutoCompleteExtender>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Descripción" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="12px" BorderStyle="None" Width="400px" Text='<%# Bind("descripcion") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidad" runat="server" Font-Size="12px" BorderStyle="None" Width="100px" Text='<%# Bind("cantidad") %>' style="text-align: right;" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Requiere<br />verificación" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkRequiereVerificacion" runat="server" Checked='<%# Eval("requiereVerificacion").ToString() == "True" ? true : false %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Requiere certificado<br />de calidad" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkRequiereCertificado" runat="server" Checked='<%# Eval("requiereCertificado").ToString() == "True" ? true : false %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:LinkButton ID="lnkAgregarItem" runat="server" Text="Agregar" OnClick="lnkAgregarItem_Click" ></asp:LinkButton>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td align="left" valign="bottom" >
                    <asp:UpdatePanel ID="updEstado" runat="server" >
                        <ContentTemplate>
                            Requisición completa: 
                            <asp:RadioButtonList ID="radLstCompleta" runat="server" RepeatDirection="Horizontal" >
                                <asp:ListItem Text="Si" Value="1" ></asp:ListItem>
                                <asp:ListItem Text="No" Value="0" ></asp:ListItem>
                            </asp:RadioButtonList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnGuardarRequisicionDeCompra" runat="server" Text="Guardar" style="border-radius: 4px;" BackColor="#00cc99" OnClick="btnGuardarRequisicionDeCompra_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" style="border-radius: 4px;" BackColor="#ff9933" OnClick="btnCancelar_Click" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>

