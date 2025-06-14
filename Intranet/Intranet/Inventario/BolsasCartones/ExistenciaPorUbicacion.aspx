<%@ Page Title="Intranet - Zuliana de Plásticos, C.A." Language="C#" AutoEventWireup="true" CodeFile="ExistenciaPorUbicacion.aspx.cs" Inherits="Inventario_BolsasCartones_ExistenciaPorUbicacion" %>
<%@ Register TagPrefix="ucMenu" TagName="Menu" Src="~/General/MenuPrincipal.ascx" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server" style="font-family: 'Helvetica'; position: absolute;" >
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server" ></asp:ScriptManager>
        <asp:Table ID="tblHeader" runat="server" Width="1018px" CellSpacing="0" >
            <asp:TableRow>
                <asp:TableCell Width="225px" RowSpan="4" >
                    <asp:Image ID="imgLogoRif" runat="server" ImageUrl="~/Images/ZuplaLogoRifFondoTrasnparente.png" />
                </asp:TableCell>
                <asp:TableCell Width="580px" RowSpan="4" >
                    <asp:Panel ID="pnlPageHeader" HorizontalAlign="Center" runat="server" Height="100px" Width="580px"  ></asp:Panel>
                </asp:TableCell>
                <asp:TableCell BackColor="#8db4e3" ForeColor="White" Font-Size="12px" Height="15px" >
                    Módulo:
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow >
                <asp:TableCell HorizontalAlign="Center" Height="15px" >
                    <asp:Label ID="lblModulo" runat="server" Text="" Font-Size="13px" ></asp:Label>
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow BackColor="#8db4e3" ForeColor="White" Font-Size="12px" >
                <asp:TableCell Height="15px" >
                    Usuario:
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow >
                <asp:TableCell HorizontalAlign="Center" Height="15" >
                    <asp:Label ID="lblUsuarioLogeado" runat="server" Text="N/A" Font-Size="13px" ></asp:Label>
                    <br />
                    <asp:LinkButton ID="btnSesion" runat="server" Text="" Font-Size="12px" OnClientClick="cerrarSession();" ></asp:LinkButton>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        <ucMenu:Menu ID="mnuPrincipal" runat="server" />
        <hr />
        <table>
            <tr>
                <td style="vertical-align: top;">
                    <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" GroupingText="Parámetros:" Width="248px" >
                        <table>
                            <tr>
                                <td>Producto:</td>
                                <td><asp:DropDownList ID="drpArticulo" runat="server" Font-Size="12px" Width="145px" ></asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td>N° de lote:</td>
                                <td>
                                    <asp:TextBox ID="txtNumeroDeLote" runat="server" Font-Size="12px" Width="145px" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Button ID="btnFiltrar" runat="server" Font-Size="12px" Text="Filtrar" OnClick="btnFiltrar_Click" /></td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlLeyenda" runat="server" Font-Size="12px" GroupingText="Leyenda:" >
                        <asp:Table ID="tblColores" runat="server" Font-Size="10px" CellSpacing="0" ></asp:Table>
                    </asp:Panel>
                </td>
                <td >
                    <asp:Panel ID="pnlAlmacen" runat="server" Font-Size="12px" GroupingText="Alacenes:" >
                        <ajax:TabContainer ID="tabAlmacenes" runat="server" Height="1500px" Width="375px" >
                            <ajax:TabPanel ID="tabAlmacen02" runat="server" HeaderText="Almacen 02" >
                                <ContentTemplate>
                                    <table>
                                        <tr>
                                            <td style="vertical-align: top;">
                                                <asp:Table ID="tblAlmacen02IzquierdaIEtapa" runat="server" CellSpacing="0" >
                                        <%-- Pasillo 01 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo01" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P01" runat="server" Height="16px" Width="16px" style="top: 213px; left:420px; position: absolute;" >P01</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P01N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P01N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P01N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 02 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo02" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P02" runat="server" Height="16px" Width="16px" style="top: 241px; left:420px; position: absolute;" >P02</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P02N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 238px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P02N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P02N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 246px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 03 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo03" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P03" runat="server" Height="16px" Width="16px" style="top: 269px; left:420px; position: absolute;" >P03</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P03N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 266px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P03N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P03N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 274px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 04 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo04" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P04" runat="server" Height="16px" Width="16px" style="top: 297px; left:420px; position: absolute;" >P04</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P04N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P04N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P04N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 05 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo05" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P05" runat="server" Height="16px" Width="16px" style="top: 325px; left:420px; position: absolute;" >P05</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P05N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P05N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P05N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 06 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo06" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P06" runat="server" Height="16px" Width="16px" style="top: 353px; left:420px; position: absolute;" >P06</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P06N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P06N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P06N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 07 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo07" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P07" runat="server" Height="16px" Width="16px" style="top: 381px; left:420px; position: absolute;" >P07</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P07N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P07N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P07N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 08 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo08" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P08" runat="server" Height="16px" Width="16px" style="top: 409px; left:420px; position: absolute;" >P08</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P08N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P08N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P08N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 09 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo09" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P09" runat="server" Height="16px" Width="16px" style="top: 437px; left:420px; position: absolute;" >P09</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P09N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P09N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P09N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 10 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo10" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P10" runat="server" Height="16px" Width="16px" style="top: 465px; left:420px; position: absolute;" >P10</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P10N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P10N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P10N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 11 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo11" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P11" runat="server" Height="16px" Width="16px" style="top: 493px; left:420px; position: absolute;" >P11</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P11N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P11N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P11N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 12 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo12" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P12" runat="server" Height="16px" Width="16px" style="top: 521px; left:420px; position: absolute;" >P12</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P12N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P12N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P12N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 13 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo13" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P13" runat="server" Height="16px" Width="16px" style="top: 549px; left:420px; position: absolute;" >P13</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P13N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P13N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P13N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 14 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo14" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P14" runat="server" Height="16px" Width="16px" style="top: 577px; left:420px; position: absolute;" >P14</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P14N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P14N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P14N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 15 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo15" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P15" runat="server" Height="16px" Width="16px" style="top: 605px; left:420px; position: absolute;" >P15</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P15N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P15N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P15N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 16 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo16" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P16" runat="server" Height="16px" Width="16px" style="top: 633px; left:420px; position: absolute;" >P16</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P16N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P16N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P16N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 17 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo17" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P17" runat="server" Height="16px" Width="16px" style="top: 661px; left:420px; position: absolute;" >P17</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P17N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P17N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P17N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 18 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo18" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P18" runat="server" Height="16px" Width="16px" style="top: 689px; left:420px; position: absolute;" >P18</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P18N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P18N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P18N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 19 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo19" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P19" runat="server" Height="16px" Width="16px" style="top: 717px; left:420px; position: absolute;" >P19</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P19N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P19N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P19N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 20 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo20" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P20" runat="server" Height="16px" Width="16px" style="top: 745px; left:420px; position: absolute;" >P20</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P20N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P20N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P20N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 21 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo21" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P21" runat="server" Height="16px" Width="16px" style="top: 773px; left:420px; position: absolute;" >P21</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P21N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P21N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P21N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 22 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo22" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P22" runat="server" Height="16px" Width="16px" style="top: 801px; left:420px; position: absolute;" >P22</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P22N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P22N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P22N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 23 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo23" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P23" runat="server" Height="16px" Width="16px" style="top: 829px; left:420px; position: absolute;" >P23</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P23N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P23N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P23N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                    <%-- Pasillo 24 --%>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo24" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P24" runat="server" Height="16px" Width="16px" style="top: 857px; left:420px; position: absolute;" >P24</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P24N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P24N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P24N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                        <asp:TableRow><asp:TableCell Height="75px" BackColor="Yellow"></asp:TableCell></asp:TableRow>
                                    </asp:Table>
                                            </td>
                                            <td style="width: 62px;"></td>
                                            <td style="vertical-align: top;">
                                                <asp:Table ID="tblAlmacen02DerechaIEtapa" runat="server" CellSpacing="0" >
                                                    
<%-- Pasillo 25 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo25" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P25" runat="server" Height="16px" Width="16px" style="top: 213px; left:460px; position: absolute;" >P25</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P25N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P25N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P25N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 26 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo26" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P26" runat="server" Height="16px" Width="16px" style="top: 241px; left:460px; position: absolute;" >P26</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P26N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 210px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P26N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P26N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 218px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 27 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo27" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P27" runat="server" Height="16px" Width="16px" style="top: 269px; left:460px; position: absolute;" >P27</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P27N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P27N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P27N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 28 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo28" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P28" runat="server" Height="16px" Width="16px" style="top: 297px; left:460px; position: absolute;" >P28</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P28N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 294px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P28N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P28N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 302px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 29 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo29" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P29" runat="server" Height="16px" Width="16px" style="top: 325px; left:460px; position: absolute;" >P29</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P29N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 322px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P29N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P29N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 330px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 30 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo30" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P30" runat="server" Height="16px" Width="16px" style="top: 353px; left:460px; position: absolute;" >P30</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P30N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 350px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P30N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P30N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 358px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 31 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo31" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P31" runat="server" Height="16px" Width="16px" style="top: 381px; left:460px; position: absolute;" >P31</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P31N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 378px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P31N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P31N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 386px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 32 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo32" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P32" runat="server" Height="16px" Width="16px" style="top: 409px; left:460px; position: absolute;" >P32</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P32N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 406px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P32N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P32N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 414px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 33 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo33" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P33" runat="server" Height="16px" Width="16px" style="top: 437px; left:460px; position: absolute;" >P33</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P33N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 434px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P33N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P33N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 442px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 34 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo34" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P34" runat="server" Height="16px" Width="16px" style="top: 465px; left:460px; position: absolute;" >P34</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P34N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 462px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P34N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P34N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 470px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 35 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo35" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P35" runat="server" Height="16px" Width="16px" style="top: 493px; left:460px; position: absolute;" >P35</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P35N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 490px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P35N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P35N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 498px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 36 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo36" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P36" runat="server" Height="16px" Width="16px" style="top: 521px; left:460px; position: absolute;" >P36</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P36N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 518px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P36N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P36N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 526px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 37 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo37" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P37" runat="server" Height="16px" Width="16px" style="top: 549px; left:460px; position: absolute;" >P37</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P37N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 546px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P37N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P37N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 554px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 38 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo38" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P38" runat="server" Height="16px" Width="16px" style="top: 577px; left:460px; position: absolute;" >P38</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P38N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 574px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P38N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P38N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 582px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 39 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo39" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P39" runat="server" Height="16px" Width="16px" style="top: 605px; left:460px; position: absolute;" >P39</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P39N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 602px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P39N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P39N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 610px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 40 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo40" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P40" runat="server" Height="16px" Width="16px" style="top: 633px; left:460px; position: absolute;" >P40</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P40N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 630px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P40N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P40N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 638px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 41 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo41" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P41" runat="server" Height="16px" Width="16px" style="top: 661px; left:460px; position: absolute;" >P41</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P41N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 658px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P41N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P41N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 666px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 42 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo42" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P42" runat="server" Height="16px" Width="16px" style="top: 689px; left:460px; position: absolute;" >P42</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P42N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 686px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P42N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P42N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 694px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 43 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo43" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P43" runat="server" Height="16px" Width="16px" style="top: 717px; left:460px; position: absolute;" >P43</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P43N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 714px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P43N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P43N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 722px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 44 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo44" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P44" runat="server" Height="16px" Width="16px" style="top: 745px; left:460px; position: absolute;" >P44</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P44N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 742px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P44N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P44N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 750px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 45 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo45" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P45" runat="server" Height="16px" Width="16px" style="top: 773px; left:460px; position: absolute;" >P45</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P45N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 770px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P45N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P45N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 778px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 46 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo46" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P46" runat="server" Height="16px" Width="16px" style="top: 801px; left:460px; position: absolute;" >P46</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P46N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 798px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P46N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P46N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 806px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 47 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo47" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P47" runat="server" Height="16px" Width="16px" style="top: 829px; left:460px; position: absolute;" >P47</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P47N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 826px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P47N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P47N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 834px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 48 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo48" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P48" runat="server" Height="16px" Width="16px" style="top: 857px; left:460px; position: absolute;" >P48</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P48N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 854px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P48N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P48N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 862px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 49 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo49" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P49" runat="server" Height="16px" Width="16px" style="top: 885px; left:460px; position: absolute;" >P49</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P49N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 882px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P49N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P49N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 890px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 50 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo50" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P50" runat="server" Height="16px" Width="16px" style="top: 913px; left:460px; position: absolute;" >P50</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P50N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 910px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P50N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P50N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 918px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 51 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo51" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P51" runat="server" Height="16px" Width="16px" style="top: 941px; left:460px; position: absolute;" >P51</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P51N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 938px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P51N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P51N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 946px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                </asp:Table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td ></td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top;">
                                                <asp:Table ID="tblAlmacen02IzquierdaIIEtapa" runat="server" CellSpacing="0" >
                                                    <asp:TableRow><asp:TableCell Height="23px"></asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 52 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo52" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P52" runat="server" Height="16px" Width="16px" style="top: 1001px; left:420px; position: absolute;" >P52</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P52N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P52N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P52N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 53 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo53" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P53" runat="server" Height="16px" Width="16px" style="top: 1029px; left:420px; position: absolute;" >P53</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P53N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P53N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P53N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 54 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo54" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P54" runat="server" Height="16px" Width="16px" style="top: 1057px; left:420px; position: absolute;" >P54</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P54N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P54N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P54N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 55 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo55" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P55" runat="server" Height="16px" Width="16px" style="top: 1085px; left:420px; position: absolute;" >P55</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P55N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P55N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P55N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 56 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo56" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P56" runat="server" Height="16px" Width="16px" style="top: 1113px; left:420px; position: absolute;" >P56</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P56N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P56N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P56N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 57 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo57" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P57" runat="server" Height="16px" Width="16px" style="top: 1141px; left:420px; position: absolute;" >P57</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P57N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P57N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P57N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 58 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo58" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P58" runat="server" Height="16px" Width="16px" style="top: 1169px; left:420px; position: absolute;" >P58</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P58N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P58N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P58N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 59 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo59" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P59" runat="server" Height="16px" Width="16px" style="top: 1197px; left:420px; position: absolute;" >P59</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P59N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P59N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P59N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 60 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo60" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P60" runat="server" Height="16px" Width="16px" style="top: 1225px; left:420px; position: absolute;" >P60</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P60N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P60N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P60N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 61 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo61" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P61" runat="server" Height="16px" Width="16px" style="top: 1253px; left:420px; position: absolute;" >P61</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P61N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P61N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P61N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 62 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo62" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P62" runat="server" Height="16px" Width="16px" style="top: 1281px; left:420px; position: absolute;" >P62</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P62N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P62N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P62N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 63 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo63" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P63" runat="server" Height="16px" Width="16px" style="top: 1309px; left:420px; position: absolute;" >P63</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P63N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P63N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P63N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 64 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo64" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P64" runat="server" Height="16px" Width="16px" style="top: 1337px; left:420px; position: absolute;" >P64</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P64N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P64N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P64N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 65 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo65" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P65" runat="server" Height="16px" Width="16px" style="top: 1365px; left:420px; position: absolute;" >P65</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P65N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P65N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P65N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 66 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo66" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P66" runat="server" Height="16px" Width="16px" style="top: 1393px; left:420px; position: absolute;" >P66</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P66N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P66N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P66N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 67 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo67" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P67" runat="server" Height="16px" Width="16px" style="top: 1421px; left:420px; position: absolute;" >P67</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P67N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P67N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P67N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 68 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo68" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P68" runat="server" Height="16px" Width="16px" style="top: 1449px; left:420px; position: absolute;" >P68</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P68N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P68N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P68N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 69 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo69" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P69" runat="server" Height="16px" Width="16px" style="top: 1477px; left:420px; position: absolute;" >P69</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P69N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P69N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P69N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 70 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo70" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P70" runat="server" Height="16px" Width="16px" style="top: 1505px; left:420px; position: absolute;" >P70</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P70N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P70N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P70N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 71 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo71" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P71" runat="server" Height="16px" Width="16px" style="top: 1533px; left:420px; position: absolute;" >P71</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P71N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P71N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P71N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 72 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo72" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P72" runat="server" Height="16px" Width="16px" style="top: 1561px; left:420px; position: absolute;" >P72</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P72N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P72N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P72N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 73 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo73" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P73" runat="server" Height="16px" Width="16px" style="top: 1589px; left:420px; position: absolute;" >P73</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P73N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P73N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P73N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 74 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo74" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P74" runat="server" Height="16px" Width="16px" style="top: 1617px; left:420px; position: absolute;" >P74</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P74N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P74N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P74N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 75 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo75" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P75" runat="server" Height="16px" Width="16px" style="top: 1645px; left:420px; position: absolute;" >P75</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P75N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:397px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P75N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:278px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:295px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:312px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:329px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:346px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:363px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:380px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P75N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:397px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <asp:TableRow><asp:TableCell Height="75px" BackColor="Yellow"></asp:TableCell></asp:TableRow>
                                                </asp:Table>
                                            </td>
                                            <td style="width: 62px;"></td>
                                            <td style="vertical-align: top;">
                                                <asp:Table ID="tblAlmacen02DerechaIIEtapa" runat="server" CellSpacing="0" >
                                                    <asp:TableRow><asp:TableCell Height="23px"></asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 76 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo76" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P76" runat="server" Height="16px" Width="16px" style="top: 1001px; left:460px; position: absolute;" >P76</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P76N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 998px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P76N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P76N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1006px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 76 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo77" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P77" runat="server" Height="16px" Width="16px" style="top: 1029px; left:460px; position: absolute;" >P77</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P77N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1026px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P77N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P77N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1034px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 77 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo78" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P78" runat="server" Height="16px" Width="16px" style="top: 1057px; left:460px; position: absolute;" >P78</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P78N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1054px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P78N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P78N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1062px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 78 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo79" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P79" runat="server" Height="16px" Width="16px" style="top: 1085px; left:460px; position: absolute;" >P79</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P79N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1082px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P79N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P79N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1090px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 79 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo80" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P80" runat="server" Height="16px" Width="16px" style="top: 1113px; left:460px; position: absolute;" >P80</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P80N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1110px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P80N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P80N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1118px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 80 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo81" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P81" runat="server" Height="16px" Width="16px" style="top: 1141px; left:460px; position: absolute;" >P81</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P81N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1138px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P81N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P81N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1146px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 81 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo82" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P82" runat="server" Height="16px" Width="16px" style="top: 1169px; left:460px; position: absolute;" >P82</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P82N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1166px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P82N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P82N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1174px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 82 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo83" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P83" runat="server" Height="16px" Width="16px" style="top: 1197px; left:460px; position: absolute;" >P83</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P83N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1194px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P83N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P83N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1202px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 84 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo84" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P84" runat="server" Height="16px" Width="16px" style="top: 1225px; left:460px; position: absolute;" >P84</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P84N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1222px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P84N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P84N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1230px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 85 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo85" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P85" runat="server" Height="16px" Width="16px" style="top: 1253px; left:460px; position: absolute;" >P85</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P85N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1250px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P85N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P85N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1258px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 86 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo86" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P86" runat="server" Height="16px" Width="16px" style="top: 1281px; left:460px; position: absolute;" >P86</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P86N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1278px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P86N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P86N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1286px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 87 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo87" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P87" runat="server" Height="16px" Width="16px" style="top: 1309px; left:460px; position: absolute;" >P87</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P87N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1306px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P87N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P87N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1314px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 88 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo88" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P88" runat="server" Height="16px" Width="16px" style="top: 1337px; left:460px; position: absolute;" >P88</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P88N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1334px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P88N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P88N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1342px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 89 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo89" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P89" runat="server" Height="16px" Width="16px" style="top: 1365px; left:460px; position: absolute;" >P89</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P89N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1362px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P89N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P89N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1370px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 90 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo90" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P90" runat="server" Height="16px" Width="16px" style="top: 1393px; left:460px; position: absolute;" >P90</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P90N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1390px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P90N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P90N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1398px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 91 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo91" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P91" runat="server" Height="16px" Width="16px" style="top: 1421px; left:460px; position: absolute;" >P91</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P91N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1418px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P91N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P91N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1426px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 92 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo92" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P92" runat="server" Height="16px" Width="16px" style="top: 1449px; left:460px; position: absolute;" >P92</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P92N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1446px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P92N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P92N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1454px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 93 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo93" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P93" runat="server" Height="16px" Width="16px" style="top: 1477px; left:460px; position: absolute;" >P93</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P93N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1474px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P93N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P93N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1482px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 94 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo94" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P94" runat="server" Height="16px" Width="16px" style="top: 1505px; left:460px; position: absolute;" >P94</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P94N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1502px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P94N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P94N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1510px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 95 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo95" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P95" runat="server" Height="16px" Width="16px" style="top: 1533px; left:460px; position: absolute;" >P95</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P95N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1530px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P95N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P95N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1538px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 96 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo96" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P96" runat="server" Height="16px" Width="16px" style="top: 1561px; left:460px; position: absolute;" >P96</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P96N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1558px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P96N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P96N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1566px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 97 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo97" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P97" runat="server" Height="16px" Width="16px" style="top: 1589px; left:460px; position: absolute;" >P97</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P97N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1586px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P97N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P97N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1594px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                    <%-- Pasillo 98 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo98" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P98" runat="server" Height="16px" Width="16px" style="top: 1618px; left:460px; position: absolute;" >P98</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P98N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1614px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P98N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P98N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1622px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
<%-- Pasillo 99 --%>
<asp:TableRow ><asp:TableCell ID="tcPasillo99" runat="server" Height="25px" Width="136px" BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlA02P99" runat="server" Height="16px" Width="16px" style="top: 1646px; left:460px; position: absolute;" >P99</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlA02P99N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1642px; left:489px; position: absolute;" ></asp:Panel>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlA02P99N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:608px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:591px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:574px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:557px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:540px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:523px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:506px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlA02P99N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" style="top: 1650px; left:489px; position: absolute;" ></asp:Panel>
                                                    </asp:TableCell></asp:TableRow>
                                                </asp:Table>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </ajax:TabPanel>
                        </ajax:TabContainer>
                    </asp:Panel>
                </td>
                <td style="vertical-align: top;">
                    <asp:Panel ID="pnlLotes" runat="server" Font-Size="12px" GroupingText="Lotes:" Width="280px" >
                        <table>
                            <tr>
                                <td style="text-align: left;">
                                    <asp:Label ID="Label1" runat="server" Font-Size="12px" Text="Total:" ></asp:Label>
                                    &nbsp;&nbsp;
                                    <asp:Label ID="lblTotalDeCajas" runat="server" Font-Size="Medium" Font-Bold="true" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ListBox ID="lstLotes" runat="server" Height="300px" ></asp:ListBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>