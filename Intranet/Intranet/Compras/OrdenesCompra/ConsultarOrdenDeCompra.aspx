<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ConsultarOrdenDeCompra.aspx.cs" Inherits="Compras_OrdenesCompra_ConsultarOrdenDeCompra" %>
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
                //$common.setLocation(ex, new Sys.UI.Point(tb.offsetParent.offsetLeft + 351, tb.offsetParent.offsetTop + 190));
                $common.setLocation(
                    ex,
                    new Sys.UI.Point(
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetLeft + 10,
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetTop + 35
                        ));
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
    <asp:UpdatePanel ID="updConsultarOrdenCompra" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;">
                <tr>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlParámetros" runat="server" GroupingText="Parámetros de busqueda:" Font-Size="12px" BackColor="AliceBlue" >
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
                                    <asp:TableCell>
                                        Numero de orden:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtNumeroOrdenCompra" runat="server" Font-Size="12px" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        Proveedor:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtProveedor" runat="server" Font-Size="12px" Width="250px" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:Button ID="btnBuscarOrden" runat="server" Text="Buscar" OnClick="btnBuscarOrden_Click" />
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes de compra:" Font-Size="12px" BackColor="AliceBlue" >
                            <div style="overflow: auto; height: 111px" >
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px" SelectedRowStyle-BackColor="GreenYellow"
                                    HorizontalAlign="Center"
                                    HeaderStyle-BackColor="#8db4e3" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnFecha_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroOrdenCompra" HeaderText="Número OC" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="500px" />
                                        <asp:TemplateField HeaderText="Aprobada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate >
                                                <asp:CheckBox ID="chkAprobada" runat="server" Checked='<%# Eval("aprobada").ToString() == "True" ? true : false %>' Enabled="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                        <hr />
                        <asp:Panel ID="pnlOrdenDeCompra" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="AliceBlue" GroupingText="Orden de compra:" Visible="false" >
                            <table id="ctl00_ContentPlaceHolder1_tblOrdenCompra" align="Center" border="0" style="font-size:12px; background-color: aliceblue;">
		                    <tr>
			                    <td align="left">
                                    <table cellpadding="0" cellspacing="0" border="0" >
                                        <tr>
                                            <td>N° de O/C:</td><td>
                                                                    <asp:LinkButton ID="lnkNumeroOC" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" BackColor="White" ></asp:LinkButton>
                                                               </td>
                                        </tr>
                                        <tr>
                                            <td>Proveedor:</td><td>
                                                                    <asp:LinkButton ID="lnkNombreProveedor" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" BackColor="White" ></asp:LinkButton>
                                                               </td>
                                            <td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td>
                                            <td>Rif:</td><td><asp:TextBox ID="txtRIF" runat="server" Font-Size="12px" Enabled="false" ></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>Grupo de proveedor:</td><td>
                                                                            <asp:DropDownList ID="drpGrupoDeProveedor" runat="server" Font-Size="12px" Enabled="false" ></asp:DropDownList>
                                                                        </td>
                                        </tr>
                                        <tr>
                                            <td>

                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="pnlDetalle" runat="server" BackColor="LightGray" BorderStyle="Double" GroupingText="Detalle" >
                                        <asp:GridView ID="grvDetalle" runat="server" AutoGenerateColumns="false" Enabled="false"
                                            HeaderStyle-Font-Size="10px"
                                            CellSpacing="0" CellPadding="0"
                                                                        >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Artículo" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtArticulo" runat="server" Font-Size="12px" BorderStyle="None" Width="400px" Text='<%# Bind("descripcion") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:TextBox>
                                                        <ajax:AutoCompleteExtender ID="autoArticulo" runat="server" ServiceMethod="BuscarCoincidenciaDeArticulo"
                                                            MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtArticulo"
                                                            FirstRowSelected="false" OnClientShown="resetPositionArticulo" ></ajax:AutoCompleteExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cantidad" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCantidad" runat="server" Font-Size="12px" BorderStyle="None" style="text-align: center;" Width="75px" Text='<%# Bind("cantidad") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Precio" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPrecio" runat="server" Font-Size="12px" BorderStyle="None" style="text-align: right;" onblur="txtPrecio_Blur(this)" onfocus="txtPrecio_Focus(this)" Width="100px" Text='<%# Bind("precio") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Precio Total" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPrecioTotal" runat="server" Font-Size="12px" BorderStyle="None" style="text-align: right;" Width="100px" Enabled="false" Text='<%# Bind("precioTotal") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td align="left" valign="top" style="width:430px;" >
                                                <asp:LinkButton ID="btnAgregarDetalle" runat="server" Text="Agregar articulo" Visible="false" ></asp:LinkButton>
                                            </td>
                                            <td>
                                                <table>
                                                    <tr>
                                                        <td style="width: 80px;">Sub-total</td><td style="text-align: right; width: 180px;" ><asp:Label ID="lblSubTotal" runat="server" Font-Size="14px" style="text-align: right;" ></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td>I.V.A. <asp:Label ID="lblIVA" runat="server" Font-Size="12px" ></asp:Label>%</td><td style="text-align: right;" ><asp:Label ID="lblIVAMonto" runat="server" Font-Size="14px" style="text-align: right;" ></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Total</b></td><td style="text-align: right;"><asp:Label ID="lblTotal" runat="server" Font-Size="14px" style="text-align: right;" Font-Bold="true" ></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td align="left" valign="top" >Observación: </td>
                                            <td>
                                                <asp:TextBox ID="txtObservacion" runat="server" Font-Size="12px" TextMode="MultiLine" Width="620px" Height="50px" Enabled="false" ></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" valign="top" >Solicitante: </td>
                                            <td align="left" valign="top" >
                                                <asp:DropDownList ID="drpSolicitante" runat="server" Font-Size="12px" Enabled="false" ></asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>