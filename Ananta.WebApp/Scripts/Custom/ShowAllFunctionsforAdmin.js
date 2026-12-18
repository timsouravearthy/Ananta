//On Page Load of Dashboard show data in tasktable,activitytable,followuptable and calender
$(document).ready(function () {
    $("#tasktable").parents(".card").eq(0).addClass("loader-box")
   /* $.ajax({
        type: "POST",
        url: '/Dashboard/Tasks',
        data: { showalltask: true },
        dataType: "JSON",
        success: function (data) {
            $(data.ID).each(function (index, row) {
                if (data.isclosed[index] == true) {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td><span class='color' style='background: " + Colorcode[index] + "'></span>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
                else {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td><td><a href='javascript:void(0)' data-id='" + data.ID[index] + "' data-title='" + data.Title[index] + "' title='Close Task' Onclick='Closetask(this)'><i class='fas fa-minus-circle'></i></a></td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
            });
            $("#tasktable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
    $("#activitytable").parents(".card").eq(0).addClass("loader-box")
    /*$.ajax({
        type: "POST",
        url: '/Dashboard/Activity',
        data: { showall: true },
        dataType: "JSON",
        success: function (data) {
            $(data.Description).each(function (index, row) {
                var newActivityRowContent = "<tr><td>" + data.Description[index] + "</td><td>" + data.RecordedDate[index] + "</td><td>" + data.Name[index] + "</td></tr>";
                $("#activitytable tbody").append(newActivityRowContent);
            });
            $("#activitytable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
    $("#followuptable").parents(".card").eq(0).addClass("loader-box")
   /* $.ajax({
        type: "POST",
        url: '/Dashboard/Followups',
        data: { showall: true },
        dataType: "JSON",
        success: function (data) {
            $("#followuptable tbody").empty();
            $(data.organization).each(function (index, row) {
                var newActivityRowContent = "<tr class='tr-date' data-projecttype=" + data.projecttype[index] + "><td><a href='/Organizations/Details/" + data.organizationID[index] + "' target='blank'>" + data.organization[index] + "</a></td><td><a href='/People/Edit/" + data.peopleID[index] + "' class='tablePEdit'><i class='fas fa-edit'></i></a><a href='/People/Details/" + data.peopleID[index] + "' target='blank'>" + data.people[index] + "</a></td><td><a href='/Project/Details/" + data.projectID[index] + "' target='blank'>" + data.project[index] + "</a></td><td class='fdate'>" + data.followupDate[index] + "</td></tr>";
                $("#followuptable tbody").append(newActivityRowContent);
            });
            $("#followuptable").parents(".card").eq(0).removeClass("loader-box")
            try {
                $(".tr-date").each(function () {
                    var tdData = $(this).find(".fdate").clone();
                    $(tdData).find("span").remove();
                    var fdate = $.trim($(tdData).text());
                    var days = datediff(parseDate(getTodayString()), parseDate(fdate))
                    //console.log(days)
                    if (days > 0 && days <= 5) {
                        $(this).addClass("amber-tr");
                    }
                    if (days < 0) {
                        $(this).addClass("red-tr");
                    }
                    if (days == 0) {
                        $(this).addClass("green-tr");
                    }
                })
            }
            catch (Ex) { }
            $("#followuptable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
    $("#showcal").change(function () {
        $('#calender').fullCalendar('refetchEvents');
    });
});

//For show adit report on Dashboard when All user navigation will change
function ShowAllActivity() {   
    if ($("#auditall").is(":checked")) {
        var showall = true;
    } else {
        var showall = false;
    }
    $("#activitytable").parents(".card").eq(0).addClass("loader-box")
    /*$.ajax({
        type: "POST",
        url: '/Dashboard/Activity',
        data: { showall: showall },
        dataType: "JSON",
        success: function (data) {
            //console.log(data);
            $("#activitytable tbody").empty();
            $(data.Description).each(function (index, row) {
                var newActivityRowContent = "<tr><td>" + data.Description[index] + "</td><td>" + data.RecordedDate[index] + "</td><td>" + data.Name[index] + "</td></tr>";
                $("#activitytable tbody").append(newActivityRowContent);
            });
            $("#activitytable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
}

//For show All Task on Dashboard when All user navigation will change
function ShowAllTask() {
    if ($("#taskDetail").is(":checked")) {
        var showall = true;
    }
    else {
        var showall = false;
    }
    $("#tasktable").parents(".card").eq(0).addClass("loader-box")
    /*$.ajax({
        type: "POST",
        url: '/Dashboard/Tasks',
        data: { showalltask: showall },
        dataType: "JSON",
        success: function (data) {
            $("#tasktable tbody").empty();
            $(data.ID).each(function (index, row) {
                if (data.isclosed[index] == true) {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td><span class='color' style='background: " + Colorcode[index] + "'></span>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
                else {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td><td><a href='javascript:void(0)' data-id='" + data.ID[index] + "' data-title='" + data.Title[index] + "' title='Close Task' Onclick='Closetask(this)'><i class='fas fa-minus-circle'></i></a></td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
            });
            $("#tasktable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
}

//For show All followup on Dashboard when All user navigation will change
function ShowAllFollowup() {
    if ($("#followupDetail").is(":checked")) {
        var showall = true;
    }
    else {
        var showall = false;
    }
    $("#followuptable").parents(".card").eq(0).addClass("loader-box")
   /* $.ajax({
        type: "POST",
        url: '/Dashboard/Followups',
        data: { showall: showall },
        dataType: "JSON",
        success: function (data) {
            $("#followuptable tbody").empty();
            $(data.organization).each(function (index, row) {
                var newActivityRowContent = "<tr class='tr-date' data-projecttype=" + data.projecttype[index] + "><td><a href='/Organizations/Details/" + data.organizationID[index] + "' target='blank'>" + data.organization[index] + "</a></td><td><a href='/People/Edit/" + data.peopleID[index] + "' class='tablePEdit'><i class='fas fa-edit'></i></a><a href='/People/Details/" + data.peopleID[index] + "' target='blank'>" + data.people[index] + "</a></td><td><a href='/Project/Details/" + data.projectID[index] + "' target='blank'>" + data.project[index] + "</a></td><td class='fdate'>" + data.followupDate[index] + "</td></tr>";
                $("#followuptable tbody").append(newActivityRowContent);
            });
            $("#followuptable").parents(".card").eq(0).removeClass("loader-box")
            try {
                $(".tr-date").each(function () {
                    var tdData = $(this).find(".fdate").clone();
                    $(tdData).find("span").remove();
                    var fdate = $.trim($(tdData).text());
                    var days = datediff(parseDate(getTodayString()), parseDate(fdate))
                    //console.log(days)
                    if (days > 0 && days <= 5) {
                        $(this).addClass("amber-tr");
                    }
                    if (days < 0) {
                        $(this).addClass("red-tr");
                    }
                    if (days == 0) {
                        $(this).addClass("green-tr");
                    }
                })
            }
            catch (Ex) { }
            $("#followuptable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
}

//Generic Function For 
function taskgrid() {
    if ($("#taskDetail").is(":checked")) {
        var showall = true;
    }
    else {
        var showall = false;
    }
    $("#tasktable tbody").empty();
    $("#tasktable").parents(".card").eq(0).addClass("loader-box")
    /*$.ajax({
        type: "POST",
        url: '/Dashboard/Tasks',
        data: { showalltask: showall },
        dataType: "JSON",
        success: function (data) {
            $(data.ID).each(function (index, row) {
                if (data.isclosed[index] == true) {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td><span class='color' style='background: " + Colorcode[index] + "'></span>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
                else {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td><td><a href='javascript:void(0)' data-id='" + data.ID[index] + "' data-title='" + data.Title[index] + "' title='Close Task' Onclick='Closetask(this)'><i class='fas fa-minus-circle'></i></a></td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
            });
            $("#tasktable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
}

//For ConvertDate
function convertDate(date) {
    return date.split('/')[2] + date.split('/')[1] + date.split('/')[0]
}

//For Close Task on Dashboard
function Closetask(that) {
    var title = $(that).data('title');
    var id = $(that).data('id');
    swal({
        title: "Are you sure to Delete Task - " + title + "?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes, do it!",
        cancelButtonText: "No, cancel please!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then(function () {
        /*$.ajax({
            type: "POST",
            url: '/Task/Close',
            data: { "id": id },
            dataType: "JSON",
            success: function (data) {
                taskgrid();
                toastr.success("Task Closed Successfully");
                $('#calender').fullCalendar('refetchEvents');
                ShowAllActivity();
            },
            error: function (xhr, ajaxOptions, thrownError) {

            }
        })*/
    })
}

//For Set Calendar on Dashboard In Agenda
var calSetting = {
    header: {
        left: 'prev,next',
        center: 'title',
        right: 'basicWeek,basicDay,agenda'
    },

    views: {
        week: {
            columnFormat: 'ddd D/M',
            eventLimit: false
        },
        agendaDay: {
            columnFormat: 'dddd',
            eventLimit: false
        },
        listWeek: {
            columnFormat: ''
        }
    },
    defaultView: 'basicWeek',
}