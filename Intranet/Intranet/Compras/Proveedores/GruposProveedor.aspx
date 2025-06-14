<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="GruposProveedor.aspx.cs" Inherits="Compras_Proveedores_GruposProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblGrupoProveedor" runat="server" BackColor="AliceBlue" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstGruposProveedor" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblGruposProveedor" runat="server" Text="Grupos de proveedor:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvGruposProveedor" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoGrupoProveedor" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell>
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiGrupoProveedor" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiGrupoProveedor" runat="server" Font-Size="11px" >
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Códigogrupo de proveedor: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigoGrupoProveedor" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

