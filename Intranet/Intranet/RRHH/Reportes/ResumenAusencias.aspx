<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenAusencias.aspx.cs" Inherits="RRHH_Reportes_ResumenAusencias" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White"  ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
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
    <asp:Panel ID="pnlTiposAusencia" runat="server" GroupingText="Leyenda:" >
        <asp:Table ID="tblTiposAusencia" runat="server" HorizontalAlign="Center" Font-Size="11px" ></asp:Table>
    </asp:Panel>
    <ajax:TabContainer ID="tabsAusencias" runat="server" >
        <ajax:TabPanel ID="tabEmpacadores" runat="server" HeaderText="Empacadores" >
            <ContentTemplate>
                <div style="width: 1100px; overflow:auto;">
                    <asp:Table ID="tblEmpacadores" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" ></asp:Table>
                </div>
            </ContentTemplate>
        </ajax:TabPanel>
        <ajax:TabPanel ID="tabOperadores" runat="server" HeaderText="Operadores" >
            <ContentTemplate>
                <div style="width: 1100px; overflow:auto;">
                    <asp:Table ID="tblOperadores" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" ></asp:Table>
                </div>
            </ContentTemplate>
        </ajax:TabPanel>
        <ajax:TabPanel ID="tabMantenimiento" runat="server" HeaderText="Mantenimiento" >
            <ContentTemplate>
                <div style="width: 1100px; overflow:auto;">
                    <asp:Table ID="tblMantenimiento" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" ></asp:Table>
                </div>
            </ContentTemplate>
        </ajax:TabPanel>
    </ajax:TabContainer>
</asp:Content>