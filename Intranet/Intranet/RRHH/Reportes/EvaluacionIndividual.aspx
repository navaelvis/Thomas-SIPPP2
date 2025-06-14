<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluacionIndividual.aspx.cs" Inherits="RRHH_Reportes_EvaluacionIndividual" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <script type="text/javascript" >
        function ImprimirEvaluacion() {
            var divToPrint = document.getElementById('divToPrint');
            var newWin = window.open('', 'Print-Window', 'width=1000,height=700');
            divToPrint.style.fontStyle.fontFamily = "Arial,Arial,Arial";
            newWin.document.open();
            //newWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');
            newWin.document.write(divToPrint.innerHTML);
            newWin.document.close();
            newWin.focus();
            newWin.print();
            newWin.close();

            setTimeout(function () { newWin.close(); }, 10);
            return true;
        }
    </script>
    <script type="text/JavaScript" src="../../General/jQuery.print.js" >
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div style="text-align: center; font-size: 12px;" >
        <asp:Label ID="lblInfo1" runat="server" style="margin: auto;" ></asp:Label>
    </div>
    <div id="divToPrint" style="font-family: Arial;" onload="jQuery('#divToPrint').print()" >
        <table>
            <tr>
                <td>
                    <asp:Image ID="imaLogoZupla" runat="server" ImageUrl="~/Images/logo zupla fondo transparente.png" Width="250px"  />
                </td>
                <td>
                    <asp:Label ID="lblTitulo" runat="server" Text="Evaluación de desempeño al personal" style="text-align: center;" Width="500px" Font-Names="Arial" ></asp:Label>
                </td>
            </tr>
        </table>
        <table style="margin: auto; font-size: 12px; border-spacing: 0px; border-color: black; border-width: 1px; border-style: groove; font-family: Arial;">
            <tr style="background-color: #f0f0f0;">
                <td colspan="2">
                    <asp:Table ID="tblEncabezado" runat="server" HorizontalAlign="Center" Font-Size="12px" >
                        <asp:TableRow>
                            <asp:TableCell>Fecha:</asp:TableCell>
                            <asp:TableCell Width="100px" HorizontalAlign="Left">
                                <asp:Label ID="lblFecha" runat="server" Width="70px" Font-Bold="true" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell>Periodo de evaluación:</asp:TableCell>
                            <asp:TableCell>
                                <asp:Label ID="lblPeriodo" runat="server" Font-Bold="true" ></asp:Label>&nbsp;
                            </asp:TableCell>
                            <asp:TableCell>
                                Desde:
                                <br />
                                Hasta:
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:Label ID="lblDesde" runat="server" Width="70px" Font-Bold="true" ></asp:Label>
                                <br />
                                <asp:Label ID="lblHasta" runat="server" Font-Bold="true" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell>Evaluador:</asp:TableCell>
                            <asp:TableCell><asp:Label ID="lblEvaluador" runat="server" Font-Bold="true" ></asp:Label>&nbsp;</asp:TableCell>
                            <asp:TableCell>Nivel:</asp:TableCell>
                            <asp:TableCell><asp:Label ID="lblNivel" runat="server" Font-Bold="true" ></asp:Label></asp:TableCell>
                        </asp:TableRow>
                        
                    </asp:Table>
                </td>
            </tr>
            <tr>
                <td style="vertical-align: top;">
                    <b>Datos del<br />evaluado:</b>
                </td>
                <td style="text-align: left;">
                    <asp:Table ID="Table1" runat="server" HorizontalAlign="Left" CellSpacing="0" Width="800px" >
                        <asp:TableRow>
                            <asp:TableCell HorizontalAlign="Left" Font-Size="14px">
                    
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell BorderWidth="1px">
                                <table>
                                    <tr>
                                        <td style="text-align: left;">
                                            Nombres y Apellidos
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTrabajador" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Top" BorderWidth="1px">
                                <table>
                                    <tr>
                                        <td style="text-align: left;">
                                            Cédula de identidad
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblCedula" runat="server" BackColor="LightGray" Font-Size="14px" Font-Bold="true" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Top" BorderWidth="1px">
                                <table>
                                    <tr>
                                        <td style="text-align: left;">
                                            Fecha de ingreso al cargo
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblFechaIngreso" runat="server" BackColor="LightGray" Font-Size="14px" Font-Bold="true" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell BorderWidth="1px">
                                <table>
                                    <tr>
                                        <td style="text-align: left;">
                                            Cargo
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblCargo" runat="server" BackColor="LightGray" Font-Size="14px" Font-Bold="true" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                            <asp:TableCell BorderWidth="1px">
                                <table>
                                    <tr>
                                        <td style="text-align: left;">
                                            Gerencia o departamento
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDepartamento" runat="server" BackColor="LightGray" Font-Size="14px" Font-Bold="true" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </td>
            </tr>
            <tr style="background-color: #f0f0f0;">
                <td style="vertical-align: top;">
                    <b>Factores<br />evaluados:</b>
                </td>
                <td style="text-align: left;">
                    <div style="overflow-x: auto; width:900px;">
                        <asp:Table ID="tblEvaluacion" runat="server" HorizontalAlign="Center" Font-Size="12px" BorderWidth="1px" CellSpacing="0" CellPadding="0" >
                        
                        </asp:Table>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="vertical-align: top;">
                    <b>Orientación sobre<br />programas de<br />formación:</b>
                </td>
                <td>
                    <table style="font-family: Arial; font-size: 12px;">
                        <tr>
                            <td style="text-align: center;">Formación</td>
                            <td style="text-align: center;">Mejoramiento</td>
                            <td style="text-align: center;">Desarrollo</td>
                        </tr>
                        <tr>
                            <td>Dirigido a la adquisición de nuevos<br />conocimientos y habilidades<br />relacionadas con el cargo actual.</td>
                            <td>Dirigido a actualizar conocimientos relacionados con el cargo actual.</td>
                            <td>Dirigido a la adquisición de conocimientos y<br />habilidades necesarias para el desempeño de<br />un nuevo cargo, (si aplica).</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtFormacion" runat="server" TextMode="MultiLine" Width="210px" Height="60px" style="overflow: hidden" Font-Size="10px" ></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtMejoramiento" runat="server" TextMode="MultiLine" Width="410px" Height="60px" style="overflow: hidden" Font-Size="10px" ></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDesarrollo" runat="server" TextMode="MultiLine" Width="270px" Height="60px" style="overflow: hidden" Font-Size="10px" ></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="background-color: #f0f0f0;">
                <td style="vertical-align: top;">
                    <b>Entrevista de<br />evaluación:</b>
                </td>
                <td>
                    <table style="font-family: Arial; font-size: 12px" >
                        <tr>
                            <td>
                                <table style="font-family: Arial; font-size: 12px" >
                                    <tr>
                                        <td style="text-align: center;">Aspectos positivos</td>
                                        <td style="text-align: center;">Aspectos a fortalecer</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtAspectosPositivos" runat="server" TextMode="MultiLine" Width="300px" style="overflow: hidden" Font-Size="10px" Height="50px" ></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAspectosFortalecer" runat="server" TextMode="MultiLine" Width="590px" style="overflow: hidden" Font-Size="10px" Height="50px" ></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td>Establecimiento de objetivos:</td><td><asp:TextBox ID="txtObjetivos" runat="server" TextMode="MultiLine" Width="730px" style="overflow: hidden" Font-Size="11px" Height="50px" ></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td>Comentarios del evaluado:</td><td><asp:TextBox ID="txtComentarios" runat="server" TextMode="MultiLine" Width="730px" style="overflow: hidden" Font-Size="11px" Height="50px" ></asp:TextBox></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <br />
        <table style="margin:auto; font-family: Arial; font-size: 12px;">
            <tr>
                <td>___________________________________________</td>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td>___________________________________________</td>
            </tr>
            <tr>
                <td style="text-align:center;">Evaluador</td>
                <td></td>
                <td style="text-align:center;">Trabajador</td>
            </tr>
        </table>
    </div>
    <div style="text-align: center; font-size: 12px;" >
        <asp:Label ID="lblInfo2" runat="server" style="margin: auto;" ></asp:Label>
    </div>
    <br />
</asp:Content>