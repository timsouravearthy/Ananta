$(document).ready(function () {
    var previousVal = "";
    var previousText = "";
    var valarr = [];
    var count = 0;

    $(document).ready(function () {
        if (count == 0) {
            $(".btn-more-remove2").hide();
            $(".rmvRow3").hide();
        }
        else {
            $(".btn-more-remove2").show();
            $(".btn-more-remove2").removeClass('none');
            $(".rmvRow3").show();
        }
        $("#addMore").click(function () {
            count = count + 1;
            SetRowDDL();
            if (count == 0) {
                $(".btn-more-remove2").hide();
                $(".rmvRow3").hide();
            }
            else {
                $(".btn-more-remove2").show();
                $(".btn-more-remove2").removeClass('none');
                $(".rmvRow3").show();
            }
        })
        $(".btn-more-remove2").click(function () {
            count = count - 1;            
            if (count == 0) {
                $(".btn-more-remove2").hide();
                $(".rmvRow3").hide();
            }
            else {
                $(".btn-more-remove2").show();
                $(".btn-more-remove2").removeClass('none');
                $(".rmvRow3").show();
            }
            var itm1 = $(".append-col .AddMoreItems").last().remove();
            $(".append-col").remove(itm1);
            totalquantity();
        })
    });
    $(document).on('click', '.rmvRow3', function () {
        count = count - 1;
        if (count == 0) {
            $(".btn-more-remove2").hide();
            $(".rmvRow3").hide();
        }
        else {
            $(".btn-more-remove2").show();
            $(".rmvRow3").show();
        }
        var itm1 = $hs(this).parents(".AddMoreItems").remove();
        $(".append-col").remove(itm1);
        $(".append-col .AddMoreItems .bootstrap-select.disabled").each(function () {
            $(this).parents(".AddMoreItems").find(".rmvRow3").hide();
        })

        previousVal = $(this).parents(".AddMoreItems").find("select").eq(0).val();
        previousText = $(this).parents(".AddMoreItems").find("select").eq(0).find("option:selected").text();
        $(this).parents(".AddMoreItems").remove();
        SetRowDDL(1);
        totalquantity();
    });



    $(document).on('click', ".append-col .dropdown-toggle", function () {
        previousVal = $(this).parents(".form-line").find("select").eq(0).val();
        previousText = $(this).parents(".form-line").find("select").eq(0).find("option:selected").text();

    });

    $(document).on('change', ".append-col select.form-control", function () {

        if ($(this)[0].selectedIndex == 0) {
            $("#addMore").show();
        }
        var $This = this;
        $($This).addClass("sel");

        valarr = [];

        $(".append-col .AddMoreItems").each(function (ii, it) {
            valarr.push($(it).find("select").eq(0).val());
        })


        //$(".append-col .AddMoreItems").each(function (i, item) {
        //    $(item).find("select").each(function (p, iit) {

        //        if ($(iit).hasClass("sel") == false) {
        //            if ($(iit).prop("value") != null) {
        //                var o = $(iit).find("option");
        //                $(o).each(function (pp, ittt) {
        //                    if (ittt.getAttribute("value") != null) {

        //                        if (ittt.getAttribute("value") == $($This).val()) {
        //                            $(ittt).remove();
        //                        }
        //                        else {


        //                        }
        //                    }
        //                })
        //                if (previousText != "Select") {

        //                    if ($(iit).val() != previousVal) {
        //                        $(iit).append("<option value='" + previousVal + "'>" + previousText + "</option>");
        //                    }

        //                }
        //            }

        //        }
        //    });
        //})

        //$($This).removeClass("sel");
        //restView();
    });
    function SetRowDDL(isup) {

        var valarr = [];

        $(".append-col .AddMoreItems").each(function () {
            valarr.push($(this).find("select").eq(0).val());
        })
        var clone = $(".append-col .AddMoreItems").last();
        var itm = $(".append-col .AddMoreItems").last().clone(true);
        $(itm).find("#GroupItemID")[0].selectedIndex = $(clone).find("#GroupItemID")[0].selectedIndex;
        $(itm).find("#Itemnanme").eq(0).val();
        $(itm).find("#ItemID").eq(0).val();
        $(itm).find("#Qty").eq(0).val();
        $(itm).find("#RatePerUnit").eq(0).val();
        $(itm).find("#Currency").eq(0).val();
        $(itm).find("#Discount").eq(0).val(); 
        $(".append-col").append(itm);
        //console.log($(".append-col .AddMoreItems").first().find("#Designno").eq(0).val());
        //restView();
    };
  
});

