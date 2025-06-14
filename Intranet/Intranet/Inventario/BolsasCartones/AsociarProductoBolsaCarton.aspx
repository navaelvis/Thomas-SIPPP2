<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AsociarProductoBolsaCarton.aspx.cs" Inherits="Inventario_BolsasCartones_AsociarProductoBolsaCarton" %>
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
    <asp:UpdatePanel ID="updAjuste" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;">
                <tr>
                    <td>
                        <asp:GridView ID="grvProductoBolsaCarton" runat="server" Font-Size="12px" AutoGenerateColumns="false" SelectedRowStyle-BackColor="AliceBlue"
                                HeaderStyle-BackColor="#8db4e3" >
                            <Columns>
                                <asp:TemplateField HeaderText="Referencia" HeaderStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnProducto" runat="server" Text='<%# Bind("producto") %>' ToolTip='<%# Bind("idProducto") %>' OnClick="btnProducto_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Caton" HeaderStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblCarton" runat="server" Text='<%# Bind("carton") %>' ToolTip='<%# Bind("idCarton") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bolsa" HeaderStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblBolsa" runat="server" Text='<%# Bind("bolsa") %>' ToolTip='<%# Bind("idBolsa") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="updModal" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;" >
                <tr>
                    <td>
                        <asp:LinkButton ID="btnAgregarProducto" runat="server" Text="Agregar producto" Font-Size="12px" ></asp:LinkButton>
                        <asp:Panel ID="pnlSeleccionarProducto" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="White" >
                            <asp:ListBox ID="lstProductos" runat="server" OnSelectedIndexChanged="lsts_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                            &nbsp;
                            <asp:ListBox ID="lstCartones" runat="server" OnSelectedIndexChanged="lsts_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                            &nbsp;
                            <asp:ListBox ID="lstBolsas" runat="server" OnSelectedIndexChanged="lsts_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                            <br />
                            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" />
                        </asp:Panel>
                        <ajax:ModalPopupExtender ID="modAgregarProducto" runat="server"
                            TargetControlID="btnAgregarProducto"
                            PopupControlID="pnlSeleccionarProducto"
                            CancelControlID="btn"
                            BackgroundCssClass="modalEmpacadores"
                             ></ajax:ModalPopupExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                        <asp:Button ID="btnGuardarCambios" runat="server" Font-Size="12px" Text="Guardar cambios" OnClick="btnGuardarCambios_Click" />
                        &nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

