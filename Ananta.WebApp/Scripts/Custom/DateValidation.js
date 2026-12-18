$hs(document).ready(function () {       
    $(".isdate").change(function () {
        var valDate = $(this).val().split('/');
        var dtDay = valDate[0];
        var dtMonth = valDate[1];
        var dtYear = valDate[2];
        var curryear = (new Date).getFullYear() + 50;

        if (dtYear == null || dtYear == undefined || dtYear == "" || dtMonth == null || dtMonth == undefined || dtMonth == "") {
            $(this).val("");
            return false;
        }
        else if (dtMonth < 1 || dtMonth > 12) {
            Notify.alert($(this).val() + " is not in correct format  ");
            $(this).val("");
            return false;
        }
        else if (dtDay < 1 || dtDay > 31)
        {
            Notify.alert($(this).val() + " is not in correct format  ");
            $(this).val("");
            return false;
        }
        else if ((dtMonth == 4 || dtMonth == 6 || dtMonth == 9 || dtMonth == 11) && dtDay == 31)
        {
            Notify.alert($(this).val() + " is not in correct format  ");
            $(this).val("");
            return false;
        }
        else if (dtMonth == 2) {
            var isleap = (dtYear % 4 == 0 && (dtYear % 100 != 0 || dtYear % 400 == 0));
            if (dtDay > 29 || (dtDay == 29 && !isleap))
            {
                Notify.alert($(this).val() + " is not in correct format  ");
                $(this).val("");
                return false;
            }
        }
        if (dtYear < 1900 || dtYear > curryear) {
            Notify.alert($(this).val() + " is not in correct format  ");
            $(this).val("");
            return false;
        }
        return true;
    })
});

