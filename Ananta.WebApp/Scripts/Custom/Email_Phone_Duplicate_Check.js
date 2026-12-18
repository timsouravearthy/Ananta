function dupcheck(that) {
    var val = $(that).val();
    //alert(val);
    var name = $(that).attr('id');
    $hs.ajax({
        url: '/Getdata/DupCheck',
        type: "POST",
        dataType: "json",
        data: { val: val},
        success: function (data) {
            if (data!="0") {
                var msg = name + " Already Exist";
                Notify.alert(msg);
            }
        },
        error: function () {


        }
    })

}

