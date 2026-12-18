//send a class name this function reset all form control inside this class
function resetControls(cls) {
    $("." + cls).find('input:text, input:password, input:file, select, textarea').val('');
    $("." + cls).find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
};
//send an id this function reset all form control inside this id
function resetControlsById(id) {
    $("#" + id).find('input:text, input:password, input:file, select, textarea').val('');
    $("#" + id).find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
};
//send an id  if the element has a value then return true
function hasVal(id) {
    var v = $("#" + id).val();
    if (v == undefined)
        return false;
    if (v.length > 0)
        return true;
    else
        return false;
}
//send the radio button name if there has a value then return true
function hasRadioVal(name) {
    if ($("input:radio[name='" + name + "']:checked").val() != undefined)
        return true;
    else
        return false;
}
//send the radio button name and get the value
function getRadioVal(name) {
    return $("input:radio[name='" + name + "']:checked").val();
}
//send the checkbox button id if that was checked then return true
function getCheckBoxVal(id) {
    return $("#" + id).is(':checked') ? true : false;
}

$(document).ready(function () {
    console.log('check connect....')
    window.setInterval('Reconnect()', 6000);
})

function Reconnect() {
    var img = new Image(1, 1);
    img.src = '/NiceBase/Reconnect';
    console.log('re connect....')
}
window.setInterval('Reconnect()', 6000); //Set to length required