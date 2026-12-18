$('.btn-more').click(function () {
   

    var table = $(this).parents().find('.AddMoreItems');

    //console.log(table);
    var clone = $(table).first().clone();
    //console.log(clone);
    $(clone).find('.form-control').each(function () {
        $(this).prop('value', '');
    });
   


    $(clone).find('.unit').html("");

    $(clone).appendTo(".append-col");


    var rowCount = $(table).length + 1;
    if (rowCount < 2) {
        $(this).next().hide();
    }
    else {
        $(this).next().show();
    }
    
});

//$('.btn-add-five').click(function () {


//    var table = $(this).parents().find('.AddMoreItems');

//    console.log(table);

//    for (var i = 0; i < 5; i++) {
//        var clone = $(table).first().clone();
//        console.log(clone);
//        $(clone).find('.form-control').each(function () {
//            $(this).prop('value', '');
//        });
//    }

//    var rowCount = $(table).length + 1;
//    if (rowCount < 2) {
//        $(this).next().hide();
//    }
//    else {
//        $(this).next().show();
//    }

//});

//$(document).on('focus', '.hasDatepicker', function () {
//    $(this).datepicker({
//            dateFormat: "dd/mm/yy"
//        })
//});

$(document).on('click', '.btn-add-five', function () {
    

    var table = $(this).parents().find('.AddMoreItems');
    for (var i = 0; i < 5; i++) {

        var clone = $(table).first().clone();
      
        $(clone).find(".cd").eq(0).prop('id', 'CuttingDateAdd' + i);
        var dp = $(clone).find(".cd")[0];
        $(dp).removeClass("hasDatepicker");
        $(dp).datepicker({
            dateFormat: "dd/mm/yy"
        })
       // $(a).unbind();
       
       
        $(clone).find('.form-control').each(function () {
            $(this).prop('value', '');
        });

        $(clone).appendTo(".append-col");
        
    }

    var rowCount = $(table).length + 1;
    if (rowCount < 2) {
        $(this).next().hide();
    }
    else {
        $(this).next().show();
    }
  

    
})


$('.btn-more-remove').click(function () {
   
    var table = $(this).parents().find('.AddMoreItems');
    $(table).last().remove();
   
    var rowCount = $(table).length - 1;
    if (rowCount < 2) {
        $(this).hide();
    }
    totalquantity();
});
function totalquantity() {
    
    var totalpendingQT = 0;
    $(".pendingq").each(function () {
        if ($(this).val() != null && $(this).val() != "") {
            totalpendingQT += parseInt($(this).val())
        }
    });

    $("#Totalqty").val(totalpendingQT)
}

$(document).ready(function () {
    
    var table = $(".btn-add-five").parents().find('.AddMoreItems');
    for (var i = 0; i < 2; i++) {
        var clone = $(table).first().clone();

        $(clone).find(".cd").eq(0).prop('id', 'CuttingDate' + i);


        $(clone).find('.form-control').each(function () {
            $(this).prop('value', '');
        });

        $(clone).appendTo(".append-col");

    }

    $(table).first().remove();
    var rowCount = $(table).length + 1;
    if (rowCount < 2) {
        $(".btn-add-five").next().hide();
    }
    else {
        $(".btn-add-five").next().show();
    }
    $('.datepickerNew').datepicker({
        dateFormat: "dd/mm/yy"
    })

})