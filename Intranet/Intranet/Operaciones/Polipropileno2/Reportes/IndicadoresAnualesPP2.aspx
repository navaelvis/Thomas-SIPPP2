<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="IndicadoresAnualesPP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Reportes_IndicadoresAnualesPP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año:" Font-Size="11px" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:DropDownList ID="drpAno" runat="server" OnSelectedIndexChanged="drpAno_SelectedIndexChanged" AutoPostBack="true" style="border: none;" ></asp:DropDownList></asp:TableCell>
                    
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:Table ID="tblIndicadoresAnuales" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="13px" >
        <asp:TableRow>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Enero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Febrero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Marzo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Abril</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Mayo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Junio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Julio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Agosto</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Septiembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Octubre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Noviembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" >Diciembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="80px" >Año</asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Programada</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow BackColor="#f1f1f1" >
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >Real</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >% cumplimiento</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow BackColor="#f1f1f1" >
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >Saldo</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >cajas/día</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow BackColor="#f1f1f1" >
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >kg. polipropileno procesados</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Desperdicio</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow BackColor="#f1f1f1" >
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >Eficiencia en transformación</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Días hábiles</asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
            <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <asp:Chart ID="graEficienciaEnTransformacion" runat="server" Width="1000px">
        <Legends>
            <asp:Legend Docking="Bottom" Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
        </Legends>
        <Series>
            <asp:Series Name="Producto terminado" ChartType="Column" IsValueShownAsLabel="True" XValueType="Double" LabelFormat="{0:n0}" YValueType="Double" >
                <Points>
                                
                </Points>
            </asp:Series>
            <asp:Series Name="Desperdicio" ChartType="Column" IsValueShownAsLabel="True" XValueType="Double" LabelFormat="{0:n0}" >
                <Points>
                                
                </Points>
            </asp:Series>
            <asp:Series Name="Eficiencia" ChartType="Line" IsValueShownAsLabel="True" XValueType="String" YAxisType="Secondary" BorderWidth="4" LabelFormat="{0:p2}" >
                <Points>
                                
                </Points>
            </asp:Series>
        </Series>
        <ChartAreas>
            <asp:ChartArea Name="areaEnficienciaEnTransformacion">
                <AxisX Title="Eficiencia de transformación" >
                    <MajorGrid Enabled="false" />
                </AxisX>
                <AxisY >
                    <LabelStyle Format="{0:n0}" ForeColor="#3366cc" />
                </AxisY>
                <AxisY2 >
                    <LabelStyle Format="{0:p0}" ForeColor="#cc3300" />
                </AxisY2>
            </asp:ChartArea>
        </ChartAreas>
    </asp:Chart>
</asp:Content>