$(document).ready(function () {
    $(".dropdown-menu .dropdown-item").click(function () {
        sessionStorage.setItem("last-menu", $(this).parents(".parent").data("menu"));
    });
    try {
        if (sessionStorage.getItem("last-menu") != null) {
            var mm = ".navbar-nav .nav-item[data-menu='" + sessionStorage.getItem("last-menu") + "']";

            $(mm).addClass("show");
            $(mm).find(".dropdown-menu").css("display","block");
        }
        
    }
    catch (ex) {

    }
    $(".nav-link.dropdown-toggle").click(function () {
        $(this).next(".dropdown-menu").slideToggle();
        $(this).parent(".parent").toggleClass("show");
    });
    $(".nav-link.dropdown-toggle").dblclick(function (e) {
        e.preventDefault();
        return false;
    })
    // $(".sidebar").niceScroll({ cursorcolor: "rgba(255,255,255,.4)", cursoropacitymax: 7, boxzoom: true, touchbehavior: true, cursorborder: "0px solid #fff", });
    
    $('.datepicker').datepicker({
        dateFormat: "dd/mm/yy"
    })
   

    //$('.table').DataTable();
    $(".table").DataTable({
        "order": [],
        dom: 'Bfrtip',
        buttons: [
            'excel'
        ],  
        fixedHeader: true,
        scrollCollapse: true,
        pageLength: 100,
        //  scrollY: '450px',
        scrollY: '50vh',
        "sScrollX": "100%",
        "sScrollXInner": "100%",
        stateSave: true,
        fixedHeader: true,
        responsive: true,
        redraw: true,
        "initComplete": function (settings, json) {
            $('.dtable').removeClass("table-loader");
        }
    });

    try {

        $('.select_two').select2({
            //closeOnSelect: false
        });

        //$('.select_two').each(function (i, e) {

        //    var element = $(e);
        //    var options = {};
        //    var control = element.select2(options);

        //    if (control.first().prop("multiple"))
        //        control.next().keyup(function (e) {
        //            if (e.keyCode === 13)
        //                control.select2("open");
                   
        //        });

        //});

        //var list = $(".select_two").select2({
        //    closeOnSelect: false
        //}).on("select2:closing", function (e) {
        //    e.preventDefault();
        //}).on("select2:closed", function (e) {
        //    list.select2("open");
        //});
        //list.select2("open");
    }
    catch (ex) {
    }
});
