<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ConsultarOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_ConsultarOrdenCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
                            <br />
                            
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes pendientes por aprobar:" Font-Size="12px" BackColor="AliceBlue" >
                            <div style="overflow: auto; height: 111px" >
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px" SelectedRowStyle-BackColor="AliceBlue"
                                    HorizontalAlign="Center"
                                    HeaderStyle-BackColor="#8db4e3" >
                                    <Columns>
                                        <%--<asp:BoundField DataField="fecha" HeaderText="Fecha" HeaderStyle-Width="75px" />--%>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroOrdenCompra" HeaderText="Número OC" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
<%--                                        <asp:TemplateField HeaderText="Orden de compra" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnOrden" runat="server" Text='<%# Bind("numeroOrdenCompra") %>' ToolTip='<%# Bind("id") %>' OnClick="btnOrden_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="500px" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <hr />
            <table id="tblOrdenCompra" style="margin: auto;">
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
                                    <br />
                                    <b>RIF:</b> <asp:Label ID="lblRif" runat="server" ></asp:Label>
                                    &nbsp;&nbsp;
                                    <br />
                                    <b>Grupo de proveedor:</b> <asp:Label ID="lblGrupoProveedor" runat="server" Font-Size="12px" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Dirección:</b> <asp:Label ID="lblDir" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Condiciones de pago:</b> <asp:Label ID="lblCondicionesPago" runat="server" ></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Table ID="tblItems" runat="server" HorizontalAlign="Center" >

                        </asp:Table>
                        <%--<asp:Button ID="btn" runat="server" Text="calcular" OnClick="btn_Click" />
                        &nbsp;
                        <asp:Button ID="btn2" runat="server" Text="Guardar cambios" OnClick="btn2_Click" />--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;" >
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
                                    <asp:Label ID="lblCantidad01" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo01" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion01" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario01" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad02" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo02" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion02" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario02" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad03" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo03" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion03" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario03" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad04" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo04" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion04" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario04" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad05" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo05" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion05" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario05" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad06" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo06" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion06" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario06" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad07" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo07" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion07" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario07" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad08" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo08" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion08" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario08" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad09" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo09" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion09" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario09" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad10" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo10" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion10" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario10" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad11" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo11" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion11" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario11" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad12" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo12" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion12" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario12" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad13" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo13" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion13" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario13" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad14" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo14" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion14" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario14" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad15" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo15" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion15" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario15" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad16" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo16" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion16" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario16" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:Label ID="lblCantidad17" runat="server" BorderStyle="None" Width="50px"  style="text-align: center;" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:Label ID="lblArticulo17" runat="server" Font-Size="11px" ></asp:Label> -
                                    <asp:Label ID="lblDescripcion17" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioUnitario17" runat="server" BorderStyle="None"  style="text-align: right;" ></asp:Label>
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
                                    <asp:Label ID="lblImpuesto" runat="server" Text="12" ></asp:Label>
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
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" />&nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

