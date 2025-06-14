<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ImportarArticulos.aspx.cs" Inherits="Inventario_Articulos_ImportarArticulos" %>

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
    <hr />
    <asp:UpdatePanel ID="updArticulos" runat="server" >
        <ContentTemplate>
            <asp:Button ID="btnProcesarSysman" runat="server" Text="Procesar lista de artículos desde Sysman" Font-Size="12px" OnClick="btnProcesarSysman_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

