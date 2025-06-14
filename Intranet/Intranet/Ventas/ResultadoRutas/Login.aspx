<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Seguridad_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblLogin" runat="server" HorizontalAlign="Center" Font-Size="12px" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" >
                <asp:Label ID="lblUserName" runat="server" >Nombre de usuario:</asp:Label>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                <asp:TextBox ID="txtUserName" runat="server" ></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="TableRow1" runat="server" >
            <asp:TableCell ID="TableCell1" runat="server" >
                <asp:Label ID="lblPass" runat="server" >Contraseña:</asp:Label>
            </asp:TableCell>
            <asp:TableCell ID="TableCell2" runat="server" >
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" ></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" ColumnSpan="2" HorizontalAlign="Center" >
                <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" Font-Size="11px" OnClick="btnLogin_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:Label ID="lblInfo" runat="server" Text="" ></asp:Label>
</asp:Content>

