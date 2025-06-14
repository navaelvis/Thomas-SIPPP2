<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaDiarioProduccionPP2Dinamico.aspx.cs" Inherits="Operaciones_Polipropileno_Programas_de_produccion_ProgramaDiarioProduccionPP2Dinamico" %>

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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" CellPadding="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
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
            <asp:TableCell>
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="11px" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <table>
        <tr>
            <td></td>
            <td></td>
        </tr>
    </table>
    <asp:Table ID="tblResumenPorMaquinaProducto" runat="server" HorizontalAlign="Center" Font-Size="12px" CellSpacing="0" >
        <asp:TableHeaderRow>
            <asp:TableHeaderCell ColumnSpan="4" BorderWidth="1px" >
                PRODUCCIÓN ESTIMADA MES DE <asp:Label ID="lblMesResumen" runat="server" ></asp:Label>&nbsp;<asp:Label ID="lblAnoResumen" runat="server" ></asp:Label>
            </asp:TableHeaderCell>
        </asp:TableHeaderRow>
        <asp:TableHeaderRow>
            <asp:TableHeaderCell BorderWidth="1px" >MÁQUINA</asp:TableHeaderCell>
            <asp:TableHeaderCell BorderWidth="1px" >PRODUCTO</asp:TableHeaderCell>
            <asp:TableHeaderCell BorderWidth="1px" >cajas</asp:TableHeaderCell>
            <asp:TableHeaderCell BorderWidth="1px" >cajas</asp:TableHeaderCell>
        </asp:TableHeaderRow>
    </asp:Table>
    <asp:Table ID="tblProgramaProduccion" runat="server" HorizontalAlign="Center" ></asp:Table>
    <br />
    <asp:Button ID="btnGuardarPrograma" runat="server" Text="Guardar programa" OnClick="btnGuardarPrograma_Click" />&nbsp;<asp:Label ID="lblInfo" runat="server" ></asp:Label>
</asp:Content>

