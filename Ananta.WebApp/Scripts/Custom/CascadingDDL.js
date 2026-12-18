$("#ParentDDL").change(function () {
   
    $.get("/Products/GetChildDDL/", { parentID: $("#ParentDDL").val(), sliD: $("#SublotID").val(), status: $("#status").val() }, function (data) {
        $("#ChildDDL").empty();
        $.each(data, function (index, row) {

            
            $("#ChildDDL").append("<option value='" + row.ID + "'>" + row.Name + "</option>")
            

        });

        getchno();

    });


    
});


$("#CountryID").change(function () {

    $.get("/CityMaster/GetChildDDL/", { parentID: $("#CountryID").val()}, function (data) {
        $("#StateID").empty();
        $.each(data, function (index, row) {


            $("#StateID").append("<option value='" + row.ID + "'>" + row.Name + "</option>")


        });

       

    });



});


$("#ChildDDL").change(function () {
    getchno();

})

function getchno() {
    var st = $("#ParentDDL").prop("value");
    var jw = $("#ChildDDL").prop("value");
    var slid = $("#SublotID").prop("value");
   


    $.ajax({
        url: '/Products/getChallan',
        type: "POST",
        data: JSON.stringify({ st: st, jw: jw, slid:slid}),
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (d) {


            $("#ChallanNo").empty();
            $.each(d, function (index, row) {


                $("#ChallanNo").append("<option value='" + row.ID + "'>" + row.Name + "</option>")


            });

            var chID = $("#ChallanNo").val();
           
            $("#viewPD")[0].onclick = function () { view(chID) };
            if (chID != null) {
                $("#viewPD").show();
            }
            else {
                $("#viewPD").hide();
            }
           
        },
        error: function (e) {

            alert(e.responseText);
        },

    });
}