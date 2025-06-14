<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="shortcut icon" type="image/x-icon" href="Images/icono.ico" />
    <title>Intranet - Zuliana de Plásticos, C.A.</title>
</head>
<body style="background-color: #084c71; font-family: Verdana;">
    <form id="form1" runat="server">
        <div >
            <table style="margin: auto;">
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <asp:Image ID="imgLogoRif" runat="server" ImageUrl="~/Images/zuplaSocialLogo.jpg" />
                    </td>
                </tr>
                <tr>
                    <td style="color: white;">Usuario:</td>
                    <td><asp:TextBox ID="txtUserName" runat="server" ></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="color: white;">Contraseña:</td>
                    <td><asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" ></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <br />
                        <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
