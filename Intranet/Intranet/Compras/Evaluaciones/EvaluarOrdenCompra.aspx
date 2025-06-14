<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluarOrdenCompra.aspx.cs" Inherits="Compras_Evaluaciones_EvaluarOrdenCompra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function chkRecibirTodo_onchange(sender) {
            var chkRecibirTodo = document.getElementById("ctl00_ContentPlaceHolder1_chkRecibirTodo");
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvDetalleOrdenCompra");
            if (chkRecibirTodo.checked) {
                for (i = 1; i < ctrl.rows.length; i++) {
                    ctrl.rows[i].childNodes[4].innerText = ctrl.rows[i].childNodes[3].innerText;
                }
            }
            else {
                for (i = 1; i < ctrl.rows.length; i++) {
                    ctrl.rows[i].childNodes[4].innerText = "";
                }
            }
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
    <asp:UpdatePanel ID="updProveedores" runat="server" style="font-size: 12px;" >
        <ContentTemplate>
            Número de orden de compra:<br />
            <asp:TextBox ID="txtNumeroOrdenCompra" runat="server" ></asp:TextBox>&nbsp;
            <asp:Button ID="btnBuscarDetalle" runat="server" Text="Buscar detalle" OnClick="btnBuscarDetalle_Click" Font-Size="12px" CommandArgument="SeHizoClickEnBuscarDetalle" CommandName="BotonBuscar" />
            <br />
            <br />
            <asp:Panel ID="pnlDetalle" runat="server" GroupingText="Detalle:" >
                <asp:GridView ID="grvDetalleOrdenCompra" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                HeaderStyle-BackColor="#8db4e3" >
                    <Columns>
                        <asp:BoundField DataField="numeroItem" HeaderText="Item" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="articulo" HeaderText="Artículo" />
                        <asp:BoundField DataField="cantidad" HeaderText="Cantidad solicitada" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" />
                        <asp:TemplateField HeaderText="Cantidad recibida" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" >
                            <ItemTemplate>
                                <asp:Label ID="txtCantidadRecibida" runat="server" Text='<%# Bind("cantidadRecibida") %>' ToolTip='<%# Bind("idTipoProveedor") %>'
                                    BorderStyle="None" style="text-align: center;"
                                    Font-Size="12px"
                                    Width="75px"  ></asp:Label>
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
                                <asp:Label ID="lblTiempoDeInicioDeServicioHeader" runat="server" CssClass="vertical" Text="TIEMPO DE INICIO<br />DEL SERVICIO" ></asp:Label>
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
                                <asp:Label ID="lblTiempoDeDuracionHeader" runat="server" CssClass="vertical" Text="TIEMPO DE DURACIÓN<br />DEL SERVICIO" ></asp:Label>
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
                <asp:CheckBox ID="chkMarcarComoCerrada" runat="server" Text="Cerrar orden de compra" TextAlign="Left" />
                <br />
                <br />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" />
                &nbsp;
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </asp:Panel>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

