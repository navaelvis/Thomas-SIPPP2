<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RequisicionPP2.aspx.cs" Inherits="Inventario_BolsasCartones_Requisicion_RequisicionPP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function enterToTab() {
            if (window.event.KeyCode == 13) {
                window.event.KeyCode = 9;
            }
        }

        function txtCantidad_Blur(sender) {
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
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updAjuste" runat="server" >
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
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                        <asp:GridView ID="grvRequisicion" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                            OnRowDataBound="grvRequisicion_RowDataBound"
                            HeaderStyle-BackColor="#8db4e3"
                             >
                            <Columns>
                                <asp:TemplateField HeaderText="Referencia" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnProducto" runat="server" Font-Size="11px" OnClick="btnProducto_Click" Text='<%# Bind("codigoProducto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:LinkButton>
                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cartones" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCartones" runat="server" Font-Size="11px" Text='<%# Bind("cartones") %>' ToolTip='<%# Bind("idCarton") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                        <asp:Label ID="lblIdMovimientoCartones" runat="server" Text='<%# Bind("idMovimientoCartones") %>' Visible="false" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="N° de lote" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLoteCartones" runat="server" Font-Size="11px" Text='<%# Bind("LoteCartones") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bobinas" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtBobinas" runat="server" Font-Size="11px" Text='<%# Bind("bolsas") %>' ToolTip='<%# Bind("idBolsa") %>' style="text-align: center;" BorderStyle="None" onblur="txtCantidad_Blur(this)" ></asp:TextBox>
                                        <asp:Label ID="lblIdMovimientoBolsas" runat="server" Text='<%# Bind("idMovimientoBolsas") %>' Visible="false" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="N° de lote" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLoteBobinas" runat="server" Font-Size="11px" Text='<%# Bind("loteBolsas") %>' style="text-align: center;" BorderStyle="None" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Button ID="btnAgregarProducto" runat="server" Font-Size="11px" Text="Agregar producto" OnClick="btnAgregarProducto_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar" OnClick="btnGuardar_Click" UseSubmitBehavior="false" OnClientClick="this.disabled='true'" />
                        &nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

