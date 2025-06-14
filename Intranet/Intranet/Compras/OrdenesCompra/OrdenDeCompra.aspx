<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="OrdenDeCompra.aspx.cs" Inherits="Compras_OrdenesCompra_OrdenDeCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script>
        function txtPrecio_Blur(sender) {
            //var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_" + sender);
            var ctrl = document.getElementById(sender.id);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function txtPrecio_Focus(sender) {
            //var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_" + sender);
            var ctrl = document.getElementById(sender.id);
            if (ctrl != null) {
                RemoverPuntos(ctrl);
            }
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }

        function RemoverPuntos(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', '');
                }
            }
        }

        function resetPosition(object, args) {
            var tb = document.getElementById(object._element.id); // tb.id is the associated textbox ID in the grid.
            // Get the position with scrolling.
            var tbposition = [tb.offsetLeft + tb.offsetParent.offsetLeft, tb.offsetTop + tb.offsetParent.offsetTop];
            var xposition = tbposition[0] - 40; // -40 lined it up horizontally with the textbox in my circumstance
            var yposition = tbposition[1] + 22; // 22 = textbox height + no spacing

            var ex = object._completionListElement;
            if (ex)
                //$common.setLocation(ex, new Sys.UI.Point(xposition, yposition));
                $common.setLocation(ex, new Sys.UI.Point(tb.offsetParent.offsetLeft + 351, tb.offsetParent.offsetTop + 190));
                
        }

        function resetPositionArticulo(object, args) {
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
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetLeft,
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetTop + 5
                        ));
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlOrdenDeCompra" runat="server" Font-Size="12" HorizontalAlign="Center" BackColor="AliceBlue" >
        <asp:Table ID="tblOrdenCompra" runat="server" HorizontalAlign="Center" Font-Size="12px" >
            <asp:TableRow>
                <asp:TableCell HorizontalAlign="Left">
                    <table cellpadding="0" cellspacing="0" border="0" >
                        <tr>
                            <td>N° de O/C:</td><td>
                                                    <asp:TextBox ID="txtCriterioDeBusqueda" runat="server" Font-Names="Calibri" Font-Size="12px" ToolTip="Ingrese el número de O/C. Ej.: 000001" Visible="true" Width="50px" style="text-align:center;" ></asp:TextBox>
                                                    <ajax:MaskedEditExtender ID="mskCriterioDeBusqueda" runat="server" Mask="999999" TargetControlID="txtCriterioDeBusqueda" ></ajax:MaskedEditExtender>
                                                    <asp:LinkButton ID="btnNumeroDeOC" runat="server" BackColor="LightGray" Font-Bold="true" Font-Names="Calibri" Font-Size="14px" Visible="false" Width="125px"
                                                         Font-Underline="false" ></asp:LinkButton>
                                                    <asp:ImageButton ID="btnBuscarOC" runat="server" ImageUrl="~/Images/search.gif" />
                                               </td>
                        </tr>
                        <tr>
                            <td>Proveedor:</td><td>
                                                    <asp:TextBox ID="txtRazonSocial" runat="server" Font-Size="12px" Width="300px" AutoPostBack="true" OnTextChanged="txtRazonSocial_TextChanged" ></asp:TextBox>
                                                    <asp:LinkButton ID="lnkNombreProveedor" runat="server" Font-Size="12px" ForeColor="Blue" OnClick="lnkNombreProveedor_Click" Font-Names="Calibri" Visible="false" ></asp:LinkButton>
                                                    <ajax:AutoCompleteExtender ID="autoRazonSocial" runat="server" ServiceMethod="BuscarCoincidenciaDeProveedor"
                                                        MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtRazonSocial"
                                                        FirstRowSelected="false" OnClientShown="resetPosition" ></ajax:AutoCompleteExtender>
                                               </td>
                            <td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td>
                            <td>Rif:</td><td><asp:TextBox ID="txtRIF" runat="server" Font-Size="12px" ></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Grupo de proveedor:</td><td>
                                                            <asp:DropDownList ID="drpGrupoDeProveedor" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpGrupoDeProveedor_SelectedIndexChanged" ></asp:DropDownList>
                                                        </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                        </tr>
                        
                    </table>
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell>
                    <asp:Panel ID="pnlDetalle" runat="server" BackColor="LightGray" BorderStyle="Double" GroupingText="Detalle" >
                        <asp:GridView ID="grvDetalle" runat="server" AutoGenerateColumns="false"
                            HeaderStyle-Font-Size="10px"
                            CellSpacing="0" CellPadding="0"
                                                        >
                            <Columns>
                                <asp:TemplateField HeaderText="Artículo" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtArticulo" runat="server" Font-Size="12px" AutoPostBack="true" OnTextChanged="txtArticulo_TextChanged" BorderStyle="None" Width="400px" Text='<%# Bind("articulo") %>' ></asp:TextBox>
                                        <ajax:AutoCompleteExtender ID="autoArticulo" runat="server" ServiceMethod="BuscarCoincidenciaDeArticulo"
                                            MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtArticulo"
                                            FirstRowSelected="false" OnClientShown="resetPositionArticulo" ></ajax:AutoCompleteExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cantidad" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCantidad" runat="server" Font-Size="12px" AutoPostBack="true" OnTextChanged="txtCantidad_TextChanged" BorderStyle="None" style="text-align: center;" Width="75px" Text='<%# Bind("cantidad") %>' ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Precio" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPrecio" runat="server" Font-Size="12px" AutoPostBack="true" OnTextChanged="txtPrecio_TextChanged" BorderStyle="None" style="text-align: right;" onblur="txtPrecio_Blur(this)" onfocus="txtPrecio_Focus(this)" Width="100px" Text='<%# Bind("precio") %>' ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Precio Total" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPrecioTotal" runat="server" Font-Size="12px" AutoPostBack="true" BorderStyle="None" style="text-align: right;" Width="100px" Enabled="false" Text='<%# Bind("precioTotal") %>' ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell HorizontalAlign="Left" VerticalAlign="Top" >
                    <asp:Table runat="server" >
                        <asp:TableRow>
                            <asp:TableCell Width="480px" VerticalAlign="Top">
                                <asp:LinkButton ID="btnAgregarDetalle" runat="server" Text="Agregar articulo" OnClick="btnAgregarDetalle_Click" ></asp:LinkButton>
                            </asp:TableCell>
                            <asp:TableCell >
                                <table>
                                    <tr>
                                        <td style="width: 100px;">Sub-total</td><td style="text-align: right; width: 150px;" ><asp:Label ID="lblSubTotal" runat="server" Font-Size="14px" style="text-align: right;" ></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>I.V.A. <asp:Label ID="lblIVA" runat="server" Font-Size="12px" ></asp:Label>%</td><td style="text-align: right;" ><asp:Label ID="lblIVAMonto" runat="server" Font-Size="14px" style="text-align: right;" ></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td><b>Total</b></td><td style="text-align: right;"><asp:Label ID="lblTotal" runat="server" Font-Size="14px" style="text-align: right;" Font-Bold="true" ></asp:Label></td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell>
                                Solicitante: <asp:DropDownList ID="drpSolicitante" runat="server" Font-Size="12px" ></asp:DropDownList>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        <table style="font-size: 12px; margin:auto;" >
            <tr>
                <td>
                    
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>

