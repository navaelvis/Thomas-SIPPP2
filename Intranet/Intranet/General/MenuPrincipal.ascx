<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuPrincipal.ascx.cs" Inherits="General_MenuPrincipal" %>

<style type="text/css" >
    .ctl00_mnuPrincipal_1ctl00_mnuPrincipal_3 {
        background-color: #666699;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }

    .modalEmpacadores {
        background-color: lightgray;
        opacity:0.5;
        filter:alpha(opacity=50);
    }

    .fondoRequerido {
        background-color: lightyellow;
    }

    .menuHoverStyle {
        border-top-style: groove;
    }
</style>

<asp:Menu ID="mnuPrincipal" runat="server" Orientation="Horizontal"
    Font-Size="13px" Font-Bold="true" BackColor="Transparent" DynamicMenuItemStyle-BackColor="LightGray" OnMenuItemClick="mnuPrincipal_MenuItemClick"
    StaticHoverStyle-CssClass="menuHoverStyle" StaticSelectedStyle-CssClass="menuHoverStyle" DynamicSelectedStyle-CssClass="menuHoverStyle"
        >
    <StaticHoverStyle BackColor="WhiteSmoke"  />
    <DynamicHoverStyle BackColor="WhiteSmoke"  />
    <DynamicMenuItemStyle BackColor="LightGray" ></DynamicMenuItemStyle>
    <Items>
        <asp:MenuItem Text="" Value="mnuInicio" NavigateUrl="~/Home.aspx" ></asp:MenuItem>
        <asp:MenuItem Text="" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Operaciones" Value="mnuOperaciones" Selectable="false" >
            <asp:MenuItem Text="Productos" Value="mnuProductosSubMenu" Selectable="true" >
                <asp:MenuItem Text="Productos" Value="mnuProductos" NavigateUrl="~/Operaciones/Productos/Productos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Categorías" Value="mnuCategorias" NavigateUrl="~/Operaciones/Productos/Categorias.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de empaques" Value="mnuTipoEmpaque" NavigateUrl="~/Operaciones/Productos/TipoEmpaques.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Plantas" Value="mnuPlantasSubMenu" Selectable="true" >
                <asp:MenuItem Text="Plantas" Value="mnuPlantas" NavigateUrl="~/Operaciones/Plantas/Plantas.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Máquinas" Value="mnuMaquinas" NavigateUrl="~/Operaciones/Plantas/Maquinas.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Turnos" Value="mnuTurnos" NavigateUrl="~/Operaciones/Plantas/Turnos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Roles" Value="mnuRoles" NavigateUrl="~/Operaciones/Plantas/Roles.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Moldes" Value="mnuMolde" NavigateUrl="~/Operaciones/Plantas/Moldes.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Laminadoras" Value="mnuLaminadoras" NavigateUrl="~/Operaciones/Plantas/Laminadoras.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Causas de parada" Value="mnuCausasParada" NavigateUrl="~/Operaciones/Plantas/CausaParada.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Grupo de causas" Value="mnuGrupoCausasParada" NavigateUrl="~/Operaciones/Plantas/GrupoCausaParada.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Subgrupo de causas de parada" Value="mnuSubGrupoCausasParada" NavigateUrl="~/Operaciones/Plantas/SubGrupoCausaParada.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de ausencias" Value="mnuTiposAusencia" NavigateUrl="~/Operaciones/Plantas/TipoAusencia.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Materia prima" Value="mnuMateriaPrima" NavigateUrl="~/Operaciones/Plantas/MateriaPrima.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Asociar artículos" Value="mnuArticulosPlantas" NavigateUrl="~/Operaciones/Plantas/ArticulosPlantas.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Poliestireno" Value="mnuPS" Selectable="true" >
                <asp:MenuItem Text="Programa" Value="mnuProgramaPS" Selectable="true" >
                    <asp:MenuItem Text="Programa de producción anual" Value="mnuProgramaAnualPS" NavigateUrl="~/Operaciones/Poliestireno/Programas de produccion/ProgramaAnualProduccionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción mensual" Value="mnuProgramaMensualPS" NavigateUrl="~/Operaciones/Poliestireno/Programas de produccion/ProgramaMensualProductoMaquinaPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción semanal" Value="mnuProgramaSemanalPS" NavigateUrl="~/Operaciones/Poliestireno/Programas de produccion/ProgramaSemanalTurnoMaquinaPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción diario" Value="mnuProgramaDiarioPS" NavigateUrl="~/Operaciones/Poliestireno/Programas de produccion/ProgramaDiarioProduccionPS.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Registros" Value="mnuRegistrosPS" Selectable="true" >
                    <asp:MenuItem Text="Producción" Value="nmuProduccionPS" NavigateUrl="~/Operaciones/Poliestireno/Registros/ProduccionDePS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Producción por empacador" Value="nmuProduccionPS" NavigateUrl="~/Operaciones/Poliestireno/Registros/ProduccionDePSEmpacadores.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Laminación" Value="nmuLaminacionPS" NavigateUrl="~/Operaciones/Poliestireno/Registros/LaminacionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias" Value="nmuAusenciasPS" NavigateUrl="~/Operaciones/Poliestireno/Registros/AusenciasPS.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Consultas" Selectable="true" >
                    <asp:MenuItem Text="Ausencias - Resumen mensual" Value="mnuResumenMensualAusenciasPS" NavigateUrl="~/Operaciones/Poliestireno/Consultas/ResumenAusenciasPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción anual por producto" Value="mnuProduccionAnualPorProducto" NavigateUrl="~/Operaciones/Poliestireno/Consultas/ProduccionAnualPorProductoPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción mensual por producto" Value="mnuProduccionMensualPorProducto" NavigateUrl="~/Operaciones/Poliestireno/Consultas/ProduccionMensualPorProductoPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción semanal por producto" Value="mnuProduccionSemanalPorProducto" NavigateUrl="~/Operaciones/Poliestireno/Consultas/ProduccionSemanalPorProductoPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Indicadores de gestión" Value="mnuIndicadoresGestionPS" NavigateUrl="~/Operaciones/Poliestireno/Consultas/IndicadoresGestionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Desempeño de empacadores" Value="mnuDesempenoEmpacadores" NavigateUrl="~/Operaciones/Poliestireno/Consultas/DesempeñoEmpacadoresPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Diferencia en registros de producción" Value="mnuDiferenciaProduccionEmpacadoresPS" NavigateUrl="~/Operaciones/Poliestireno/Consultas/DiferenciaProduccionEmpacadoresPS.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Reportes" Value="mnuPSReportes" Selectable="true" >
                    <asp:MenuItem Text="Ausencias - resumen anual por tipo" Value="mnuPSRepAusenciasAnualPorTipo" NavigateUrl="~/Operaciones/Poliestireno/Reportes/ResumenAnualTipoAusenciaPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias - resumen anual por trabajador" Value="mnuPSRepAusenciasAnualPorTrabajador" NavigateUrl="~/Operaciones/Poliestireno/Reportes/ResumenAnualTrabajadorPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias - resumen anual por trabajador por tipo" Value="mnuPSRepAusenciasAnualPorTrabajadorPorTipo" NavigateUrl="~/Operaciones/Poliestireno/Reportes/ResumenAnualTrabajadorPorTipoAusenciaPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Comportamiento de producción diaria" Value="mnuPSComportamientoDiaraio" NavigateUrl="~/Operaciones/Poliestireno/Reportes/ComportamientoProduccionDiaria.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Diario de indicadores de producción" Value="mnuPSDiarioIndicadores" NavigateUrl="~/Operaciones/Poliestireno/Reportes/DiarioIndicadoresProduccionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Indicadores anuales" Value="mnuPSIndicadoresAnuales" NavigateUrl="~/Operaciones/Poliestireno/Reportes/IndicadoresAnualesPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Desempeño anual de empacadoras" Value="mnuDesempenoAnualEmpacadorasPS" NavigateUrl="~/Operaciones/Poliestireno/Reportes/DesempeñoAnualEmpacadores.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Reporte de sacos utilizados de Polipropileno" Value="mnuSacosUtilizadosDeJ600" NavigateUrl="~/Operaciones/Poliestireno/Reportes/ReporteDeSacosJ600Utilizados.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Polipropileno" Value="mnuPP" Selectable="true" >
                <asp:MenuItem Text="Programa" Value="mnuProgramaPP" Selectable="true" >
                    <asp:MenuItem Text="Programa de producción anual" Value="mnuProgramaAnualPP" NavigateUrl="~/Operaciones/Polipropileno/Programas de produccion/ProgramaAnualProduccionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción mensual" Value="mnuProgramaMensualPP" NavigateUrl="~/Operaciones/Polipropileno/Programas de produccion/ProgramaMensualProductoMaquinaPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción diario" Value="mnuProgramaDiarioPP" NavigateUrl="~/Operaciones/Polipropileno/Programas de produccion/ProgramaDiarioProduccionPP.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Registros" Value="mnuRegistrosPP" Selectable="true" >
                    <asp:MenuItem Text="Producción" Value="nmuProduccionPP" NavigateUrl="~/Operaciones/Polipropileno/Registros/ProduccionDePP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Producción por empacador" Value="nmuProduccionEmpacadorPP" NavigateUrl="~/Operaciones/Polipropileno/Registros/ProduccionDePPEmpacadores.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Laminación" Value="nmuLaminacionPP" NavigateUrl="~/Operaciones/Polipropileno/Registros/LaminacionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias" Value="nmuAusenciasPP" NavigateUrl="~/Operaciones/Polipropileno/Registros/AusenciasPP.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Consultas" Value="mnuConsultasPP" Selectable="true" >
                    <asp:MenuItem Text="Ausencias - Resumen mensual" Value="mnuResumenMensualAusenciasPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/ResumenAusenciasPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Causas de parada - Resumen mensual" Value="mnuCausasParadaPPResumenMensual" NavigateUrl="~/Operaciones/Polipropileno/Consultas/Causas de parada/ResumenCausaParadaPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción anual por producto" Value="mnuProduccionAnualPorProductoPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/ProduccionAnualPorProductoPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción mensual por producto" Value="mnuProduccionMensualPorProductoPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/ProduccionMensualPorProductoPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen de producción semanal por producto" Value="mnuProduccionSemanalPorProductoPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/ProduccionSemanalPorProductoPP.aspx" ></asp:MenuItem>
                    <%--<asp:MenuItem Text="Indicadores de gestión" Value="mnuIndicadoresGestionPP" NavigateUrl="../../IntranetBlazor/Polipropileno/IndicadoresDeGestionDePP" ></asp:MenuItem>--%>
                    <asp:MenuItem Text="Indicadores de gestión" Value="mnuIndicadoresGestionPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/IndicadoresGestionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Desempeño de empacadores" Value="mnuDesempenoEmpacadoresPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/DesempeñoEmpacadoresPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Diferencia en registros de producción" Value="mnuDiferenciaProduccionEmpacadoresPP" NavigateUrl="~/Operaciones/Polipropileno/Consultas/DiferenciaProduccionEmpacadoresPP.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Reportes" Value="mnuReportesPP" Selectable="true" >
                    <asp:MenuItem Text="Ausencias - resumen anual por tipo" Value="mnuPPRepAusenciasAnualPorTipo" NavigateUrl="~/Operaciones/Polipropileno/Reportes/ResumenAnualTipoAusenciaPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias - resumen anual por trabajador" Value="mnuPPRepAusenciasAnualPorTrabajador" NavigateUrl="~/Operaciones/Polipropileno/Reportes/ResumenAnualTrabajadorPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias - resumen anual por trabajador por tipo" Value="mnuPPRepAusenciasAnualPorTrabajadorPorTipo" NavigateUrl="~/Operaciones/Polipropileno/Reportes/ResumenAnualTrabajadorPorTipoAusenciaPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Diario de indicadores de producción" Value="mnuPPDiarioIndicadores" NavigateUrl="~/Operaciones/Polipropileno/Reportes/DiarioIndicadoresProduccionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Indicadores anuales" Value="mnuPPIndicadoresAnuales" NavigateUrl="~/Operaciones/Polipropileno/Reportes/IndicadoresAnualesPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Desempeño anual de empacadoras" Value="mnuDesempenoAnualEmpacadorasPP" NavigateUrl="~/Operaciones/Polipropileno/Reportes/DesempeñoAnualEmpacadores.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Eficiencia de produccion por bobina" Value="mnuEficienciaDeProduccionPorBobinaPP" NavigateUrl="~/Operaciones/Polipropileno/Reportes/EficienciaDeProduccionPorBobina.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Polipropileno II" Value="mnuPP2" Selectable="true" >
                <asp:MenuItem Text="Programa" Value="mnuProgramaPP2" Selectable="true" >
                    <asp:MenuItem Text="Programa de producción anual" Value="mnuProgramaAnualPP2" NavigateUrl="~/Operaciones/Polipropileno2/Programas de produccion/ProgramaAnualProduccionPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción diario" Value="mnuProgramaDiarioPP2" NavigateUrl="~/Operaciones/Polipropileno2/Programas de produccion/ProgramaDiarioProduccionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Registros" Value="mnuRegistrosPP2" Selectable="true" >
                    <asp:MenuItem Text="Producción" Value="nmuProduccionPP2" NavigateUrl="~/Operaciones/Polipropileno2/Registros/ProduccionDePP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Producción por empacador" Value="nmuProduccionEmpacadorPP2" NavigateUrl="~/Operaciones/Polipropileno2/Registros/ProduccionPP2Empacadores.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Causas de parada" Value="nmuCausasPP2" NavigateUrl="~/Operaciones/Polipropileno2/Registros/CausasParadasPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ausencias" Value="nmuAusenciasPP2" NavigateUrl="~/Operaciones/Polipropileno2/Registros/AusenciasPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Consultas" Value="mnuConsultasPP2" Selectable="true" >
                    <asp:MenuItem Text="Ausencias - Resumen mensual" Value="mnuResumenMensualAusenciasPP2" NavigateUrl="~/Operaciones/Polipropileno2/Consultas/ResumenAusenciasPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Indicadores de gestión" Value="mnuIndicadoresGestionPP2" NavigateUrl="~/Operaciones/Polipropileno2/Consultas/IndicadoresGestionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Reportes" Value="mnuReportesPP2" Selectable="true" >
                    <asp:MenuItem Text="Indicadores anuales" Value="mnuPP2IndicadoresAnuales" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/IndicadoresAnualesPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Cajas afectadas por grupo y subgrupo" Value="mnuPP2CajasAfectadasGrupoSubgrupo" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/CajasAfectadasPorLineaGrupoSubGrupoCausaDeParadaPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Control de pesos de PP2" Value="mnuPP2ControlPesos" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/ControlDePesoPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Programa de producción semanal de PP2" Value="mnuPP2ProgramaProduccionSemanal" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/ProgramaMensualPorSemanaPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen anual de ausencias por tipo" Value="mnuPP2ResumenAusenciasPorTipo" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/ResumenAnualTipoAusenciaPP2.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resumen anual de ausencias por trabajador" Value="mnuPP2ResumenAusenciasPorTrabajador" NavigateUrl="~/Operaciones/Polipropileno2/Reportes/ResumenAnualTrabajadorAusenciaPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Gerencia de operaciones" Value="mnuIndicadoresOperaciones" Selectable="true" >
                <asp:MenuItem Text="Indicadores de operaciones mensual" Value="mnuIndicadoresOperacionesMensual" NavigateUrl="~/Operaciones/IndicadoresOperaciones.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Indicadores de gestión de plantas" Value="mnuTableroIndicadores" NavigateUrl="~/Operaciones/TableroIndicadores.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Balance de almacén" Value="mnuBalanceAlmacen" NavigateUrl="~/Operaciones/DiferenciaProduccionAlmacen.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Existencia de inventario" Value="mnuExistenciaInventario" NavigateUrl="~/Operaciones/ExistenciaInventario.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Camaras" Value="mnuCamaras" Selectable="true" >
                    <asp:MenuItem Text="PS" Value="mnuCamarasPS" NavigateUrl="http://camaras.zupla.com.ve/" ></asp:MenuItem>
                    <asp:MenuItem Text="PP" Value="mnuCamarasPP" NavigateUrl="http://planta.zupla.com.ve/" ></asp:MenuItem>
                    <asp:MenuItem Text="PP2" Value="mnuCamarasPP2" NavigateUrl="http://plantapp2.zupla.com.ve/" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <%--<asp:MenuItem Text="Trazabilidad del Producto" Value="mnuTrazabilidad" NavigateUrl="~/Operaciones/Traza.aspx" ></asp:MenuItem>--%>
            <asp:MenuItem Text="Trazabilidad del Producto" Value="mnuTrazabilidad" NavigateUrl="../../IntranetBlazor/Operaciones/Traza.aspx" ></asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Mercadeo" Value="mnuVentas" Selectable="true" >
            <asp:MenuItem Text="Cuotas" Value="mnuCuotas" Selectable="true" >
                <asp:MenuItem Text="Mantenimiento de cuotas" Value="nmuMttoCuotas" NavigateUrl="../../IntranetBlazor/Ventas/Cuotas" ></asp:MenuItem>
                <asp:MenuItem Text="Cuotas por ruta" Value="mnuCuotasPorRuta" NavigateUrl="../../IntranetBlazor/Ventas/CuotasPorRutas" ></asp:MenuItem>
                <asp:MenuItem Text="Cuotas por ruta por categoría" Value="mnuCuotasPorRuta" NavigateUrl="../../IntranetBlazor/Ventas/CuotasPorCategorias" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen de resultados" Value="mnuResumenDeResultado" NavigateUrl="../../IntranetBlazor/Ventas/ResumenDeResultado" ></asp:MenuItem>
                <asp:MenuItem Text="Cuotas por producto" Value="mnuCuotasPorProducto" NavigateUrl="~/Ventas/CuotaPorProducto.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Kg. por cuotas de producto" Value="mnuCuotasPorProducto" NavigateUrl="~/Ventas/KgPorCuotaDeProducto.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen trimestral de cuotas" Value="mnuResumenTrimestralCuotas" NavigateUrl="~/Ventas/CuotaProductoResumenTrimestral.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen por factura" Value="mnuVenResultadoPorFactura" NavigateUrl="~/Ventas/ResultadoPorFactura.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resultado por rutas" Value="mnuResultadoPorRutas" >
                    <asp:MenuItem Text="Consulta de resultado por ruta" Value="mnuResultadoPorRuta" NavigateUrl="~/Ventas/ResultadoRutas/ResultadoRuta.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Cobranza" Value="mnuCobranza" Selectable="true" >
                <asp:MenuItem Text="Cobranza" Value="mnuCobranzas" NavigateUrl="../../IntranetMVC/Ventas/Cobranza" ></asp:MenuItem>
                <asp:MenuItem Text="Aviso de cobro" Value="mnuAvisoDeCobro" NavigateUrl="~/Ventas/Cobranza/AvisoDeCobranza.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Logística y despacho" Value="mnuLogistica" Selectable="true" >
                <asp:MenuItem Text="Efectividad de operaciones" Value="mnuEfecOperaciones" NavigateUrl="~/Ventas/DespachoIndicadores.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Efectividad por rutas" Value="mnuEfecPorRutas" >
                    <asp:MenuItem Text="Efectividad de operaciones" Value="mnuEfecOperacionesPorRutas" NavigateUrl="~/Ventas/ResultadoDespachos/DespachoIndicadores.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Verificar fecha de garantía de servicio" Value="mnuFechaCGS" ></asp:MenuItem>
                <asp:MenuItem Text="Evaluación de cliente a transportistas" Value="mnuVenEvaluacionDeClienteATransportista" >
                    <asp:MenuItem Text="Evaluación" Value="mnuVenEvaluacionClienteTransportista" NavigateUrl="~/Ventas/EvaluacionClienteTrasnportista/EvaluacionClienteTrasportista.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Aspectos" Value="mnuVenAspectos" NavigateUrl="~/Ventas/EvaluacionClienteTrasnportista/Aspecto.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Transporte" Value="mnuVenTransporte" NavigateUrl="~/Ventas/EvaluacionClienteTrasnportista/Transporte.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Resultado de evaluación" Value="mnuVenTransporte" NavigateUrl="~/Ventas/EvaluacionClienteTrasnportista/ResultadoDeEvaluacionClienteTransportista.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Usuario a rutas" Value="mnuVenUsuarioRuta" NavigateUrl="~/Ventas/UsuarioRuta.aspx" ></asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Compras" Value="mnuCompras" Selectable="true" >
            <asp:MenuItem Text="Proveedores" Value="mnuProveedores" Selectable="true" >
                <asp:MenuItem Text="Proveedores" Value="mnuProveedor" NavigateUrl="~/Compras/Proveedores/Proveedores.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Grupos de proveedor" Value="mnuComGruposProveedor" NavigateUrl="~/Compras/Proveedores/GruposProveedor.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de proveedores" Value="mnuComTiposProveedor" NavigateUrl="~/Compras/Proveedores/TiposProveedor.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Requisitos" Value="mnuRequisitos" NavigateUrl="~/Compras/Proveedores/Requisitos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Comunicaciones" Value="mnuComComunicaciones" NavigateUrl="~/Compras/Proveedores/ComunicacionesProveedor.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Ordenes de compra" Value="mnuOrdenCompras" Selectable="true" >
                <asp:MenuItem Text="Ordenes de compra" Value="mnuOrdenCompra" Selectable="true" >
                    <%--<asp:MenuItem Text="Crear/Modificar" Value="mnuCrearOrdenCompra" NavigateUrl="~/Compras/OrdenesCompra/CrearOrdenDeCompra.aspx" ></asp:MenuItem>--%>
                    <%--<asp:MenuItem Text="Crear" Value="mnuCrearOrdenCompra" NavigateUrl="https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/CrearOrdenDeCompra" ></asp:MenuItem>
                    <asp:MenuItem Text="Modificar" Value="mnuModificarOrdenCompra" NavigateUrl="https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/Modificar" ></asp:MenuItem>
                    <asp:MenuItem Text="Consultar" Value="mnuConsultarOrdenCompra" NavigateUrl="https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/Consultar" ></asp:MenuItem>--%>
                    <asp:MenuItem Text="Crear" Value="mnuCrearOrdenCompra" NavigateUrl="../../IntranetMVC/Compras/OrdenesDeCompra/CrearOrdenDeCompra" ></asp:MenuItem>
                    <asp:MenuItem Text="Modificar" Value="mnuModificarOrdenCompra" NavigateUrl="../../IntranetMVC/Compras/OrdenesDeCompra/Modificar" ></asp:MenuItem>
                    <asp:MenuItem Text="Consultar" Value="mnuConsultarOrdenCompra" NavigateUrl="../../IntranetMVC/Compras/OrdenesDeCompra/Consultar" ></asp:MenuItem>
                    <asp:MenuItem Text="Eliminar" Value="mnuComEliminarOrdenCompra" NavigateUrl="~/Compras/OrdenesCompra/EliminarOrdenDeCompra.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Imprimir" Value="mnuComImprimirOrdenCompra" NavigateUrl="~/Compras/OrdenesCompra/ImprimirOrdenDeCompra.aspx" ></asp:MenuItem>
                    <%--<asp:MenuItem Text="Aprobar" Value="mnuAprobarOrdenCompra" NavigateUrl="https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/Aprobar" ></asp:MenuItem>--%>
                    <asp:MenuItem Text="Aprobar" Value="mnuAprobarOrdenCompra" NavigateUrl="../../IntranetMVC/Compras/OrdenesDeCompra/Aprobar" ></asp:MenuItem>
                    <asp:MenuItem Text="Aprobación técnica" Value="mnuAprobacionTecnicaOrdenCompra" NavigateUrl="~/Compras/OrdenesCompra/AprobacionTecnicaOrdenDeCompra.aspx" ></asp:MenuItem>
                    <%--<asp:MenuItem Text="Cancelar" Value="mnuCancelarOrdenCompra" NavigateUrl="https://intranet.zupla.com.ve:8043/Compras/OrdenesDeCompra/Cerrar" ></asp:MenuItem>--%>
                    <asp:MenuItem Text="Cancelar" Value="mnuCancelarOrdenCompra" NavigateUrl="../../IntranetMVC/Compras/OrdenesDeCompra/Cerrar" ></asp:MenuItem>
                    <asp:MenuItem Text="Cerrar" Value="mnuCerrarOrdenCompra" NavigateUrl="~/Compras/OrdenesCompra/CerrarOrdenDeCompra.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Requisición de compra" Value="mnuRequisicionDeCompra" Selectable="true" >
                    <asp:MenuItem Text="Crear/Modificar" Value="mnuCrearRequisicionDeCompra" NavigateUrl="../../IntranetBlazor/Compras/CrearModificarRequisicionDeCompra" ></asp:MenuItem>
                    <asp:MenuItem Text="Clasificacíon de prioridad" Value="mnuPrioridadRequisicionDeCompra" NavigateUrl="~/Compras/Requisicion/PrioridadRequisicionDeCompra.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Aprobar" Value="mnuAprobarRequisicionDeCompra" NavigateUrl="~/Compras/Requisicion/AprobarRequisicionDeCompra.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Condiciones de pago" Value="mnuCondicionPago" NavigateUrl="~/Compras/OrdenesCompra/CondicionesPago.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Recepción" Value="mnuRecepcion" NavigateUrl="~/Compras/OrdenesCompra/RecibirOrdenCompra.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Evaluaciones" Value="mnuEvaluaciones" Selectable="true" >
                <asp:MenuItem Text="Evaluar Orden de Compra" NavigateUrl="~/Compras/Evaluaciones/EvaluarOrdenCompra.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Evaluar proveedor de servicio" NavigateUrl="~/Compras/Evaluaciones/EvaluarProveedorDeServicio.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Generar resumen de evaluaciones" NavigateUrl="~/Compras/Evaluaciones/GenerarResumenDeEvaluaciones.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Aspectos" Value="mnuComAspecto" NavigateUrl="~/Compras/Evaluaciones/Aspectos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Histórico de evaluaciones" Value="mnuComHistoricoDeEvaluaciones" NavigateUrl="~/Compras/Evaluaciones/HistoricoDeEvaluaciones.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Reportes" Value="mnuComReportes" >
                <asp:MenuItem Text="Orden de compra" Value="mnuComReportesOrdenDeCompra" >
                    <asp:MenuItem Text="Ordenes de compra en proceso" Value="mnuComRequisitosPorProveedor" NavigateUrl="~/Compras/Reportes/OrdenDeCompra/OrdenesDeCompraAbiertas.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Análisis de fechas" Value="mnuComAnalisisDeFechasDeOrdenDeCompra" NavigateUrl="~/Compras/Reportes/OrdenDeCompra/AnalisisDeFechas.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Cierre de ordenes por grupo de proveedor" Value="mnuComCierreDeOrdenesPorGrupoDeProveedor" NavigateUrl="~/Compras/Reportes/OrdenDeCompra/CirreDeOrdenPorGrupoDeProveedor.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Evaluaciones por proveedor" Value="mnuComEvaluacionesPorProveedor" NavigateUrl="~/Compras/Reportes/EvaluacionesPorProveedor.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Evaluaciones por proveedor de Servicio" Value="mnuComEvaluacionesPorProveedorDeServicio" NavigateUrl="~/Compras/Reportes/EvaluacionesDeProveedoresDeServicio.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Histórico de evaluaciones" Value="mnuComHistoricoEvaluaciones" NavigateUrl="~/Compras/Reportes/HistoricoResultadoDeEvaluaciones.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Requisitos por proveedor" Value="mnuComRequisitosPorProveedor" NavigateUrl="~/Compras/Reportes/RequisitosPorProveedor.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Proveedores activos" Value="mnuComProveedoresActivos" NavigateUrl="~/Compras/Reportes/ProveedoresActivos.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Inventario" Value="mnuInventario" Selectable="true" >
            <asp:MenuItem Text="Almacenes" Value="mnuInvAlmacenes" Selectable="true" >
                <asp:MenuItem Text="Almacenes" Value="mnuInvAlmacen" NavigateUrl="~/Inventario/Almacen/Almacen.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de almacenes" Value="mnuInvTipoAlmacen" NavigateUrl="~/Inventario/Almacen/TipoAlmacen.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de movimientos" Value="mnuInvTipoMovimiento" NavigateUrl="~/Inventario/Almacen/TipoMovimiento.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Transferencias" Value="mnuInvTransferencia" >
                    <asp:MenuItem Text="Crear/Modificar" Value="mnuInvCrearTransferencia" NavigateUrl="~/Inventario/Transferencias/CrearTransferencia.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Aprobar" Value="mnuInvAprobarTransferencia" NavigateUrl="~/Inventario/Transferencias/AprobarTransferencia.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Ajustes" Value="mnuInvAjustes" Selectable="true" >
                    <asp:MenuItem Text="Ajuste de entrada" Value="mnuInvAjusteEntrada" NavigateUrl="~/Inventario/Ajustes/CrearAjusteEntrada.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ajuste de salida" Value="mnuInvAjusteSalida" NavigateUrl="~/Inventario/Ajustes/CrearAjusteSalida.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Aprobar ajustes" Value="mnuInvAprobarAjustes" NavigateUrl="~/Inventario/Ajustes/AprobarAjustes.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Insumos/Materiales" Value="mnuInvInsumos" Selectable="true" >
                <asp:MenuItem Text="Artículos" Value="mnuArticulo" NavigateUrl="~/Inventario/Articulos/Articulos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Unidades de medida" Value="mnuUnidadMedida" NavigateUrl="~/Inventario/Articulos/UnidadesMedida.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Importar artículos" Value="mnuImportarArticulos" NavigateUrl="~/Inventario/Articulos/ImportarArticulos.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Materia prima" Value="mnuInvMateriaPrima" Selectable="true" >
                <asp:MenuItem Text="Ajuste" Value="mnuInvMateriaPrimaAjuste" Selectable="true" >
                    <asp:MenuItem Text="Ajuste de entrada" Value="mnuInvMateriaPrimaAjusteEntrada" NavigateUrl="~/Inventario/MateriaPrima/Ajustes/CrearAjusteEntrada.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Ajuste de salida" Value="mnuInvMateriaPrimaAjusteSalida" NavigateUrl="~/Inventario/MateriaPrima/Ajustes/CrearAjusteSalida.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Aprobar ajustes" Value="mnuInvMateriaPrimaAprobarAjustes" NavigateUrl="~/Inventario/MateriaPrima/Ajustes/AprobarAjustes.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Requisición" Value="mnuInvMateriaPrimaRequisicion" Selectable="true" >
                    <asp:MenuItem Text="Requisición PS" Value="mnuInvMateriaPrimaRequisicionPS" NavigateUrl="~/Inventario/MateriaPrima/Requisicion/RequisicionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Requisición PP" Value="mnuInvMateriaPrimaRequisicionPP" NavigateUrl="~/Inventario/MateriaPrima/Requisicion/RequisicionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Requisición PP2" Value="mnuInvMateriaPrimaRequisicionPP2" NavigateUrl="~/Inventario/MateriaPrima/Requisicion/RequisicionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Devolución" Value="mnuInvMateriaPrimaDevolucion" Selectable="true" >
                    <asp:MenuItem Text="Devolución PS" Value="mnuInvMateriaPrimaDevolucionPS" NavigateUrl="~/Inventario/MateriaPrima/Devolucion/DevolucionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Devolución PP" Value="mnuInvMateriaPrimaDevolucionPP" NavigateUrl="~/Inventario/MateriaPrima/Devolucion/DevolucionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Devolución PP2" Value="mnuInvMateriaPrimaDevolucionPP2" NavigateUrl="~/Inventario/MateriaPrima/Devolucion/DevolucionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Reportes" Value="mnuInvMateriaPrimaReportes" Selectable="true" >
                    <asp:MenuItem Text="Existencias por almacén por producto" Value="mnuInvMateriaPrimaReportePorAlmacenPorProducto" NavigateUrl="~/Inventario/MateriaPrima/Reportes/ExistenciaPorAlmacenPorProducto.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Existencias por almacén por producto por lote" Value="mnuInvMateriaPrimaReportePorAlmacenPorProductoPorLote" NavigateUrl="~/Inventario/MateriaPrima/Reportes/ExistenciaPorAlmacenPorProductoPorLote.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Movimientos por artículos" Value="mnuInvMateriaPrimaReporteMovimientoPorArticulos" NavigateUrl="~/Inventario/MateriaPrima/Reportes/MovimientoPorProducto.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Tipo de materia prima" Value="mnuInvTipoMateriaPrima" NavigateUrl="~/Inventario/MateriaPrima/TipoMateriaPrima.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Asociar tipo de materia prima a producción" Value="mnuInvAsociarTiposMateriaPrimaProduccion" NavigateUrl="~/Inventario/MateriaPrima/AsociarMateriaPrima.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Asociar tipo de materia prima a inventario" Value="mnuInvAsociarTiposMateriaPrimaInventario" NavigateUrl="~/Inventario/MateriaPrima/AsociarTipoMateriaPrimaArticulo.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Traslado entre almacenes" Value="mnuInvMateriaPrimaTraslados" NavigateUrl="~/Inventario/MateriaPrima/TransferenciaEntreAlmacenes.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Existencia" Value="mnuInvMateriaPrimaExistencia" NavigateUrl="~/Inventario/MateriaPrima/Existencia.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Bobinas" Value="mnuBobinas" Selectable="true" >
                <asp:MenuItem Text="Reportes" Selectable="true" >
                    <asp:MenuItem Text="Movimientos por bobina" Value="mnuInvMovimientosPorBobinas" NavigateUrl="~/Inventario/Bobinas/Reportes/MovimientoPorProducto.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Existencia" Value="mnuInvExistenciaBobinas" NavigateUrl="~/Inventario/Bobinas/Existencia.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Bolsas y cartones" Value="mnuBolsasCartones" Selectable="true" >
                <asp:MenuItem Text="Asociar productos a bolsas y cartones" Value="mnuInvProductoCartonBolsa" NavigateUrl="~/Inventario/BolsasCartones/AsociarProductoBolsaCarton.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Requisición" Value="mnuInvRequisicionBolsasCartones" Selectable="true" >
                    <asp:MenuItem Text="PS" Value="mnuInvRequisicionBolsasCartonesPS" NavigateUrl="~/Inventario/BolsasCartones/Requisicion/RequisicionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="PP" Value="mnuInvRequisicionBolsasCartonesPP" NavigateUrl="~/Inventario/BolsasCartones/Requisicion/RequisicionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="PP2" Value="mnuInvRequisicionBolsasCartonesPP2" NavigateUrl="~/Inventario/BolsasCartones/Requisicion/RequisicionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Devolución" Value="mnuInvDevolucionBolsasCartones" Selectable="true" >
                    <asp:MenuItem Text="PS" Value="mnuInvDevolucionBolsasCartonesPS" NavigateUrl="~/Inventario/BolsasCartones/Devolucion/DevolucionPS.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="PP" Value="mnuInvDevolucionBolsasCartonesPP" NavigateUrl="~/Inventario/BolsasCartones/Devolucion/DevolucionPP.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="PP2" Value="mnuInvDevolucionBolsasCartonesPP2" NavigateUrl="~/Inventario/BolsasCartones/Devolucion/DevolucionPP2.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="PP2" Value="mnuInvInventarioCartonesBolsas" Selectable="true" >
                    <asp:MenuItem Text="Entrada" Value="mnuInvExistenciaCatonesBolsasEntrada" NavigateUrl="~/Inventario/BolsasCartones/PP2/Entrada.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Salida" Value="mnuInvExistenciaCatonesBolsasSalida" NavigateUrl="~/Inventario/BolsasCartones/PP2/Salida.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Existencia por ubicación" Value="mnuInvExistenciaCatonesBolsasPorUbicacion" NavigateUrl="~/Inventario/BolsasCartones/ExistenciaPorUbicacion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Existencia" Value="mnuInvExistenciaCartonesBolsas" NavigateUrl="~/Inventario/BolsasCartones/Existencia.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Traslado" Value="mnuInvTrasladoCartonesBolsa" NavigateUrl="~/Inventario/BolsasCartones/Traslado.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Producto terminado" Value="mnuProductoTerminado" Selectable="true" >
                <asp:MenuItem Text="Inventario físico" Value="mnuProductoTerminadoInventarioFisico" Selectable="true" >
                    <asp:MenuItem Text="Iniciar proceso" Value="mnuProductoTerminadoInventarioFisicoIniciar" NavigateUrl="~/Inventario/ProductosTerminados/InventarioFisico/IniciarTomaDeInventarioFisico.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Reporte teórico" Value="mnuProductoTerminadoInventarioFisicoTeorico" NavigateUrl="~/Inventario/ProductosTerminados/InventarioFisico/TeoricoPorProducto.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Listado para conteo" Value="mnuProductoTerminadoInventarioFisicoListado" NavigateUrl="~/Inventario/ProductosTerminados/InventarioFisico/ListadosParaCoteo.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Registro de conteo" Value="mnuProductoTerminadoInventarioFisicoRegistro" NavigateUrl="~/Inventario/ProductosTerminados/InventarioFisico/RegistroDeConteo.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Analisis de diferencias" Value="mnuProductoTerminadoInventarioFisicoDiferencias" NavigateUrl="~/Inventario/ProductosTerminados/InventarioFisico/AnalisisDeDiferencias.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Estructura" Value="mnuProductoTerminadoEstructura" Selectable="true" >
                    <asp:MenuItem Text="Pasillo" Value="mnuProductoTerminadoPasillo" NavigateUrl="~/Inventario/ProductosTerminados/Estructura/Pasillo.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Nivel" Value="mnuProductoTerminadoNivel" NavigateUrl="~/Inventario/ProductosTerminados/Estructura/Nivel.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Posición" Value="mnuProductoTerminadoPosicion" NavigateUrl="~/Inventario/ProductosTerminados/Estructura/Posicion.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Presentación" Value="mnuProductoTerminadoPresentacion" NavigateUrl="~/Inventario/ProductosTerminados/Estructura/Presentacion.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Estibado" Value="mnuProductoTerminadoEstibado" NavigateUrl="~/Inventario/ProductosTerminados/Estructura/Estibado.aspx" ></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Entrada por producción" Value="mnuProductoTerminadoEntradaPorProduccion" NavigateUrl="~/Inventario/ProductosTerminados/EntradaPorProduccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Despacho" Value="mnuProductoTerminadoDespacho" NavigateUrl="~/Inventario/ProductosTerminados/Despacho.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Traslado" Value="mnuProductoTerminadoTraslado" NavigateUrl="~/Inventario/ProductosTerminados/Traslado.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Existencia" Value="mnuProductoTerminadoExistencia" NavigateUrl="~/Inventario/ProductosTerminados/ExistenciaDeProductoTerminado.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Reportes" Value="mnuInvReportes" Selectable="true" >
                <asp:MenuItem Text="Existencias por almacén por producto" Value="mnuInvExistenciaPorAlmacenPorProducto" NavigateUrl="~/Inventario/Reportes/ExistenciaPorAlmacenPorProducto.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Movimientos por artículos" Value="mnuInvMovimientoPorArticulos" NavigateUrl="~/Inventario/Reportes/MovimientoPorProducto.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Administración" Value="mnuAdmon" Selectable="true" ></asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="RRHH" Value="mnuRRHH" Selectable="true" >
            <asp:MenuItem Text="Trabajadores" Value="mnuTrabajadores" Selectable="true" >
                <asp:MenuItem Text="Carga de trabajadores" Value="mnuCargaTrabajadores" NavigateUrl="~/RRHH/CargaTrabajadores.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Mantenimiento de trabajadores" Value="mnuMttoTrabajadores" NavigateUrl="~/RRHH/MttoTrabajadores.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Asignar horario" Value="mnuRRHHAsignarHorario" NavigateUrl="~/RRHH/AsignarTurnoPorTrabajador.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Estructura" Value="mnuEstructura" Selectable="true" >
                <asp:MenuItem Text="Cargo" Value="mnuRRHHCargo" NavigateUrl="~/RRHH/Estructura/Cargo.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Departamento" Value="mnuRRHHDepartamento" NavigateUrl="~/RRHH/Estructura/Departamento.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Chequeos" Value="mnuChequeos" Selectable="true" >
                <asp:MenuItem Text="Cargar chequeos" Value="mnuCargaChequeos" NavigateUrl="~/RRHH/Chequeos.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Ausencias" Value="mnuRRHHAusencias" Selectable="true" >
                <asp:MenuItem Text="Registro de ausencias" Value="mnuRRHHAusencia" NavigateUrl="~/RRHH/Ausencias/Ausencias.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Evaluaciones" Value="mnuRRHHEvaluaciones" Selectable="true" >
                <asp:MenuItem Text="Evaluación" Value="mnuRRHHEvaluacion" NavigateUrl="~/RRHH/Evaluacion/Evaluacion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Configuración" Value="mnuRRHHEvaluacionesConfiguracion" >
                    <asp:MenuItem Text="Niveles" Value="mnuRRHHNivel" NavigateUrl="~/RRHH/Evaluacion/Nivel.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Factores" Value="mnuRRHHFactor" NavigateUrl="~/RRHH/Evaluacion/Factor.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Periodos" Value="mnuRRHHPeriodo" NavigateUrl="~/RRHH/Evaluacion/Periodo.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Rangos" Value="mnuRRHHRango" NavigateUrl="~/RRHH/Evaluacion/RangosDeEvaluacion.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Matriz ideal" Value="mnuRRHHMatrizIdeal" NavigateUrl="~/RRHH/Evaluacion/MatrizIdeal.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Formaciones" Value="mnuRRHHFormaciones" Selectable="true" >
                <asp:MenuItem Text="Formación" Value="mnuRRHHFormacion" NavigateUrl="~/RRHH/Formacion/Formacion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Evaluación de formaciones" Value="mnuRRHHFormacionEvaluacion" NavigateUrl="~/RRHH/Formacion/FormacionEvaluacion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Registrar asistencia a formación" Value="mnuRRHHAusenciaFormacion" NavigateUrl="~/RRHH/Formacion/RegistroDeAsistencia.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Configuración" Value="mnuRRHHFormacionConfiguracion" >
                    <asp:MenuItem Text="Criterios" Value="mnuRRHHFormacionCriterio" NavigateUrl="~/RRHH/Formacion/Configuracion/Criterios.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Escala" Value="mnuRRHHFormacionEscala" NavigateUrl="~/RRHH/Formacion/Configuracion/Escala.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Estados" Value="mnuRRHHFormacionEstados" NavigateUrl="~/RRHH/Formacion/Configuracion/Estados.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Empresas" Value="mnuRRHHFormacionEmpresas" NavigateUrl="~/RRHH/Formacion/Configuracion/Empresas.aspx" ></asp:MenuItem>
                    <asp:MenuItem Text="Tutores" Value="mnuRRHHFormacionTutores" NavigateUrl="~/RRHH/Formacion/Configuracion/Tutores.aspx" ></asp:MenuItem>
                </asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Reportes" Value="mnuRRHHReporte" Selectable="true" >
                <asp:MenuItem Text="Resultado de evaluaciones" Value="mnuRRHHReporteDeEvaluaciones" NavigateUrl="~/RRHH/Reportes/ResultadoDeEvaluaciones.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Evaluacion vs Matriz Ideal" Value="mnuRRHHReporteDeEvaluacionVsMatrizIdeal" NavigateUrl="~/RRHH/Reportes/EvaluacionVsMatrizIdeal.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resultado de formaciones" Value="mnuRRHHReporteDeFormaciones" NavigateUrl="~/RRHH/Reportes/ResultadosDeFormaciones.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Sugerencias de formación" Value="mnuRRHHSugerenciasDeFormacion" NavigateUrl="~/RRHH/Reportes/SugerenciasDeFormacion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen anual de ausencias" Value="mnuRRHHReporteAusencias" NavigateUrl="~/RRHH/Reportes/ResumenAnualTrabajadorPorTipoAusencia.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen mensual de ausencias" Value="mnuRRHHReporteMensualAusencias" NavigateUrl="~/RRHH/Reportes/ResumenAusencias.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Horas nocturnas" Value="mnuRRHHReporteHorasNocturnas" NavigateUrl="~/RRHH/HorasNocturnas.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="SGC" Value="mnuSGC" NavigateUrl="~/SGC/SGC.aspx" >
            <asp:MenuItem Text="Procesos" Value="mnuSGCProcesos" NavigateUrl="~/SGC/Procesos/MapaDeProcesosNivel1.aspx" ></asp:MenuItem>
            <asp:MenuItem Text="Indicadores" Value="mnuSGCIndicadores" >
                <asp:MenuItem Text="Definir/Modificar indicador" Value="mnuSGCDefinirIndicador" NavigateUrl="~/SGC/Indicadores/DefinicionDeIndicador.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Registrar medición" Value="mnuSGCRegistrarMedicion" NavigateUrl="~/SGC/Indicadores/Medicion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Indice global" Value="mnuSGCIndiceGlobal" NavigateUrl="~/SGC/Indicadores/IndiceGlobal.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Análisis de indicador" Value="mnuSGCAnalisisDeIndicador" NavigateUrl="~/SGC/Indicadores/AnlisisDeIndicador.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Acciones" Value="mnuSGCAcciones" Selectable="true" >
                <asp:MenuItem Text="Crear acción" Value="mnuSGCCrearAccion" NavigateUrl="~/SGC/Acciones/CrearAccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Editar/Consultar acción" Value="mnuSGCModificarAccion" NavigateUrl="~/SGC/Acciones/ModificarAccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Avance de acción" Value="mnuSGCAvanceAccion" NavigateUrl="~/SGC/Acciones/AvanceAccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Seguimiento de acciones" Value="mnuSgcSeguimientoAcciones" NavigateUrl="~/SGC/Acciones/AccionesParaComite.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Atributos de Calidad" Value="mnuSGCAtributosDeCalidad" Selectable="true" >
                <asp:MenuItem Text="Registrar muestras" Value="mnuSGCRegistrarAtributosDeCalidad" NavigateUrl="~/SGC/AtributosDeCalidad/RegistrarMuestras.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Análisis de atributos" Value="mnuSGCAnalisisDeAtributos" NavigateUrl="~/SGC/AtributosDeCalidad/AnalisisDeAtributos.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Reporte de atributos por mes" Value="mnuSGCReporteDeAtributosPorMes" NavigateUrl="~/SGC/AtributosDeCalidad/ReporteDeRegistro.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Elementos del sistema" Value="mnuSgcDefinicion" >
                <asp:MenuItem Text="Objetivos estratégicos" value="mnuSGCObjetivosEstrategicos" NavigateUrl="~/SGC/Definicion/ObjetivoEstrategico.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Objetivos de la calidad" Value="mnuSGCObjetivosDeCalidad" NavigateUrl="~/SGC/Definicion/ObjetivoDeCalidad.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de acciones" Value="mnuSgcTipoAccion" NavigateUrl="~/SGC/Definicion/TipoAccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Estados de acciones" Value="mnuSgcEstadoAccion" NavigateUrl="~/SGC/Definicion/EstadoAccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Vías de detección" Value="mnuSgcViasDeteccion" NavigateUrl="~/SGC/Definicion/ViaDeDeteccion.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Procesos" Value="mnuSgcProceso" NavigateUrl="~/SGC/Definicion/Proceso.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Área de impacto"  Value="mnuSgcAreaDeImpacto" NavigateUrl="~/SGC/Definicion/AreaDeImpacto.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Tipos de Producto No Conforme" Value="mnuSgcTipoProductoNoConforme" NavigateUrl="~/SGC/Definicion/TipoProductoNoConforme.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Asociar usuario a procesos"  Value="mnuSgcUsuarioProceso" NavigateUrl="~/SGC/Definicion/UsuarioProceso.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="SHA" Value="mnuSHA" Selectable="true" >
            <asp:MenuItem Text="Acciones SHA" Value="mnuSHAAccionesSHA" Selectable="true" >
                <asp:MenuItem Text="Crear acción SHA" Value="mnuSHACrearAccionSHA" NavigateUrl="~/SHA/AccionesSHA/CrearAccionSHA.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Editar/Consultar acción" Value="mnuSHAModificarAccion" NavigateUrl="~/SHA/AccionesSHA/ModificarAccionSHA.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Avance de acción SHA" Value="mnuSHAAvanceAccion" NavigateUrl="~/SHA/AccionesSHA/AvanceAccionSHA.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Definiciones" Value="mnuSHADefiniciones" Selectable="true" >
                <asp:MenuItem Text="Área de impacto" Value="mnuSHAAreaDeImpacto" NavigateUrl="~/SHA/Definicion/AreaDeImpacto.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Reportes" Value="mnuSHAReportes" Selectable="true" >
                <asp:MenuItem Text="Planificadas/Cerradas por mes" Value="mnuSHAPlanificadasCerradasPorMes" NavigateUrl="~/SHA/Reportes/PlanificadasCerradasPorMes.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Mantenimiento" Value="mnuMtto" Selectable="true" >
            <asp:MenuItem Text="Ausencias" Value="mnuManAusencias" Selectable="true" >
                <asp:MenuItem Text="Registrar ausencias" Value="mnuManRegistrarAusencias" NavigateUrl="~/Mantenimiento/Ausencias/AusenciasMtto.aspx" ></asp:MenuItem>
                <asp:MenuItem Text="Resumen de ausencias por mes" Value="mnuManResumenAusencias" NavigateUrl="~/Mantenimiento/Ausencias/ResumenAusenciasMtto.aspx" ></asp:MenuItem>
            </asp:MenuItem>
            <asp:MenuItem Text="Reportes" Value="mnuManReportes" Selected="true" >
                <asp:MenuItem Text="Paradas por mes" Value="mnuManParadasPorMes" NavigateUrl="~/Mantenimiento/Reportes/ParadasPorMes.aspx" ></asp:MenuItem>
            </asp:MenuItem>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Sistemas" Value="mnuSistemas" Selectable="true" >
            <asp:MenuItem Text="Formularios" Value="mnuSistemasFor" Selectable="true" >
                <%--<asp:MenuItem Text="Solicitud de desarrollo de software" Value="mnuSistemasForSolicitudDeDesarrolloDeSoftware" NavigateUrl="https://intranet.zupla.com.ve:8043/Sistemas/Formularios/SolicitudDeDesarrollo" ></asp:MenuItem>--%>
                <asp:MenuItem Text="Solicitud de desarrollo de software" Value="mnuSistemasForSolicitudDeDesarrolloDeSoftware" NavigateUrl="../../IntranetMVC/Sistemas/Formularios/SolicitudDeDesarrollo" ></asp:MenuItem>
            </asp:MenuItem>
            <%--<asp:MenuItem Text="Revisión de solicitudes" Value="mnuSistemasRevisionDeSolicitudesDeDesarrolloDeSoftware" NavigateUrl="~/Sistemas/RevisionDeSolicitudesDeDesarrollo.aspx" ></asp:MenuItem>--%>
        </asp:MenuItem>
        <%--<asp:MenuItem Text="&nbsp;&nbsp;" Enabled="false" ></asp:MenuItem>--%>
        <asp:MenuItem Text="&nbsp;" Enabled="false" ></asp:MenuItem>
        <asp:MenuItem Text="Configuracion" Value="mnuConfiguracion" Selectable="true" >
            <asp:MenuItem Text="Configuración" Value="mnuConfiguracion" NavigateUrl="~/Configuracion/Configuracion.aspx" ></asp:MenuItem>
            <asp:MenuItem Text="Permisos" Value="mnuPermisos" NavigateUrl="~/Configuracion/Permisos.aspx" ></asp:MenuItem>
        </asp:MenuItem>
    </Items>
</asp:Menu>