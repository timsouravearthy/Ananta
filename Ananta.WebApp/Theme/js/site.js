function showModal(id) {
    $(id).addClass("in").show();
    $("body").addClass("modal-open");
    //$(id).modal("show");
    //$(".modal-backdrop").remove();
    $(".modal-backdrop").addClass("show");
}
function hideModal(id) {
    $(id).removeClass("in").hide();
    $(id).modal("hide");
    $("body").removeClass("modal-open");
    $(".modal-backdrop").removeClass("show");

}
function exportData(t) {
    var query = "buttons-excel";
    $(t).parents('.dt-buttons').find('.' + query).click();
    event.preventDefault();
    return false;
}
$(document).on("click", "*[data-dismiss='modal']", function () {
    var id = "#" + $(this).parents(".modal").eq(0).prop("id");
    hideModal(id);
})
var datatable;
//$.fn.table.moment('YYYY-MM-DD hh:mm:ss');
$(document).ready(function () {
    $.fn.dataTable.moment('DD/MM/YYYY');

    datatable = $('.table').not(".dt-none").on('order.dt', function () {
        $(".DateFilter").each(function () {
            var date = $(this).text();
            //alert(data);
            var res = date.split("/");
            if (res.length > 1) {
                var value = res[2] + "" + res[1] + "" + res[0];
                $(this).text(value);
            }
        })
    })
        .on('search.dt', function () {
            $(".DateFilter").each(function () {
                var date = $(this).text();
                //alert(data);
                var res = date.split("/");
                if (res.length > 1) {
                    var value = res[2] + "" + res[1] + "" + res[0];
                    $(this).text(value);
                }

            })
        })
        .on('page.dt', function () {
            $(".DateFilter").each(function () {
                var date = $(this).text();
                //alert(data);
                var res = date.split("/");
                if (res.length > 1) {
                    var value = res[2] + "" + res[1] + "" + res[0];
                    $(this).text(value);
                }
            })
        }).DataTable({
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
            //stateSave: true,
            responsive: true,
             //stateSave: true,
            redraw: true,
            "drawCallback": function (settings) {
                $(".new-pg").eq(0).remove();
                $(".new-pg2").eq(0).remove();
                console.log(8)
                $($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).addClass("new-pg").insertAfter($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                $($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).addClass("new-pg2").insertAfter($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
            },
            "initComplete": function (settings, json) {
                $(".DateFilter").each(function () {
                    var date = $(this).text();
                    //alert(data);
                    var res = date.split("/");
                    if (res.length > 1) {
                        var value = res[2] + "" + res[1] + "" + res[0];
                        $(this).text(value);
                    }
                })
                var actioncell = $(this).find("tr").eq(0)[0];
                var ll = actioncell.cells.length;
                // console.log(actioncell.cells[ll - 1].innerText.toUpperCase());
                if (actioncell.cells[ll - 1].innerText.toUpperCase() == "ACTION") {
                    //  console.log($($(this).find("tr").eq(0)[0]));
                    $($(this).find("tr").eq(0)[0].cells[ll - 1]).addClass("noExport");
                }
                if (!$(this).hasClass("no-export")) {
                    $($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dt-buttons").eq(0).prepend("<button class='btn btn-primary' onclick='exportData(this)'>Export to Excel</button>");
                }
                else {
                    $(this).parents(".dataTables_wrapper").eq(0).find(".dt-buttons .dt-button").remove()
                }
                //$($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dt-buttons").eq(0).prepend("<button class='btn btn-primary' onclick='exportData(this)'>Export to Excel</button>");

                //$($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_paginate").clone(true).addClass("new-pg").insertAfter($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));
                //$($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_info").clone(true).addClass("new-pg2").insertAfter($($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").eq(0));

                var html = "";
                //var listDatatable = [];
                $($(this)[0]).find("th").each(function (index) {

                    html += "<li><label><input type='checkbox' class='cll" + index + "' checked='checked' data-id='" + index + "' /> " + $(this).text() + "</label></li>";
                });
                $($(this)[0]).parents(".dataTables_wrapper").eq(0).find(".dt-buttons").eq(0).prepend("<div class='chk-list-box chk'><span onclick='tog(this)'>View <em>▼</em></span><ul class='tblDrop'>" + html + "</ul></div>");



                $(".chk-list-box input").change(function () {
                    var id = $(this).data("id");
                    var checked = $(this).prop("checked");
                    var data = sessionStorage.getItem(window.location.href);
                    if (checked == true) {
                        if (data != null) {
                            var getResult = JSON.parse(data);
                            var obj = getResult.find(o => o.id === id);
                            if (obj != null || obj != undefined) {
                                obj.value = checked
                            }
                            else {
                                getResult.push({ id: id, text: $(this).parent().text(), value: checked })
                            }
                            sessionStorage.setItem(window.location.href, JSON.stringify(getResult));
                        }
                        else {
                            sessionStorage.setItem(window.location.href, JSON.stringify([{ id: id, text: $(this).parent().text(), value: checked }]));
                        }
                    }
                    else {
                        if (data != null) {
                            var getResult = JSON.parse(data);
                            var obj = getResult.find(o => o.id === id);
                            if (obj != null || obj != undefined) {
                                obj.value = checked
                            }
                            else {
                                getResult.push({ id: id, text: $(this).parent().text(), value: checked })
                            }
                            sessionStorage.setItem(window.location.href, JSON.stringify(getResult));
                        }
                        else {
                            sessionStorage.setItem(window.location.href, JSON.stringify([{ id: id, text: $(this).parent().text(), value: checked }]));
                        }
                    }
                    console.log(id)
                    datatable.column(id).visible(checked);

                })
                setTimeout(function () {
                    var Alldata = sessionStorage.getItem(window.location.href);
                    if (Alldata != null) {
                        var jsonItem = JSON.parse(Alldata);
                        console.log(jsonItem)
                        for (var itm of jsonItem) {
                            var itmid = itm.id;
                            var itmvalue = itm.value;
                            console.log(itmvalue)
                            if (itmvalue != true) {
                                console.log($(".cll" + itmid).eq(0))
                                $(".cll" + itmid).eq(0).removeAttr("checked");
                            }
                            datatable.column(itmid).visible(itmvalue);
                        }
                    }
                }, 500);
                (function (el) {
                    setTimeout(function () {
                        let thasc = $(el).find("thead tr th.order-asc")
                        let thdesc = $(el).find("thead tr th.order-desc")
                        if (thasc.length == 1) {
                            datatable.order([thasc[0].cellIndex, 'asc']).draw();
                        }
                        else if (thdesc.length == 1) {
                            datatable.order([thdesc[0].cellIndex, 'desc']).draw();
                        }
                    }, 500)
                })($(this))
            }
        });
    $("a.projectItem").click(function () {
        var search = $(this).data("name");
        $.fn.dataTable.ext.search.pop();
        $("a.projectItem").removeClass("active");
        $(this).addClass("active");
        datatable.draw();
        if (search == "all") {
            return;
        }
        $.fn.dataTable.ext.search.push(
            function (settings, data, dataIndex) {
                return $(datatable.row(dataIndex).node()).attr('data-projecttype') == search;
            }
        );
        datatable.draw();
    })
})

function restdtTable() {
    datatable = $('.table.dt-none').DataTable({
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
        //stateSave: true,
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
                        console.log(pageOf)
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
                var date = $(this).text();
                //alert(data);
                var res = date.split("/");
                if (res.length > 1) {
                    var value = res[2] + "" + res[1] + "" + res[0];
                    $(this).text(value);
                }
            })

            var html = "";
            //var listDatatable = [];
            $($(this)[0]).find("th").each(function (index) {
                var elemnt = $($(this)[0]).parents('.rb-table').eq(0).find('.table').eq(0).data("dishide").toString() + '';
                if (elemnt != null && elemnt != "" && elemnt != undefined) {
                    var hideIdss = elemnt.split(',');
                    if (hideIdss.length > 0) {
                        var findex = hideIdss.findIndex(a => a == index)
                        if (findex == -1) {
                            html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + index + '" checked="checked" data-id="' + index + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                        }

                    }
                }
                else {
                    html += '<div class="ct-item"><div class="togglebutton"><label><input type="checkbox" class="toggle-info cll' + index + '" checked="checked" data-id="' + index + '"><span class="toggle"></span></label></div><div class="ct-ext">' + $(this).text() + '</div></div>';
                }
            });
            if (html != "") {
                $($(this)[0]).parents('.rb-table').find(".extools").eq(0).append("<div class='chk-list-box chk'><span onclick='tog(this)'>View <em>▼</em></span><ul class='tblDrop'>" + html + "</ul></div>");
            }

            var actioncell = $(this).find("tr").eq(0)[0];
            var ll = actioncell.cells.length;
            // console.log(actioncell.cells[ll - 1].innerText.toUpperCase());
            if (actioncell.cells[ll - 1].innerText.toUpperCase() == "ACTIONS") {
                //  console.log($($(this).find("tr").eq(0)[0]));
                $($(this).find("tr").eq(0)[0].cells[ll - 1]).addClass("noExport");
            }
            if (!$(this).hasClass("no-export")) {
                $($(this)[0]).parents('.rb-table').find(".extools").eq(0).append("<button class='btn btn-primary' onclick='exportData2(this)'>Export to Excel</button>");
            }
            else {
                $(this).parents(".dataTables_wrapper").eq(0).find(".dt-buttons .dt-button").remove()
            }
            //$(this).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter").remove()
            $($(this)[0]).parents('.rb-table').find(".searchtools").eq(0).append($(this).parents(".dataTables_wrapper").eq(0).find(".dataTables_filter"));


            $(".chk-list-box input").change(function () {
                $(".chk-list-box input").each(function () {
                    var id = $(this).data("id");
                    hideUnhideColumn(datatable, id, this)
                })


            });
            (function (el) {
                setTimeout(function () {
                    var Alldata = sessionStorage.getItem(window.location.href);
                    if (Alldata != null) {
                        var jsonItem = JSON.parse(Alldata);
                        for (var itm of jsonItem) {
                            var itmid = itm.id;
                            var itmvalue = itm.value;
                            if (itmvalue != true) {
                                $(el).parents(".rb-table").eq(0).find(".cll" + itmid).eq(0).removeAttr("checked");
                            }
                            datatable.column(itmid).visible(itmvalue);
                        }
                    }
                    else {
                        if ($(el).data("hide") != null && $(el).data("hide") != "" && $(el).data("hide") != undefined) {
                            var hideIds = ($(el).data("hide") + '').toString().split(',');
                            if (hideIds.length > 0) {
                                for (var it of hideIds) {
                                    $(el).parents(".rb-table").eq(0).find(".cll" + it).eq(0).removeAttr("checked");
                                    datatable.column(it).visible(false);
                                }

                            }
                        }

                    }
                }, 500);
            })($(this));
            (function (el) {
                setTimeout(function () {
                    let thasc = $(el).find("thead tr th.order-asc")
                    let thdesc = $(el).find("thead tr th.order-desc")
                    if (thasc.length == 1) {
                        datatable.order([thasc[0].cellIndex, 'asc']).draw();
                    }
                    else if (thdesc.length == 1) {
                        datatable.order([thdesc[0].cellIndex, 'desc']).draw();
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


function disBTN(elm, text) {
    try {
        if (elm != undefined && elm != null) {
            $(elm).attr("disabled", "disabled");
            $(elm).addClass("disabledbtn");
            $(elm).data("text", $(elm).html());
            var nodeName = elm.nodeName == undefined ? elm[0].nodeName : elm.nodeName;
            if (nodeName == "INPUT") {
                if (text != undefined && text != "") {
                    $(elm).attr("value", text);
                }
                else {
                    $(elm).attr("value", "Submitting");
                }
            }
            else {
                if (text != undefined && text != "") {
                    $(elm).html(text + "<img src='/Theme/Images/loader.svg'/>");
                }
                else {
                    $(elm).html("Submitting <img src='/Theme/Images/loader.svg'/>");
                }
            }
        }
    }
    catch (Ex) { console.log("error on disable btn") }
}
function enbBTN(elm) {
    try {
        if (elm != undefined && elm != null) {
            $(elm).removeAttr("disabled");
            var text = $(elm).data("text");
            $(elm).removeClass("disabledbtn");
            var nodeName = elm.nodeName == undefined ? elm[0].nodeName : elm.nodeName;
            if (nodeName == "INPUT") {
                $(elm).attr("value", text);
            }
            else {
                $(elm).html(text);
            }
        }
    }
    catch (Ex) { console.log("error on enable btn") }
}