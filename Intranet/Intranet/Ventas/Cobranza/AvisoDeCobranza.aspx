<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AvisoDeCobranza.aspx.cs" Inherits="Ventas_Cobranza_AvisoDeCobranza" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        
    </div>
    <asp:UpdatePanel ID="updCobranza" runat="server" >
        <ContentTemplate>
            <asp:UpdateProgress ID="proGlobal" runat="server" >
                <ProgressTemplate>
                    <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                        <asp:Image ID="a" runat="server" />
                        <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                    </asp:Panel>
                </ProgressTemplate>
            </asp:UpdateProgress>
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            <ajax:TabContainer ID="tabRutas" runat="server" Font-Size="11px" Width="1500px" ></ajax:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

