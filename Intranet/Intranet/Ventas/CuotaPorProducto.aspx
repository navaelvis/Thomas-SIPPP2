<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CuotaPorProducto.aspx.cs" Inherits="Ventas_CuotaPorProducto" %>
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
    <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" OnTextChanged="txtAno_TextChanged" AutoPostBack="true" ></asp:TextBox></asp:TableCell>
            <asp:TableCell ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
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
    <asp:GridView ID="grvCuotaPorProducto" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" HeaderStyle-BackColor="#8db4e3"
        Font-Size="12px" AlternatingRowStyle-BackColor="LightGray"
         >
        <Columns>
            <asp:BoundField DataField="codiProd" HeaderText="Producto" ItemStyle-Width="100px" />
            <asp:BoundField DataField="cuotaProducto"  HeaderText="Volumen" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
            <asp:BoundField DataField="resultadoProducto"  HeaderText="Resultado Vol." ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
            <asp:BoundField DataField="cuotaActivacion" HeaderText="Activación" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
            <asp:BoundField DataField="resultadoActivacion" HeaderText="Resultado Act." ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
        </Columns>
    </asp:GridView>
</asp:Content>

