<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RecepcionPP2.aspx.cs" Inherits="Inventario_BolsasCartones_Recepcion_RecepcionPP2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updRecepcion" runat="server" >
        <ContentTemplate>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

