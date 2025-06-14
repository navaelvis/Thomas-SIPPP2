<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="UsuarioRuta.aspx.cs" Inherits="Ventas_UsuarioRuta" %>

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
    <asp:Panel ID="pnlUsuarioRuta" runat="server" GroupingText="Asosiar usuario a rutas" HorizontalAlign="Center" Font-Size="12px" >
        <table style="text-align: center; margin: auto;">
            <tr>
                <td>
                    <asp:ListBox ID="lstUsuarios" runat="server" Height="400px" OnSelectedIndexChanged="lstUsuarios_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
                <td style="width: 200px; font-size: 40px;" >
                    <b>></b>
                </td>
                <td>
                    <asp:ListBox ID="lstRutas" runat="server" Height="400px" Width="100px" SelectionMode="Multiple" OnSelectedIndexChanged="lstRutas_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <br />
                    <br />
                    <%--<asp:Button ID="btnGuardarAsignacion" runat="server" Text="Guardar" OnClick="btnGuardarAsignacion_Click" />--%>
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

