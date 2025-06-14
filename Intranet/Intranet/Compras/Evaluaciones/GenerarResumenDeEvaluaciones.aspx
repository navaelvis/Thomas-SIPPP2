<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="GenerarResumenDeEvaluaciones.aspx.cs" Inherits="Compras_Evaluaciones_GenerarResumenDeEvaluaciones" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%--<div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updGenerarEvaluaciones" runat="server" style="font-size: 12px;" >
        <ContentTemplate>--%>
            <asp:Panel ID="pnlGenerarEvaluaciones" runat="server" HorizontalAlign="Center" BorderStyle="None" Font-Size="12px" >
                <asp:Table runat="server">
                    <asp:TableRow>
                        <asp:TableCell ColumnSpan="2">
                            <asp:Button ID="btnGenerarEvaluaciones" runat="server" Text="Generar evaluaciones" OnClick="btnGenerarEvaluaciones_Click" />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Table runat="server" CellSpacing="0" >
                                <asp:TableRow>
                                    <asp:TableCell ColumnSpan="2" style="text-align: left; background-color: #8db4e3; border-width: 1px; border-color: black; border-style: groove;" ><b>Período a evaluar:</b></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell style="text-align: left; background-color: #8db4e3; border-width: 1px; border-color: black; border-style: groove;" ><b>Desde:</b></asp:TableCell>
                                    <asp:TableCell style="text-align: left; border-width: 1px; border-color: black; border-style: groove;" >
                                        <asp:TextBox ID="txtDesde" runat="server" Font-Bold="true" Width="110px" BorderStyle="None" Font-Size="11px" ></asp:TextBox>
                                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="MMMM yyyy" TargetControlID="txtDesde" DefaultView="Months" ></ajax:CalendarExtender>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell style="text-align: left; background-color: #8db4e3; border-width: 1px; border-color: black; border-style: groove;" ><b>Hasta:</b></asp:TableCell>
                                    <asp:TableCell style="text-align: left; border-width: 1px; border-color: black; border-style: groove;" >
                                        <asp:TextBox ID="txtHasta" runat="server" Font-Bold="true" Width="110px" BorderStyle="None" Font-Size="11px" ></asp:TextBox>
                                        <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="MMMM yyyy" TargetControlID="txtHasta" DefaultView="Months" ></ajax:CalendarExtender>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell ColumnSpan="2" style="text-align: left; background-color: #8db4e3; border-width: 1px; border-color: black; border-style: groove;" ><b>Proveedores a evaluar:</b></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell ColumnSpan="2" style="border-width: 1px; border-color: black; border-style: groove;" >
                                        <asp:GridView ID="grvProveedores" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#8db4e3" Font-Size="9px" AlternatingRowStyle-BackColor="LightGray" >
                                            <Columns>
                                                <asp:BoundField HeaderText="Nombre" HeaderStyle-HorizontalAlign="Left" DataField="nombreProveedor" ItemStyle-HorizontalAlign="Left" />
                                                <asp:TemplateField >
                                                    <HeaderTemplate >
                                                        <asp:CheckBox ID="chkProveedores" runat="server" OnCheckedChanged="chkProveedores_CheckedChanged" AutoPostBack="true" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate >
                                                        <asp:CheckBox ID="chkProveedor" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </asp:TableCell>
                        <asp:TableCell style="vertical-align:top;">
                            <table style="border-spacing: 0px; font-size: 11px;">
                                <tr>
                                    <td style="text-align: center; background-color: #8db4e3; border-width: 1px; border-color: black; border-style: groove; width:700px;" ><b>Resultado:</b></td>
                                </tr>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <asp:Table ID="tblResumenDeEvaluaciones" runat="server" HorizontalAlign="Center" CellSpacing="0" >
                                            <asp:TableRow >
                                                <asp:TableCell>Proveedor</asp:TableCell><asp:TableCell>Tipo de proveedor</asp:TableCell><asp:TableCell>Resultado</asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                
                <br />
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </asp:Panel>
        <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

