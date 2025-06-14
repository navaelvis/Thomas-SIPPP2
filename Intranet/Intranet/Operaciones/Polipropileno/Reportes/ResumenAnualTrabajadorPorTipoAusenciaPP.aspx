<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenAnualTrabajadorPorTipoAusenciaPP.aspx.cs" Inherits="Operaciones_Polipropileno_Reportes_ResumenAnualTrabajadorPorTipoAusenciaPP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell>&nbsp</asp:TableCell>
            <asp:TableCell>
                <asp:Button ID="btnReporte" runat="server" Text="Generar reporte" Font-Size="12px" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:Panel ID="pnlTiposAusencia" runat="server" GroupingText="Leyenda:" >
        <asp:Table ID="tblTiposAusencia" runat="server" HorizontalAlign="Center" Font-Size="11px" ></asp:Table>
    </asp:Panel>
    <asp:Table ID="tblResumen" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
        <asp:TableRow>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell ColumnSpan="13" BackColor="#c5e3f1" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" Wrap="false" RowSpan="2" >Trabajador</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="1" ColumnSpan="4" >Enero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="2" ColumnSpan="4" >Febrero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="3" ColumnSpan="4" >Marzo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="4" ColumnSpan="4" >Abril</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="5" ColumnSpan="4" >Mayo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="6" ColumnSpan="4" >Junio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="7" ColumnSpan="4" >Julio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="8" ColumnSpan="4" >Agosto</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="9" ColumnSpan="4" >Septiembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="10" ColumnSpan="4" >Octubre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="11" ColumnSpan="4" >Noviembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="12" ColumnSpan="4" >Diciembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="80px" RowSpan="2" >Total</asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

