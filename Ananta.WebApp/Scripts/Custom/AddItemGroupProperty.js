$(document).ready(function () {
    $("#addattributediv").hide();  
    $("#Lblshow").hide();
});

$(document).on('change', '#ItemGroupID', function () {
    var itmGrpID = $("#ItemGroupID").val();
    $.ajax({
        url: '/ItemMasters/GetAttributesData',
        type: "GET",
        data: { "itmGrpID": itmGrpID },
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            if (data != null && data != 0) {                
                $("#addattributediv").empty();
                $("#addattributediv").show();
                $.each(data.data, function (index, row) {
                    $("#addattributediv").append('<div class="col-md-4 rq" ><input type="hidden" name="Attributeid" id="Attributeid" value="' + row.ID + '" /><div class="form-group form-float"><label class="form-label">' + row.Property + '</label><div class="form-line"><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" id="Label" name="Label" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div>');
                });
                //restView();
            }
            else {
                $("#addattributediv").empty();
                $("#addattributediv").hide();
                $("#Lblshow").hide();
            }
        },
        error: function () {
            $("#addattributediv").empty();
            $("#addattributediv").hide();
            $("#Lblshow").hide();
            //restView();
            ////$("#addattribute").modal('hide'); 
        }
    });
});
$("#btnsave").click(function () {   
    $(".myattr").each(function () {
        //var Quantity = $(this).parents(".row").eq(0).find("#Label").val();        
        if ($(this).val() == "" || $(this).val() == null) {
            alert("Please Enter Property");
            CloseEvent();
            event.preventDefault();
            return false;
        }
    });  
});

