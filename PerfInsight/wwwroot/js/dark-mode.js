(function () {
    var STORAGE_KEY = 'perfinsight_theme';

    function getStoredTheme() {
        try { return localStorage.getItem(STORAGE_KEY); } catch(e) { return null; }
    }

    function setStoredTheme(theme) {
        try { localStorage.setItem(STORAGE_KEY, theme); } catch(e) {}
    }

    function applyTheme(theme) {
        if (theme === 'light') {
            document.body.classList.add('light-mode');
        } else {
            document.body.classList.remove('light-mode');
        }
        var icons = document.querySelectorAll('#darkModeIcon');
        for (var i = 0; i < icons.length; i++) {
            icons[i].className = theme === 'light' ? 'bi bi-moon-stars' : 'bi bi-sun';
        }
        var texts = document.querySelectorAll('#darkModeText');
        for (var i = 0; i < texts.length; i++) {
            texts[i].textContent = theme === 'light' ? 'Dark Mode' : 'Light Mode';
        }
    }

    function toggleTheme() {
        var current = document.body.classList.contains('light-mode') ? 'light' : 'dark';
        var next = current === 'light' ? 'dark' : 'light';
        setStoredTheme(next);
        applyTheme(next);
    }

    function init() {
        var stored = getStoredTheme();
        if (stored === 'light') {
            applyTheme('light');
        } else {
            applyTheme('dark');
            if (!stored) setStoredTheme('dark');
        }

        var btn = document.getElementById('darkModeToggle');
        if (btn) {
            btn.addEventListener('click', function(e) {
                e.preventDefault();
                toggleTheme();
            });
        }
    }

    init();

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', function() {
            var btn = document.getElementById('darkModeToggle');
            if (btn) {
                btn.addEventListener('click', function(e) {
                    e.preventDefault();
                    toggleTheme();
                });
            }
        });
    }
})();
