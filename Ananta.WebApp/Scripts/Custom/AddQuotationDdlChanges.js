$(document).ready(function () {
    $("#addquoationdiv").hide();
    $("#Lblshow").hide();
});

function addproperty() {
    var projectID = $("#ProjectID").val();
    //alert(itmGrpID);
    $.ajax({
        url: '/QuotationMasters/GetQuotationData',
        type: "GET",
        data: { "projectID": projectID },
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            //console.log(data.data);
            // console.log(data);
            if (data != null && data != 0) {
                $("#addquoationdiv").empty();
                $("#addquoationdiv").show();
                $.each(data.data, function (index, row) {
                    $("#addquoationdiv").append('<div class="col-sm-11 rq" ><div class="form-group"><label>Customer Name</label><div class=""><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" value="' + row.Company + '"id="Label" disabled="disabled" name="Label" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div><div class="col-sm-11 rq" ><div class="form-group"><label>Customer Address</label><div class=""><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" value="' + row.Address + '"id="Label" name="Label" disabled="disabled" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div><div class="col-sm-11 rq" ><div class="form-group"><label>Contact Person</label><div class=""><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" value="' + row.People + '"id="Label" disabled="disabled" name="Label" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div><div class="col-sm-11 rq" ><div class="form-group"><label>Phone</label><div class=""><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" value="' + row.Mobile + '"id="Label" disabled="disabled" name="Label" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div><div class="col-sm-11 rq" ><div class="form-group"><label>Email id</label><div class=""><input autofocus="True" class="form-control text-box myattr" data-val="true" data-val-required="" value="' + row.Email + '"id="Label" disabled="disabled" name="Label" type="text"></div><span class="field-validation-valid text-danger" style="display:none" data-valmsg-for="Label" data-valmsg-replace="true">This field is required</span></div></div>');
                    $("#EnquiryDate").val(row.Enquirydate);
                    $("#EnqDate").val(row.Enquirydate);
                    $("#EnquiryRef").val(row.Projectid);
                    $("#EnqRef").val(row.Projectid);
                    $("#OfferDate").val(row.Offerdate);
                    $("#Type").val(row.Type);
                    $("#ProjectType").val(row.Type);
                    return false;
                });
                
                //restView();
            }
            else {
                $("#addquoationdiv").empty();
                $("#addquoationdiv").hide();
                $("#Lblshow").hide();
            }
        },
        error: function () {
            $("#addquoationdiv").empty();
            $("#addquoationdiv").hide();
            $("#Lblshow").hide();
            //restView();
            ////$("#addattribute").modal('hide'); 
        }
    })
}

function showrateperitem(id,that) {
    //alert(id);
    $.ajax({
        url: '/QuotationMasters/GetRatePerUnit',
        type: "GET",
        data: { id: id },
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            $hs(that).parents(".AddMoreItems").eq(0).find("#RatePerUnit").val(data);
        },
        error: function () {
        }
    })
}

function priceoffer() {
    $hs("#pricetab").append("");
    $hs("#pricetab").empty();
    var x = $hs(".AddMoreItems").clone();
    //console.log($(x).html());
    //$(x).find(".hideitem").each(function () {
    //    console.log("samiron_test");

    //})
    $hs(x).find(".hideitem").remove();
    $hs(x).find(".disableditem").attr("disabled", true);
    $hs(x).find(".chngecrncy").removeClass("col-sm-2");
    $hs(x).find(".chngecrncy").addClass("col-sm-3");    
    $hs(x).find(".chngedscnt").removeClass("col-sm-1");
    $hs(x).find(".chngedscnt").addClass("col-sm-2");
    $hs(x).addClass("col-md-12");
    $("#pricetab").append(x.append('<div class="col-sm-1"><div class= "form-group"><input type="checkbox" id="pricecheck" class="chkbx" style="margin-left:30px;" name="pricecheck" checked="checked"/><input type="hidden" id="pricecheck1" class="chks" name="pricecheck1" value="true"/></div></div>'));
    
    $("#pricetab").append('<div class="col-md-12 append-colRD mar-bot-0" style="margin-left:0px;"><div class="row AddMoreItemsRD"><br /><div class="col-sm-2"><div class="form-group"><label>Custom item</label><input type="text" id="custmitemnm" name="custmitemnm" class="form-control" /></div></div><div class="col-sm-2"><div class="form-group"><label>Quantity</label><div class=""><input type="text" id="custmqty" name="custmqty" class="form-control" /></div></div></div><div class="col-sm-2"><div class="form-group"><label>Rate Per Unit</label><div class=""><input type="text" id="custmrate" name="customrate" class="form-control" /></div></div></div>     <div class="col-sm-3"><div class="form-group"><label>Currency</label><div class=""><select id="custmcurrency" name="custmcurrency" class="form-control"><option value="EUR">EUR</option><option value="INR" selected>INR</option><option value="USD">USD</option></select></div></div></div><div class="col-sm-2"><div class="form-group"><label>Discount</label><div class=""><input type="text" id="custmdiscount" name="custmdiscount" class="form-control" /></div></div></div><div class="col-sm-1"><div class="form-group"><i class="fas fa-minus-circle rmvRow3RD" title="Remove Row" style="cursor:pointer;color:red;"></i></div></div></div></div>');
}