<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AsociarTipoMateriaPrimaArticulo.aspx.cs" Inherits="Inventario_MateriaPrima_AsociarMateriaPrimaArticulo" %>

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
    <asp:UpdatePanel ID="updAsociarMateriaPrima" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;">
                <tr>
                    <td>
                        <asp:GridView ID="grvTipoMateriaPrima" runat="server" Font-Size="12px" AutoGenerateColumns="false" SelectedRowStyle-BackColor="AliceBlue"
                            OnRowDataBound="grvTipoMateriaPrima_RowDataBound"
                                HeaderStyle-BackColor="#8db4e3" >
                            <Columns>
                                <asp:TemplateField HeaderText="Referencia" HeaderStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpTipoMateriaPrima" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpTipoMateriaPrima_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                        <asp:Label ID="lblIdTipoMateriaPrima" runat="server" Visible="false" Text='<%# Bind("idTipoMateriaPrima") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Artículo" HeaderStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpMateriaPrimaArticulo" runat="server" Font-Size="11px" style="border: none;" OnSelectedIndexChanged="drpTipoMateriaPrima_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                        <asp:Label ID="lblIdMateriaPrimaArticulo" runat="server" Visible="false" Text='<%# Bind("idArticulo") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <asp:Button ID="btnAgregarTipoProducto" runat="server" Text="Agregar tipo de materia prima" Font-Size="11px" OnClick="btnAgregarTipoProducto_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

