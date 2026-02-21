$(document).ready(function () {
    //var token = $('input[name=__RequestVerificationToken]').val();

    //$("#loginform").append(
    //    '<input type="hidden" name="__RequestVerificationToken" value="' + token + '">'
    //);

    //$("<input />").attr("type", "hidden")
    //    .attr("name", "__RequestVerificationToken")
    //    .attr("value", $('input[name=__RequestVerificationToken]').val())
    //    .appendTo("#loginform");
});

function submitMe() {

    $("<input />").attr("type", "hidden")
        .attr("name", "__RequestVerificationToken")
        .attr("value", $('input[name=__RequestVerificationToken]').val())
        .appendTo("#loginform");
    $("#loginform").submit();
}