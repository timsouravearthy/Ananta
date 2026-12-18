/*
 * All Function releted to DATA TABLE
 * */

function exportData2(t) {
    $(t).parents('.rb-table').find('.buttons-excel').click();
    event.preventDefault();
    return false;
}
var cll = 0;
$(document).ready(function () {
    $.fn.dataTable.moment('DD/MM/YYYY');
    $('.table.dt-none').each(function () {
        if (!$.fn.DataTable.isDataTable($(this))) {
            $(this).DataTable({
                "order": [],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excel',
                        exportOptions: {
                            columns: "thead th:not(.noExport)",
                            format: {
                                body: function (data, row, column, node) {
                                    try {
                                        var el = $(node);
                                        if ($(el)[0].childElementCount > 0) {
                                            var value = "";
                                            if ($(el).find("select").length > 0) {
                                                var selectELm = $(el).find("select")[0];
                                                value = $(selectELm).find("option").eq(selectELm.selectedIndex).html();
                                            }
                                            else if ($(el).find("input[type='text']").length > 0) {
                                                value = $(el).find("input[type='text']").eq(0).val();
                                            }
                                            else if ($(el).find("input[type='checkbox']").length > 0) {
                                                value = $(el).find("input[type='checkbox']").eq(0).prop("checked");
                                            }
                                            else if ($(el).find("input[type='radio']").length > 0) {
                                                value = $(el).find("input[type='radio']").eq(0).prop("checked");
                                            }
                                            else if ($(el).find("span").length > 0) {
                                                value = $(el).find("span").eq(0).text();
                                            }
                                            else if ($(el).find("a").length > 0) {
                                                value = $(el).find("a").eq(0).text();
                                            }
                                            else if ($(el).find("div").length > 0) {
                                                value = $(el).find("div").eq(0).text();
                                            }
                                            else {
                                                value = data;
                                                var l = value.length;
                                                var pos = value.indexOf('>') + 1;
                                                value = value.substring(pos);
                                            }
                                            return value.trim();
                                        }
                                        return data.trim();
                                    }
                                    catch (e) {
                                        return data;
                                    }

                                }
                            }
                        }
                    }, {
                        extend: 'pdf',

                        exportOptions: {
                            columns: "thead th:not(.noExport)"
                        }
                    }
                ],
                fixedHeader: true,
                scrollCollapse: true,
                "lengthMenu": [[2, 4, 8, -1], [2, 4, 8, "All"]],
                "pageLength": 100,
                stateSave: true,
                responsive: true,
                "pagingType": "input",
                "language": {
                    paginate: {
                        next: '<i class="fa fa-chevron-right" aria-hidden="true"></i>',
                        previous: '<i class="fa fa-chevron-left" aria-hidden="true"></i>'
                    }
                },
                // stateSave: true,
                redraw: true,
                "drawCallback": function (settings) {
                    (function (settings) {
                        setTimeout(async function () {
                            $(".new-pg").eq(0).remove();
                            $(".new-pg2").eq(0).remove();

                            $($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).addClass("new-pg").insertAfter($($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                            $($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).addClass("new-pg2").insertAfter($($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                            let allElements = $(settings.nTableWrapper).find(".dataTables_paginate").eq(0);

                            let input = $(settings.nTableWrapper).find(".dataTables_paginate .paginate_input").eq(0);
                            let pageOf = $(settings.nTableWrapper).find(".paginate_of").eq(0);
                            let searchOf = $(settings.nTableWrapper).find(".dataTables_filter").eq(0);

                            if ($(allElements).is(":visible")) {

                                if (!$(pageOf).html().includes("pages")) {
                                    $(pageOf).html($(pageOf).html() + " pages");
                                }
                            } else {

                                $(allElements).show();
                                $(input).val(1);
                                //console.log(pageOf)
                                $(pageOf).html("of 1 pages");
                            }

                            $(settings.nTableWrapper).find(".first.paginate_button").eq(0).remove();
                            $(settings.nTableWrapper).find(".last.paginate_button").eq(0).remove();

                            let info = $(settings.nTableWrapper).find(".dataTables_info").eq(0);
                            $(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(info);
                            //$(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(searchOf);

                            let length = $(settings.nTableWrapper).find(".dataTables_length select").eq(0).addClass("sel-pageList");
                            if (length.length != 0) {
                                $(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(length);
                            } else {
                                $(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0).insertBefore($(settings.nTableWrapper).find(".dataTables_paginate .dataTables_info").eq(0));
                            }

                            $(settings.nTableWrapper).find(".dataTables_length").eq(0).remove();



                            $(pageOf).insertBefore($(pageOf).prevAll(".paginate_input"))



                            let previous = $(settings.nTableWrapper).find(".previous.paginate_button").eq(0);
                            $(previous).insertBefore($(previous).nextAll(".paginate_input"))


                            let darrow = $(settings.nTableWrapper).find(".dataTables_paginate .ar-select").eq(0);

                            if (darrow.length != 0) {
                                $(darrow).insertAfter($(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0))
                            } else {
                                darrow = $.parseHTML('<i class="ar-select fa fa-sort-desc"></i>');
                                $(darrow).insertAfter($(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0));
                            }
                            $(input).prevAll(".paginate_page").html($(input).val() + "&nbsp;")
                            let inputLength = $(this).val().length;
                            $(input).css("width", inputLength + 30 + 'px')
                            // console.log($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dt-buttons").eq(0))
                            $(".dataTables_paginate2").eq(0).remove();
                            $(settings.nTable).parents(".rb-table").eq(0).find(".pagination").html('');
                            //$(settings.nTable).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).appendTo($(settings.nTable).parents(".rb-table").eq(0).find(".pagination").eq(0));
                            $(settings.nTable).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).appendTo($(settings.nTable).parents(".rb-table").eq(0).find(".pagination").eq(0));

                        }, 500)
                    })(settings)

                },
                "initComplete": async function (settings, json) {
                    $(".DateFilter").each(function () {
                        let date = $(this).text();
                        //alert(data);
                        let res = date.split("/");
                        if (res.length > 1) {
                            let value = res[2] + "" + res[1] + "" + res[0];
                            $(this).text(value);
                        }
                    });


                    (function (el) {
                        setTimeout(function () {
                            var html = "";

                            var itel = $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api();
                            //console.log(itel);
                            //var listDatatable = [];
                            $(itel.columns().header()).each(function (index) {
                                var elemnt = "";
                                let isvis = itel.column(index).visible();
                                try {
                                    elemnt = $($(this)[0]).parents('.rb-table').eq(0).find('.table').eq(0).data("dishide").toString() + '';
                                }
                                catch (ex) {
                                    elemnt = "";
                                }

                                if (elemnt != null && elemnt != "" && elemnt != undefined) {
                                    let hideIdss = elemnt.split(',');
                                    if (hideIdss.length > 0) {
                                        let findex = hideIdss.includes(index.toString());
                                        console.log(findex);
                                        if (!findex) {
                                            if (isvis) {
                                                html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" checked="checked" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                            }
                                            else {
                                                html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                            }
                                        }

                                    }
                                }
                                else {
                                    if (isvis) {
                                        html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" checked="checked"  data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                    }
                                    else {
                                        html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                    }
                                }
                                cll++;
                            });
                            if (html != "") {
                                $($(el)[0]).parents('.rb-table').find(".extools").eq(0).append("<div class='chk-list-box chk'><span onclick='tog(this)'>View <em>▼</em></span><ul class='tblDrop'>" + html + "</ul></div>");
                            }

                            let actioncell = $(el).find("tr").eq(0)[0];
                            let ll = actioncell.cells.length;
                            // console.log(actioncell.cells[ll - 1].innerText.toUpperCase());
                            if (actioncell.cells[ll - 1].innerText.toUpperCase() == "ACTIONS") {
                                //  console.log($($(this).find("tr").eq(0)[0]));
                                $($(el).find("tr").eq(0)[0].cells[ll - 1]).addClass("noExport");
                            }
                            if (!$(el).hasClass("no-export")) {
                                $($(el)[0]).parents('.rb-table').find(".extools").eq(0).append("<button class='btn btn-primary' onclick='exportData2(this)'>Export to Excel</button>");
                            }
                            else {
                                $(el).parents(".dataTables_wrapper").eq(0).find(".dt-buttons .dt-button").remove()
                            }
                            if ($(el).hasClass("isimport")) {
                                $($(el)[0]).parents(".rb-table").find(".extools").eq(0).append("<button class='btn btn-success' onclick='importitem()' style='margin-left:8px;'>Import Items</button>");
                            }
                            //$(this).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").remove()
                            $(el).parents('.rb-table').find(".searchtools").eq(0).append($(el).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter"));
                        }, 500);
                    })($(this));
                    (function (el) {
                        setTimeout(function () {
                            let thasc = $(el).find("thead tr th.order-asc")
                            let thdesc = $(el).find("thead tr th.order-desc")
                            if (thasc.length == 1) {
                                $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api().order([thasc[0].cellIndex, 'asc']).draw();
                            }
                            else if (thdesc.length == 1) {
                                $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api().order([thdesc[0].cellIndex, 'desc']).draw();
                            }
                        }, 200)
                    })($(this));

                    (function (el) {
                        setTimeout(function () {
                            $(el).find(".disable-sort").each(function () {
                                $(this).off();
                            })
                        }, 200)
                    })($(this));
                }
            });
        }
    });

    $hs(document).on("click", "a.projectItem", function () {
        var search = $(this).data("name");
        $.fn.dataTable.ext.search.pop();
        $("a.projectItem").removeClass("active");
        $(this).addClass("active");
        var prj = $(".prj").eq(0).dataTable().api();
        prj.draw();
        if (search == "all") {
            return;
        }
        $.fn.dataTable.ext.search.push(
            function (settings, data, dataIndex) {
                return $(prj.row(dataIndex).node()).attr('data-projecttype') == search;
            }
        );
        prj.draw();
    });
})

function restdtTable() {
    cll = 0;
    $('.table.dt-none').each(function () {
        if ($.fn.DataTable.isDataTable($(this))) {
            $(this).destroy();
        }
        $(this).DataTable({
            "order": [],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',

                    exportOptions: {
                        columns: "thead th:not(.noExport)",
                        format: {
                            body: function (data, row, column, node) {
                                try {
                                    var el = $(node);
                                    if ($(el)[0].childElementCount > 0) {
                                        var value = "";
                                        if ($(el).find("select").length > 0) {
                                            var selectELm = $(el).find("select")[0];
                                            value = $(selectELm).find("option").eq(selectELm.selectedIndex).html();
                                        }
                                        else if ($(el).find("input[type='text']").length > 0) {
                                            value = $(el).find("input[type='text']").eq(0).val();
                                        }
                                        else if ($(el).find("input[type='checkbox']").length > 0) {
                                            value = $(el).find("input[type='checkbox']").eq(0).prop("checked");
                                        }
                                        else if ($(el).find("input[type='radio']").length > 0) {
                                            value = $(el).find("input[type='radio']").eq(0).prop("checked");
                                        }
                                        else if ($(el).find("span").length > 0) {
                                            value = $(el).find("span").eq(0).text();
                                        }
                                        else if ($(el).find("a").length > 0) {
                                            value = $(el).find("a").eq(0).text();
                                        }
                                        else {
                                            value = data;
                                        }
                                        return value;
                                    }
                                    return data;
                                }
                                catch (e) {
                                    return data;
                                }

                            }
                        }
                    }
                }, {
                    extend: 'pdf',

                    exportOptions: {
                        columns: "thead th:not(.noExport)"
                    }
                }
            ],
            fixedHeader: true,
            scrollCollapse: true,
            "lengthMenu": [[2, 4, 8, -1], [2, 4, 8, "All"]],
            "pageLength": 100,
            stateSave: true,
            responsive: true,
            "pagingType": "input",
            "language": {
                paginate: {
                    next: '<i class="fa fa-chevron-right" aria-hidden="true"></i>',
                    previous: '<i class="fa fa-chevron-left" aria-hidden="true"></i>'
                }
            },
            // stateSave: true,
            redraw: true,
            "drawCallback": function (settings) {
                (function (settings) {
                    setTimeout(async function () {
                        $(".new-pg").eq(0).remove();
                        $(".new-pg2").eq(0).remove();
                        //console.log(settings)

                        $($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).addClass("new-pg").insertAfter($($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                        $($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).addClass("new-pg2").insertAfter($($(settings)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                        let allElements = $(settings.nTableWrapper).find(".dataTables_paginate").eq(0);

                        let input = $(settings.nTableWrapper).find(".dataTables_paginate .paginate_input").eq(0);
                        let pageOf = $(settings.nTableWrapper).find(".paginate_of").eq(0);
                        let searchOf = $(settings.nTableWrapper).find(".dataTables_filter").eq(0);

                        if ($(allElements).is(":visible")) {

                            if (!$(pageOf).html().includes("pages")) {
                                $(pageOf).html($(pageOf).html() + " pages");
                            }
                        } else {

                            $(allElements).show();
                            $(input).val(1);
                            //console.log(pageOf)
                            $(pageOf).html("of 1 pages");
                        }

                        $(settings.nTableWrapper).find(".first.paginate_button").eq(0).remove();
                        $(settings.nTableWrapper).find(".last.paginate_button").eq(0).remove();

                        let info = $(settings.nTableWrapper).find(".dataTables_info").eq(0);
                        $(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(info);
                        //$(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(searchOf);

                        let length = $(settings.nTableWrapper).find(".dataTables_length select").eq(0).addClass("sel-pageList");
                        if (length.length != 0) {
                            $(settings.nTableWrapper).find(".dataTables_paginate").eq(0).prepend(length);
                        } else {
                            $(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0).insertBefore($(settings.nTableWrapper).find(".dataTables_paginate .dataTables_info").eq(0));
                        }

                        $(settings.nTableWrapper).find(".dataTables_length").eq(0).remove();



                        $(pageOf).insertBefore($(pageOf).prevAll(".paginate_input"))



                        let previous = $(settings.nTableWrapper).find(".previous.paginate_button").eq(0);
                        $(previous).insertBefore($(previous).nextAll(".paginate_input"))


                        let darrow = $(settings.nTableWrapper).find(".dataTables_paginate .ar-select").eq(0);

                        if (darrow.length != 0) {
                            $(darrow).insertAfter($(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0))
                        } else {
                            darrow = $.parseHTML('<i class="ar-select fa fa-sort-desc"></i>');
                            $(darrow).insertAfter($(settings.nTableWrapper).find(".dataTables_paginate .sel-pageList").eq(0));
                        }
                        $(input).prevAll(".paginate_page").html($(input).val() + "&nbsp;")
                        let inputLength = $(this).val().length;
                        $(input).css("width", inputLength + 30 + 'px')
                        // console.log($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dt-buttons").eq(0))
                        $(".dataTables_paginate2").eq(0).remove();
                        $(settings.nTable).parents(".rb-table").eq(0).find(".pagination").html('');
                        //$(settings.nTable).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).appendTo($(settings.nTable).parents(".rb-table").eq(0).find(".pagination").eq(0));
                        $(settings.nTable).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).appendTo($(settings.nTable).parents(".rb-table").eq(0).find(".pagination").eq(0));

                    }, 500)
                })(settings)

            },
            "initComplete": async function (settings, json) {
                $(".DateFilter").each(function () {
                    let date = $(this).text();
                    //alert(data);
                    let res = date.split("/");
                    if (res.length > 1) {
                        let value = res[2] + "" + res[1] + "" + res[0];
                        $(this).text(value);
                    }
                });


                (function (el) {
                    setTimeout(function () {
                        var html = "";

                        var itel = $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api();
                        //console.log(itel);
                        //var listDatatable = [];
                        $(itel.columns().header()).each(function (index) {
                            var elemnt = "";
                            let isvis = itel.column(index).visible();
                            try {
                                elemnt = $($(this)[0]).parents('.rb-table').eq(0).find('.table').eq(0).data("dishide").toString() + '';
                            }
                            catch (ex) {
                                elemnt = "";
                            }

                            if (elemnt != null && elemnt != "" && elemnt != undefined) {
                                let hideIdss = elemnt.split(',');
                                if (hideIdss.length > 0) {
                                    let findex = hideIdss.includes(index.toString());
                                    console.log(findex);
                                    if (!findex) {
                                        if (isvis) {
                                            html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" checked="checked" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                        }
                                        else {
                                            html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                        }
                                    }

                                }
                            }
                            else {
                                if (isvis) {
                                    html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" checked="checked"  data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                }
                                else {
                                    html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + cll + '" data-index="' + index + '" data-id="' + cll + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                                }
                            }
                            cll++;
                        });
                        if (html != "") {
                            $($(el)[0]).parents('.rb-table').find(".extools").eq(0).append("<div class='chk-list-box chk'><span onclick='tog(this)'>View <em>▼</em></span><ul class='tblDrop'>" + html + "</ul></div>");
                        }

                        let actioncell = $(el).find("tr").eq(0)[0];
                        let ll = actioncell.cells.length;
                        // console.log(actioncell.cells[ll - 1].innerText.toUpperCase());
                        if (actioncell.cells[ll - 1].innerText.toUpperCase() == "ACTIONS") {
                            //  console.log($($(this).find("tr").eq(0)[0]));
                            $($(el).find("tr").eq(0)[0].cells[ll - 1]).addClass("noExport");
                        }
                        if (!$(el).hasClass("no-export")) {
                            $($(el)[0]).parents('.rb-table').find(".extools").eq(0).append("<button class='btn btn-primary' onclick='exportData2(this)'>Export to Excel</button>");
                        }
                        else {
                            $(el).parents(".dataTables_wrapper").eq(0).find(".dt-buttons .dt-button").remove()
                        }
                        //$(this).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").remove()
                        $(el).parents('.rb-table').find(".searchtools").eq(0).append($(el).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter"));
                    }, 500);
                })($(this));
                (function (el) {
                    setTimeout(function () {
                        let thasc = $(el).find("thead tr th.order-asc")
                        let thdesc = $(el).find("thead tr th.order-desc")
                        if (thasc.length == 1) {
                            $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api().order([thasc[0].cellIndex, 'asc']).draw();
                        }
                        else if (thdesc.length == 1) {
                            $(el).parents(".rb-table").eq(0).find("table").eq(0).dataTable().api().order([thdesc[0].cellIndex, 'desc']).draw();
                        }
                    }, 200)
                })($(this));

                (function (el) {
                    setTimeout(function () {
                        $(el).find(".disable-sort").each(function () {
                            $(this).off();
                        })
                    }, 200)
                })($(this));
            }
        });
    })
}

$(document).on("change", ".chk-list-box input", function () {
    let index = $(this).data("index");
    let sTable = $(this).parents(".rb-table").eq(0).find("table.dt-none").eq(0);
    if ($.fn.DataTable.isDataTable($(sTable))) {
        let dt = $(sTable).dataTable();
        let checked = $(this).prop("checked");
        dt.api().column(index).visible(checked);
    }
});