<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AprobarOrdenDeCompra.aspx.cs" Inherits="Compras_OrdenesCompra_AprobarOrdenDeCompra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updProveedores" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblOrdenes" runat="server" Font-Size="12px" HorizontalAlign="Center" >
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes pendientes" Font-Size="12px" Width="800px" HorizontalAlign="Center" BackColor="AliceBlue" >
                            <div style="overflow: auto; height: 150px">
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px" HorizontalAlign="Center"
                                    SelectedRowStyle-BackColor="LightGreen"
                                    HeaderStyle-BackColor="#8db4e3" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnFecha_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroOrdenCompra" HeaderText="N° de OC" HeaderStyle-Width="75px" />
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="300px" />
                                        <asp:BoundField DataField="condicionPago" HeaderText="Condición de pago" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" />
                                        <asp:BoundField DataField="totalOrden" HeaderText="Total orden" ItemStyle-HorizontalAlign="Right" />
                                        <asp:TemplateField HeaderText="Aprobación técnica" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" >
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAprobacionTecnicaOrden" runat="server"
                                                    Checked='<%# Eval("aprobacionTecnica").ToString() == "True" ? true : false %>'
                                                    Enabled="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Aprobar" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAprobarOrden" runat="server" OnCheckedChanged="chkAprobarOrden_CheckedChanged" AutoPostBack="true"
                                                    Checked='<%# Eval("aprobada").ToString() == "True" ? true : false %>'
                                                    Enabled='<%# Eval("aprobada").ToString() == "True" ? false : true %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAprobado" runat="server" Checked='<%# Eval("aprobada").ToString() == "True" ? true : false %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <hr />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlOrdenDeCompra" runat="server" Font-Size="12" HorizontalAlign="Center" BackColor="AliceBlue" >
                            <table id="ctl00_ContentPlaceHolder1_tblOrdenCompra" align="Center" border="0" style="font-size:12px;">
		                        <tr>
			                        <td align="left">
                                        <table cellpadding="0" cellspacing="0" border="0" >
                                            <tr>
                                                <td>N° de O/C:</td><td>
                                                                        <asp:LinkButton ID="lnkNumeroOC" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" BackColor="White" Enabled="false" ></asp:LinkButton>
                                                                   </td>
                                            </tr>
                                            <tr>
                                                <td>Proveedor:</td><td>
                                                                        <asp:LinkButton ID="lnkNombreProveedor" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" BackColor="White" Enabled="false" ></asp:LinkButton>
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
                                            <asp:GridView ID="grvDetalle" runat="server" AutoGenerateColumns="false"
                                                HeaderStyle-Font-Size="10px"
                                                CellSpacing="0" CellPadding="0" Enabled="false" 
                                                                            >
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Artículo" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtArticulo" runat="server" Font-Size="12px" BorderStyle="None" Width="400px" Text='<%# Bind("articulo") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:TextBox>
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
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

