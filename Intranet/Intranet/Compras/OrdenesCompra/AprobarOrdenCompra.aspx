<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AprobarOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_AprobarOrdenCompra" %>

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
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes pendientes" Font-Size="12px" Width="800px" HorizontalAlign="Center" >
                            <div style="overflow: auto; height: 150px">
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px" HorizontalAlign="Center"
                                    HeaderStyle-BackColor="#8db4e3" SelectedRowStyle-BackColor="AliceBlue" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroOrdenCompra" HeaderText="Fecha" HeaderStyle-Width="75px" />
                                        <%--<asp:BoundField DataField="fecha" HeaderText="Fecha" HeaderStyle-Width="75px" />
                                        <asp:TemplateField HeaderText="Orden de compra" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnOrden" runat="server" Text='<%# Bind("numeroOrdenCompra") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="250px" />
                                        <asp:BoundField DataField="condicionPago" HeaderText="Condición de pago" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="totalOrden" HeaderText="Total orden" ItemStyle-HorizontalAlign="Right" />
                                        <asp:TemplateField HeaderText="Aprobación técnica" ItemStyle-HorizontalAlign="Center" >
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
            </asp:Table>
<%--            <table >
                <tr>
                    <td style="width: 500px;">

                    </td>
                    <td style="font-size: 12px;">
                        Calle 147 Nro. 61-77. Zona Industrial de Maracaibo. Apartado <br />
                        No. 901. Telf.: 0261-7360679, 7361719, 7362919, 7362639, <br />
                        7360605 . Fax: (0261) 7361186. E-mail: zuplaca@cantv.net <br />
                        Maracaibo - Venezuela <br />
                        <b>RIF: J-070090707</b> 
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;" colspan="2">
                        <br />
                        ORDEN DE COMPRA N° <asp:Label ID="lblNumeroCompra" runat="server" ></asp:Label>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td style="font-size: 12px;" colspan="2">
                        <table>
                            <tr>
                                <td>
                                    <b>Maracaibo,</b> <asp:Label ID="lblDia" runat="server" ></asp:Label>
                                    <b>de</b> <asp:Label ID="lblMes" runat="server" ></asp:Label>
                                    <b>de</b> <asp:Label ID="lblAno" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Nombre o razón social:</b> <asp:Label ID="lblProveedor" runat="server" ></asp:Label>
                                    &nbsp;&nbsp;
                                    <b>RIF:</b> <asp:Label ID="lblRif" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Dirección:</b> <asp:Label ID="lblDir" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Condiciones de pago:</b> <asp:Label ID="lblCondicionPago" runat="server" ></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;" colspan="2">
                        Sirvase a despachar con cargo a nuestra cuenta lo siguiente:
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;" >--%>
                        <asp:Table ID="tblDetalle" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="12px" >
                            <asp:TableRow BackColor="#8db4e3" ForeColor="White"  >
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Width="100px" >
                                    Cantidad
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Width="500px" >
                                    D E S C R I P C I Ó N
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    Precio<br />
                                    Unitario
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    Precio Total
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad01" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo01" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion01" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario01" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad02" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo02" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion02" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario02" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad03" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo03" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion03" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario03" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad04" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo04" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion04" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario04" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad05" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo05" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion05" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario05" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad06" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo06" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion06" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario06" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad07" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo07" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion07" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario07" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad08" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo08" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion08" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario08" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad09" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo09" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion09" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario09" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad10" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo10" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion10" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario10" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad11" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo11" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion11" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario11" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad12" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo12" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion12" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario12" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad13" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo13" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion13" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario13" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad14" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo14" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion14" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario14" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad15" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo15" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion15" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario15" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad16" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo16" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion16" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario16" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad17" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo17" runat="server" ></asp:Label>-
                                    <asp:Label ID="lblDescripcion17" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario17" runat="server" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal17" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell HorizontalAlign="Center" ></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >SUB-TOTAL</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    I.V.A.
                                    <asp:Label ID="lblImpuesto" runat="server" Text="" ></asp:Label>
                                    %
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ><b>TOTAL</b></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
<%--                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                        <asp:CheckBox ID="chkAprobada" runat="server" Text="Aprobada:" TextAlign="Left" OnCheckedChanged="chkAprobada_CheckedChanged" AutoPostBack="true" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        
                    </td>
                </tr>
            </table>--%>
            <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
<%--    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>--%>
</asp:Content>

