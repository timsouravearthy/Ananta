function ShowAddTaskModal(that) {    
    var usrid = $(that).data('currentid');
    //console.log(usrid);
    $('#Projctid').empty();
    $('#Userid').empty();    
    //$('#Projctid').append("<option value=0>Select</option>)");
    $('#Userid').append("<option value=0>Select</option>)");
    $('.drps').empty();
    $.ajax({
        type: "POST",
        url: '/Getdata/Project',
        data: {"prefix":"1"},
        dataType: "JSON",
        success: function (data) {
            //console.log(data);            
            $(data.userName).each(function (index, row) {
                //$('#Userid').append("<option value='" + data.userID[index] + "'>" + data.userName[index] + "</option>")
                if (data.userID[index] == usrid) {
                    $('#Userid').append("<option value='" + data.userID[index] + "'selected>" + data.userName[index] + "</option>")
                }
                else {
                    $('#Userid').append("<option value='" + data.userID[index] + "'>" + data.userName[index] + "</option>")
                }
            });
            $(data.priorityLabel).each(function (index, row) {
                //$('#taskPriority').append("<option value='" + data.priorityID[index] + "' style='background-color:" + data.colorCode[index] +";'>" + data.priorityLabel[index] + "</option>")
                $('.drps').append("<li data-value='" + data.priorityID[index] + "' data-color='" + data.colorCode[index] + "'><span class='color' style='background: " + data.colorCode[index] + "'></span>" + data.priorityLabel[index] + "</li>")
            });
            showModal("#addtaskmodal");
        },
        error: function () {
        }
    })
}



function AddTaskDetails() {
    var desc = $("#taskDescription").val();
    var rem = $("#taskremark").val();
    var taskdate = $("#taskStartDate").val();
    //console.log($("input#Projct"))
    var taskid = "task";
    var projectid = $("input#Projct").val();
    var userid = $("#Userid").val();
    var tasktitle = $("#taskTitle").val();
    var PriorityID = $("#taskPriority").data("value");
    //if (projectid == "" || projectid == null) {
    //    Notify.alert("Please Select Project");
    //    CloseEvent();
    //    return null;
    //}
    //if (PriorityID == "" || PriorityID == null) {
    //    Notify.alert("Please Select Priority");
    //    CloseEvent();
    //    return null;
    //}
    if (taskdate == "" || taskdate == null) {
        Notify.alert("Please enter TaskDate");
        CloseEvent();
        return null;
    }
    if (tasktitle == "" || tasktitle == null) {
        Notify.alert("Please enter Task Title");
        CloseEvent();
        return null;
    }
    if (userid == "0" || userid == 0) {
        Notify.alert("Please Select User");
        CloseEvent();
        return null;
    }
    //if (desc == "" || desc == null) {
    //    Notify.alert("Please enter Description");
    //    CloseEvent();
    //    return null;
    //}
    $.ajax({
        type: "POST",
        url: '/Task/Create',
        data: { "Description": desc,"Remark": rem ,"OpenDate": taskdate, "ProjectID": projectid, "Userid": userid, "pID": PriorityID, "title": tasktitle},
        dataType: "JSON",
        success: function (data) {
            $("#desc").val("");
            $("rem").val("");
            $("#taskclosedate").val("");
            $("#Projctid").val("");
            hideModal("#addtaskmodal");
            Notify.alert("Task Added Successfully");
            taskgrid1();
            reloadTable();
            $('#calender').fullCalendar('refetchEvents');
            ShowAllActivity();
            if (projectid != null && projectid != "") {
                var issameproject =$("#projectind");
                if (issameproject.length>0) {
                    if (issameproject.val() == projectid) {
                        var url = "/project/details?pageReload=" + taskid + "&id=" + projectid;
                        $(".cardxxx").addClass("loader-box");
                        $("#projectDetail").load(url, function () {
                            //console.log($('.table'))
                            restdtTable();
                            $(".cardxxx").removeClass("loader-box");
                        });
                    }
                    
                }
               
            }
        },
        error: function () {
        }
    })
}

function reloadTable() {
    if ($("#taskshow").is(":checked")) {
        var url = "/task?pageReload=" + 1 + "&ischecked=" + true;
        $("#taskDetail").load(url, function () {
            restdtTable();
        });
    } else {
        var url = "/task?pageReload=" + 1 + "&ischecked=" + false;
        $("#taskDetail").load(url, function () {
            restdtTable();
        });
    }
}
$(document).ready(function () {
    $("#taskshow").change(function () {
        reloadTable();
    });
});

function taskgrid1() {
    if ($("#taskDetail").is(":checked")) {
        var showall = true;
    }
    else {
        var showall = false;
    }
    $("#tasktable tbody").empty();
    $("#tasktable").parents(".card").eq(0).addClass("loader-box")
   /* $.ajax({
        type: "POST",
        url: '/Dashboard/GeTopHospitalList',
        data: {},
        dataType: "JSON",
        success: function (data) {
            $(data.ID).each(function (index, row) {
                if (data.isclosed[index] == true) {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td><span class='color' style='background: " + Colorcode[index] + "'></span>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
                else {
                    var newRowContent = "<tr><td>" + data.Griddate[index] + "</td><td>" + data.Title[index] + "</td><td>" + data.Priority[index] + "</td><td>" + data.Username[index] + "</td><td>" + data.Createdby[index] + "</td><td><td><a href='javascript:void(0)' data-id='" + data.ID[index] + "' data-title='" + data.Title[index] + "' title='Close Task' Onclick='Closetask(this)'><i class='fas fa-minus-circle'></i></a></td></tr>";
                    $("#tasktable tbody").append(newRowContent);
                }
            });
            $("#tasktable").parents(".card").eq(0).removeClass("loader-box")
        },
        error: function (xhr, ajaxOptions, thrownError) {

        }
    })*/
}

function ShowAllActivity() {
    if ($("#auditall").is(":checked")) {
        var showall = true;
    } else {
        var showall = false;
    }
    $("#activitytable").parents(".card").eq(0).addClass("loader-box")
    $.ajax({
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
    })
}


