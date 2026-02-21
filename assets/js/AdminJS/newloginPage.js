$(document).ready(function () {

    $("#logindiv").hide();
    $("#varifycodediv").hide();

    $("#preloginbtn").on("click", function () {
        var resiverphone = $("#phone").val();
        var pattern = new RegExp($('#phone').attr('pattern'));
        if (pattern.test(resiverphone)) {

            $('#sendcode').text("در حال ارسال");
            $('#spinner').show();





            $.post("/Home/sendvarifysmscus", { resiverphone: resiverphone })
                .done(function (res) {
                    if (res.code == "0") {
                        $("#varifycodediv").show();
                        $("#logindiv").show();
                        $("#prelogindiv").hide();
                    } else {
                        Swal.fire({
                            title: "خطا در ارسال پیامک",
                            text: res.content,
                            icon: "error"
                        });
                    }

                })
                .fail(function () {

                });

        }
    })
});