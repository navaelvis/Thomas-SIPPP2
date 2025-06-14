<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionAnualPorProductoPP.aspx.cs" Inherits="Operaciones_Polipropileno_Consultas_ProduccionAnualPorProductoPP" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="70" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell><asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="12px" /></asp:TableCell>
        </asp:TableRow>
        <%--<asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" >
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
        </asp:TableRow>--%>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <%--<div style="margin: auto; overflow:scroll; width:1004px; font-size:13px;">--%>
                <table style="margin:auto; border-spacing: 0px;">
                    <tr >
                        <td style="vertical-align:top; padding:0px; text-align: center;">
                            <asp:Label ID="lblAnoActual" runat="server" Font-Names="Calibri" Font-Size="15px" ></asp:Label><br />
                            <asp:Table ID="tblProductos" runat="server" CellSpacing="0" BorderWidth="0px" >
                                <asp:TableRow>
                                    <asp:TableCell Height="14px" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow BackColor="#00b0f0" BorderWidth="1px" Height="49px" Font-Size="13px" >
                                    <asp:TableCell Text="Producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Producción<br />anual<br />estimada" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" Wrap="true" ></asp:TableCell>
                                    <asp:TableCell Text="Enero" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="1" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Febrero" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="2" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Marzo" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="3" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Abril" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="4" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Mayo" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="5" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Junio" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="6" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Julio" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="7" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Agosto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="8" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Septiembre" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="9" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Octubre" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="10" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Noviembre" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="11" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Diciembre" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ToolTip="12" Width="70px" ></asp:TableCell>
                                    <asp:TableCell Text="Resumen" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="% de<br />participación" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </td>
                    </tr>
                    <%--<tr>
                        <td style="vertical-align:top; padding:0px;">
                            <br />
                            <asp:Table ID="tblMateriaPrima" runat="server" CellSpacing="0" BorderWidth="0px" >
                                <asp:TableHeaderRow BackColor="#00b0f0" BorderWidth="1px" >
                                    <asp:TableCell ColumnSpan="12" HorizontalAlign="Center" >RESUMEN MENSUAL</asp:TableCell>
                                </asp:TableHeaderRow>
                                <asp:TableRow BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
                                    <asp:TableCell Text="Materia prima" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Producción programadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Producción fabricadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Eficacia producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="kg entregados<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso promedio<br />real<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="kg referencia<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso promedio<br />referencia<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia kg" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia %" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </td>
                    </tr>--%>
                </table>
            <%--</div>--%>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

