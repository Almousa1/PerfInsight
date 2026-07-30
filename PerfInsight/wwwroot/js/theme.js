/* ============================================================
   PerfInsight — Theme Manager
   Toggles data-theme="dark" attribute on <html>
   Persists choice to localStorage
   Dispatches 'themechange' event for charts to re-render
   ============================================================ */
(function () {
    'use strict';

    var STORAGE_KEY = 'perfinsight_theme';
    var DARK = 'dark';
    var LIGHT = 'light';

    /* Read stored preference */
    function getStoredTheme() {
        try {
            return localStorage.getItem(STORAGE_KEY);
        } catch (e) {
            return null;
        }
    }

    /* Persist preference */
    function setStoredTheme(theme) {
        try {
            localStorage.setItem(STORAGE_KEY, theme);
        } catch (e) { /* private mode */ }
    }

    /* Detect system preference */
    function getSystemTheme() {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            return DARK;
        }
        return LIGHT;
    }

    /* Apply theme to <html> */
    function applyTheme(theme) {
        var root = document.documentElement;

        if (theme === DARK) {
            root.setAttribute('data-theme', 'dark');
        } else {
            root.removeAttribute('data-theme');
        }

        updateToggleUI(theme);

        /* Notify charts and other listeners */
        var event;
        try {
            event = new CustomEvent('themechange', { detail: { theme: theme } });
        } catch (e) {
            event = document.createEvent('CustomEvent');
            event.initCustomEvent('themechange', true, true, { theme: theme });
        }
        document.dispatchEvent(event);
    }

    /* Update toggle button icon + label */
    function updateToggleUI(theme) {
        var icons = document.querySelectorAll('#darkModeIcon');
        for (var i = 0; i < icons.length; i++) {
            icons[i].className = theme === DARK ? 'bi bi-sun' : 'bi bi-moon-stars';
        }
        var labels = document.querySelectorAll('#darkModeText');
        for (var j = 0; j < labels.length; j++) {
            var lightText = labels[j].getAttribute('data-light-text') || 'Light Mode';
            var darkText = labels[j].getAttribute('data-dark-text') || 'Dark Mode';
            labels[j].textContent = theme === DARK ? lightText : darkText;
        }
    }

    /* Toggle between themes */
    function toggleTheme() {
        var current = document.documentElement.getAttribute('data-theme') === 'dark' ? DARK : LIGHT;
        var next = current === DARK ? LIGHT : DARK;
        setStoredTheme(next);
        applyTheme(next);
    }

    /* Initialize on page load */
    function init() {
        var stored = getStoredTheme();
        var theme = stored || getSystemTheme();

        /* Apply immediately (before DOM ready to avoid flash) */
        if (theme === DARK) {
            document.documentElement.setAttribute('data-theme', 'dark');
        }

        /* Wire up toggle buttons once DOM is ready */
        function wireToggles() {
            var buttons = document.querySelectorAll('#darkModeToggle');
            for (var i = 0; i < buttons.length; i++) {
                buttons[i].addEventListener('click', function (e) {
                    e.preventDefault();
                    toggleTheme();
                });
            }
            updateToggleUI(document.documentElement.getAttribute('data-theme') === 'dark' ? DARK : LIGHT);
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', wireToggles);
        } else {
            wireToggles();
        }

        /* Listen for system preference changes */
        if (window.matchMedia) {
            window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function (e) {
                if (!getStoredTheme()) {
                    applyTheme(e.matches ? DARK : LIGHT);
                }
            });
        }
    }

    init();

    /* Public API */
    window.PerfInsight = window.PerfInsight || {};
    window.PerfInsight.theme = {
        toggle: toggleTheme,
        apply: applyTheme,
        get: function () {
            return document.documentElement.getAttribute('data-theme') === 'dark' ? DARK : LIGHT;
        },
        isDark: function () {
            return document.documentElement.getAttribute('data-theme') === 'dark';
        }
    };
})();
