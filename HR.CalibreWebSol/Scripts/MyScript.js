$(".OnlyDecimal").keypress(function (event) {
    var e = event || evt; // for trans-browser compatibility
    var charCode = e.which || e.keyCode;
    if (charCode === 46 || charCode === 48 || charCode === 49 || charCode === 50 || charCode === 51 || charCode === 52 || charCode === 53 || charCode === 54 || charCode === 55 || charCode === 56 || charCode === 57)
        return true;
    return false;
})
$(".OnlyNumber").keypress(function (evt) {

    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {

        return false;
    }
    return true;
})
$(".OnlyCharcter").keypress(function (evt) {
    evt = (evt) ? evt : event;
    var charCode = (evt.charCode) ? evt.charCode : ((evt.keyCode) ? evt.keyCode :
       ((evt.which) ? evt.which : 0));
    if (charCode > 31 && (charCode < 65 || charCode > 90) &&
       (charCode < 97 || charCode > 122)) {
        alert("Enter letters only.");
        return false;
    }
    return true;
})
function ValidateEmail(mail) {
    alert();
    if (/^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/.test(mail)) {
        return (true)
    }
    return (false)
}

$(".RemoveValidationErrorEdit").click(function () {
    $(".input-validation-error").addClass("valid").removeClass("input-validation-error")
    $(".field-validation-error").addClass("field-validation-valid").removeClass("field-validation-error")
})
$(".RemoveValidationErrorAdd").click(function () {
    $(".input-validation-error :text").val("");
    $(".dd").val(null);
    $(".txt").val("");
    $(".input-validation-error").addClass("valid").removeClass("input-validation-error")
    $(".field-validation-error").addClass("field-validation-valid").removeClass("field-validation-error")
})