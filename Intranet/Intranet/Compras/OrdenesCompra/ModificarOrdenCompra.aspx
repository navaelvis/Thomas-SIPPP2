<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ModificarOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_ModificarOrdenCompra" %>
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
    <asp:UpdatePanel ID="updModificarOrdenCompra" runat="server" >
        <ContentTemplate>
            <table style="margin: auto; background-color: aliceblue;" >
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
                        <asp:Panel ID="pnlOrdenes" runat="server" GroupingText="Ordenes pendientes por aprobar:" Font-Size="12px" >
                            <div style="overflow: auto; height: 111px" >
                                <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                    SelectedRowStyle-BackColor="GreenYellow"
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
                                        <asp:BoundField DataField="nombreProveedor" HeaderText="Proveedor" HeaderStyle-Width="250px" />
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
                                    <asp:TextBox ID="btn" runat="server" ></asp:TextBox><asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />&nbsp;
                                    <ajax:CalendarExtender ID="calExt" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="btn" ></ajax:CalendarExtender>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b>Nombre o razón social:</b> <asp:DropDownList ID="drpProveedor" runat="server" OnSelectedIndexChanged="drpProveedor_SelectedIndexChanged" AutoPostBack="true" Enabled="true" ></asp:DropDownList>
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
                                    <b>Condiciones de pago:</b> <asp:DropDownList ID="drpCondicionesPago" runat="server" ></asp:DropDownList>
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
                                    <asp:TextBox ID="txtCantidad01" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo01" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion01" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario01" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad02" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo02" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion02" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario02" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad03" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo03" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion03" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario03" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad04" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo04" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion04" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario04" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad05" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo05" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion05" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario05" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad06" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo06" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion06" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario06" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad07" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo07" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion07" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario07" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad08" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo08" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion08" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario08" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad09" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo09" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion09" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario09" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad10" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo10" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion10" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario10" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad11" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo11" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion11" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario11" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad12" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo12" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion12" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario12" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad13" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo13" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion13" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario13" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad14" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo14" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion14" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario14" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad15" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo15" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion15" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario15" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad16" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo16" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion16" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario16" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad17" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo17" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion17" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario17" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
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
                        <%--<asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />&nbsp;--%>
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

