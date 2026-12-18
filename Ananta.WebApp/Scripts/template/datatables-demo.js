// Call the dataTables jQuery plugin
$(document).ready(function() {
    $('#dataTable').DataTable({
        "order": [],
        dom: 'Bfrtip',
        buttons: [
            'excel'
        ],
        fixedHeader: true,
        scrollCollapse: true,
        stateSave: true,
        pageLength: 100,
        //  scrollY: '450px',

        responsive: true,
        redraw: true,
        "initComplete": function (settings, json) {
            $('.dtable').removeClass("table-loader");
        }
    });
});
