$(document).ready(function () {
    $(".btn-update").hide();
    $(".btn-cancel").hide();
});

//Add Project Note in Project Details Page
$hs(document).on("click", "#Saveprojectnote", function () {
    var textval = $("#notetext").val();
    var id = $("#prjctid").val();
    var noteid = "ProjectNote";
    $.ajax({
        type: "POST",
        url: '/Project/Addnote',
        data: { "id": id, "textval": textval },
        dataType: "JSON",
        success: function (d) {
            if (d == "Success") {
                hideModal("#projectnotemodal");
                Notify.alert("Notes Added Successfully");
                var url = "/project/details?pageReload=" + noteid + "&id=" + id;
                $(".card").addClass("loader-box");
                $("#projectDetail").load(url, function () {
                    //console.log($('.table'))
                    restdtTable();
                    $(".card").removeClass("loader-box");
                });
            }
        },
        error: function () {

        }
    })

})


//Show Follow Up modal in Project Details Page
//$(".ico").hide();
//let date = new Date();
//let day = date.getDate();
//let month = date.getMonth() + 1;
//let year = date.getFullYear();
//$("#date").val(day.toString().toString().padStart(2, 0) + "/" + month.toString().toString().padStart(2, 0) + "/" + year);
var xhr;

$hs(document).on("click", ".icons-popo span", function () {
    if (xhr != null) {
        xhr.abort();
    }
    let date = new Date();
    let day = date.getDate();
    let month = date.getMonth() + 1;
    let year = date.getFullYear();
    $("#date").val(day.toString().toString().padStart(2, 0) + "/" + month.toString().toString().padStart(2, 0) + "/" + year);
    var Followupby = $(this).data("name");
    var projectID = $(this).data("pid");
    var primarypeople = $(this).data("mainpeople");
    $('#peopleID').empty();
    $('#peopleID').append("<option value=0>Select</option>)");
    $("#remarks").val("").focus();
    $("#followdate").val("");
    $("#followtype").val($(this).data("id"));
    $("#projectID").val($(this).data("pid"));
    //$("#followupmodalTitle").text("Project: " + projectname + " Follow up by " + Followupby);
    $("#followupmodalTitle").text("Follow up by " + Followupby);
    $.ajax({
        type: "POST",
        url: "/Project/GetProjectPersonsbyProjectid",
        data: { projectID: projectID },
        success: function (data) {
            if (data != null) {
                $(data.ID).each(function (index, row) {
                    if (data.ID[index] == primarypeople) {
                        $('#peopleID').append("<option value='" + data.ID[index] + "'selected>" + data.Name[index] + "</option>")
                    }
                    else {
                        $('#peopleID').append("<option value='" + data.ID[index] + "'>" + data.Name[index] + "</option>")
                    }
                });
            }
            showModal("#followupmodal");
        },
        error: function () {


        }
    });
    //$("#follownmae").text(peoplename);
    $("#btnfollw").text("Save changes");
    $("#btnfollw").removeAttr("disabled");
    $("#remarks").focus();
})


//Add Follow Up in Project Details Page
$hs(document).on("submit", "#frmfollow", function () {
    event.preventDefault();
    var GDate = $('#date').val().split('/');
    var FDate = $('#followdate').val().split('/');
    var sysdate = $('#Sysdatetime').val().split(/[-/]/);
    var systemdate = sysdate[2] + '-' + sysdate[1] + '-' + sysdate[0];
    var GGDate = GDate[2] + '-' + GDate[1] + '-' + GDate[0];
    var FFDate = FDate[2] + '-' + FDate[1] + '-' + FDate[0];
    var folowdte = $('#followdate').val();
    var projctid = $('#projectID').val();
    var folowup = "FollowUp";
    //console.log(projctid);
    var remrk = $('#remarks').val();
    var userid = $('#peopleID').val();
    if (userid == "" || userid == "0") {
        Notify.alert("Select People Name");
        CloseEvent();
        return null;
    }
    if (folowdte == "" || folowdte == null) {
        Notify.alert("Select Next Follow up Date");
        CloseEvent();
        return null;
    }
    if (remrk == "" || remrk == null) {
        Notify.alert("Enter Remarks");
        CloseEvent();
        return null;
    }
    $("#btnfollw").attr("disabled", "disabled");
    $("#btnfollw").text("Please wait..");
    if ($("#projectID").val() == "" || $("#followtype").val() == "") {
        Notify.alert("Pls. Add Properly");
        $("#btnfollw").text("Save changes");
        $("#btnfollw").removeAttr("disabled");
    }
    else if (GGDate > systemdate) {
        Notify.alert("Date should be today or before today");
        $("#btnfollw").text("Save changes");
        $("#btnfollw").removeAttr("disabled");
    }
    else if (FFDate < systemdate) {
        Notify.alert("Follow up date should be today or after today");
        $("#btnfollw").text("Save changes");
        $("#btnfollw").removeAttr("disabled");
    }
    else {
        var fromdata = $("#frmfollow").serialize();
        xhr = $.ajax({
            type: "POST",
            url: "/Project/CreateFollowUp",
            data: fromdata ,
            success: function (msg) {
                if (msg == "success") {
                    Notify.alert("Follow up added successfully.");
                    $("#btnfollw").text("Save changes");
                    $("#btnfollw").removeAttr("disabled");
                    hideModal("#followupmodal");
                    $('#peopleID').empty();
                    var url = "/project/details?pageReload=" + folowup + "&id=" + projctid;
                    $(".card").addClass("loader-box");
                    $("#projectDetail").load(url, function () {
                        //console.log($('.table'))
                        restdtTable();
                        $(".card").removeClass("loader-box");
                    });
                }
                else {
                    Notify.alert("Failed to added Follow up added.");
                    $("#btnfollw").text("Save changes");
                    $("#btnfollw").removeAttr("disabled");
                }

            },
            error: function () {

                $("#btnfollw").text("Save changes");
                $("#btnfollw").removeAttr("disabled");
            }
        });
    }

})



//Show Project note modal in Project Details Page
function Shownote(that) {
    var n = $(that).data('proj');
    var r = $(that).data('id');
    $("#prjctid").val(r);
    $("#notetext").val("");
    $("#projectnotemodalLabel").text("Add Note For Project : " + n);
    showModal("#projectnotemodal");
}

function ShowAddTaskModal_ProjectDetails(that) {
    var projctname = $(that).data('prj');
    var id = $(that).data('id');
    $('#Projct').empty();
    $('#allUserID').empty();
    var usrid = $(that).data('userid');
    $('#allUserID').append("<option value=0>Select</option>");
    $('.drps').empty();
    $.ajax({
        type: "POST",
        url: '/Getdata/Project',
        data: { "prefix": "1" },
        dataType: "JSON",
        success: function (data) {
            $('#Projct').append("<option value='" + id + "'>" + projctname + "</option>)")
            $(data.userName).each(function (index, row) {
                if (data.userID[index] == usrid) {
                    $('#allUserID').append("<option value='" + data.userID[index] + "'selected>" + data.userName[index] + "</option>)")
                }
                else {
                    $('#allUserID').append("<option value='" + data.userID[index] + "'>" + data.userName[index] + "</option>)")
                }
            });
            $(data.priorityLabel).each(function (index, row) {
                $('.drps').append("<li data-value='" + data.priorityID[index] + "' data-color='" + data.colorCode[index] + "'><span class='color' style='background: " + data.colorCode[index] + "'></span>" + data.priorityLabel[index] + "</li>")
            });
            showModal("#addtaskmodalprojectdetails");
        },
        error: function () {
        }
    })
}

//savetaskdetailsfromprojectpage
function AddTaskDetailsProject() {
    var desc = $("#taskDescriptn").val();
    var taskdate = $("#taskStrtDate").val();
    var projectid = $("select#Projct").val();
    var userid = $("#allUserID").val();
    var tasktitle = $("#taskTitl").val();
    var taskid = "task";
    var PriorityID = $("#taskPriority").data("value");
    //if (projectid == "" || projectid == null) {
    //    Notify.alert("Please Select Project");
    //    CloseEvent();
    //    return null;
    //}
    //if (PriorityID == "" || PriorityID == null) {
    //    Notify.alert("Please Select Project");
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
        data: { "Description": desc, "OpenDate": taskdate, "ProjectID": projectid, "Userid": userid, "pID": PriorityID, "title": tasktitle },
        dataType: "JSON",
        success: function (data) {
            $("#desc").val("");
            $("#taskclosedate").val("");
            $("#Projctid").val("");
            hideModal("#addtaskmodalprojectdetails");
            Notify.alert("Task Added Successfully");
            var url = "/project/details?pageReload=" + taskid + "&id=" + projectid;
            $(".card").addClass("loader-box");
            $("#projectDetail").load(url, function () {
                //console.log($('.table'))
                restdtTable();
                $(".card").removeClass("loader-box");
            });
        },
        error: function () {
        }
    })

}


////// for alert funtion

$(document).ready(function () {
    $("#btnEventAdd_flower").click(function () {
    AddFollowedUpDetailsProject()
});

//savefollowupdetailsfromprojectpage
    function AddFollowedUpDetailsProject() {
    //var Projectid = $("#projectID").val();
    var Peopleid = $("#PeopleID").val();
    var Followdate = $("#dateFollowedOn").val();
    var NextFollowedate = $("#nextFollowedDate").val();
    var FollowType = $("#followUpType").val();
    var remark = $("#Remark").val();
    var followupid = "followUp"
    if (Followdate == "" || Followdate == null) {
        Notify.alert("Please enter FollowDate");
        CloseEvent();
        return null;
    }
    if (NextFollowedate == "" || NextFollowedate == null) {
        Notify.alert("Please enter Next Followed Date");
        CloseEvent();
        return null;
    }
    if (FollowType == "" || FollowType == null) {
        Notify.alert("Please enter Followed Up Type");
        CloseEvent();
        return null;
    }
    if (Peopleid == "0" || Peopleid == 0) {
        Notify.alert("Please Select Person Name");
        CloseEvent();
        return null;
    }

    var projectID = $("#projectind").val();
    console.log(projectID);
    $.ajax({
        type: "POST",
        url: '/Project/CreateFollowUp',
        data: { "projectID": projectID,"followdate": Followdate, "followtype": FollowType, "remarks": remark, "peopleID": Peopleid, "date": NextFollowedate},
        dataType: "JSON",
        success: function (data) {
            $("#Remark").val("");
           // $("#taskclosedate").val("");
            $("#Projctid").val("");
            hideModal("#addfollowmodalprojectdetailsFollow");
            Notify.alert("Follow Up Added Successfully");
            var url = "/project/details?pageReload=" + followupid + "&id=" + projectID;
            $(".card").addClass("loader-box");
            $("#projectDetail").load(url, function () {
                //console.log($('.table'))
                restdtTable();
                $(".card").removeClass("loader-box");
            });
        },
        error: function () {
        }
    })

    }

});