<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RecibirOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_RecibirOrdenCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        //function txtCantidadRecibida_onblur(sender) {
        //    var ctrl = sender.parentNode.parentNode;
        //    if (ctrl.childNodes[3].childNodes[0].nodeValue - ctrl.childNodes[4].childNodes[1].value <= 0) {
        //        for (i = 5; i < ctrl.childNodes.length - 1; i++) {
        //            ctrl.childNodes[i].style.backgroundColor = "white";
        //            ctrl.childNodes[i].childNodes[0].disabled = false;
        //        }
        //    }
        //    else {
        //        for (i = 5; i < ctrl.childNodes.length - 1; i++) {
        //            ctrl.childNodes[i].style.backgroundColor = "#cccccc";
        //            ctrl.childNodes[i].childNodes[0].disabled = true;
        //        }
        //    }
        //}

        function chkRecibirTodo_onchange(sender) {
            var chkRecibirTodo = document.getElementById("ctl00_ContentPlaceHolder1_chkRecibirTodo");
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvDetalleOrdenCompra");
            if (chkRecibirTodo.checked) {
                for (i = 1; i < ctrl.rows.length; i++) {
                    ctrl.rows[i].childNodes[6].childNodes[1].value = ctrl.rows[i].childNodes[5].innerText;
                    //for (j = 5; j < ctrl.rows[i].childNodes.length - 1; j++) {
                    //    ctrl.rows[i].childNodes[j].childNodes[0].disabled = false;
                    //}
                }
            }
            else {
                for (i = 1; i < ctrl.rows.length; i++) {
                    ctrl.rows[i].childNodes[6].childNodes[1].value = "";
                    //for (j = 5; j < ctrl.rows[i].childNodes.length - 1; j++) {
                    //    ctrl.rows[i].childNodes[j].style.backgroundColor = "#cccccc";
                    //    ctrl.rows[i].childNodes[j].childNodes[0].disabled = true;
                    //}
                }
            }
        }
    </script>
    <style>
        .vertical
        {
            writing-mode: tb-rl;
            filter: flipH flipV;
        }
        
    </style>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updProveedores" runat="server" style="font-size: 12px;" >
        <ContentTemplate>
            <table>
                <tr>
                    <td>
                        Fecha:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        Número de orden de compra:&nbsp;&nbsp;&nbsp;
                    </td>
                    <td>
                        Almacen de recepción:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtNumeroOrdenCompra" runat="server" Font-Size="12px" ></asp:TextBox>
                        <asp:ImageButton ID="btnBuscar" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarDetalle_Click" />
                        <%--<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarDetalle_Click" />--%>
                    </td>
                    <td>
                        <asp:DropDownList ID="drpAlmacen" runat="server" Font-Size="12px" ></asp:DropDownList>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlDetalle" runat="server" GroupingText="Detalle:" >
                <asp:CheckBox ID="chkRecibirTodo" runat="server" Text="Recibir todo:" TextAlign="Left" Visible="false" onchange="chkRecibirTodo_onchange(this)" />
                <%--<asp:CheckBox ID="CheckBox1" runat="server" Text="Recibir todo:" TextAlign="Left" Visible="false" onchange="chkRecibirTodo_onchange(this)" />--%>
                <br /><br />
                <asp:GridView ID="grvDetalleOrdenCompra" runat="server" AutoGenerateColumns="false" Font-Size="11px"
                                HeaderStyle-BackColor="#8db4e3" >
                    <Columns>
                        <asp:BoundField DataField="numeroItem" HeaderText="#" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="Artículo" >
                            <ItemTemplate>
                                <asp:Label ID="lblArticulo" runat="server" Text='<%# Bind("articulo") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="cantidad" HeaderText="Solic." ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="45px" />
                        <asp:BoundField DataField="cantidadRecibida" HeaderText="Recib." ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="45px" />
                        <asp:BoundField DataField="pendiente" HeaderText="Pend." ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="45px" />
                        <asp:TemplateField HeaderText="Cant." ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="45px" ItemStyle-BackColor="AliceBlue" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCantidadARecibir" runat="server" Text='<%# Bind("cantidadARecibir") %>' ToolTip='<%# Bind("idTipoProveedor") %>'
                                    BorderStyle="None" style="text-align: center;"
                                    Font-Size="12px"
                                    BackColor="AliceBlue"
                                    Width="55px"  ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="# de lote" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="95px" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtNumeroDeLote" runat="server" Text='<%# Bind("cantidadARecibir") %>' ToolTip='<%# Bind("idTipoProveedor") %>'
                                    BorderStyle="None" style="text-align: center;"
                                    Font-Size="12px"
                                    BackColor="AliceBlue"
                                    Width="95px"  ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="1" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblDocumentacionHeader" runat="server" CssClass="vertical" Text="DOCUMENTACIÓN<br />LEGAL" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpDocumentaionHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpDocumentacion" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-5-6-7-8-9-10-11-12-13-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="2" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblCreaditoHeader" runat="server" CssClass="vertical" Text="CRÉDITO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpCreditoHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCredito" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-6-7-9-10-11-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="3" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblCertificadoHeader" runat="server" CssClass="vertical" Text="CERT.<Br >DE CALIDAD" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpCertificadoHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCertificados" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-4-14-15" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="4" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblPrecioHeader" runat="server" CssClass="vertical" Text="PRECIO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpPrecioHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpPrecio" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-5-6-7-9-10-11-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="5" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblTiempoDeEntregaHeader" runat="server" CssClass="vertical" Text="TIEMPO<br />DE ENTREGA" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpTiempoDeEntregaHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoEntrega" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-8-11-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="6" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblCantidadHeader" runat="server" CssClass="vertical" Text="CANTIDAD" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpCantidadHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCantidad" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-5-6-7-8-9-10-11-12-13-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="7" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblCaracteristicasHeader" runat="server" CssClass="vertical" Text="CARAC. DEL<br />PRODUCTO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpCaracteristicasHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCaracteristicas" runat="server" Font-Size="8px" style="border: none;" ToolTip="1-2-3-4-5-6-7-9-10-11-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="8" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblPostVentaHeader" runat="server" CssClass="vertical" Text="SERVICIO<br />POST VENTA" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpPostVentaHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpPostVenta" runat="server" Font-Size="8px" style="border: none;" ToolTip="5-6-7-8-9-10-12-13-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="9" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblTiempoDeInicioDeServicioHeader" runat="server" CssClass="vertical" Text="TIEMPO DE INICIO DEL SERVICIO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpTiempoDeInicioDeServicioHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoInicioServicio" runat="server" Font-Size="8px" style="border: none;" ToolTip="5-6-7-9-10" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="10" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblTiempoDeDuracionHeader" runat="server" CssClass="vertical" Text="TIEMPO DE DURACIÓN DEL SERVICIO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpTiempoDeDuracionHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoDuracionServicio" runat="server" Font-Size="8px" style="border: none;" ToolTip="5-6-7-9-10" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="11" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblCondicionesDeLaUnidadHeader" runat="server" CssClass="vertical" Text="CONDICIONES DE LA UNIDAD" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpCondicionesDeLaUnidadHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCondicionesDeLaUnidad" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="12" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblEvaluacionDeEficaciaHeader" runat="server" CssClass="vertical" Text="EVALUACIÓN DE LA EFICACIA" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpEvaluacionDeEficaciaHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpEvaluacioEficacia" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="13" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblEvaluacionDeFormacionHeader" runat="server" CssClass="vertical" Text="EVALUACIÓN DE LA ACCIÓN DE FORMACIÓN" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpEvaluacionDeFormacionHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpEvaluacionFormacion" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="14" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" HeaderStyle-VerticalAlign="Bottom" >
                            <HeaderTemplate>
                                <asp:Label ID="lblAcuerdoDeServicioHeader" runat="server" CssClass="vertical" Text="ACUERDO DE SERVICIO" ></asp:Label>
                                <br />
                                <asp:DropDownList ID="drpAcuerdoDeServicioHeader" runat="server" Font-Size="8px" style="border: none;" OnSelectedIndexChanged="drpHeader_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpAcuerdoServicio" runat="server" Font-Size="8px" style="border: none;" ToolTip="8-11-13" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:Table ID="tblDetalleOredenCompra" runat="server" Font-Size="12px" CellSpacing="0" ></asp:Table>
                <br />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px"  OnClick="btnGuardar_Click" />
                <%--<asp:Button ID="Button1" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" />--%>
                &nbsp;
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </asp:Panel>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

