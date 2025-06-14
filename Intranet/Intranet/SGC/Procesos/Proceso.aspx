<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Proceso.aspx.cs" Inherits="SGC_Procesos_Proceso" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>
<%@ Register Assembly="PdfViewer" Namespace="PdfViewer" TagPrefix="pdfViewer" %>
<%@ Register Src="~/SGC/Procesos/Indicadores.ascx" TagName="Indicadores" TagPrefix="Indicadores"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%--<Indicadores:Indicadores id="ucIndicadores" runat="server"></Indicadores:Indicadores>--%>
    <asp:Table ID="tblDocumentos" runat="server" HorizontalAlign="Center" >
        <asp:TableRow>
            <asp:TableCell>
                <ajax:TabContainer ID="tabDocumentos" runat="server" Font-Names="Calibri" Font-Size="12px" Height="500" Width="1000" >
                    <ajax:TabPanel ID="tabFicha" runat="server" HeaderText="Ficha" >
                        <ContentTemplate>
                            <asp:Table ID="tblFicha" runat="server" HorizontalAlign="Center" CellPadding="0" CellSpacing="0" >
                                <asp:TableRow>
                                    <asp:TableCell ID="tcFichaDeProceso" runat="server" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell ID="tcCaracterizacionDeProceso" runat="server" HorizontalAlign="Center" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabManualDeLaCalidad" runat="server" HeaderText="Plan de la calidad" Visible="false" >
                        <ContentTemplate>
                            <asp:Table ID="tblManual" runat="server" HorizontalAlign="Center" >
                                <asp:TableRow>
                                    <asp:TableCell ID="tcManualDeLaCalidad" runat="server" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabProcedimientos" runat="server" HeaderText="Procedimientos" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlProcedimientos" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabInstruccionesDeTrabajo" runat="server" HeaderText="Instrucciones de trabajo" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlInstruccionesDeTrabajo" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabFormularios" runat="server" HeaderText="Formularios" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlFormularios" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabAnexos" runat="server" HeaderText="Anexos" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlAnexos" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabDescripcionesDeCargo" runat="server" HeaderText="Descripciones de cargo" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlDescripcionesDeCargo" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabLMD" runat="server" HeaderText="LMD" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlLMD" runat="server" ScrollBars="Vertical" Height="490px" ></asp:Panel>
                        </ContentTemplate>
                    </ajax:TabPanel>
                    <ajax:TabPanel ID="tabIndicadores" runat="server" HeaderText="Indicadores" ScrollBars="Vertical" ></ajax:TabPanel>
                    <ajax:TabPanel ID="tabPSST" runat="server" HeaderText="PSST" ScrollBars="Vertical" Visible="false" ></ajax:TabPanel>
                    <ajax:TabPanel ID="tabGuiasDeUsuario" runat="server" HeaderText="Guias de usuario" ScrollBars="Vertical" Visible="false" ></ajax:TabPanel>
                </ajax:TabContainer>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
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
</asp:Content>