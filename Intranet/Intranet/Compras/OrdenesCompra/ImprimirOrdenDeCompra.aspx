<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ImprimirOrdenDeCompra.aspx.cs" Inherits="Compras_OrdenesCompra_ImprimirOrdenDeCompra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function ImprimirOrdenCompra() {
            var divToPrint = document.getElementById('divToPrint');
            var newWin = window.open('', 'Print-Window', 'width=1000,height=700');
            //divToPrint.style.fontStyle.fontFamily = "Arial";
            newWin.document.open();
            newWin.document.write('<html><body onload="window.print()" >' + divToPrint.innerHTML + '</body></html>');
            newWin.document.close();
            //setTimeout(function () { newWin.close(); }, 10);

            ////Get the HTML of div
            //var divElements = document.getElementById(divToPrint).innerHTML;
            ////Get the HTML of whole page
            //var oldPage = document.body.innerHTML;
            ////Reset the page's HTML with div's HTML only
            //document.body.innerHTML =
            //  "<html><head><title></title></head><body>" +
            //  divElements + "</body>";
            ////Print Page
            //window.print();
            ////Restore orignal HTML
            //document.body.innerHTML = oldPage;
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
        <div id="divToPrint"  >
            <table id="tblMenbrete" align="Center" border="0" style="font-size:12px; font-family: Calibri;">
                <tr>
                    <td>
                        <asp:Image ID="imaLogoTransparente" runat="server" ImageUrl="~/Images/ZuplaLogoRifFondoTrasnparente.png" />
                    </td>
                    <td style="width: 90px;" ></td>
                    <td style="margin: auto; text-align: center;">
                        Calle 147 Nro. 61-77. Zona Industrial de Maracaibo. Apartado<br />
                        No. 901. Telf.: 0261-7360679, 7361719, 7362919, 7362639<br />
                        7360605. Fax: (0261) 7361186. E-mail: zuplaca@cantv.net<br />
                                       Maracaibo - Venezuela<br />
                                       <b>RIF: J-070090707</b>
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <table id="ctl00_ContentPlaceHolder1_tblOrdenCompra" align="Center" border="0" style="font-size:12px;">
		        <tr>
			        <td align="left">
                        <table cellpadding="0" cellspacing="0" border="0" style="font-size:15px; font-family: Calibri;" >
                            <tr>
                                <td>N° de O/C:</td><td>
                                                        <asp:TextBox ID="txtCriterioDeBusqueda" runat="server" Font-Names="Calibri" Font-Size="12px" ToolTip="Ingrese el número de O/C. Ej.: 000001" Visible="true" Width="50px" style="text-align:center;" ></asp:TextBox>
                                                        <asp:LinkButton ID="lnkNumeroOC" runat="server" Font-Size="15px" ForeColor="Blue" OnClick="lnkNumeroOC_Click" Font-Names="Calibri" Visible="false" BackColor="White" Font-Bold="true" ></asp:LinkButton>
                                                        <asp:LinkButton ID="btnNumeroDeOC" runat="server" BackColor="LightGray" Font-Bold="true" Font-Names="Calibri" Font-Size="14px" Visible="false" Width="125px"
                                                             Font-Underline="false" ></asp:LinkButton>
                                                        <asp:ImageButton ID="btnBuscarOC" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarOC_Click" />
                                                   </td>
                            </tr>
                            <tr>
                                <td>Proveedor:</td><td>
                                                        <asp:LinkButton ID="lnkNombreProveedor" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" Visible="false" BackColor="White" Font-Bold="true" ></asp:LinkButton>
                                                   </td>
                                <td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td>
                                <td>Rif:</td><td><asp:TextBox ID="txtRIF" runat="server" Font-Size="12px" style="border: none;" ReadOnly="true" Font-Bold="true" ></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>Dirección:</td>
                                <td colspan="6" ><asp:TextBox ID="txtDireccion" runat="server" Font-Size="12px" Width="485px" style="border: none;" ReadOnly="true" Font-Bold="true" ></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>Persona de contacto:</td>
                                <td colspan="6" >
                                    <table cellpadding="0" cellspacing="0" border="0" >
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtPersonaDeContacto" runat="server" Font-Size="12px" Width="170px" style="border: none;" ReadOnly="true" Font-Bold="true" ></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            </td>
                                            <td>Teléfono:</td>
                                            <td>
                                                <asp:TextBox ID="txtTelefonoDeContacto" runat="server" Font-Size="12px" Width="214px" style="border: none;" ReadOnly="true" Font-Bold="true" ></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <%--<tr>
                                <td>Grupo de proveedor:</td><td>
                                                                <asp:DropDownList ID="drpGrupoDeProveedor" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpGrupoDeProveedor_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                            </td>
                            </tr>--%>
                            <tr>
                                <td>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="pnlDetalle" runat="server" BackColor="LightGray" BorderStyle="Double" GroupingText="Detalle" BorderWidth="0px" style="font-size:15px; font-family: Calibri;" >
                            <asp:GridView ID="grvDetalle" runat="server" AutoGenerateColumns="false"
                                HeaderStyle-Font-Size="10px"
                                CellSpacing="0" CellPadding="0"
                                style="margin: auto; font-size:15px; font-family: Calibri;"
                                SelectedRowStyle-BackColor="LightGreen"
                                BackColor="White"
                                                            >
                                <Columns>
                                    <asp:TemplateField HeaderText="Artículo" >
                                        <ItemTemplate>
                                            <%--<asp:TextBox ID="txtArticulo" runat="server" Font-Size="12px" AutoPostBack="true" BorderStyle="None" Height="50px" Width="400px" TextMode="MultiLine" Text='<%# Bind("articulo") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:TextBox>--%>
                                            <asp:Label ID="txtArticulo" runat="server" Font-Size="12px" BorderStyle="None" BackColor="White" Width="400px" Text='<%# Bind("articulo") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidad" runat="server" Font-Size="12px" AutoPostBack="true" BorderStyle="None" style="text-align: center;" Width="75px" Text='<%# Bind("cantidad") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Precio" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPrecio" runat="server" Font-Size="12px" AutoPostBack="true" BorderStyle="None" style="text-align: right;" onblur="txtPrecio_Blur(this)" onfocus="txtPrecio_Focus(this)" Width="100px" Text='<%# Bind("precio") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Precio Total" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPrecioTotal" runat="server" Font-Size="12px" AutoPostBack="true" BorderStyle="None" style="text-align: right;" Width="100px" ReadOnly="true" Text='<%# Bind("precioTotal") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="font-size:15px; font-family: Calibri;">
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
                        <table style="font-size:15px; font-family: Calibri; display: none;">
                            <tr>
                                <td align="left" valign="top" >Observación: </td>
                                <td>
                                    <asp:TextBox ID="txtObservacion" runat="server" Font-Size="12px" TextMode="MultiLine" Width="620px" Height="50px" style="overflow: hidden;" ReadOnly="true" ></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="font-size:15px; font-family: Calibri;">
                            <tr>
                                <td align="left" valign="top" >Solicitado por: </td>
                                <td align="left" valign="top" >
                                    <asp:Label ID="lblSolicitante" runat="server" BackColor="White" Width="75px" style="text-align: center;" ></asp:Label>
                                </td>
                                <td style="width: 280px;"></td>
                                <td align="left" valign="top" >Aprobado por: </td>
                                <td align="left" valign="top" >
                                    <asp:Label ID="lblAprobante" runat="server" BackColor="White" Width="75px" style="text-align: center;" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" ></td>
                                <td align="left" valign="top" ></td>
                                <td style="width: 280px;"></td>
                                <td colspan="2" align="left" valign="top" >
                                    <asp:Image ID="imaFirma" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <asp:Button ID="btnImprimir" runat="server" Font-Size="12px" Text="Imprimir" style="margin: auto;" OnClientClick="ImprimirOrdenCompra();" />
    </asp:Panel>
</asp:Content>

