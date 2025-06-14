<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DesempeñoAnualEmpacadores.aspx.cs" Inherits="Operaciones_Polipropileno_Reportes_DesempeñoAnualEmpacadores" %>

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
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblDesempenioAnualEmpacadores" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="11px" >
                <asp:TableRow>
                    <asp:TableCell></asp:TableCell>
                    <%--<asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Enero</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Febrero</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Marzo</asp:TableCell>--%>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Abril</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Mayo</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Junio</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Julio</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Agosto</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Septiembre</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Octubre</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Noviembre</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Diciembre</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Enero</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Febrero</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="60px" >Marzo</asp:TableCell>
                    <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="70px" >Año</asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

