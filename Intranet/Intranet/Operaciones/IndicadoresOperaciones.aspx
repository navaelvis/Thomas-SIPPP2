<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="IndicadoresOperaciones.aspx.cs" Inherits="Operaciones_IndicadoresOperaciones" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
    <asp:UpdatePanel ID="updEncabezado" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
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
            <asp:Table ID="tblResumen" runat="server" HorizontalAlign="Center" Font-Size="13px" CellSpacing="0" Font-Names="Helvetica"
                
                 >
                <asp:TableRow Font-Bold="true" Height="40px" >
                    <asp:TableCell Width="200px" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#00b0f0" Width="120px" >PITILLO</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#00b0f0" Width="120px" >PS</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#00b0f0" Width="120px" >PP</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#00b0f0" Width="120px" >PP2</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#00b0f0" Width="120px" >Total</asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Cajas programadas</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnCajasProgramadasMesPITILLO" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnCajasProgramadasMesPS" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnCajasProgramadasMesPP" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnCajasProgramadasMesPP2" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnCajasProgramadasMesTotal" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" >Cajas fabricadas</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnCajasFabricadasMesPITILLO" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnCajasFabricadasMesPS" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnCajasFabricadasMesPP" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnCajasFabricadasMesPP2" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnCajasFabricadasMesTotal" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Cajas/día</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblPromedioCajasDiaPITILLO" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblPromedioCajasDiaPS" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblPromedioCajasDiaPP" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblPromedioCajasDiaPP2" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" >Cajas/dia/empacador</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPromedioCajasDiaEmpacadorPITILLO" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPromedioCajasDiaEmpacadorPS" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPromedioCajasDiaEmpacadorPP" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPromedioCajasDiaEmpacadorPP2" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Kg. procesados</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnKgTransformadosPITILLO" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnKgTransformadosPS" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnKgTransformadosPP" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnKgTransformadosPP2" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnKgTransformadosTotal" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" >Diferencia %</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblDiferenciaPorcentualPITILLO" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblDiferenciaPorcentualPS" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblDiferenciaPorcentualPP" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblDiferenciaPorcentualPP2" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:LinkButton ID="btnDiferenciaPorcentualTotal" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Personal por planta</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" >Peso promedio de caja</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPesoPromedioCajaKgPITILLO" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPesoPromedioCajaKgPS" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPesoPromedioCajaKgPP" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                        <asp:Label ID="lblPesoPromedioCajaKgPP2" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell ID="lblPesoPromedioCajaKgTotal" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Cajas/hora</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblCajaHoraPITILLO" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblCajaHoraPS" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblCajaHoraPP" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:Label ID="lblCajaHoraPP2" runat="server" ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow BackColor="#00b0f0" Font-Bold="true" Height="25px"  >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >Eficacia total</asp:TableCell>
                    <asp:TableCell ID="tcEficaciaTotalPITILLO" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcEficaciaTotalPS" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcEficaciaTotalPP" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcEficaciaTotalPP2" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcEficaciaTotal" runat="server" BorderWidth="1px" HorizontalAlign="Right"  >
                        <asp:LinkButton ID="btnEficaciaTotal" runat="server" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Aporte por planta</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" >
                        <asp:LinkButton ID="btnAporteTotal" runat="server" Text="100 %" ></asp:LinkButton>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#e4edf6" >Resina PS</asp:TableCell>
                    <asp:TableCell ID="tcResinaPSPITILLO" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPSPS" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPSPP" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPSPP2" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPS" runat="server" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow Height="20px" >
                    <asp:TableCell BorderWidth="1px" BackColor="#c8daee" >Resina PP</asp:TableCell>
                    <asp:TableCell ID="tcResinaPPPITILLO" runat="server" BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPPPS" runat="server" BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPPPP" runat="server" BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPPPP2" runat="server" BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                    <asp:TableCell ID="tcResinaPP" runat="server" BorderWidth="1px" HorizontalAlign="Right" BackColor="#e4edf6" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>

            <ajax:ModalPopupExtender ID="modGraficaProduccionPITILLO" runat="server" PopupControlID="pnlGraficaProduccionPITILLO" TargetControlID="btnCajasProgramadasMesPITILLO"
                CancelControlID="graPITILLO"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaProduccionPITILLO" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graPITILLO" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Programa" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPITILLO">
                            <AxisX Title="Pitillo" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaProduccionPS" runat="server" PopupControlID="pnlGraficaProduccionPS" TargetControlID="btnCajasProgramadasMesPS"
                CancelControlID="graPS"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaProduccionPS" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graPS" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Programa" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPS">
                            <AxisX Title="Poliestireno" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaProduccionPP" runat="server" PopupControlID="pnlGraficaProduccionPP" TargetControlID="btnCajasProgramadasMesPP"
                CancelControlID="graPP"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaProduccionPP" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graPP" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Programa" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPP" >
                            <AxisX Title="Polopropileno" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaProduccionPP2" runat="server" PopupControlID="pnlGraficaProduccionPP2" TargetControlID="btnCajasProgramadasMesPP2"
                CancelControlID="graPP2"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaProduccionPP2" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graPP2" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Programa" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPP2" >
                            <AxisX Title="Polipropileno II" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaProduccionTotal" runat="server" PopupControlID="pnlGraficaProduccionTotal" TargetControlID="btnCajasProgramadasMesTotal"
                CancelControlID="graTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaProduccionTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graTotal" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Produccion " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Produccion" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Programa" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaTotal" >
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>

            <ajax:ModalPopupExtender ID="modGraficaFabricadasPITILLO" runat="server" PopupControlID="pnlGraficaFabricadasPITILLO" TargetControlID="btnCajasFabricadasMesPITILLO"
                CancelControlID="btnVolverGraficasProduccionPITILLO"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaFabricadasPITILLO" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <ajax:TabContainer ID="tabGraficasProduccionPITILLO" runat="server" >
                    <ajax:TabPanel ID="tabGraficaProduccionPITILLO" runat="server" HeaderText="Producción PITILLO" >
                        <ContentTemplate>
                            <asp:Chart ID="graFabricadasPITILLO" runat="server" Width="1000px">
                                <Legends>
                                    <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                                </Legends>
                                <Series>
                                    <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                    <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                </Series>
                                <ChartAreas>
                                    <asp:ChartArea Name="graficaPITILLO">
                                        <AxisX Title="Pitillo" >
                                            <MajorGrid Enabled="false" />
                                        </AxisX>
                                    </asp:ChartArea>
                                </ChartAreas>
                            </asp:Chart>
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <asp:LinkButton ID="btnVolverGraficasProduccionPITILLO" runat="server" Text="Volver" ></asp:LinkButton>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaFabricadasPS" runat="server" PopupControlID="pnlGraficaFabricadasPS" TargetControlID="btnCajasFabricadasMesPS"
                CancelControlID="btnVolverGraficasProduccionPS"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaFabricadasPS" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <ajax:TabContainer ID="tabGraficasProduccionPS" runat="server" >
                    <ajax:TabPanel ID="tabGraficaProduccionPS" runat="server" HeaderText="Producción PS" >
                        <ContentTemplate>
                            <asp:Chart ID="graFabricadasPS" runat="server" Width="1000px">
                                <Legends>
                                    <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                                </Legends>
                                <Series>
                                    <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                    <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}" >
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                </Series>
                                <ChartAreas>
                                    <asp:ChartArea Name="graficaPS">
                                        <AxisX Title="Poliestireno" >
                                            <MajorGrid Enabled="false" />
                                        </AxisX>
                                    </asp:ChartArea>
                                </ChartAreas>
                            </asp:Chart>
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <asp:LinkButton ID="btnVolverGraficasProduccionPS" runat="server" Text="Volver" ></asp:LinkButton>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaFabricadasPP" runat="server" PopupControlID="pnlGraficaFabricadasPP" TargetControlID="btnCajasFabricadasMesPP"
                CancelControlID="btnVolverGraficasProduccionPP"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaFabricadasPP" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <ajax:TabContainer ID="tabGraficasProduccionPP" runat="server" >
                    <ajax:TabPanel ID="tabGraficaProduccionPP" runat="server" HeaderText="Producción PP" >
                        <ContentTemplate>
                            <asp:Chart ID="graFabricadasPP" runat="server" Width="1000px" >
                                <Legends>
                                    <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                                </Legends>
                                <Series>
                                    <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                    <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                </Series>
                                <ChartAreas>
                                    <asp:ChartArea Name="graficaPP" >
                                        <AxisX Title="Polopropileno" >
                                            <MajorGrid Enabled="false" />
                                        </AxisX>
                                    </asp:ChartArea>
                                </ChartAreas>
                            </asp:Chart>
                        </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <asp:LinkButton ID="btnVolverGraficasProduccionPP" runat="server" Text="Volver" ></asp:LinkButton>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaFabricadasPP2" runat="server" PopupControlID="pnlGraficaFabricadasPP2" TargetControlID="btnCajasFabricadasMesPP2"
                CancelControlID="btnVolverGraficasProduccionPP2"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaFabricadasPP2" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <ajax:TabContainer ID="tabGraficasProduccionPP2" runat="server" >
                    <ajax:TabPanel ID="tabGraficaProduccionPP2" runat="server" HeaderText="Producción PP2" >
                        <ContentTemplate>
                            <asp:Chart ID="graFabricadasPP2" runat="server" Width="1000px" >
                                <Legends>
                                    <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                                </Legends>
                                <Series>
                                    <asp:Series Name="Producción " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                    <asp:Series Name="Producción" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                                        <Points>
                                
                                        </Points>
                                    </asp:Series>
                                </Series>
                                <ChartAreas>
                                    <asp:ChartArea Name="graficaPP2" >
                                        <AxisX Title="Polipropileno II" >
                                            <MajorGrid Enabled="false" />
                                        </AxisX>
                                    </asp:ChartArea>
                                </ChartAreas>
                            </asp:Chart>
                            </ContentTemplate>
                    </ajax:TabPanel>
                </ajax:TabContainer>
                <asp:LinkButton ID="btnVolverGraficasProduccionPP2" runat="server" Text="Volver" ></asp:LinkButton>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaFabricadasTotal" runat="server" PopupControlID="pnlGraficaFabricadasTotal" TargetControlID="btnCajasFabricadasMesTotal"
                CancelControlID="graFabricadasTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaFabricadasTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graFabricadasTotal" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Fabricadas " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Fabricadas" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n0}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaTotal" >
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>

            <ajax:ModalPopupExtender ID="modGraficaKgTransformadoPITILLO" runat="server" PopupControlID="pnlGraficaKgTransformadoPITILLO" TargetControlID="btnKgTransformadosPITILLO"
                CancelControlID="graKgTransformadoPITILLO"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaKgTransformadoPITILLO" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graKgTransformadoPITILLO" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Kg procesados " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Kg procesados" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
<%--                    <Series>
                        <asp:Series Name="Kg referencia" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>--%>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPITILLO">
                            <AxisX Title="Pitillo" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaKgTransformadoPS" runat="server" PopupControlID="pnlGraficaKgTransformadoPS" TargetControlID="btnKgTransformadosPS"
                CancelControlID="graKgTransformadoPS"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaKgTransformadoPS" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graKgTransformadoPS" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Kg procesados " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Kg procesados" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
<%--                    <Series>
                        <asp:Series Name="Kg referencia" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>--%>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPS">
                            <AxisX Title="Poliestireno" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaKgTransformadoPP" runat="server" PopupControlID="pnlGraficaKgTransformadoPP" TargetControlID="btnKgTransformadosPP"
                CancelControlID="graKgTransformadoPP"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaKgTransformadoPP" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graKgTransformadoPP" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Kg procesados " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Kg procesados" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
<%--                    <Series>
                        <asp:Series Name="Kg referencia" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>--%>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPP" >
                            <AxisX Title="Polopropileno" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaKgTransformadoPP2" runat="server" PopupControlID="pnlGraficaKgTransformadoPP2" TargetControlID="btnKgTransformadosPP2"
                CancelControlID="graKgTransformadoPP2"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaKgTransformadoPP2" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graKgTransformadoPP2" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Kg procesados " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Kg procesados" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
<%--                    <Series>
                        <asp:Series Name="Kg referencia" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>--%>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPP2" >
                            <AxisX Title="Polipropileno II" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modGraficaKgTransformadoTotal" runat="server" PopupControlID="pnlGraficaKgTransformadoTotal" TargetControlID="btnKgTransformadosTotal"
                CancelControlID="graKgTransformadoTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaKgTransformadoTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graKgTransformadoTotal" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Kg procesados " ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                        <asp:Series Name="Kg procesados" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}">
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
<%--                    <Series>
                        <asp:Series Name="Kg referencia" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:n2}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>--%>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaTotal" >
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>

            <ajax:ModalPopupExtender ID="modGraficaEficaciaTotal" runat="server" PopupControlID="pnlGraficaEficaciaTotal" TargetControlID="btnEficaciaTotal"
                CancelControlID="graEficaciaTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaEficaciaTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graEficaciaTotal" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Eficacia total" ChartType="Column" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaEficaciaTotal">
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>

            <ajax:ModalPopupExtender ID="modGraficaAporteTotal" runat="server" PopupControlID="pnlGraficaAporteTotal" TargetControlID="btnAporteTotal"
                CancelControlID="graAporteTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaAporteTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graAporteTotal" runat="server" Width="1000px" >
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="Aporte %" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="PITILLO" ChartType="StackedColumn" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <Series>
                        <asp:Series Name="PS" ChartType="StackedColumn" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <Series>
                        <asp:Series Name="PP" ChartType="StackedColumn" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <Series>
                        <asp:Series Name="PP2" ChartType="StackedColumn" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaPS">
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>

            <ajax:ModalPopupExtender ID="modGraficaDiferenciaPorcentualTotal" runat="server" PopupControlID="pnlGraficaDiferenciaPorcentualTotal" TargetControlID="btnDiferenciaPorcentualTotal"
                CancelControlID="graDiferenciaPorcentualTotal"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlGraficaDiferenciaPorcentualTotal" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
                <asp:Chart ID="graDiferenciaPorcentualTotal" runat="server" Width="1000px">
                    <Legends>
                        <asp:Legend Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series>
                        <asp:Series Name="Direfencia % total" ChartType="StackedColumn" IsValueShownAsLabel="True" XValueType="String" LabelFormat="{0:p}" >
                            <Points>
                                
                            </Points>
                        </asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="graficaDiferenciaPorcentualTotal" >
                            <AxisX Title="Zuliana de Plásticos, C.A." >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

