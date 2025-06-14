<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CuotaProductoResumenTrimestral.aspx.cs" Inherits="Ventas_CuotaProductoResumenTrimestral" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="Table1" runat="server" Font-Names="Consolas" CellSpacing="0" BorderStyle="Groove" BorderWidth="1px">
        <asp:TableRow ID="TableRow1" runat="server">
            <asp:TableCell ID="TableCell1" runat="server" BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Size="11px" ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell2" runat="server" BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="2013" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="TableRow2" runat="server">
            <asp:TableCell ID="TableCell3" runat="server" BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblTrimestre" runat="server" Text="Trimestre" Font-Size="11px" ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell4" runat="server" BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpTrimestre" runat="server" style="border-width:0px;" Font-Size="11px" >
                    <asp:ListItem>1 - (ene, feb, mar)</asp:ListItem>
                    <asp:ListItem>1,33 - (feb, mar, abr)</asp:ListItem>
                    <asp:ListItem>1,66 - (mar, abr, may)</asp:ListItem>
                    <asp:ListItem>2 - (abr, may, jun)</asp:ListItem>
                    <asp:ListItem>2,33 - (may, jun, jul)</asp:ListItem>
                    <asp:ListItem>2,66 - (jun, jul, ago)</asp:ListItem>
                    <asp:ListItem>3 - (jul, ago, sep)</asp:ListItem>
                    <asp:ListItem>3,33 - (ago, sep, oct)</asp:ListItem>
                    <asp:ListItem>3,66 - (sep, oct, nov)</asp:ListItem>
                    <asp:ListItem>4 - (oct, nov, dic)</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:Button ID="btnGenerarResumenTrimestral" runat="server" Text="Generar" OnClick="btnGenerarResumenTrimestral_Click" Font-Size="12px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <%--<asp:Button ID="btnGenerarGraficas" runat="server" Text="Generar gráficas por Ozs." OnClick="btnGenerarGraficas_Click"/>--%>
    <%--<asp:Button ID="btnGenerarResumenTrimestralPorOzs" runat="server" Text="Generar resumen por Ozs." OnClick="btnGenerarResumenTrimestralPorOzs_Click" />--%>
    <br />
    <br />
    <asp:Table ID="tblResumen" runat="server" CellSpacing="0" BorderStyle="None" BorderWidth="0" >
        <asp:TableRow ID="TableRow3" runat="server" BorderWidth ="0" BorderStyle="None"  >
            <asp:TableCell ID="TableCell5" runat="server" VerticalAlign="Top" BorderWidth="0" BorderStyle="None" >
                <asp:Table runat="server" ID="tblProductos" CellSpacing="0" BorderWidth="0" BorderStyle="None"></asp:Table>
            </asp:TableCell>
            <asp:TableCell ID="tcDatos" runat="server" VerticalAlign="Top" HorizontalAlign="Left" BorderWidth="0" BorderStyle="None"  >
                <div id="divDatos" runat="server" style="width:750px;overflow:auto;">
                    <asp:Table ID="tblRutas" runat="server" BorderWidth="0" BorderStyle="None" ></asp:Table>
                </div>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:GridView ID="grvResumenPorOzs" runat="server" AutoGenerateColumns="true" Font-Size="11px" HeaderStyle-BackColor="#8db4e3" Caption="Resumen por onzas" >
        <Columns>
<%--            <asp:BoundField HeaderText="Capacidad" DataField="capacidad" />
            <asp:BoundField HeaderText="Ruta" DataField="ruta" />
            <asp:BoundField HeaderText="" DataField="mes1" />
            <asp:BoundField HeaderText="" DataField="mes2" />
            <asp:BoundField HeaderText="" DataField="mes3" />--%>
        </Columns>
    </asp:GridView>
<%--    <asp:Chart ID="Chart1" runat="server">
        <Series>
            <asp:Series Name="Jul" >
                <Points>
                    <asp:DataPoint AxisLabel="Ruta03" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta04" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta05" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta07" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta15" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta16" YValues="30" />
                </Points>
            </asp:Series>
            <asp:Series Name="Ago" >
                <Points>
                    <asp:DataPoint AxisLabel="Ruta03" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta04" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta05" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta07" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta15" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta16" YValues="30" />
                </Points>
            </asp:Series>
            <asp:Series Name="Sep" >
                <Points>
                    <asp:DataPoint AxisLabel="Ruta03" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta04" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta05" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta07" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta15" YValues="30" />
                    <asp:DataPoint AxisLabel="Ruta16" YValues="30" />
                </Points>
            </asp:Series>
        </Series>
        <ChartAreas>
            <asp:ChartArea Name="ChartArea1" >
            </asp:ChartArea>
        </ChartAreas>
    </asp:Chart>--%>
</asp:Content>
