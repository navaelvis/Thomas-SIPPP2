<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ImprimirOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_ImprimirOrdenCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function ImprimirOrdenCompra() {
            var divToPrint = document.getElementById('divToPrint');
            var newWin = window.open('', 'Print-Window', 'width=1000,height=700');
            divToPrint.style.fontStyle .fontFamily = "Arial,Arial,Arial";
            newWin.document.open();
            newWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');
            newWin.document.close();
            setTimeout(function () { newWin.close(); }, 10);
        }
    </script>
    <style type="text/css">
        .body {
            font-family: Arial;
        }
    </style>
    <table style="margin: auto;">
        <tr>
            <td style="vertical-align: top;">
                <asp:Panel ID="pnlParámetros" runat="server" GroupingText="Parámetros de busqueda:" Font-Size="12px" >
                    <asp:Table ID="tblParámetros" runat="server" >
                        <asp:TableRow>
                            <asp:TableCell>
                                Fecha:
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell>
                                Numero de orden:
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:TextBox ID="txtNumeroOrdenCompra" runat="server" Font-Size="12px" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell>
                                Proveedor:
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:TextBox ID="txtProveedor" runat="server" Font-Size="12px" Width="250px" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                    <br />
                    <asp:Button ID="btnBuscarOrden" runat="server" Text="Buscar" OnClick="btnBuscarOrden_Click" />
                </asp:Panel>
            </td>
            <td style="vertical-align: top;">
                <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes aprobadas" Font-Size="12px" >
                    <div style="overflow: auto; height: 111px" >
                        <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                            HeaderStyle-BackColor="#8db4e3" SelectedRowStyle-BackColor="AliceBlue" 
                            OnRowCreated="grvOrdenes_RowCreated" OnRowDataBound="grvOrdenes_RowDataBound" >
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="numeroOrdenCompra" HeaderText="Numero OC" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="250px" />
                                <asp:TemplateField HeaderText="Impresa" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblImpresa" runat="server" Text='<%# Eval("impresa").ToString() == "True" ? "Si" : "No" %>' Font-Size="12px" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td style="text-align: center;" colspan="2" >
                <button id="btnImprimir" runat="server" name="Imprimir orden de compra" onclick="ImprimirOrdenCompra();" >Imprimir</button>
            </td>
        </tr>
    </table>
    <div id="divToPrint" >
        <table id="tblOrdenCompra" style="margin: auto; width: 750px; border-width: 1px;  ">
            <tr>
                <td style="text-align: left; height: 120px;">
                    <br />
                    <asp:Image ID="ima" runat="server" ImageUrl="~/Images/logo zupla.JPG" />
                    <br />
                </td>
            </tr>
            <tr >
                <td style="font-size: 12px; " >
                    <table>
                        <tr >
                            <td style="width: 60px; ">Maracaibo,</td>
                            <td style="width: 20px; border-width: 1px;  text-align: center;">
                                <asp:Label ID="lblDia" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                            <td style="width: 20px; ">de</td>
                            <td style="width: 100px; border-width: 1px;  text-align: center;">
                                <asp:Label ID="lblMes" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                            <td style="width: 40px;" >de 20</td>
                            <td style="width: 20px; border-width: 1px;  text-align: center;">
                                <asp:Label ID="lblAno" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td style="width: 140px;">Nombre o razón social:</td>
                            <td style=" border-width: 1px; width: 430px;">
                                <asp:Label ID="lblProveedor" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                            <td style="width: 20px;">R.I.F.:</td>
                            <td style="">
                                <asp:Label ID="lblRif" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td style="width: 60px;">Dirección:</td>
                            <td>
                                <asp:Label ID="lblDir" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td style="width: 140px;">Condiciones de pago:</td>
                            <td>
                                <asp:Label ID="lblCondicionPago" runat="server" Font-Bold="true" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="height: 15px">
                    <asp:Table ID="tbl" runat="server" HorizontalAlign="Center" >
                        <asp:TableRow>
                            <asp:TableCell>Sírvase a despachar con cargo a nuestra cuenta lo siguiente:</asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </td>
            </tr>
        </table>
        <table id="tblOrdenCompraDetalle" style="margin: auto;">
            <tr>
                <td style="text-align: center;" >
                    <asp:Table ID="tblDetalle" runat="server" CellSpacing="0" HorizontalAlign="Center" 
                        Font-Size="12px" BorderWidth="1px" Width="760px" BorderColor="Transparent" >
                        <asp:TableRow Height="27px">
                            <asp:TableCell HorizontalAlign="Center" Width="95px" ></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" Width="440px" ></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" Width="80px" ></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" ></asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad01" runat="server" BorderStyle="None" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblArticulo01" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion01" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblPrecioUnitario01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblPrecioTotal01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad02" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo02" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion02" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad03" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo03" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion03" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad04" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo04" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion04" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad05" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo05" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion05" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad06" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo06" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion06" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad07" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo07" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion07" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad08" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo08" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion08" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad09" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo09" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion09" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad10" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo10" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion10" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad11" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo11" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion11" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad12" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo12" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion12" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad13" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo13" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion13" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad14" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo14" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion14" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad15" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo15" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion15" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad16" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo16" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion16" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" BorderColor="Transparent" >
                                <asp:Label ID="lblCantidad17" runat="server" BorderStyle="None" Width="50px" style="text-align: center;" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell style="text-align: left;" >
                                <asp:Label ID="lblArticulo17" runat="server" ></asp:Label>&nbsp;
                                <asp:Label ID="lblDescripcion17" runat="server" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioUnitario17" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" >
                                <asp:Label ID="lblPrecioTotal17" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" ></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" ></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" ></asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" >
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblImpuesto" runat="server" Text="" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" ></asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow Height="25px">
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Center" ><b></b></asp:TableCell>
                            <asp:TableCell HorizontalAlign="Right" ></asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </td>
            </tr>
        </table>
    </div>
    <asp:Panel ID="pnlNumeroOrdenCompra" runat="server" BackColor="White" HorizontalAlign="Center" Font-Size="12px" >
        <br />
        Ingrese el numero de orden de compra impreso en el formato:
        <br />
        <br />
        <asp:TextBox ID="txtNumeroOrdenCompraImpreso" runat="server" Font-Size="12px" style="text-align: center;" ></asp:TextBox>
        <br />
        <asp:RegularExpressionValidator ID="valTxtNumeroOrdenCompra" runat="server"
            ControlToValidate="txtNumeroOrdenCompraImpreso"
            ErrorMessage="*"
            ValidationExpression="\d{6}"
            SetFocusOnError="true" ></asp:RegularExpressionValidator>
        <br />
        <asp:Label ID="lblInfoNumeroOrdenCompra" runat="server" ></asp:Label>
        <br />
        <asp:Button ID="btnAceptar" runat="server" Font-Size="12px" Text="Aceptar" OnClick="btnAceptar_Click" />
        &nbsp;
        <asp:Button ID="btnCancelar" runat="server" Font-Size="12px" Text="Cancelar" />
        <br />
        <br />
    </asp:Panel>
    <ajax:ModalPopupExtender ID="modNumeroOrdenCompra" runat="server" BackgroundCssClass="modalEmpacadores"
        CancelControlID="btnCancelar"
        PopupControlID="pnlNumeroOrdenCompra"
        TargetControlID="btnImprimir" ></ajax:ModalPopupExtender>
</asp:Content>

