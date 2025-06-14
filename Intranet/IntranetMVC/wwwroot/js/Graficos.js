function CargarGrafica() {
    google.charts.load('current', { 'packages': ['corechart'] });
    google.charts.setOnLoadCallback(drawChart);
}

function drawChart() {
    //var data = google.visualization.arrayToDataTable([
    //    ['Month', 'Bolivia', 'Ecuador', 'Madagascar', 'Papua New Guinea', 'Rwanda', 'Average'],
    //    ['2004/05', 165, 938, 522, 998, 450, 614.6],
    //    ['2005/06', 135, 1120, 599, 1268, 288, 682],
    //    ['2006/07', 157, 1167, 587, 807, 397, 623],
    //    ['2007/08', 139, 1110, 615, 968, 215, 609.4],
    //    ['2008/09', 136, 691, 629, 1026, 366, 569.6]
    //]);

    var data = google.visualization.arrayToDataTable([
        ['Month', 'Planificado', 'Producido', '% Eficacia'],
        ['2004/05', 165, 938, 614.6],
        ['2005/06', 135, 1120, 682],
        ['2006/07', 157, 1167, 623],
        ['2007/08', 139, 1110, 609.4],
        ['2008/09', 136, 691, 569.6]
    ]);

    var options = {
        title: 'Monthly Coffee Production by Country',
        seriesType: 'bars',
        series: {
            0: { axis: 'produccion', type: 'bars' },
            1: { axis: 'produccion', type: 'bars' },
            2: { axis: 'eficacia', type: 'line' }
        },
        axes: {
            // Adds labels to each axis; they don't have to match the axis names.
            y: {
                produccion: { label: 'Temps (Celsius)' },
                eficacia: { label: 'Daylight' }
            }
        }
    };

    var chart = new google.visualization.ComboChart(document.getElementById('graProduccionPP2-2'));
    chart.draw(data, options);

    //var data1 = google.visualization.arrayToDataTable([
    //    ['Year', 'Sales', 'Expenses', 'Profit'],
    //    ['2014', 1000, 400, 200],
    //    ['2015', 1170, 460, 250],
    //    ['2016', 660, 1120, 300],
    //    ['2017', 1030, 540, 350]
    //]);

    //var options1 = {
    //    chart: {
    //        title: 'Company Performance',
    //        subtitle: 'Sales, Expenses, and Profit: 2014-2017',
    //    },
    //    bars: 'horizontal' // Required for Material Bar Charts.
    //};

    //var chart1 = new google.charts.Bar(document.getElementById('graProduccionPP2'));

    //chart1.draw(data1, google.charts.Bar.convertOptions(options1));


    ////// chart2
    //var data2 = google.visualization.arrayToDataTable([
    //    ['Año', 'Planificado', 'Producido', '% Eficacia' ],
    //    ['07-feb', 1000, 400, 100 ],
    //    ['10-feb', 1170, 460, 79 ],
    //    ['11-feb', 660, 1120, 28 ],
    //    ['12-feb', 1030, 540, 14 ]
    //]);

    //var options2 = {
    //    chart: {
    //        title: 'Línea-02',
    //        //subtitle: 'Sales, Expenses, and Profit: 2014-2017',
    //    },
    //    //bars: 'horizontal' // Required for Material Bar Charts.
    //    bars: 'vertical',
    //    seriesType: 'bar',
    //    series: { 2: { type: 'line' } }
    //};

    //var chart2 = new google.charts.Bar(document.getElementById('graProduccionPP2-2'));

    //chart2.draw(data2, google.charts.Bar.convertOptions(options2));
}

