<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CuotasPorRutaPorCategoria.aspx.cs" Inherits="Ventas_CuotasPorRutaPorCategoria" %>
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
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" EnableViewState="true" Font-Size="11px" >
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
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <ajax:TabContainer ID="tabRutas" runat="server" Font-Size="10px" >
                <%--<ajax:TabPanel ID="tabResumen" runat="server" HeaderText="Resumen" Visible="false" Font-Size="10px" >
                    <ContentTemplate>
                        <asp:Table ID="tblButtons" runat="server" >
                            <asp:TableRow runat="server">
                                <asp:TableCell runat="server" >
                                    <asp:UpdatePanel ID="updButton" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="btnResumen" runat="server" Text="Generar resumen" OnClick="btnResumen_Click" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                </ajax:TabPanel>--%>
            </ajax:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

