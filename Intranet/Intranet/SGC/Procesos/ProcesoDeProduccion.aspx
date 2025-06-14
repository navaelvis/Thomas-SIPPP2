<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProcesoDeProduccion.aspx.cs" Inherits="SGC_Procesos_ProcesoDeProduccion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdatePanel ID="updProcesosDeProduccion" runat="server" >
        <ContentTemplate>
            <div style="text-align: center; font-family: Calibri;">
                <br />
                <br />
                <br />
                <asp:Table ID="tblPlantas" runat="server" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell Width="300px">
                            <a href="Proceso.aspx?Proceso=POLIESTIRENO" ><img src="../../Images/Z-127ConT-12_2.png" alt="Alternate Tex" height="200px" /></a>
                            <%--<asp:ImageButton ID="imaPS" runat="server" ImageUrl="~/Images/Z-127ConT-12_2.png" Height="200px" PostBackUrl="~/SGC/Procesos/ProcesoPS.aspx" />--%>
                            <br /><br />
                            POLIESTIRENO
                        </asp:TableCell>
                        <asp:TableCell Width="300px">
                            <a href="Proceso.aspx?Proceso=POLIPROPILENO" ><img src="../../Images/ZunZun_2.png" alt="Alternate Tex" height="200px" /></a>
                            <%--<asp:ImageButton ID="imaPP" runat="server" ImageUrl="~/Images/ZunZun_2.png" Height="200px" />--%>
                            <br /><br />
                            POLIPROPILENO
                        </asp:TableCell>
                        <asp:TableCell Width="300px">
                            <a href="Proceso.aspx?Proceso=POLIPROPILENO 2" ><img src="../../Images/227SS_2.png" alt="Alternate Tex" height="200px" /></a>
                            <%--<asp:ImageButton ID="imaPP2" runat="server" ImageUrl="~/Images/227SS_2.png" Height="200px" />--%>
                            <br /><br />
                            POLIPROPILENO II
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <br />
                <%--<asp:ImageMap ID="Plantas"
                    ImageUrl="~/Images/PlantasDeProduiccion.png"
                    style="position: relative;"
                    HotSpotMode ="PostBack"
                    Width="800"
                    Height="569"
                    runat="server" >

                    <asp:PolygonHotSpot
                        Coordinates="262,23,428,25,430,163,265,163"
                        PostBackValue="PS"
                        AlternateText="Poliestireno" >
                    </asp:PolygonHotSpot>

                    <asp:PolygonHotSpot
                        Coordinates="328,310,440,310,440,300,460,300,460,440,400,440,400,428,348,428,348,435,338,435,338,428,328,428"
                        PostBackValue="PP"
                        AlternateText="Polipropileno" >
                    </asp:PolygonHotSpot>
                </asp:ImageMap>--%>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

