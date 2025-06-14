<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CajasAfectadasPorLineaGrupoSubGrupoCausaDeParadaPP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Reportes_CajasAfectadasPorLineaGrupoSubGrupoCausaDeParadaPP2" %>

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
            <asp:TableCell>&nbsp;</asp:TableCell>
            <asp:TableCell>Supervisor</asp:TableCell>
            <asp:TableCell>&nbsp;</asp:TableCell>
            <asp:TableCell>Operador</asp:TableCell>
            <asp:TableCell>&nbsp;</asp:TableCell>
            <asp:TableCell RowSpan="2" >
                <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" OnClick="btnAceptar_Click" />
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" >
                    <asp:ListItem>Todos</asp:ListItem>
                    <asp:ListItem Value="1" >Enero</asp:ListItem>
                    <asp:ListItem Value="2" >Febrero</asp:ListItem>
                    <asp:ListItem Value="3" >Marzo</asp:ListItem>
                    <asp:ListItem Value="4" >Abril</asp:ListItem>
                    <asp:ListItem Value="5" >Mayo</asp:ListItem>
                    <asp:ListItem Value="6" >Junio</asp:ListItem>
                    <asp:ListItem Value="7" >Julio</asp:ListItem>
                    <asp:ListItem Value="8" >Agosto</asp:ListItem>
                    <asp:ListItem Value="9" >Septiembre</asp:ListItem>
                    <asp:ListItem Value="10" >Octubre</asp:ListItem>
                    <asp:ListItem Value="11" >Noviembre</asp:ListItem>
                    <asp:ListItem Value="12" >Diciembre</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell>
                <asp:DropDownList ID="drpSupervisor" runat="server" ></asp:DropDownList>
            </asp:TableCell>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell>
                <asp:DropDownList ID="drpOperador" runat="server" ></asp:DropDownList>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <div style="width: 1000px; overflow: scroll;">
        <asp:Table ID="tblReporte" runat="server" Font-Size="12px" CellSpacing="0" ></asp:Table>
    </div>
</asp:Content>

