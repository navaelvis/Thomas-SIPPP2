<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="TableroIndicadores.aspx.cs" Inherits="Operaciones_TableroIndicadores" %>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <hr />
    <table>
        <tr>
            <td style="vertical-align:top;">
                <asp:UpdatePanel ID="updResumenPS" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblDiarioPS" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >INDICADORES DE GESTIÓN</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >REPORTE DIARIO PLANTA POLIESTIRENO</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >CAJAS PROGRAMADAS MES:</asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasMesPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="90px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow> 
                                <asp:TableCell BorderWidth="1px" >CAJAS PROGRAMADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaProgramadasAlPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaProgramadasAlPS" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaProgramadasAlPS_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaProgramadasAlPS" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaProgramadasAlPS" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaProgramadasAlPS" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaProgramadasAlPS" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasAlPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >CAJAS FABRICADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaFabricadasAlPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaFabricadasAlPS" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaFabricadasAlPS_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaFabricadasAlPS" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFabricadasAlPS" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaFabricadasAlPS" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaFabricadasAlPS" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasFabricadasAlPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >EFICACIA:</asp:TableCell>
                                <asp:TableCell ID="tcEficaciaPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >SALDO:</asp:TableCell>
                                <asp:TableCell ID="tcSaldoPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO DE CAJAS/DÍA:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioCajasDiaPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioEmpacadorasPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO CAJAS/DÍA/EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioCajasDiaEmpacadorasPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblParticipacionPS" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="3" BackColor="#00b0f0" HorizontalAlign="Center" >DESGLOSE DE LA PRODUCCIÓN FABRICADA X TIPO PRODUCTO</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >VASOS</asp:TableCell>
                                <asp:TableCell ID="tcVasosPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >0</asp:TableCell>
                                <asp:TableCell ID="tcPorcantajeVasosPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="90px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >TAPAS</asp:TableCell>
                                <asp:TableCell ID="tcTapasPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >0</asp:TableCell>
                                <asp:TableCell ID="tcPorcentajeTapasPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >PITILLOS</asp:TableCell>
                                <asp:TableCell ID="tcPitillosPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >0</asp:TableCell>
                                <asp:TableCell ID="tcPorcentajePitillosPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >HELADERÍA</asp:TableCell>
                                <asp:TableCell ID="tcHeladeriaPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" >0</asp:TableCell>
                                <asp:TableCell ID="tcPorcentajeHeladeriaPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow BackColor="#dbeef3">
                                <asp:TableCell BorderWidth="1px" >FUNPARM (PLATOS)</asp:TableCell>
                                <asp:TableCell ID="tcPlatosPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow BackColor="#dbeef3">
                                <asp:TableCell BorderWidth="1px" >FUNPARM (T-567)</asp:TableCell>
                                <asp:TableCell ID="tcT567PS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblLaminadorasPS" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="3" BackColor="#00b0f0" HorizontalAlign="Center" >RENDIMIENTO DE LAS LAMINADORAS</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell RowSpan="4" BorderWidth="1px" >WELEX 1</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" >N° BOBINAS BUENAS</asp:TableCell>
                                <asp:TableCell ID="tcBobinasBuenasWelex1PS" runat="server" HorizontalAlign="Center" Width="90px" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >N° BOBINAS MALAS</asp:TableCell>
                                <asp:TableCell ID="tcBobinasMalasWelex1PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. PROCESADOS</asp:TableCell>
                                <asp:TableCell ID="tcKgProcesadosWelex1PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG./HORA</asp:TableCell>
                                <asp:TableCell ID="tcKgHoraWelex1PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell RowSpan="4" BorderWidth="1px" >WELEX 2</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" >N° BOBINAS BUENAS</asp:TableCell>
                                <asp:TableCell ID="tcBobinasBuenasWelex2PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >N° BOBINAS MALAS</asp:TableCell>
                                <asp:TableCell ID="tcBobinasMalasWelex2PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. PROCESADOS</asp:TableCell>
                                <asp:TableCell ID="tcKgProcesadosWelex2PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG./HORA</asp:TableCell>
                                <asp:TableCell ID="tcKgHoraWelex2PS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblMateriaPrimaPS" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >MATERIA PRIMA TRANSFORMADA</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. ESTIRENO:</asp:TableCell>
                                <asp:TableCell ID="tcEstirenoPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="90px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >PESO PROMEDIO CAJA (KG.):</asp:TableCell>
                                <asp:TableCell ID="tcPesoPromedioCajaKgPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. J600:</asp:TableCell>
                                <asp:TableCell ID="tcKgJ600PS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >PESO PROMEDIO BULTO (KG.):</asp:TableCell>
                                <asp:TableCell ID="tcPesoPromedioBultoKgPS" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblRelacionAusenciasPS" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >RELACIÓN AUSENCIAS</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasEmpacadorasPS" runat="server" HorizontalAlign="Center" Width="90px" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >OPERADORES:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasOperadoresPS" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td style="vertical-align:top;">
                <asp:UpdatePanel ID="updResumenPP" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblDiarioPP" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#c5be97" ColumnSpan="3" >INDICADORES DE GESTIÓN</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#c5be97" ColumnSpan="3" >REPORTE DIARIO PLANTA POLIPROPILENO</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >CAJAS PROGRAMADAS MES:</asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasMesPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px">CAJAS PROGRAMADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaProgramadasAlPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaProgramadasAlPP" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaProgramadasAlPP_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaProgramadasAlPP" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaProgramadasAlPP" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaProgramadasAlPP" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaProgramadasAlPP" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasAlPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >CAJAS FABRICADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaFabricadasAlPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaFabricadasAlPP" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaFabricadasAlPP_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaFabricadasAlPP" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFabricadasAlPP" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaFabricadasAlPP" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaFabricadasAlPP" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasFabricadasAlPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >EFICACIA:</asp:TableCell>
                                <asp:TableCell ID="tcEficaciaPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >SALDO:</asp:TableCell>
                                <asp:TableCell ID="tcSaldoPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO DE CAJAS/DÍA:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioCajasDiaPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioEmpacadorasPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO CAJAS/DÍA/EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioCajasDiaEmpacadorasPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblLaminadorasPP" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="3" BackColor="#c5be97" HorizontalAlign="Center" >RENDIMIENTO DE LAS LAMINADORAS</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >BOBINAS</asp:TableCell>
                                <asp:TableCell ID="tcBobinasBuenasPP" runat="server" HorizontalAlign="Center" Width="76px" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. PROCESADOS</asp:TableCell>
                                <asp:TableCell ID="tcKgProcesadosPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >VELOCIDAD PROMEDIO EXTRUSORA/LAMINADORA</asp:TableCell>
                                <asp:TableCell ID="tcVelocidadPromedioEstrusoraLaminadoraPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >TIEMPO DE FABRICACIÓN PROMEDIO/BOBINA</asp:TableCell>
                                <asp:TableCell ID="tcTiempoFabricacionPromedioBobinaPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >KG. PROCESADOS HORA</asp:TableCell>
                                <asp:TableCell ID="tcKgHoraPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblMateriaPrimaPP" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#c5be97" HorizontalAlign="Center" >MATERIA PRIMA TRANSFORMADA</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >Materia prima transformada:</asp:TableCell>
                                <asp:TableCell ID="tcKGTransformadoPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >Peso promedio de caja:</asp:TableCell>
                                <asp:TableCell ID="tcPesoPromedioCajaKgPP" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblRelacionAusenciasPP" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#c5be97" HorizontalAlign="Center" >RELACIÓN AUSENCIAS</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasEmpacadorasPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >OPERADORES:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasOperadoresPP" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
                <td style="vertical-align:top;">
                <asp:UpdatePanel ID="updResumenPP2" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblDiarioPP2" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >INDICADORES DE GESTIÓN</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableHeaderRow>
                                <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >REPORTE DIARIO PLANTA POLIPROPILENO 2</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >CAJAS PROGRAMADAS MES:</asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasMesPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px">CAJAS PROGRAMADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaProgramadasAlPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaProgramadasAlPP2" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaProgramadasAlPP2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaProgramadasAlPP2" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaProgramadasAlPP2" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaProgramadasAlPP2" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaProgramadasAlPP2" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasProgramadasAlPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >CAJAS FABRICADAS AL:</asp:TableCell>
                                <asp:TableCell ID="tcFechaFabricadasAlPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtFechaFabricadasAlPP2" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaFabricadasAlPP2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaFabricadasAlPP2" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFabricadasAlPP2" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaFabricadasAlPP2" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaFabricadasAlPP2" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell ID="tcCajasFabricadasAlPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >EFICACIA:</asp:TableCell>
                                <asp:TableCell ID="tcEficaciaPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >SALDO:</asp:TableCell>
                                <asp:TableCell ID="tcSaldoPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO DE CAJAS/DÍA:</asp:TableCell>
                                <asp:TableCell ID="tcPromedioCajasDiaPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblParticipacionPorProductoPP2" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="3" BackColor="#00b0f0" HorizontalAlign="Center" >Total de cajas por producto</asp:TableCell>
                            </asp:TableHeaderRow>
                        </asp:Table>
                        <asp:Table ID="tblMateriaPrimaPP2" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >MATERIA PRIMA TRANSFORMADA</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >Polipropileno (kg):</asp:TableCell>
                                <asp:TableCell ID="tcKGTransformadoPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >Peso promedio de caja (kg):</asp:TableCell>
                                <asp:TableCell ID="tcPesoPromedioCajaKgPP2" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Table ID="tblRelacionAusenciasPP2" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                            <asp:TableHeaderRow>
                                <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >RELACIÓN AUSENCIAS</asp:TableCell>
                            </asp:TableHeaderRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >EMPACADORAS:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasEmpacadorasPP2" runat="server" HorizontalAlign="Center" BorderWidth="1px" Width="76px" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" >OPERADORES:</asp:TableCell>
                                <asp:TableCell ID="tcAusenciasOperadoresPP2" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
</asp:Content>

