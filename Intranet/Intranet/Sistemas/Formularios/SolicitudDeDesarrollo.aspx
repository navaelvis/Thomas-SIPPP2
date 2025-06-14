<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="SolicitudDeDesarrollo.aspx.cs" Inherits="Sistemas_Formularios_SilicitudDeDesarrollo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="pnlSolicitud" runat="server" GroupingText="Crear/Modificar Solicitud:" BackColor="AliceBlue" Font-Size="12px" >
        <table style="margin:auto;">
            <tbody>
                <tr>
                    <td>
                        Solicitante:
                        <asp:DropDownList ID="drpSolicitante" runat="server" OnSelectedIndexChanged="drpSolicitante_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td><br/></td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grvSolicitudes" runat="server" AutoGenerateColumns="false" Font-Size="12px" SelectedRowStyle-BackColor="GreenYellow"
                            BackColor="White"
                            HorizontalAlign="Center"
                            HeaderStyle-BackColor="#8db4e3" >
                            <Columns>
                                <asp:TemplateField HeaderText="N°" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("fechaDeSolicitud") %>' ToolTip='<%# Bind("id") %>' OnClick="btnId_Click" Width="65px" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="titulo" HeaderText="Titulo" ItemStyle-Width="500px" />
                                <asp:BoundField DataField="estado" HeaderText="Estado" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="95px" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td><br/></td>
                </tr>
                <tr>
                    <td>Titulo:</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="txtTitulo" runat="server" Width="720px" ></asp:TextBox>
                    </td>
                </tr><tr>
                    <td><br/></td>
                </tr>
                <tr>
                    <td>Descripción:</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="txtDescripcion" runat="server" Width="720px" Height="100px" TextMode="MultiLine" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td>Observación:</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="txtObservacion" runat="server" Width="720px" Height="100px" TextMode="MultiLine" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                        &nbsp;&nbsp;
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        
                    </td>
                </tr>
            </tbody>
        </table>
    </asp:Panel>
</asp:Content>

