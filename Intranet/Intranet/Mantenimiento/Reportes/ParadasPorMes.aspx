<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ParadasPorMes.aspx.cs" Inherits="Mantenimiento_Reportes_ParadasPorMes" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="Black" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" AutoPostBack="true" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="Black" ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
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
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:Table ID="tblReporte" runat="server" HorizontalAlign="Center" CellSpacing="0" CellPadding="0" Font-Size="12px" >
        <asp:TableRow BackColor="LightGray" ForeColor="Black" Font-Bold="true" >
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="110px" >Planta</asp:TableCell>
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="110px" >Fecha</asp:TableCell>
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="110px" >Maquina</asp:TableCell>
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="410px" >Causa de parada</asp:TableCell>
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="110px" >Hora de parada</asp:TableCell>
            <asp:TableCell BorderColor="Black" BorderStyle="Groove" BorderWidth="1px" HorizontalAlign="Center" Width="110px" >Tiempo de parada</asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
</asp:Content>