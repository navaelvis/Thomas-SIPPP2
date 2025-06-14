<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ListadosParaCoteo.aspx.cs" Inherits="Inventario_ProductosTerminados_InventarioFisico_ListadosParaCoteo" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function ImprimirOrdenCompra() {
            var divReporte = document.getElementById('divReporte');
            var newWin = window.open('', 'Print-Window', 'width=1000,height=700');
            //divReporte.style.fontStyle.fontFamily = "Arial";
            newWin.document.open();
            newWin.document.write('<html><body style="font-family: Arial;" onload="window.print()" >' + divReporte.innerHTML + '</body></html>');
            newWin.document.close();
            //setTimeout(function () { newWin.close(); }, 10);
        }
    </script>
    <table style="margin: auto; font-size: 12px;">
        <tr>
            <td>Almacén:</td>
            <td><asp:DropDownList ID="drpAlmacenes" runat="server" ></asp:DropDownList></td>
        </tr>
        <tr>
            <td>Pasillo(s):</td>
            <td>
                <asp:TextBox ID="txtPasillos" runat="server" ></asp:TextBox>
                <ajax:TextBoxWatermarkExtender runat="server" TargetControlID="txtPasillos" WatermarkText="Blanco para todos" WatermarkCssClass="marcaDeAgua" ></ajax:TextBoxWatermarkExtender>
            </td>
            <td>
                <asp:Button ID="btnGenerar" runat="server" Font-Size="12px" Text="Generar" style="margin: auto;" OnClick="btnGenerar_Click" />
            </td>
            <td>
                <asp:Button ID="btnImprimir" runat="server" Font-Size="12px" Text="Imprimir" style="margin: auto;" OnClientClick="ImprimirOrdenCompra();" />
            </td>
        </tr>
    </table>
    <div id="divReporte" style="margin: auto;" >
        <asp:Panel ID="pnlReporte" runat="server" HorizontalAlign="Center" ></asp:Panel>
    </div>
</asp:Content>