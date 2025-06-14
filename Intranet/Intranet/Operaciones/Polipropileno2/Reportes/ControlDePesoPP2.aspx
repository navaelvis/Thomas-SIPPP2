<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ControlDePesoPP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Reportes_ControlDePesoPP2" %>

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
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" >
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
    <asp:Table ID="tblMateriaPrima" runat="server" CellSpacing="0" BorderWidth="0px" Font-Size="12px" HorizontalAlign="Center" >
        <%--<asp:TableHeaderRow BackColor="#00b0f0" BorderWidth="1px" >
            <asp:TableCell ColumnSpan="12" HorizontalAlign="Center" >RESUMEN MENSUAL</asp:TableCell>
        </asp:TableHeaderRow>--%>
        <asp:TableRow BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
            <asp:TableCell Text="Producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="kg entregados<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="kg referencia<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="Diferencia kg" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="Diferencia %" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="Peso promedio<br />real<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
            <asp:TableCell Text="Peso promedio<br />referencia<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

