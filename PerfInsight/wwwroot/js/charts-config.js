/* ============================================================
   PerfInsight — Theme-Aware Chart Configuration
   Reads CSS variables and configures ApexCharts dynamically
   Re-renders charts automatically on theme toggle
   ============================================================ */
(function () {
    'use strict';

    /* Read a CSS variable value from :root */
    function getCSSVar(name) {
        return getComputedStyle(document.documentElement)
            .getPropertyValue(name)
            .trim();
    }

    /* Build the chart palette from the current theme */
    function getThemeColors() {
        return {
            primary: getCSSVar('--primary'),
            primaryHover: getCSSVar('--primary-hover'),
            success: getCSSVar('--success'),
            warning: getCSSVar('--warning'),
            danger: getCSSVar('--danger'),
            info: getCSSVar('--info'),
            textSecondary: getCSSVar('--text-secondary'),
            textMuted: getCSSVar('--text-muted'),
            textPrimary: getCSSVar('--text-primary'),
            gridColor: getCSSVar('--chart-grid'),
            tooltipBg: getCSSVar('--bg-elevated'),
            tooltipBorder: getCSSVar('--border-color'),
            surface: getCSSVar('--bg-surface'),
            seriesColors: [
                getCSSVar('--primary'),
                getCSSVar('--info'),
                getCSSVar('--success'),
                getCSSVar('--warning'),
                getCSSVar('--danger')
            ]
        };
    }

    /* Shared base options for all charts */
    function getBaseOptions(colors) {
        var isDark = document.documentElement.getAttribute('data-theme') === 'dark';
        return {
            chart: {
                fontFamily: "'Cairo', 'Inter', sans-serif",
                foreColor: colors.textSecondary,
                toolbar: { show: false },
                animations: {
                    enabled: true,
                    easing: 'easeinout',
                    speed: 600
                },
                background: 'transparent'
            },
            colors: colors.seriesColors,
            grid: {
                borderColor: colors.gridColor,
                strokeDashArray: 4,
                xaxis: { lines: { show: false } },
                yaxis: { lines: { show: true } },
                padding: { top: 0, right: 0, bottom: 0, left: 10 }
            },
            xaxis: {
                labels: {
                    style: {
                        colors: colors.textSecondary,
                        fontSize: '12px',
                        fontFamily: "'Cairo', 'Inter', sans-serif"
                    }
                },
                axisBorder: { show: false },
                axisTicks: { show: false }
            },
            yaxis: {
                labels: {
                    style: {
                        colors: colors.textSecondary,
                        fontSize: '12px',
                        fontFamily: "'Cairo', 'Inter', sans-serif"
                    }
                }
            },
            tooltip: {
                theme: false,
                custom: undefined,
                style: {
                    fontSize: '13px',
                    fontFamily: "'Cairo', 'Inter', sans-serif"
                },
                marker: { show: true },
                onDatasetHover: { highlightDataSeries: true }
            },
            legend: {
                labels: { colors: colors.textSecondary },
                markers: { radius: 12 },
                itemMargin: { horizontal: 12, vertical: 4 }
            },
            dataLabels: { enabled: false },
            stroke: {
                curve: 'smooth',
                width: 2.5
            },
            plotOptions: {
                bar: {
                    borderRadius: 6,
                    columnWidth: '55%',
                    borderRadiusApplication: 'end'
                },
                radar: {
                    polygons: {
                        strokeColors: colors.gridColor,
                        fill: {
                            colors: isDark
                                ? ['rgba(255,255,255,0.02)', 'transparent']
                                : ['rgba(0,0,0,0.02)', 'transparent']
                        }
                    }
                }
            },
            fill: {
                type: 'gradient',
                gradient: {
                    shadeIntensity: 1,
                    opacityFrom: 0.35,
                    opacityTo: 0.05,
                    stops: [0, 90, 100]
                }
            }
        };
    }

    /* Inject tooltip CSS once */
    function injectTooltipStyles() {
        if (document.getElementById('apex-tooltip-theme')) return;
        var style = document.createElement('style');
        style.id = 'apex-tooltip-theme';
        style.textContent =
            '.apexcharts-tooltip {' +
            '  background: ' + getCSSVar('--chart-tooltip-bg') + ' !important;' +
            '  color: ' + getCSSVar('--chart-tooltip-text') + ' !important;' +
            '  border: 1px solid ' + getCSSVar('--border-color') + ' !important;' +
            '  border-radius: 8px !important;' +
            '  box-shadow: 0 4px 12px ' + getCSSVar('--shadow-color') + ' !important;' +
            '  font-family: "Cairo", "Inter", sans-serif !important;' +
            '}' +
            '.apexcharts-tooltip-title {' +
            '  background: ' + getCSSVar('--bg-elevated') + ' !important;' +
            '  border-bottom: 1px solid ' + getCSSVar('--border-color') + ' !important;' +
            '  font-family: "Cairo", "Inter", sans-serif !important;' +
            '}';
        document.head.appendChild(style);
    }

    /* Registry of live chart instances for theme updates */
    var chartRegistry = [];

    function registerChart(chart) {
        chartRegistry.push(chart);
        return chart;
    }

    /* Re-render all registered charts when theme changes */
    function refreshChartsOnThemeChange() {
        var colors = getThemeColors();
        var base = getBaseOptions(colors);
        chartRegistry.forEach(function (chart) {
            try {
                chart.updateOptions({
                    chart: base.chart,
                    colors: base.colors,
                    grid: base.grid,
                    xaxis: base.xaxis,
                    yaxis: base.yaxis,
                    legend: base.legend,
                    plotOptions: base.plotOptions
                }, false, true, true);
            } catch (e) { /* chart may have been destroyed */ }
        });
        /* Re-inject tooltip styles with new colors */
        var old = document.getElementById('apex-tooltip-theme');
        if (old) old.remove();
        injectTooltipStyles();
    }

    /* Initialize theme listener */
    function init() {
        injectTooltipStyles();
        document.addEventListener('themechange', refreshChartsOnThemeChange);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    /* Public API */
    window.PerfInsight = window.PerfInsight || {};
    window.PerfInsight.charts = {
        colors: getThemeColors,
        base: getBaseOptions,
        register: registerChart,
        refresh: refreshChartsOnThemeChange
    };
})();
