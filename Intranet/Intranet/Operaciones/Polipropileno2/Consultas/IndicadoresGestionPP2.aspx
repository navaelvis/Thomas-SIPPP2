<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="IndicadoresGestionPP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Consultas_IndicadoresGestionPP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell runat="server" BorderWidth="1px" VerticalAlign="Top" >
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
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblDiario" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                <asp:TableHeaderRow>
                    <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >INDICADORES DE GESTIÓN</asp:TableCell>
                </asp:TableHeaderRow>
                <asp:TableHeaderRow>
                    <asp:TableCell BorderStyle="None" HorizontalAlign="Center" BackColor="#00b0f0" ColumnSpan="3" >REPORTE DIARIO PLANTA POLIPROPILENO 2</asp:TableCell>
                </asp:TableHeaderRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="2" BorderWidth="1px" >CAJAS PROGRAMADAS MES:</asp:TableCell>
                    <asp:TableCell ID="tcCajasProgramadasMes" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px">CAJAS PROGRAMADAS AL:</asp:TableCell>
                    <asp:TableCell ID="tcFechaProgramadasAl" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtFechaProgramadasAl" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaProgramadasAl_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFechaProgramadasAl" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaProgramadasAl" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFechaProgramadasAl" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaProgramadasAl" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                    </asp:TableCell>
                    <asp:TableCell ID="tcCajasProgramadasAl" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" >CAJAS FABRICADAS AL:</asp:TableCell>
                    <asp:TableCell ID="tcFechaFabricadasAl" runat="server" BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtFechaFabricadasAl" runat="server" BorderStyle="None" Font-Size="12px" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFechaFabricadasAl_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFechaFabricadasAl" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFabricadasAl" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFechaFabricadasAl" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaFabricadasAl" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                    </asp:TableCell>
                    <asp:TableCell ID="tcCajasFabricadasAl" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="2" BorderWidth="1px" >EFICACIA:</asp:TableCell>
                    <asp:TableCell ID="tcEficacia" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="2" BorderWidth="1px" >SALDO:</asp:TableCell>
                    <asp:TableCell ID="tcSaldo" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="2" BorderWidth="1px" >PROMEDIO DE CAJAS/DÍA:</asp:TableCell>
                    <asp:TableCell ID="tcPromedioCajasDia" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Table ID="tblParticipacionPorProducto" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                <asp:TableHeaderRow>
                    <asp:TableCell ColumnSpan="3" BackColor="#00b0f0" HorizontalAlign="Center" >Total de cajas por producto</asp:TableCell>
                </asp:TableHeaderRow>
            </asp:Table>
            <asp:Table ID="tblMateriaPrima" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                <asp:TableHeaderRow>
                    <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >MATERIA PRIMA TRANSFORMADA</asp:TableCell>
                </asp:TableHeaderRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" >Polipropileno (kg):</asp:TableCell>
                    <asp:TableCell ID="tcKGTransformado" runat="server" BorderWidth="1px" HorizontalAlign="Center" Width="76px" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" >Peso promedio de caja (kg):</asp:TableCell>
                    <asp:TableCell ID="tcPesoPromedioCajaKg" runat="server" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Table ID="tblRelacionAusencias" runat="server" HorizontalAlign="Center" Font-Size="13px" Font-Names="Calibri" BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="350px" >
                <asp:TableHeaderRow>
                    <asp:TableCell ColumnSpan="2" BackColor="#00b0f0" HorizontalAlign="Center" >RELACIÓN AUSENCIAS</asp:TableCell>
                </asp:TableHeaderRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" >EMPACADORES:</asp:TableCell>
                    <asp:TableCell ID="tcAusenciasEmpacadores" runat="server" HorizontalAlign="Center" BorderWidth="1px" Width="76px" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" >OPERADORES:</asp:TableCell>
                    <asp:TableCell ID="tcAusenciasOperadores" runat="server" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

