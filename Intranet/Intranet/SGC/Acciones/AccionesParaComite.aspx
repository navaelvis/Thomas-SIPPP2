<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AccionesParaComite.aspx.cs" Inherits="SGC_Acciones_AccionesParaComite" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="pnlAcciones" runat="server" GroupingText="Acciones:" Font-Size="14px" Font-Names="Calibri" BackColor="AliceBlue" >
        <table style="border-spacing: 0px; padding: 0px">
            <tr>
                <td style="vertical-align:top;">
                    <table style="padding: 0px; border-spacing: 0px;">
                        <tr style="vertical-align: top; font-size: 14px;">
                            <td>Proceso: <br /><asp:DropDownList ID="drpProcesos" runat="server" Font-Size="14px" Font-Names="Calibri" ></asp:DropDownList></td>
                            <td>Fecha: <br />
                                <asp:TextBox ID="txtFecha" runat="server" Font-Size="14px" Width="100px" style="text-align:center;" ></asp:TextBox>
                                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                <ajax:CalendarExtender ID="calFecha" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFecha" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                            </td>
                            <td>
                                <asp:Button ID="btnFiltrar" runat="server" Font-Size="12px" Text="Filtrar" OnClick="btnFiltrar_Click" BackColor="#0099cc" />
                                <ajax:RoundedCornersExtender ID="rndBtnFiltrar" runat="server" Corners="All" Radius="4" TargetControlID="btnFiltrar" ></ajax:RoundedCornersExtender>
                            </td>
                            <td style="width: 400px;">
                            </td>
                            <td rowspan="3" style="padding: 0px; text-align: left; vertical-align: top; border-spacing: 0px;">
                                <table style="border-spacing: 0; padding: 0; vertical-align: top;">
                                    <tr style="vertical-align: top;">
                                        <td style="vertical-align: top;">
                                            <asp:Label ID="lblTotalDeAcciones" runat="server" Text="Total de acciones: " Font-Size="18px" Font-Bold="true" ></asp:Label><asp:Label ID="lblNumeroTotalDeAcciones" runat="server" Text="" Font-Bold="true" Font-Size="16px" ></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="text-align: left;">
                                        <td id="tcTotalPorTiposDeAcciones" runat="server" style="text-align: left; font-size: 13px;" ></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="">
                    <div style="overflow: auto; margin:auto; " >
                        <asp:GridView ID="grvAcciones" runat="server" Font-Size="16px" AutoGenerateColumns="false" 
                            HeaderStyle-ForeColor="White"  HeaderStyle-Font-Bold="true" HeaderStyle-BackColor="#93A599" HeaderStyle-Font-Size="14px"
                            AlternatingRowStyle-BackColor="#f1f1f1" EmptyDataText="Sin acciones" ShowHeaderWhenEmpty="true"
                            SelectedRowStyle-BackColor="LightGreen" HorizontalAlign="Center"
                            >
                            <Columns>
                                <%--<asp:BoundField DataField="codigoAccion" HeaderText="CÓDIGO ACCIÓN" HeaderStyle-Width="140px" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="16px" />--%>
                                <asp:TemplateField HeaderText="CÓDIGO ACCIÓN" HeaderStyle-Width="110px" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="16px" >
                                    <ItemTemplate >
                                        <%--<asp:LinkButton ID="lnkCodigoDeAccion" runat="server" Text='<%# Bind("codigoAccion") %>' PostBackUrl='<%# Bind("postBackURL") %>' Font-Size="15px" ></asp:LinkButton>--%>
                                        <a href='<%# Eval("postBackURL") %>' target="_blank" >
                                            <asp:Label ID="lnkCodigoDeAccion" runat="server" Text='<%# Bind("codigoAccion") %>' Font-Size="14px" Font-Underline="true" ></asp:Label>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="viaDeteccion" HeaderText="MECANISMO<br />DETECCIÓN" HeaderStyle-Width="115px" ItemStyle-BorderStyle="None" ItemStyle-HorizontalAlign="Center" />--%>
                                <asp:TemplateField HeaderText="MECANISMO<br />DETECCIÓN" HeaderStyle-Width="135px" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblViaDeteccion" runat="server" Text='<%# Bind("viaDeteccion") %>' Font-Size="16px" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FECHA<br />DETECTADA" HeaderStyle-Width="85px" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" Visible="false" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecha" runat="server" Text='<%# Bind("fecha") %>' BorderStyle="None" BackColor="Transparent" Font-Size="16px" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FECHA<br />DE CIERRE" HeaderStyle-Width="85px" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaDeCierre" runat="server" Text='<%# Bind("fechaDeCierre") %>' BorderStyle="None" BackColor="Transparent" Font-Size="16px" ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="EXTENSION<br />DE FECHA<br />DE CIERRE" ItemStyle-BorderColor="#93A599" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblExtensionFechaFin" runat="server" Text='<%# Bind("extensionFechaFin") %>' Font-Size="16px" ></asp:Label>
                                        <%--<asp:Textbox ID="txtFechaDeCierre" runat="server" BorderStyle="None" BackColor="Transparent" Font-Size="14px" style="text-align: center;" Text='<%# Bind("extensionFechaFin") %>' ReadOnly="true" ></asp:Textbox>--%>
                                    </ItemTemplate>
                                </asp:TemplateField>
				                <asp:BoundField DataField="descripcion" HeaderText="REFERENCIA" HeaderStyle-Width="545px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ItemStyle-BorderColor="#93A599" ItemStyle-Height="50px" />
                                <asp:BoundField DataField="porcentaje" HeaderText="%" HeaderStyle-Width="25px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderColor="#93A599" />
                            </Columns>
                        </asp:GridView>
                        <br />
                    </div>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <ajax:RoundedCornersExtender ID="rndPnlAcciones" runat="server" Corners="All" Radius="5" TargetControlID="pnlAcciones" ></ajax:RoundedCornersExtender>
</asp:Content>