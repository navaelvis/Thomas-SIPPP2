<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ExistenciaPorAlmacenPorProductoPorLote.aspx.cs" Inherits="Inventario_MateriaPrima_Reportes_ExistenciaPorAlmacenPorProductoPorLote" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script>
        function resetPosition(object, args) {
            var tb = document.getElementById(object._element.id); // tb.id is the associated textbox ID in the grid.
            // Get the position with scrolling.
            var tbposition = [tb.offsetLeft + tb.offsetParent.offsetLeft, tb.offsetTop + tb.offsetParent.offsetTop];
            var xposition = tbposition[0] - 40; // -40 lined it up horizontally with the textbox in my circumstance
            var yposition = tbposition[1] + 22; // 22 = textbox height + no spacing

            var ex = object._completionListElement;
            if (ex)
                //$common.setLocation(ex, new Sys.UI.Point(xposition, yposition));
                //$common.setLocation(ex, new Sys.UI.Point(tb.offsetParent.offsetLeft + 351, tb.offsetParent.offsetTop + 190));
                $common.setLocation(
                    ex,
                    new Sys.UI.Point(
                        //tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetLeft + 1,
                        //tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetTop + 9
                        ));
        }
    </script>
     <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" GroupingText="Parámetros:" >
        <table>
            <tr>
                <td>
                    A la fecha:
                </td>
                <td>
                    <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                </td>
            </tr>
            <tr style="vertical-align:top;">
                <td>
                    Almacen:
                </td>
                <td>
                    <asp:DropDownList ID="drpAlmacenes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpAlmacenes_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                    <asp:ListBox ID="lstAlmacenes" runat="server" Font-Size="12px" OnSelectedIndexChanged="lstAlmacenes_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
                <td>Producto:</td>
                <td>
                    <asp:DropDownList ID="drpArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                    <asp:ListBox ID="lstArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="lstArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
                <td>Lote:</td>
                <td>
                    <ajax:AutoCompleteExtender ID="autoNumeroDeLote" runat="server" ServiceMethod="BuscarCoincidenciaDeNumeroDeLote"
                        MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtNumeroDeLote"
                        FirstRowSelected="false" OnClientShown="resetPosition" ></ajax:AutoCompleteExtender>
                    <asp:TextBox ID="txtNumeroDeLote" runat="server" Font-Size="12px" Width="200px" AutoPostBack="true" ></asp:TextBox>
                </td>
                <td>
                    <asp:Button ID="btnGenerarReporte" runat="server" OnClick="btnGenerarReporte_Click" Font-Size="12px" Text="Generar reporte" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <hr />
</asp:Content>

