<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenMensualTipoAusenciaPP.aspx.cs" Inherits="Operaciones_Polipropileno_Reportes_ResumenMensualTipoAusenciaPP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblResumen" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
        <asp:TableRow>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell ColumnSpan="13" BackColor="#c5e3f1" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" Wrap="false" >Tipo de ausencia</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="1" >Enero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="2" >Febrero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="3" >Marzo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="4" >Abril</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="5" >Mayo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="6" >Junio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="7" >Julio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="8" >Agosto</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="9" >Septiembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="10" >Octubre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="11" >Noviembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="12" >Diciembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="80px" >Total</asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

