<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="IndicadoresAnualesPS.aspx.cs" Inherits="Operaciones_Poliestireno_Reportes_IndicadoresAnualesPS" %>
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
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año:" Font-Size="11px" Font-Bold="true" ></asp:Label></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" ><asp:DropDownList ID="drpAno" runat="server" OnSelectedIndexChanged="drpAno_SelectedIndexChanged" AutoPostBack="true" style="border: none;" ></asp:DropDownList></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblMes" runat="server" Text="Mes:" Font-Size="11px" Font-Bold="true" ></asp:Label></asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >
                        <asp:DropDownList ID="drpMes" runat="server" OnSelectedIndexChanged="drpAno_SelectedIndexChanged" AutoPostBack="true" style="border: none;" >
                            <asp:ListItem Text="Enero" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Febrero" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Marzo" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Abril" Value="4"></asp:ListItem>
                            <asp:ListItem Text="Mayo" Value="5"></asp:ListItem>
                            <asp:ListItem Text="Junio" Value="6"></asp:ListItem>
                            <asp:ListItem Text="Julio" Value="7"></asp:ListItem>
                            <asp:ListItem Text="Agosto" Value="8"></asp:ListItem>
                            <asp:ListItem Text="Septiembre" Value="9"></asp:ListItem>
                            <asp:ListItem Text="Octubre" Value="10"></asp:ListItem>
                            <asp:ListItem Text="Noviembre" Value="11"></asp:ListItem>
                            <asp:ListItem Text="Diciembre" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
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
                <asp:TableRow BackColor="#f1f1f1">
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >cajas/día/empacadoras</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >HH disponibles</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesEnero" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesFebrero" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesMarzo" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesAbril" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesMayo" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesJunio" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesJulio" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesAgosto" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesSeptiembre" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesOctubre" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesNoviembre" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                        <asp:TextBox ID="txtHHDisponiblesDiciembre" runat="server" Font-Size="11px" BackColor="#f1f1f1" BorderStyle="None" Width="50px" OnTextChanged="txtHHDisponibles_TextChanged" style="text-align:center;" AutoPostBack="true" ></asp:TextBox>
                    </asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Horas ausencias (sin vacaciones)</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >% ausentismo</asp:TableCell>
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
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Horas permiso pre y postnatal</asp:TableCell>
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
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Desperdicio de Laminación</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >Eficiencia en Transformación (Laminación)</asp:TableCell>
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
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >kg. Poliestireno procesados Termoformado</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >kg. Poliestireno Termoformados (Envases)</asp:TableCell>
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
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >Eficiencia en transformación (Envases)</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >kg. Polipropileno procesados</asp:TableCell>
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
                <asp:TableRow >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#f1f1f1" >kg. Polipropileno transformados</asp:TableCell>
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
                <asp:TableRow BackColor="#f1f1f1">
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" BackColor="#c8c8c8" >Eficiencia en transformación (Pitillos)</asp:TableCell>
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
                <asp:TableRow >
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
                <asp:TableRow>
                    <asp:TableCell>
                        <br />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="13" HorizontalAlign="Center" >
                        <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar" OnClick="btnGuardar_Click" />
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

