<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Estibado.aspx.cs" Inherits="Inventario_ProductosTerminados_Estructura_Estibado" %>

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
    <asp:Table ID="tblEstibados" runat="server" HorizontalAlign="Center" BackColor="AliceBlue" Font-Size="12px" BorderWidth="1px" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top" Width="350px">
                <asp:GridView ID="grvEstibados" runat="server"
                    AutoGenerateColumns="false"
                    BorderStyle="None"
                    Font-Size="12px"
                    AlternatingRowStyle-BackColor="LightGray"
                    SelectedRowStyle-BackColor="GreenYellow"
                    Width="340px"
                        >
                    <Columns>
                        <asp:TemplateField ShowHeader="false" HeaderStyle-BorderStyle="None" ItemStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20px" >
                            <ItemTemplate>
                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click"  ></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="codigoDeEstibado" HeaderText="Codigo de Estibado" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" HeaderStyle-BackColor="#00b0f0" ItemStyle-HorizontalAlign="Left" />
                    </Columns>
                </asp:GridView>
            </asp:TableCell>
            <asp:TableCell VerticalAlign="Top" >
                <asp:Table ID="tblEditarEstibado" runat="server" CellSpacing="0" BorderStyle="Inset" BorderWidth="5px" BorderColor="LightGray" BackColor="#ddefff" >
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Código:</asp:TableCell>
                        <asp:TableCell>
                            <asp:TextBox ID="txtCodigoDeEstibado" runat="server" Width="100px" ></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <%--<asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Activo:</asp:TableCell>
                        <asp:TableCell>
                            <asp:CheckBox ID="chkActivo" runat="server" TextAlign="Left" />
                        </asp:TableCell>
                    </asp:TableRow>--%>
                    <asp:TableRow><asp:TableCell ColumnSpan="2" ></asp:TableCell></asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Descripción:</asp:TableCell>
                        <asp:TableCell><asp:TextBox ID="txtDescripcion" runat="server" Width="300px" ></asp:TextBox></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Producto:</asp:TableCell>
                        <asp:TableCell><asp:DropDownList ID="drpProducto" runat="server" Width="200px" AutoPostBack="true" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" BackColor="Orange" ></asp:DropDownList></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Presentación:</asp:TableCell>
                        <asp:TableCell><asp:DropDownList ID="drpPresentacion" runat="server" Width="200px" ></asp:DropDownList></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >Cajas x estiba:</asp:TableCell>
                        <asp:TableCell><asp:TextBox ID="txtCajasPorEstiba" runat="server" Width="50px" ></asp:TextBox></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell HorizontalAlign="Center" ColumnSpan="2">
                            <br />
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />&nbsp;
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />&nbsp;
                            <%--<asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />--%>
                            <br />
                            <br />
                            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

