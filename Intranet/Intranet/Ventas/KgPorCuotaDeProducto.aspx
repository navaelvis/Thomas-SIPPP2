<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="KgPorCuotaDeProducto.aspx.cs" Inherits="Ventas_KgPorCuotaDeProducto" %>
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
    <table style="margin: auto;">
        <tr>
            <td>
                <table>
                    <tr>
                        <td>
                            <asp:GridView ID="grvCuotaPorProducto" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" HeaderStyle-BackColor="#8db4e3"
                                Font-Size="12px" AlternatingRowStyle-BackColor="LightGray"
                                 >
                                <Columns>
                                    <asp:BoundField DataField="codiProd" HeaderText="Producto" ItemStyle-Width="100px" />
                                    <asp:BoundField DataField="cuotaProducto"  HeaderText="Volumen" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
                                    <asp:BoundField DataField="kgProducto"  HeaderText="Kg. por Vol." ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
                                    <asp:BoundField DataField="resultadoProducto"  HeaderText="Resultado Vol." ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
                                    <asp:BoundField DataField="kgResultadoProducto"  HeaderText="Kg. por resultado Vol." ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
                &nbsp;&nbsp;
            </td>
            <td style="vertical-align: top" >
                <asp:Table ID="tblTotales" runat="server" CellSpacing = "0" >
                    <asp:TableHeaderRow BackColor="#8db4e3" >
                        <asp:TableCell ColumnSpan="4" >Total kg. para el mes:</asp:TableCell>
                    </asp:TableHeaderRow>
                    <asp:TableFooterRow>
                        <asp:TableCell BackColor="#8db4e3" HorizontalAlign="Right" >Kg.</asp:TableCell>
                        <asp:TableCell BackColor="#8db4e3" HorizontalAlign="Right" >
                            <asp:Label ID="lblKgTotales" runat="server" ></asp:Label>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#8db4e3" HorizontalAlign="Right" >
                            <asp:Label ID="lblKgTotalesVolumen" runat="server" ></asp:Label>
                        </asp:TableCell>
                    </asp:TableFooterRow>
                </asp:Table>
                <%--<table>
                    <tr>
                        <td style="background-color: #8db4e3;">Total kg. para el mes:</td>
                    </tr>
                    <tr>
                        <td style="text-align: right;">
                            
                        </td>
                    </tr>
                </table>--%>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                
            </td>
        </tr>
    </table>
    
</asp:Content>
