function Closefollowup(that) {
    var title = $(that).data('title');
    var id = $(that).data('id');
    var followuptypeID = $(that).data('followuptypeid');
    console.log(followuptypeID);
    swal({
        title: "Are you sure to Close Follow Up - " + title + "?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes, do it!",
        cancelButtonText: "No, cancel please!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then(function () {
        $.ajax({
            type: "POST",
            url: '/Project/Closefollowup',
            data: { "id": id, "FollowTypeID": followuptypeID },
            dataType: "JSON",
            success: function (data) {
                reloadfollowuptabledata();
             },
            error: function (xhr, ajaxOptions, thrownError) {

            }
        })
    })
}
