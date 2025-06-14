<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ExistenciaDeProductoTerminado.aspx.cs" Inherits="Inventario_ProductosTerminados_ExistenciaDeProductoTerminado" %>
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
        <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" Width="1010px" GroupingText="Parámetros:" >
            <table>
                <tr><td>Producto:</td><td><asp:DropDownList ID="drpProductos" runat="server" Font-Size="12px" Width="100px" ></asp:DropDownList></td><td><asp:Button ID="btnFiltrar" runat="server" Font-Size="12px" Text="Filtrar" OnClick="btnFiltrar_Click" /></td></tr>
                <tr>
                    <td>N° de lote:</td>
                    <td>
                        <asp:TextBox ID="txtNumeroDeLote" runat="server" Font-Size="12px" Width="100px" ></asp:TextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <table style="position: absolute; top: 240px;" >
            <tr>
                <td>
                    <asp:Table ID="tblColores" runat="server" Font-Size="10px" CellSpacing="0" ></asp:Table>
                </td>
            </tr>
        </table>
        <ajax:TabContainer ID="tabExistenciaDeProductoTerminado" runat="server" style="position: absolute; top: 240px; left: 270px;" Width="450px" >
            <ajax:TabPanel ID="tabAlmacen01" runat="server" HeaderText="Almacén 1" >
                <ContentTemplate>
                    <asp:Table ID="tblAlmacen01" runat="server" CellSpacing="0" HorizontalAlign="Left" BackColor="#e0e0e0" >
                        <asp:TableRow>
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell>
                                <asp:Table ID="Table1" runat="server" CellSpacing="0" Width="140px" >
                                    <asp:TableRow ><asp:TableCell Height="25px"  BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell Height="25px"  BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell Height="25px"  BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell Height="25px"  BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell Height="25px"  ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo01" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP01" runat="server" Height="16px" Width="16px" style="top: 182px; left: 155px; position: absolute;" >P01</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP01N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP01N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP01N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP01N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP01N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo02" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP02" runat="server" Height="16px" Width="16px" style="top: 210px; left: 155px; position: absolute;" >P02</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP02N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP02N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP02N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP02N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP02N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo03" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP03" runat="server" Height="16px" Width="16px" style="top: 238px; left:155px; position: absolute;" >P03</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP03N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP03N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP03N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP03N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP03N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo04" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP04" runat="server" Height="16px" Width="16px" style="top: 266px; left:155px; position: absolute;" >P04</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP04N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP04N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP04N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP04N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:133px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP04N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo05" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP05" runat="server" Height="16px" Width="16px" style="top: 294px; left:155px; position: absolute;" >P05</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP05N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP05N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP05N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP05N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP05N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo06" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP06" runat="server" Height="16px" Width="16px" style="top: 322px; left:155px; position: absolute;" >P06</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP06N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP06N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP06N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP06N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP06N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo07" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP07" runat="server" Height="16px" Width="16px" style="top: 350px; left:155px; position: absolute;" >P07</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP07N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP07N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP07N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP07N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP07N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo08" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP08" runat="server" Height="16px" Width="16px" style="top: 378px; left:155px; position: absolute;" >P08</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP08N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP08N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP08N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP08N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP08N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo09" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP09" runat="server" Height="16px" Width="16px" style="top: 406px; left:155px; position: absolute;" >P09</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP09N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP09N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP09N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP09N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP09N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo10" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP10" runat="server" Height="16px" Width="16px" style="top: 434px; left:155px; position: absolute;" >P10</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP10N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP10N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP10N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP10N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP10N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo11" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP11" runat="server" Height="16px" Width="16px" style="top: 462px; left:155px; position: absolute;" >P11</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP11N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP11N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP11N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP11N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP11N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo12" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP12" runat="server" Height="16px" Width="16px" style="top: 490px; left:155px; position: absolute;" >P12</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP12N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP12N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP12N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP12N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP12N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo13" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP13" runat="server" Height="16px" Width="16px" style="top: 518px; left:155px; position: absolute;" >P13</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP13N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP13N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP13N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP13N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP13N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo14" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP14" runat="server" Height="16px" Width="16px" style="top: 546px; left:155px; position: absolute;" >P14</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP14N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP14N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP14N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP14N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP14N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo15" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP15" runat="server" Height="16px" Width="16px" style="top: 574px; left:155px; position: absolute;" >P15</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP15N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP15N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP15N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP15N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP15N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo16" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP16" runat="server" Height="16px" Width="16px" style="top: 602px; left:155px; position: absolute;" >P16</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP16N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP16N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP16N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP16N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP16N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo17" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP17" runat="server" Height="16px" Width="16px" style="top: 630px; left:155px; position: absolute;" >P17</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP17N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP17N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP17N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP17N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP17N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo18" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP18" runat="server" Height="16px" Width="16px" style="top: 658px; left:155px; position: absolute;" >P18</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP18N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP18N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP18N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP18N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP18N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo19" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP19" runat="server" Height="16px" Width="16px" style="top: 686px; left:155px; position: absolute;" >P19</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP19N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP19N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP19N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP19N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP19N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                </asp:Table>
                            </asp:TableCell>
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell>
                                <asp:Table ID="tblPasillos02" runat="server" CellSpacing="0" Width="140px" >
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo20" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP20" runat="server" Height="16px" Width="16px" style="top: 42px; left:219px; position: absolute;" >P20</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP20N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP20N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 34px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP20N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP20N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP20N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 42px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo21" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP21" runat="server" Height="16px" Width="16px" style="top: 70px; left:219px; position: absolute;" >P21</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP21N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP21N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 62px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP21N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP21N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP21N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 70px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo22" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP22" runat="server" Height="16px" Width="16px" style="top: 98px; left:219px; position: absolute;" >P22</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP22N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP22N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 90px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP22N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP22N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP22N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 98px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo23" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP23" runat="server" Height="16px" Width="16px" style="top: 126px; left:219px; position: absolute;" >P23</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP23N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP23N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 118px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP23N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP23N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP23N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 126px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo24" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP24" runat="server" Height="16px" Width="16px" style="top: 154px; left:219px; position: absolute;" >P24</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP24N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP24N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 146px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP24N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP24N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP24N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 154px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo25" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP25" runat="server" Height="16px" Width="16px" style="top: 182px; left:219px; position: absolute;" >P25</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP25N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP25N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 174px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP25N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP25N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP25N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 182px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo26" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP26" runat="server" Height="16px" Width="16px" style="top: 210px; left:219px; position: absolute;" >P26</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP26N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP26N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 202px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP26N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP26N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP26N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 210px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo27" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP27" runat="server" Height="16px" Width="16px" style="top: 238px; left:219px; position: absolute;" >P27</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP27N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP27N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 230px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP27N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP27N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP27N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 238px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo28" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP28" runat="server" Height="16px" Width="16px" style="top: 266px; left:219px; position: absolute;" >P28</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP28N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP28N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 258px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP28N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP28N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP28N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 266px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo29" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP29" runat="server" Height="16px" Width="16px" style="top: 294px; left:219px; position: absolute;" >P29</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP29N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP29N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 286px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP29N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP29N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP29N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 294px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo30" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP30" runat="server" Height="16px" Width="16px" style="top: 322px; left:219px; position: absolute;" >P30</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP30N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP30N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 314px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP30N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP30N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP30N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 322px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo31" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP31" runat="server" Height="16px" Width="16px" style="top: 350px; left:219px; position: absolute;" >P31</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP31N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP31N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 342px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP31N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP31N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP31N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 350px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo32" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP32" runat="server" Height="16px" Width="16px" style="top: 378px; left:219px; position: absolute;" >P32</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP32N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP32N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 370px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP32N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP32N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP32N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 378px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo33" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP33" runat="server" Height="16px" Width="16px" style="top: 406px; left:219px; position: absolute;" >P33</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP33N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP33N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 398px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP33N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP33N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP33N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 406px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo34" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP34" runat="server" Height="16px" Width="16px" style="top: 434px; left:219px; position: absolute;" >P34</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP34N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP34N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 426px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP34N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP34N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP34N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 434px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo35" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP35" runat="server" Height="16px" Width="16px" style="top: 462px; left:219px; position: absolute;" >P35</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP35N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP35N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 454px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP35N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP35N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP35N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 462px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo36" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP36" runat="server" Height="16px" Width="16px" style="top: 490px; left:219px; position: absolute;" >P36</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP36N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP36N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 482px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP36N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP36N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP36N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 490px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo37" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP37" runat="server" Height="16px" Width="16px" style="top: 518px; left:219px; position: absolute;" >P37</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP37N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP37N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 510px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP37N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP37N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP37N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 518px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo38" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP38" runat="server" Height="16px" Width="16px" style="top: 546px; left:219px; position: absolute;" >P38</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP38N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP38N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 538px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP38N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP38N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP38N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 546px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo39" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP39" runat="server" Height="16px" Width="16px" style="top: 574px; left:219px; position: absolute;" >P39</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP39N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP39N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 566px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP39N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP39N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP39N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 574px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo40" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP40" runat="server" Height="16px" Width="16px" style="top: 602px; left:219px; position: absolute;" >P40</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP40N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP40N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 594px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP40N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP40N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP40N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 602px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo41" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP41" runat="server" Height="16px" Width="16px" style="top: 630px; left:219px; position: absolute;" >P41</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP41N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP41N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 622px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP41N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP41N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP41N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 630px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo42" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP42" runat="server" Height="16px" Width="16px" style="top: 658px; left:219px; position: absolute;" >P42</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP42N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP42N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 650px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP42N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP42N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP42N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 658px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo43" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP43" runat="server" Height="16px" Width="16px" style="top: 686px; left:219px; position: absolute;" >P43</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP43N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP43N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 678px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP43N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP43N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP43N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 686px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                </asp:Table>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow><asp:TableCell Height="10px" ></asp:TableCell></asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell>
                                <asp:Table ID="tblPasillos03" runat="server" CellSpacing="0" Width="140px" >
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo44" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP44" runat="server" Height="16px" Width="16px" style="top: 728px; left:155px; position: absolute;" >P44</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP44N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP44N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP44N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP44N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP44N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo45" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP45" runat="server" Height="16px" Width="16px" style="top: 756px; left:155px; position: absolute;" >P45</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP45N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP45N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP45N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP45N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP45N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                       </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo46" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP46" runat="server" Height="16px" Width="16px" style="top: 784px; left:155px; position: absolute;" >P46</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP46N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP46N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 776px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP46N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP46N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP46N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 784px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo47" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP47" runat="server" Height="16px" Width="16px" style="top: 812px; left:155px; position: absolute;" >P47</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP47N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP47N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP47N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP47N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP47N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo48" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP48" runat="server" Height="16px" Width="16px" style="top: 840px; left:155px; position: absolute;" >P48</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP48N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP48N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP48N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP48N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP48N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo49" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP49" runat="server" Height="16px" Width="16px" style="top: 868px; left:155px; position: absolute;" >P49</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP49N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP49N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP49N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP49N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP49N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo50" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP50" runat="server" Height="16px" Width="16px" style="top: 896px; left:155px; position: absolute;" >P50</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP50N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP50N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP50N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP50N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP50N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo51" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP51" runat="server" Height="16px" Width="16px" style="top: 924px; left:155px; position: absolute;" >P51</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP51N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP51N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP51N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP51N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP51N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo52" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP52" runat="server" Height="16px" Width="16px" style="top: 952px; left:155px; position: absolute;" >P52</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP52N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP52N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:150px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP52N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:14px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:31px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:48px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:65px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:82px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:99px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:116px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP52N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:133px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP52N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:150px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                </asp:Table>
                            </asp:TableCell>
                            <asp:TableCell Width="90px"></asp:TableCell>
                            <asp:TableCell>
                                <asp:Table ID="tblPasillos04" runat="server" CellSpacing="0" Width="140px" >
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo53" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP53" runat="server" Height="16px" Width="16px" style="top: 728px; left:219px; position: absolute;" >P53</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP53N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP53N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 720px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP53N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP53N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP53N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 728px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo54" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP54" runat="server" Height="16px" Width="16px" style="top: 756px; left:219px; position: absolute;" >P54</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP54N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP54N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 748px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP54N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP54N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP54N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 756px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell Height="25px" Width="138px" ></asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo55" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP55" runat="server" Height="16px" Width="16px" style="top: 812px; left:219px; position: absolute;" >P55</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP55N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP55N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 804px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP55N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP55N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP55N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 812px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo56" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP56" runat="server" Height="16px" Width="16px" style="top: 840px; left:219px; position: absolute;" >P56</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP56N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP56N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 832px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP56N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP56N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP56N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 840px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo57" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP57" runat="server" Height="16px" Width="16px" style="top: 868px; left:219px; position: absolute;" >P57</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP57N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP57N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 860px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP57N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP57N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP57N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 868px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo58" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP58" runat="server" Height="16px" Width="16px" style="top: 896px; left:219px; position: absolute;" >P58</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP58N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP58N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 888px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP58N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP58N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP58N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 896px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                    </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo59" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP59" runat="server" Height="16px" Width="16px" style="top: 924px; left:219px; position: absolute;" >P59</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP59N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP59N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 916px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP59N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP59N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP59N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 924px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                       </asp:TableCell></asp:TableRow>
                                    <asp:TableRow ><asp:TableCell ID="tcPasillo60" runat="server" Height="25px"  BorderWidth="1px" BorderColor="Gray" >
                                        <asp:Panel ID="pnlP60" runat="server" Height="16px" Width="16px" style="top: 952px; left:219px; position: absolute;" >P60</asp:Panel>
                                        <%-- Piso 01 --%>
                                        <asp:Panel ID="pnlP60N1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP60N1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 944px; left:248px; position: absolute;" ></asp:Panel>--%>
                                        <%-- Piso 02 --%>
                                        <asp:Panel ID="pnlP60N2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:367px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:350px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:333px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:316px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:299px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:282px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:265px; position: absolute;" ></asp:Panel>
                                        <asp:Panel ID="pnlP60N2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:248px; position: absolute;" ></asp:Panel>
                                        <%--<asp:Panel ID="pnlP60N2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 952px; left:248px; position: absolute;" ></asp:Panel>--%>
                                                   </asp:TableCell></asp:TableRow>
                                </asp:Table>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </ContentTemplate>
            </ajax:TabPanel>
            <ajax:TabPanel ID="tabAlmacen02" runat="server" HeaderText="Almacén 2" >
                <ContentTemplate>
                    <div id="pnlAlmacen02" runat="server" style="height: 1600px;" ></div>
                </ContentTemplate>
            </ajax:TabPanel>
            <ajax:TabPanel ID="tabAlmacen03" runat="server" HeaderText="Almacén 3" >
                <ContentTemplate>
                    <div id="pnlAlmacen03" runat="server" style="height: 1600px;" ></div>
                </ContentTemplate>
            </ajax:TabPanel>
        </ajax:TabContainer>
        <asp:Panel ID="pnlLotes" runat="server" style="position: absolute; top: 240px; left: 720px; font-size: 13px; text-align: center;" GroupingText="Lotes:" Width="280px" >
            <table>
                <tr>
                    <td style="text-align: left;">
                        <asp:Label ID="Label1" runat="server" Font-Size="Medium" Text="Total de cajas:" ></asp:Label>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblTotalDeCajas" runat="server" Font-Size="Medium" Font-Bold="true" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:ListBox ID="lstLotes" runat="server" Width="240px" Height="500px" ></asp:ListBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    </form>
</body>
</html>