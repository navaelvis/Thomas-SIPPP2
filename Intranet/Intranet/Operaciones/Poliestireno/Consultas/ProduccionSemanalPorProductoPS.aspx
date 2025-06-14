<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionSemanalPorProductoPS.aspx.cs" Inherits="Operaciones_Poliestireno_Consultas_ProduccionSemanalPorProductoPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 11px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" >
                <asp:Label ID="lblDesde" runat="server" Text="Desde:" ></asp:Label>
                <asp:TextBox ID="txtDesde" runat="server" Font-Size="12px" OnTextChanged="txtDesde_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesde" ></ajax:CalendarExtender>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                <asp:Label ID="lblHasta" runat="server" Font-Size="11px" Text="Hasta: " ></asp:Label>
                <asp:TextBox ID="txtHasta" runat="server" Font-Size="12px" OnTextChanged="txtHasta_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHasta" ></ajax:CalendarExtender>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <div id="div" runat="server" visible="false" style="overflow:scroll; width:1004px; font-size:13px;">
                <table style="border-spacing: 0px;">
                    <tr >
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Table ID="tblProductos" runat="server" CellSpacing="0" BorderWidth="0px" >
                                <asp:TableRow runat="server" >
                                    <asp:TableCell runat="server" Height="14px" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow runat="server" BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
                                    <asp:TableCell runat="server" Text="Producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell runat="server" Text="Referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel ID="pnlCaracteristicas" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <asp:LinkButton ID="lnkCaracteristicas" runat="server" Text="Kg" ></asp:LinkButton>
                                <asp:Panel ID="pnlCaracteristicasDetalle" runat="server" HorizontalAlign="Center" >
                                    <asp:Table ID="tblCaracteristicas" runat="server" CellSpacing="0" BorderWidth="0px" >
                                        <asp:TableRow runat="server" BackColor="#00b0f0" BorderWidth="1px" >
                                            <asp:TableCell runat="server" Text="Peso Ref. Prod.<br />(kg / Caja)" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                            <asp:TableCell runat="server" Text="Peso Ref. (Gr.)<br />Estuche" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                            <asp:TableCell runat="server" Text="Peso<br />Caja +<br />Bolsas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                            <asp:TableCell runat="server" Text="Prod. /<br />Estuche" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                            <asp:TableCell runat="server" Text="Estuches /<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                            <asp:TableCell runat="server" Text="Prod. /<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                        </asp:TableRow>
                                    </asp:Table>
                                </asp:Panel>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel Visible="false" ID="pnlDia1" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#00b0f0; text-align:left;">
                                            <asp:LinkButton ID="lnkDia1" runat="server" Text="Dia1" Font-Bold="true" ForeColor="Black" ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlDia1Detalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblDia1" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell runat="server" Text="Cajas<br />fab." BackColor="#dbeef3" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso<br />Prom.<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Caja +<br />Bolsa" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel Visible="false" ID="pnlDia2" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#00b0f0; text-align:left;">
                                            <asp:LinkButton ID="lnkDia2" runat="server" Text="Dia2" Font-Bold="true" ForeColor="Black" ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlDia2Detalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblDia2" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell runat="server" Text="Cajas<br />fab." BackColor="#dbeef3" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso<br />Prom.<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Caja +<br />Bolsa" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel Visible="false" ID="pnlDia3" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#00b0f0; text-align:left;">
                                            <asp:LinkButton ID="lnkDia3" runat="server" Text="Dia3" Font-Bold="true" ForeColor="Black" ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlDia3Detalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblDia3" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell runat="server" Text="Cajas<br />fab." BackColor="#dbeef3" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso<br />Prom.<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Caja +<br />Bolsa" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel Visible="false" ID="pnlDia4" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#00b0f0; text-align:left;">
                                            <asp:LinkButton ID="lnkDia4" runat="server" Text="Dia4" Font-Bold="true" ForeColor="Black" ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlDia4Detalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblDia4" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow ID="TableRow1" runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell ID="TableCell1" runat="server" Text="Cajas<br />fab." BackColor="#dbeef3" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell ID="TableCell2" runat="server" Text="Peso<br />Prom.<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell ID="TableCell3" runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell ID="TableCell4" runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell ID="TableCell5" runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell ID="TableCell6" runat="server" Text="Peso Total<br />Caja +<br />Bolsa" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel Visible="false" ID="pnlDia5" runat="server" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#00b0f0; text-align:left;">
                                            <asp:LinkButton ID="lnkDia5" runat="server" Text="Dia5" Font-Bold="true" ForeColor="Black" ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlDia5Detalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblDia5" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell runat="server" Text="Cajas<br />fab." BackColor="#dbeef3" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso<br />Prom.<br />Caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Caja +<br />Bolsa" Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Panel ID="pnlResumenSemana" runat="server" HorizontalAlign="Center" Wrap="false" BorderColor="LightGray" BorderWidth="1px" >
                                <table style="border-spacing: 0px;">
                                    <tr>
                                        <td style="vertical-align:top; padding:0px; background-color:#ffff00; text-align:left;">
                                            <asp:Label ID="lblResumenSemana" runat="server" Text="Resumen semana x referencia" Font-Bold="true" ForeColor="Black" ></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align:top; padding:0px;" >
                                            <asp:Panel ID="pnlResumenSemanaDetalle" runat="server" HorizontalAlign="Center" >
                                                <asp:Table ID="tblResumenSemana" runat="server" CellSpacing="0" BorderWidth="0px" >
                                                    <asp:TableRow runat="server" Height="49px" BorderWidth="1px" >
                                                        <asp:TableCell runat="server" Text="Total<br />cajas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Prod." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Peso Total<br />Ref." Wrap="false" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                        <asp:TableCell runat="server" Text="Desv." Width="60px" ForeColor="Red" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                                    </asp:TableRow>
                                                </asp:Table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </div>
            <ajax:CollapsiblePanelExtender ID="cpnCaracteristicas" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlCaracteristicasDetalle"
                CollapsedSize="0" ExpandedSize="448" Collapsed="true" ExpandControlID="lnkCaracteristicas" CollapseControlID="lnkCaracteristicas" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
            <ajax:CollapsiblePanelExtender ID="cpnDia1" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlDia1Detalle"
                CollapsedSize="0" ExpandedSize="365" Collapsed="true" ExpandControlID="lnkDia1" CollapseControlID="lnkDia1" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
            <ajax:CollapsiblePanelExtender ID="cpnDia2" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlDia2Detalle"
                CollapsedSize="0" ExpandedSize="365" Collapsed="true" ExpandControlID="lnkDia2" CollapseControlID="lnkDia2" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
            <ajax:CollapsiblePanelExtender ID="cpnDia3" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlDia3Detalle"
                CollapsedSize="0" ExpandedSize="365" Collapsed="true" ExpandControlID="lnkDia3" CollapseControlID="lnkDia3" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
            <ajax:CollapsiblePanelExtender ID="cpnDia4" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlDia4Detalle"
                CollapsedSize="0" ExpandedSize="365" Collapsed="true" ExpandControlID="lnkDia4" CollapseControlID="lnkDia4" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
            <ajax:CollapsiblePanelExtender ID="cpnDia5" runat="server" ExpandDirection="Horizontal" TargetControlID="pnlDia5Detalle"
                CollapsedSize="0" ExpandedSize="365" Collapsed="true" ExpandControlID="lnkDia5" CollapseControlID="lnkDia5" AutoCollapse="false" AutoExpand="false"
                 ></ajax:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <table style="border-spacing: 0px;">
        <tr>
            <td>.</td>
        </tr>
    </table>
    <ajax:RoundedCornersExtender ID="rouConsultar" runat="server" Radius="2" TargetControlID="btnConsultar" Corners="All" ></ajax:RoundedCornersExtender>
</asp:Content>

