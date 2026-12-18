$hs(document).ready(function () {
    var previousVal = "";
    var previousText = "";
    var valarr = [];
    var cont = 0;

    $hs(document).ready(function () {
        if (cont == 0) {
            $hs(".btn-more-remove2RD").hide();
            $hs(".rmvRow3RD").hide();
        }
        else {
            $hs(".btn-more-remove2RD").show();
            $hs(".btn-more-remove2RD").removeClass('none');
            $hs(".rmvRow3RD").show();
        }
        $hs("#addMoreRD").click(function () {
            cont = cont + 1;
            SetRowDDLRD();
            if (cont == 0) {
                $hs(".btn-more-remove2RD").hide();
                $hs(".rmvRow3RD").hide();
            }
            else {
                $hs(".btn-more-remove2RD").show();
                $hs(".btn-more-remove2RD").removeClass('none');
                $hs(".rmvRow3RD").show();
            }
        })
        $hs(".btn-more-remove2RD").click(function () {
            cont = cont - 1;
            if (cont == 0) {
                $hs(".btn-more-remove2RD").hide();
                $hs(".rmvRow3RD").hide();
            }
            else {
                $hs(".btn-more-remove2RD").show();
                $hs(".btn-more-remove2RD").removeClass('none');
                $hs(".rmvRow3RD").show();
            }
            
            var itm1 = $hs(".append-colRD .AddMoreItemsRD").last().remove();
            $hs(".append-colRD").remove(itm1);
            totalquantity();
        })
    });
    $hs(document).on('click', '.rmvRow3RD', function () {
        cont = cont - 1;
        if (cont == 0) {
            $hs(".btn-more-remove2RD").hide();
            $hs(".rmvRow3RD").hide();
        }
        else {
            $hs(".btn-more-remove2RD").show();
            $hs(".rmvRow3RD").show();
        }
        var itm1 = $hs(this).parents(".AddMoreItemsRD").remove();
        $hs(".append-colRD").remove(itm1);
        $hs(".append-colRD .AddMoreItemsRD .bootstrap-select.disabled").each(function () {
            $hs(this).parents(".AddMoreItemsRD").find(".rmvRow3RD").hide();
        })

        previousVal = $hs(this).parents(".AddMoreItemsRD").find("select").eq(0).val();
        previousText = $hs(this).parents(".AddMoreItemsRD").find("select").eq(0).find("option:selected").text();
        $hs(this).parents(".AddMoreItemsRD").remove();
        SetRowDDLRD(1);
        totalquantity();
    });



    $hs(document).on('click', ".append-colRD .dropdown-toggle", function () {
        previousVal = $hs(this).parents(".form-line").find("select").eq(0).val();
        previousText = $hs(this).parents(".form-line").find("select").eq(0).find("option:selected").text();

    });

    $hs(document).on('change', ".append-colRD select.form-control", function () {

        if ($hs(this)[0].selectedIndex == 0) {
            $hs("#addMoreRD").show();
        }
        var $hsThis = this;
        $hs($hsThis).addClass("sel");

        valarr = [];

        $hs(".append-colRD .AddMoreItemsRD").each(function (ii, it) {
            valarr.push($hs(it).find("select").eq(0).val());
        })


        //$hs(".append-colRD .AddMoreItemsRD").each(function (i, item) {
        //    $hs(item).find("select").each(function (p, iit) {

        //        if ($hs(iit).hasClass("sel") == false) {
        //            if ($hs(iit).prop("value") != null) {
        //                var o = $hs(iit).find("option");
        //                $hs(o).each(function (pp, ittt) {
        //                    if (ittt.getAttribute("value") != null) {

        //                        if (ittt.getAttribute("value") == $hs($hsThis).val()) {
        //                            $hs(ittt).remove();
        //                        }
        //                        else {


        //                        }
        //                    }
        //                })
        //                if (previousText != "Select") {

        //                    if ($hs(iit).val() != previousVal) {
        //                        $hs(iit).append("<option value='" + previousVal + "'>" + previousText + "</option>");
        //                    }

        //                }
        //            }

        //        }
        //    });
        //})

        //$hs($hsThis).removeClass("sel");
        //restView();
    });
    function SetRowDDLRD(isup) {

        var valarr = [];

        $hs(".append-colRD .AddMoreItemsRD").each(function () {
            valarr.push($hs(this).find("select").eq(0).val());
        })
        var clone = $hs(".append-colRD .AddMoreItemsRD").last();
        var itm = $hs(".append-colRD .AddMoreItemsRD").last().clone(true);
        //$hs(itm).find("#GroupItemID")[0].selectedIndex = $hs(clone).find("#GroupItemID")[0].selectedIndex;
        $hs(itm).find("#custmitemnm").eq(0).val();       
        $hs(itm).find("#custmqty").eq(0).val();
        $hs(itm).find("#custmrate").eq(0).val();
        $hs(itm).find("#custmcurrency")[0].selectedIndex = $hs(clone).find("#custmcurrency")[0].selectedIndex;
        $hs(itm).find("#custmdiscont").eq(0).val();
        $hs(".append-colRD").append(itm);
        //console.log($hs(".append-colRD .AddMoreItemsRD").first().find("#Designno").eq(0).val());
        //restView();
    };

});

