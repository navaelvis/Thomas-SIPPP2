<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RequisicionPP2.aspx.cs" Inherits="Inventario_MateriaPrima_Requisicion_RequisicionPP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updRequisicion" runat="server" >
        <ContentTemplate>
            <table style="font-size: 12px; margin:auto;">
                <tr>
                    <td style="visibility: hidden;">
                        N°: <asp:Label ID="lblId" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Fecha: <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                    </td>
                    <td>
                        Turno: <asp:DropDownList ID="drpTurno" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpTurno_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                    </td>
                    <td>
                        Ing. de operaciones: <asp:DropDownList ID="drpIngOperaciones" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpIngOperaciones_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="3" >
                        <br />
                        <asp:GridView ID="grvRequisicionDetalle" runat="server" Font-Size="11px" AutoGenerateColumns="false"
                            OnRowDataBound="grvRequisicionDetalle_RowDataBound"
                            HeaderStyle-BackColor="#8db4e3"
                             >
                            <Columns>
                                <asp:TemplateField HeaderText="Tipo de materia prima" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnTipoMateriaPrima" runat="server" Font-Size="11px" OnClick="btnTipoMateriaPrima_Click" Text='<%# Bind("codigoTipoMateriaPrima") %>' ToolTip='<%# Bind("idTipoMateriaPrima") %>' ></asp:LinkButton>
                                        <asp:DropDownList ID="drpTipoMateriaPrima" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpTipoMateriaPrima_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estibas" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtEstibas" runat="server" Font-Size="11px" Text='<%# Bind("estibas") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cubigbag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCubigbag" runat="server" Font-Size="11px" Text='<%# Bind("cubigbag") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sacos" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSacos" runat="server" Font-Size="11px" Text='<%# Bind("sacos") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cantidad (kg)" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCantidad" runat="server" Font-Size="11px" Text='<%# Bind("cantidad") %>' ToolTip='<%# Bind("idMovimientoMateriaPrima") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="N° lote fabricación" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNumeroDeLote" runat="server" Font-Size="11px" Text='<%# Bind("numeroDeLote") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Button ID="btnAgregarProducto" runat="server" Font-Size="11px" Text="Agregar producto" OnClick="btnAgregarProducto_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Font-Size="12px" Text="Guardar" OnClick="btnGuardar_Click" UseSubmitBehavior="false" OnClientClick="this.disabled='true'" />
                        &nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>