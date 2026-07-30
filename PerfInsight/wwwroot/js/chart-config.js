(function () {
    function getThemeColors() {
        var isLight = document.body.classList.contains('light-mode');
        return {
            gridColor: isLight ? 'rgba(0,0,0,0.06)' : 'rgba(255,255,255,0.06)',
            tickColor: isLight ? '#555577' : '#9999b8',
            textColor: isLight ? '#1a1a2e' : '#e8e8f0',
            mutedColor: isLight ? '#8888aa' : '#666688',
            bgColor: isLight ? '#ffffff' : '#161631',
            primary: '#00d4aa',
            primaryDim: '#00b894',
            secondary: '#6c5ce7',
            accent: '#fd79a8',
            accentWarm: '#e17055',
            palette: ['#00d4aa', '#6c5ce7', '#fd79a8', '#e17055', '#00cec9', '#a29bfe', '#fab1a0', '#74b9ff', '#55efc4', '#ffeaa7']
        };
    }

    function applyDefaults() {
        if (typeof Chart === 'undefined') return;

        var colors = getThemeColors();

        Chart.defaults.font.family = "'Cairo', sans-serif";
        Chart.defaults.font.size = 12;
        Chart.defaults.color = colors.tickColor;
        Chart.defaults.responsive = true;
        Chart.defaults.maintainAspectRatio = false;
        Chart.defaults.plugins.legend.display = true;
        Chart.defaults.plugins.legend.position = 'bottom';
        Chart.defaults.plugins.legend.labels.usePointStyle = true;
        Chart.defaults.plugins.legend.labels.pointStyle = 'circle';
        Chart.defaults.plugins.legend.labels.padding = 20;
        Chart.defaults.plugins.legend.labels.color = colors.tickColor;
        Chart.defaults.plugins.legend.labels.font = {
            family: "'Cairo', sans-serif",
            size: 12,
            weight: '600'
        };
        Chart.defaults.plugins.tooltip.backgroundColor = colors.bgColor;
        Chart.defaults.plugins.tooltip.titleColor = colors.textColor;
        Chart.defaults.plugins.tooltip.bodyColor = colors.tickColor;
        Chart.defaults.plugins.tooltip.borderColor = colors.gridColor;
        Chart.defaults.plugins.tooltip.borderWidth = 1;
        Chart.defaults.plugins.tooltip.cornerRadius = 10;
        Chart.defaults.plugins.tooltip.padding = 12;
        Chart.defaults.plugins.tooltip.titleFont = {
            family: "'Cairo', sans-serif",
            size: 13,
            weight: '700'
        };
        Chart.defaults.plugins.tooltip.bodyFont = {
            family: "'Cairo', sans-serif",
            size: 12
        };
        Chart.defaults.plugins.tooltip.displayColors = true;
        Chart.defaults.plugins.tooltip.boxPadding = 4;

        Chart.defaults.elements.line.tension = 0.4;
        Chart.defaults.elements.line.borderWidth = 2.5;
        Chart.defaults.elements.point.radius = 4;
        Chart.defaults.elements.point.hoverRadius = 7;
        Chart.defaults.elements.point.borderWidth = 2;
        Chart.defaults.elements.point.backgroundColor = colors.bgColor;
        Chart.defaults.elements.arc.borderWidth = 0;
        Chart.defaults.elements.bar.borderRadius = 6;

        if (Chart.defaults.scales && Chart.defaults.scales.x) {
            Chart.defaults.scales.x.grid = {
                color: colors.gridColor,
                drawBorder: false
            };
            Chart.defaults.scales.x.ticks = {
                color: colors.tickColor,
                font: {
                    family: "'Cairo', sans-serif",
                    size: 11
                }
            };
            Chart.defaults.scales.x.border = {
                display: false
            };
        }

        if (Chart.defaults.scales && Chart.defaults.scales.y) {
            Chart.defaults.scales.y.grid = {
                color: colors.gridColor,
                drawBorder: false
            };
            Chart.defaults.scales.y.ticks = {
                color: colors.tickColor,
                font: {
                    family: "'Cairo', sans-serif",
                    size: 11
                }
            };
            Chart.defaults.scales.y.border = {
                display: false
            };
        }
    }

    function getChartColors() {
        return getThemeColors();
    }

    function createGradient(ctx, startColor, endColor, vertical) {
        var gradient = vertical !== false
            ? ctx.createLinearGradient(0, 0, 0, ctx.canvas.height)
            : ctx.createLinearGradient(0, 0, ctx.canvas.width, 0);
        gradient.addColorStop(0, startColor);
        gradient.addColorStop(1, endColor);
        return gradient;
    }

    function getPrimaryGradient(ctx) {
        return createGradient(ctx, 'rgba(0,212,170,0.4)', 'rgba(0,212,170,0.02)');
    }

    function getSecondaryGradient(ctx) {
        return createGradient(ctx, 'rgba(108,92,231,0.4)', 'rgba(108,92,231,0.02)');
    }

    function getAccentGradient(ctx) {
        return createGradient(ctx, 'rgba(253,121,168,0.4)', 'rgba(253,121,168,0.02)');
    }

    function refreshChartDefaults() {
        applyDefaults();
    }

    applyDefaults();

    window.PerfInsight = window.PerfInsight || {};
    window.PerfInsight.chartColors = getChartColors;
    window.PerfInsight.createGradient = createGradient;
    window.PerfInsight.getPrimaryGradient = getPrimaryGradient;
    window.PerfInsight.getSecondaryGradient = getSecondaryGradient;
    window.PerfInsight.getAccentGradient = getAccentGradient;
    window.PerfInsight.refreshChartDefaults = refreshChartDefaults;
})();
