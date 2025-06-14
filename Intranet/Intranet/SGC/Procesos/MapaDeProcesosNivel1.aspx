<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="MapaDeProcesosNivel1.aspx.cs" Inherits="SGC_Procesos_MapaDeProcesosNivel1" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<%@ Register Assembly="PdfViewer" Namespace="PdfViewer" TagPrefix="pdfViewer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdatePanel ID="updTreeView" runat="server" >
        <ContentTemplate>
            <ajax:Accordion ID="acoMapasDeProcesos" runat="server" >
                <Panes>
                    <ajax:AccordionPane ID="acoMapaDeProcesoNivel1" runat="server" >
                        <Header>
                            <table id="tblMapaProcesoNivel1" runat="server" style="margin: auto; background-color: lightgray; width: 846px; text-align: center;" >
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="btnMapaProcesoNivel1" runat="server" Text="Mapa de proceso nivel 1" Font-Size="14px" Font-Names="Calibri" ></asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                            <ajax:RoundedCornersExtender ID="roundedHeaderMapaprocesoNivel1" runat="server" Corners="Top" Radius="15" TargetControlID="tblMapaProcesoNivel1" ></ajax:RoundedCornersExtender>
                        </Header>
                        <Content>
                            <div style="text-align: center;">
                                <asp:ImageMap ID="Regions"
                                    ImageUrl="~/Images/MapaDeProcesoNivel1.png"
                                    style="position: relative;"
                                    HotSpotMode ="PostBack"
                                    Width="1002"
                                    Height="569"
                                    runat="server" >

                                    <%-- Dirección --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="300,60,480,60,480,90,300,90"
                                        PostBackValue="Direccion"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=DIRECCION"
                                        AlternateText="Dirección" >
                                    </asp:PolygonHotSpot>

                                    <%-- Gestión de la calidad --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="500,60,700,60,700,90,500,90"
                                        PostBackValue="GestionDeLaCalidad"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=CALIDAD"
                                        AlternateText="Gestión de la calidad" >
                                    </asp:PolygonHotSpot>

                                    <%-- Mercadeo y ventas --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="150,177,315,177,355,213,315,248,150,248,190,213"
                                        PostBackValue="MercadeoVentas"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=MERCADEO Y VENTAS"
                                        AlternateText="Mercadeo y ventas" >
                                    </asp:PolygonHotSpot>

                                    <%-- PS y PP --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="335,179,621,179,660,214,621,247,335,247,374,213"
                                        PostBackValue="PSyPP"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/ProcesoDeProduccion.aspx"
                                        AlternateText="Fabricación de envases Plásticos desechables de poliestireno y polipropileno" >
                                    </asp:PolygonHotSpot>

                                    <%-- Almacenaje y despacho --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="638,179,811,179,852,214,811,247,638,247,680,213"
                                        PostBackValue="AlmacenajeDespacho"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=ALMACEN"
                                        AlternateText="Almacenaje y despacho" >
                                    </asp:PolygonHotSpot>

                                    <%-- Administración --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="130,350,310,350,310,380,130,380"
                                        PostBackValue="Administracion"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=ADMINISTRACION"
                                        AlternateText="Administración" >
                                    </asp:PolygonHotSpot>

                                    <%-- Mantenimiento --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="320,350,490,350,490,380,320,380"
                                        PostBackValue="Mantenimiento"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=MANTENIMIENTO"
                                        AlternateText="Mantenimiento" >
                                    </asp:PolygonHotSpot>

                                    <%-- RRHH --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="510,350,685,350,685,380,510,380"
                                        PostBackValue="RRHH"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=RRHH"
                                        AlternateText="RRHH" >
                                    </asp:PolygonHotSpot>

                                    <%-- Compras --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="700,350,880,350,880,380,700,380"
                                        PostBackValue="Compras"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=COMPRAS"
                                        AlternateText="Compras" >
                                    </asp:PolygonHotSpot>

                                    <%-- SHA --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="130,395,310,395,310,425,130,425"
                                        PostBackValue="SHA"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=SHA"
                                        AlternateText="SHA" >
                                    </asp:PolygonHotSpot>

                                    <%-- Gestión de la calidad --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="320,395,490,395,490,425,320,425"
                                        PostBackValue="GestionDeLaCalidad"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=CALIDAD"
                                        AlternateText="Gestión de la calidad" >
                                    </asp:PolygonHotSpot>

                                    <%-- Sistemas --%>
                                    <asp:PolygonHotSpot
                                        Coordinates="510,395,685,395,685,425,510,425"
                                        PostBackValue="Sistemas"
                                        HotSpotMode="Navigate"
                                        NavigateUrl="~/SGC/Procesos/Proceso.aspx?Proceso=SISTEMAS"
                                        AlternateText="Sistemas" >
                                    </asp:PolygonHotSpot>

                                    <%-- Trasnporte --%>
                                    <%--<asp:PolygonHotSpot
                                        Coordinates="125,454,300,454,300,484,125,484"
                                        PostBackValue="Transporte"
                                        AlternateText="Transporte" >
                                    </asp:PolygonHotSpot>--%>
                                </asp:ImageMap>
                            </div>
                        </Content>
                    </ajax:AccordionPane>
                    <ajax:AccordionPane ID="acoMapaProcesoNivel2" runat="server" >
                        <Header>
                            <table id="tblMapaProcesoNivel2" runat="server" style="margin: auto; background-color: lightgray; width: 846px; text-align: center;" >
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="btnMapaProcesoNivel2" runat="server" Text="Mapa de proceso nivel 2" Font-Size="14px" Font-Names="Calibri" ></asp:LinkButton>
                                    </td>
                                </tr>
                            </table>
                            <ajax:RoundedCornersExtender ID="roundedHeaderMapaprocesoNivel2" runat="server" Corners="Bottom" Radius="15" TargetControlID="tblMapaProcesoNivel2" ></ajax:RoundedCornersExtender>
                        </Header>
                        <Content>
                            <table style="margin: auto;">
                                <tr>
                                    <td id="tcMapaProcedoNivel2" runat="server" >
                                        
                                    </td>
                                </tr>
                            </table>
                        </Content>
                    </ajax:AccordionPane>
                </Panes>
            </ajax:Accordion>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

