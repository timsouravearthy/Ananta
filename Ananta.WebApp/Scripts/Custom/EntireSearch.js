
$(document).on("click", ".item-src", function () {
    $(".navbar-form").removeClass('open');
    $("#navbar_search").val('');
    $(".sr-result").hide();

})
$(document).on("click", ".sr-result .heading", function () {
    $(this).next().slideToggle(400);

})