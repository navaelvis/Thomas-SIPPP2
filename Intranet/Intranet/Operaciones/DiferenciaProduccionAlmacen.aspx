<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DiferenciaProduccionAlmacen.aspx.cs" Inherits="Operaciones_DiferenciaProduccionAlmacen" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
                    <asp:TableCell ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White"  ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                        <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" EnableViewState="true" Font-Size="11px" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" AutoPostBack="true" >
                            <asp:ListItem>Enero</asp:ListItem>
                            <asp:ListItem>Febrero</asp:ListItem>
                            <asp:ListItem>Marzo</asp:ListItem>
                            <asp:ListItem>Abril</asp:ListItem>
                            <asp:ListItem>Mayo</asp:ListItem>
                            <asp:ListItem>Junio</asp:ListItem>
                            <asp:ListItem>Julio</asp:ListItem>
                            <asp:ListItem>Agosto</asp:ListItem>
                            <asp:ListItem>Septiembre</asp:ListItem>
                            <asp:ListItem>Octubre</asp:ListItem>
                            <asp:ListItem>Noviembre</asp:ListItem>
                            <asp:ListItem>Diciembre</asp:ListItem>
                        </asp:DropDownList>
                    </asp:TableCell>
                    <asp:TableCell></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <asp:Table ID="tblResumen" runat="server" HorizontalAlign="Center" Font-Size="12px" CellSpacing="0" >
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="4" HorizontalAlign="Center" >
                        <table>
                            <tr>
                                <td>
                                    Cajas producidas:
                                </td>
                                <td>
                                    <asp:Label ID="lblCajasProducidas" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Cajas vendidas:
                                </td>
                                <td>
                                    <asp:Label ID="lblCajasVendidas" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="border-top-style: double; border-top-width: 1px; border-top-color: black;" >
                                    Balance de almacen:
                                    <br />
                                    <br />
                                </td>
                                <td style="border-top-style: double; border-top-width: 1px; border-top-color: black; text-align: center;" >
                                    <asp:LinkButton ID="btnBalanceAlmacen" runat="server" ></asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <br />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow BackColor="#8db4e3" ForeColor="White"  >
                    <asp:TableCell BorderWidth="1px" >Producto</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Cajas producidas</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Cajas vendidas</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Diferencia</asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <ajax:ModalPopupExtender ID="modGraficaBalanceAlmacen" runat="server" PopupControlID="pnlGraficaBalanceAlmacen" TargetControlID="btnBalanceAlmacen"
                CancelControlID="graBalanceAlmacen"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaBalanceAlmacen" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graBalanceAlmacen" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Balance de almacén" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaBalanceAlmacen" >
                            <AxisX Title="Zuliana de plásticos, C.A." ></AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

