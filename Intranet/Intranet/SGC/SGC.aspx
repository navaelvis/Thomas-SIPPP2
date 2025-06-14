<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="SGC.aspx.cs" Inherits="SGC_SGC" %>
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
    <asp:UpdatePanel ID="updTreeView" runat="server" >
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="updDocumentosRectores" runat="server" >
        <ContentTemplate>
            <%--HotSpotMode ="PostBack"--%>
            <table style="margin: auto;">
                <tr>
                    <td>
                        <asp:ImageMap ID="imaDocumentosRectores" runat="server" OnClick="imaDocumentosRectores_Click"
                            ImageUrl="~/Images/DocumentosRectores2.png"
                            style="position: relative; "
                            Width="740"
                            Height="600"
                        >
                            <%-- Visión --%>
                            <asp:PolygonHotSpot
                                Coordinates="287,1,454,1,454,72,287,72"
                                PostBackValue="Visión"
                                HotSpotMode="PostBack"
                                AlternateText="Visión" >
                            </asp:PolygonHotSpot>

                            <%-- Misión --%>
                            <asp:PolygonHotSpot
                                Coordinates="503,79,668,79,668,150,503,150"
                                PostBackValue="Misión"
                                HotSpotMode="PostBack"
                                AlternateText="Misión" >
                            </asp:PolygonHotSpot>

                            <%-- Valores organizacionales --%>
                            <asp:PolygonHotSpot
                                Coordinates="573,187,739,187,739,260,573,260"
                                PostBackValue="Valores"
                                HotSpotMode="PostBack"
                                AlternateText="Valores" >
                            </asp:PolygonHotSpot>

                            <%-- Política de calidad --%>
                            <asp:PolygonHotSpot
                                Coordinates="573,330,739,330,739,415,573,415"
                                PostBackValue="Política"
                                HotSpotMode="PostBack"
                                AlternateText="Política" >
                            </asp:PolygonHotSpot>

                            <%-- Objetivos de la calidad y SSL --%>
                            <asp:PolygonHotSpot
                                Coordinates="503,460,668,460,668,535,503,535"
                                PostBackValue="Objetivos"
                                HotSpotMode="PostBack"
                                AlternateText="Objetivos" >
                            </asp:PolygonHotSpot>

                            <%-- Alineación organizacional --%>
                            <asp:PolygonHotSpot
                                Coordinates="287,525,454,525,454,595,287,595"
                                PostBackValue="Alineación"
                                HotSpotMode="PostBack"
                                AlternateText="Alineación" >
                            </asp:PolygonHotSpot>

                            <%-- Compromiso con la calidad --%>
                            <asp:PolygonHotSpot
                                Coordinates="90,460,255,460,255,535,90,535"
                                PostBackValue="Compromiso"
                                HotSpotMode="PostBack"
                                AlternateText="Compromiso" >
                            </asp:PolygonHotSpot>
                            
                            <%-- Estructura organizativa --%>
                            <asp:PolygonHotSpot
                                Coordinates="1,330,165,330,165,415,1,415"
                                PostBackValue="Estructura"
                                HotSpotMode="PostBack"
                                AlternateText="Estructura" >
                            </asp:PolygonHotSpot>

                            <%-- Manual de la calidad --%>
                            <%--<asp:PolygonHotSpot
                                Coordinates="1,187,165,187,165,260,1,260"
                                PostBackValue="Manual"
                                HotSpotMode="PostBack"
                                AlternateText="Manual" >
                            </asp:PolygonHotSpot>--%>

                            <%-- Guia de implementación --%>
                            <asp:PolygonHotSpot
                                Coordinates="1,187,165,187,165,260,1,260"
                                PostBackValue="GuiaDeImplementacion"
                                HotSpotMode="PostBack"
                                AlternateText="GuiaDeImplementacion" >
                            </asp:PolygonHotSpot>

                            <%-- Procesos --%>
                            <asp:PolygonHotSpot
                                Coordinates="75,79,240,79,240,150,75,150"
                                PostBackValue="Procesos"
                                HotSpotMode="Navigate"
                                NavigateUrl="~/SGC/Procesos/MapaDeProcesosNivel1.aspx"
                                AlternateText="Procesos" >
                            </asp:PolygonHotSpot>
                        </asp:ImageMap>
                    </td>
                </tr>
            </table>
            <ajax:ModalPopupExtender ID="modDocumento" runat="server" TargetControlID="lblModal" CancelControlID="btnCerrarModal" PopupControlID="pnlDocumento" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlDocumento" runat="server" >
                <table style="background-color: white;">
                    <tr style="text-align: center;">
                        <td><asp:LinkButton ID="btnCerrarModal" runat="server" Text="Volver" Font-Underline="false" Font-Size="13px" ></asp:LinkButton></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td id="tcDocumento" runat="server" >

                        </td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Label ID="lblModal" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

