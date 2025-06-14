<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CerrarOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_CerrarOrdenCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updModificarOrdenCompra" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;">
                <tr>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlParámetros" runat="server" GroupingText="Parámetros de busqueda:" Font-Size="12px" >
                            <asp:Table ID="tblParámetros" runat="server" >
                                <asp:TableRow>
                                    <asp:TableCell>
                                        Fecha:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell>
                                        Numero de orden:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtNumeroOrdenCompra" runat="server" Font-Size="12px" ></asp:TextBox>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell>
                                        Proveedor:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtProveedor" runat="server" Font-Size="12px" Width="250px" ></asp:TextBox>
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                            <br />
                            <asp:Button ID="btnBuscarOrden" runat="server" Text="Buscar" OnClick="btnBuscarOrden_Click" />
                        </asp:Panel>
                    </td>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes pendientes" Font-Size="12px" >
                            <div style="overflow: auto; height: 111px" >
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                    HeaderStyle-BackColor="#8db4e3" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroOrdenCompra" HeaderText="Numero OC" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                                        <%--<asp:BoundField DataField="fecha" HeaderText="Fecha" HeaderStyle-Width="75px" />
                                        <asp:TemplateField HeaderText="Orden de compra" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnOrden" runat="server" Text='<%# Bind("numeroOrdenCompra") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ForeColor="Red" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="250px" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlConfirmarCerrar" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="White" >
                <br />
                Cerrará la orden número <asp:Label ID="lblOrdenCompra" runat="server" Font-Size="12px" ForeColor="Red" ></asp:Label>
                <br />
                <table>
                    <tr>
                        <td style="vertical-align: text-top;" >
                            Motivo de cierre:
                        </td>
                        <td>
                            <asp:TextBox ID="txtMotivo" runat="server" Font-Size="12px" TextMode="MultiLine" Height="100px" ></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <br />
                <br />
                <asp:Button ID="btnConfirmarCerrar" runat="server" Text="Confirmar" Font-Size="12px" OnClick="btnConfirmarCerrar_Click" />
                &nbsp;
                <asp:Button ID="btnCancelarCerrar" runat="server" Text="Cancelar" Font-Size="12px" />
            </asp:Panel>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" Enabled="false" />
            <ajax:ModalPopupExtender ID="modConfirmarCerrar" runat="server"
                TargetControlID="btn"
                PopupControlID="pnlConfirmarCerrar"
                CancelControlID="btnCancelarCerrar"
                BackgroundCssClass="modalEmpacadores"
                 ></ajax:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

