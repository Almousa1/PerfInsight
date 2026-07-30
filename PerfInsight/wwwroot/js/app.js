(function () {
    var sidebarEl = document.querySelector('.sidebar');
    var toggleBtn = document.querySelector('#menuToggle');

    function applySidebarState(collapsed) {
        if (collapsed) {
            document.body.classList.add('sidebar-collapsed');
        } else {
            document.body.classList.remove('sidebar-collapsed');
        }
    }

    function isMobile() {
        return window.innerWidth <= 991;
    }

    function initSidebar() {
        var saved = localStorage.getItem('sidebar_collapsed');
        if (isMobile()) {
            applySidebarState(true);
        } else {
            applySidebarState(saved === 'true');
        }
    }

    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            var isCollapsed = document.body.classList.contains('sidebar-collapsed');
            applySidebarState(!isCollapsed);
            localStorage.setItem('sidebar_collapsed', (!isCollapsed).toString());
        });
    }

    window.addEventListener('resize', function () {
        if (!isMobile()) {
            var saved = localStorage.getItem('sidebar_collapsed');
            applySidebarState(saved === 'true');
        }
    });

    initSidebar();
})();

(function () {
    function getDataTablesLanguage() {
        var lang = document.documentElement.lang || 'en';
        if (lang.startsWith('ar')) {
            return {
                processing: 'جارٍ المعالجة...',
                search: 'بحث:',
                lengthMenu: 'عرض _MENU_ سجلات',
                info: 'عرض _START_ إلى _END_ من أصل _TOTAL_ سجل',
                infoEmpty: 'لا توجد سجلات',
                infoFiltered: '(تمت التصفية من _MAX_ سجل)',
                loadingRecords: 'جارٍ التحميل...',
                zeroRecords: 'لم يتم العثور على سجلات',
                emptyTable: 'لا توجد بيانات متاحة',
                paginate: { first: 'الأول', previous: 'السابق', next: 'التالي', last: 'الأخير' }
            };
        }
        return {
            processing: 'Processing...',
            search: 'Search:',
            lengthMenu: 'Show _MENU_ entries',
            info: 'Showing _START_ to _END_ of _TOTAL_ entries',
            infoEmpty: 'No entries to show',
            infoFiltered: '(filtered from _MAX_ total entries)',
            loadingRecords: 'Loading...',
            zeroRecords: 'No matching records found',
            emptyTable: 'No data available',
            paginate: { first: 'First', previous: 'Previous', next: 'Next', last: 'Last' }
        };
    }

    document.addEventListener('DOMContentLoaded', function () {
        if (typeof $ !== 'undefined' && typeof $.fn.DataTable !== 'undefined') {
            $('.data-table-auto').each(function () {
                var tableId = $(this).attr('id');
                if (tableId && !$.fn.DataTable.isDataTable('#' + tableId)) {
                    $('#' + tableId).DataTable({
                        responsive: true,
                        autoWidth: false,
                        language: getDataTablesLanguage(),
                        pageLength: 10,
                        lengthMenu: [10, 25, 50, 100],
                        order: []
                    });
                }
            });
        }
    });
})();

function exportTableToCSV(tableSelector, filename) {
    var table = document.querySelector(tableSelector);
    if (!table) return;
    var csv = [];
    var rows = table.querySelectorAll('tr');
    for (var i = 0; i < rows.length; i++) {
        var row = [];
        var cols = rows[i].querySelectorAll('th, td');
        for (var j = 0; j < cols.length; j++) {
            var text = cols[j].innerText.replace(/"/g, '""').replace(/(\r\n|\n|\r)/gm, ' ').trim();
            row.push('"' + text + '"');
        }
        csv.push(row.join(','));
    }
    var blob = new Blob(['\uFEFF' + csv.join('\n')], { type: 'text/csv;charset=utf-8;' });
    var link = document.createElement('a');
    link.setAttribute('href', URL.createObjectURL(blob));
    link.setAttribute('download', (filename || 'export') + '.csv');
    link.style.display = 'none';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

window.PerfInsight = { exportTableToCSV: exportTableToCSV };
