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

$hs(document).ready(function () {
    $("select:not(.no-dl)").each(function () {
        $("<span class='dllar'></span>").insertAfter(this);
    })
})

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
    catch (Ex) { console.log("error on enable btn") }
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