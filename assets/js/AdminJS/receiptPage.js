$(document).ready(function () {
    const d = new Date();
    var date = d.getFullYear() + "/" + (d.getMonth() + 1) + "/" + d.getDate();
    var allowToPay = false;
    var validationAddress = -1;
    var validationName = -1;
    var customerInfo;
    var sumPrices = 0;
    var listofcartObj = [];

    var buybasketclass = new ManageBuyBasket('buyBasket', ',');

    var buybasketObj = buybasketclass.convertList2OBJ();

    $("#datetime").text(date);

    $.post("/Home/getCustomerInfo")

        .done(function (res) {
            console.log(res);
            customerInfo = res;

            if (res[0].cusAddress == null) {

                $("#shipping-change-address").hide();
                $("#shipping-address").text(" ");
                validationAddress = 1;
            } else {

                $("#shipping-change-address").text("ویرایش یا تغییر آدرس");
                $("#shipping-address").text(res[0].cusAddress);
                if (res[0].cusPostal == null) {
                    validationAddress = 2;
                } else {
                    validationAddress = 0;
                }
            }

            if (res[0].cusName == null || res[0].cusFamily == null) {
                $("#customer-name").text("کاربر مهمان");


            } else {
                var cusname = res[0].cusName + " " + res[0].cusFamily;
                $("#customer-name").text(cusname);
                validationName = 0;
            }

            if (validationAddress == 0 && validationName == 0) {
                $("#customer-info").hide();
            }

        })
        .fail(function () {

        })
        .always(function () {

        });



    $("#try-to-pay").on("click", function () {
        if (validationAddress == 0 && validationName == 0) {
            allowToPay = true;
        }

        if (allowToPay) {
            //alert("برو به صفحه پرداخت")
            
            var buybasket = JSON.stringify({ 'buybasketObj': buybasketObj, 'payBuyBasket': [{ 'totalPrice': sumPrices, 'Name': 'testname' }] });
            
           
            var token = $('input[name="__RequestVerificationToken"]').val();
            $.post("/Home/setInvoice", { buybasket: buybasket, __RequestVerificationToken: token })
                .done(function (res) {
                    //console.log(res);
                    if (res.statuse == 0) {

                        getTransId(String(res.totalPrice), String(res.factorNum));
                    }
                })
                .fail(function () {

                })
                .always(function () {

                });

        } else {
            Swal.fire({
                title: "مشخصات کاربری خود را کامل کنید",

                icon: "error"
            });
            $("#myModal").modal();
        }
    });

    $("#customer-info").on("click", function () {
        $("#myModal").modal("show");
    })

    $('form').submit(function (e) {
        e.preventDefault();

        $.ajax({
            url: '/Home/CompleteInfo',
            type: 'POST',
            data: $(this).serialize(),
            success: function (response) {
                // Handle the response here
                console.log(response);
                customerInfo = response;
                $("#customer-name").text(response[0].cusName + " " + response[0].cusFamily);
                $("#shipping-address").text(response[0].cusAddress);
                $("#shipping-change-address").show();
                $("#shipping-change-address").text("ویرایش یا تغییر آدرس");
                $("#customer-info").hide();
                validationAddress = 0;
                validationName = 0;

            },
            error: function (xhr, status, error) {
                // Handle any errors here
                console.error(error);
            },
            complete: function () {
                $("#myModal").modal("hide");
            },
        });
    });

    //$(document).on("ajaxComplete", function () {
    //    $("#myModal").modal("hide");
    //});

    $("#shipping-change-address").on("click", function () {
        $("#firstname").val(customerInfo[0].cusName);
        $("#lastname").val(customerInfo[0].cusFamily);
        $("#address").val("");
        $("#postcode").val("");
        $("#myModal").modal();
    });




    $.post("/Home/getLatestPro")
        .done(function (res) {

            for (var i = 0; i < buybasketObj.length; i++) {
                var index = getIndexWithPropertyListOBJ(res, "pkID", buybasketObj[i].proPKID);
                listofcartObj.push({
                    proPKID: buybasketObj[i].proPKID, proCount: buybasketObj[i].count, proName: res[index].Name,
                    proPrice: res[index].Price, proimage: res[index].Image
                })
            }

            $("tbody").empty();
            for (var i = 0; i < listofcartObj.length; i++) {
                sumPrices = sumPrices + listofcartObj[i].proCount * listofcartObj[i].proPrice;
                $("tbody").append(
                    '<tr>' +
                    '<td class="col-md-6"><em>' + listofcartObj[i].proName + '</em></td>' +
                    '<td class="col-md-2" style="text-align: center">' + listofcartObj[i].proCount + '</td>' +
                    '<td class="col-md-2 text-center">TMN ' + listofcartObj[i].proPrice + '</td>' +
                    '<td class="col-md-2 text-center">TMN ' + listofcartObj[i].proCount * listofcartObj[i].proPrice + '</td>' +
                    '</tr>'

                );


            }
            $("tbody").append(
                '<tr>' +
                '<td>   </td>' +
                '<td>   </td>' +
                '<td class="text-right">' +
                '<p>' +
                '<strong>Subtotal: </strong>' +
                '</p>' +
                '<p>' +
                '<strong>Tax: </strong>' +
                '</p>' +
                '</td>' +
                '<td class="text-center">' +
                '<p>' +
                '<strong>TMN ' + sumPrices + '</strong>' +
                '</p>' +
                '<p>' +
                '<strong>$0</strong>' +
                '</p>' +
                '</td>' +
                '</tr>' +
                '<tr>' +
                'td>   </td>' +
                '<td>   </td>' +
                '<td class="text-right"><h4><strong>Total: </strong></h4></td>' +
                '<td class="text-center text-danger"><h4><strong>TMN ' + sumPrices + '</strong></h4></td>' +
                '</tr>'
            );




        })
        .fail(function () {

        })
        .always(function () {

        });


})

function getTransId(amount, factornum) {
    var token = $('input[name="__RequestVerificationToken"]').val();
    $.post("/Pay/submit", {
        amount: amount, factornum: factornum,
        __RequestVerificationToken: token
    })
        .done(function (res) {
            console.log(res);
            if (res.getTransID) {
                window.location.href = res.message;
            } else {

               
                Swal.fire({
                    title: "کد تایید اشتباه استعملیات ناموفق بود دوباره تلاش کنید",

                    icon: "error"
                });
                Swal.fire({
                    title: res.message,

                    icon: "error"
                });
              
            }
        })
        .fail(function () {

        })
        .always(function () {

        });
}