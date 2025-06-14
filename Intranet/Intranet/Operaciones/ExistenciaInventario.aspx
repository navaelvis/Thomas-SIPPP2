<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ExistenciaInventario.aspx.cs" Inherits="Operaciones_ExistenciaInventario" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
<%--    <asp:UpdatePanel ID="updEncabezado" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        &nbsp;&nbsp;
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <hr />--%>
    <asp:UpdatePanel ID="updExistencia" runat="server" >
        <ContentTemplate>
            <asp:GridView ID="grvExistencia" runat="server" Font-Size="12px" HorizontalAlign="Center" AutoGenerateColumns="false" ShowFooter="true"
                HeaderStyle-BackColor="#8db4e3" FooterStyle-BackColor="#8db4e3" >
                <Columns>
                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                        <HeaderTemplate>
                            <asp:LinkButton ID="btnOrdenarPorProducto" runat="server" Text="Producto" OnClick="btnOrdenarPorProducto_Click" ></asp:LinkButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblProducto" runat="server" Text='<%# Bind("codiProd") %>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right" >
                        <HeaderTemplate>
                            <asp:LinkButton ID="btnOrdenarPorExistencia" runat="server" Text="Cantidad en existencia" OnClick="btnOrdenarPorExistencia_Click" ></asp:LinkButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Bind("cantidad") %>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <br />
            <asp:Label ID="lblOrdenadoPor" runat="server" Visible="false" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

