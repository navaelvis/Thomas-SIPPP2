<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblLogin" runat="server" HorizontalAlign="Center" Font-Size="12px" >
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblUserName" runat="server" >Nombre de usuario:</asp:Label>
            </asp:TableCell>
            <asp:TableCell>
                <asp:TextBox ID="txtUserName" runat="server" Width="150px" ></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblPass" runat="server" >Contraseña:</asp:Label>
            </asp:TableCell>
            <asp:TableCell>
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" Width="150px" ></asp:TextBox>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" Font-Size="11px" OnClick="btnLogin_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:Label ID="lblInfo" runat="server" Text="" ></asp:Label>
</asp:Content>

