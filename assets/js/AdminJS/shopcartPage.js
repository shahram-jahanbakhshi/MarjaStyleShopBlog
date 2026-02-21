$(document).ready(function () {

    var sumPrices = 0;
    var listofcartObj = [];
    var selectedShipping = false;
    var shippingprice = 0;

    var buybasketclass = new ManageBuyBasket('buyBasket', ',');

    if (!buybasketclass.updateBuyBasketInView('buy-basket-count', 'class')) {
        console.log('undefined attribute type');
    }

    console.log(buybasketclass.getListofItems());

    var buybasketObj = buybasketclass.convertList2OBJ();

    console.log(buybasketObj);



    $.post("/Home/getLatestPro")
        .done(function (res) {

            for (var i = 0; i < buybasketObj.length; i++) {
                var index = getIndexWithPropertyListOBJ(res, "pkID", buybasketObj[i].proPKID);
                listofcartObj.push({
                    proPKID: buybasketObj[i].proPKID, proCount: buybasketObj[i].count, proName: res[index].Name,
                    proPrice: res[index].Price, proimage: res[index].Image
                })
            }

            $("#list-of-cart").empty();
            for (var i = 0; i < listofcartObj.length; i++) {
                sumPrices = sumPrices + listofcartObj[i].proCount * listofcartObj[i].proPrice;
                $("#list-of-cart").append(
                    '<div id="cart-' + listofcartObj[i].proPKID + '" class="row border-top border-bottom">' +
                    '<div class="row main align-items-center">' +
                    '<div class="col-2"><img class="img-fluid" src="/assets/images/' + listofcartObj[i].proimage + '"></div>' +
                    '<div class="col">' +
                    '<div class="row text-muted">Shirt</div>' +
                    '<div class="row">' + listofcartObj[i].proName + '</div>' +
                    '</div>' +
                    '<div class="col">' +
                    '<a class="minus" id="minus-' + listofcartObj[i].proPKID + '" href="#">-</a><a id="proCount-' + listofcartObj[i].proPKID + '" href="#" class="border">' + listofcartObj[i].proCount + '</a><a class="pluse" id="pluse-' + listofcartObj[i].proPKID + '" href="#">+</a>' +
                    '</div>' +
                    '<div class="col">' + listofcartObj[i].proPrice + ' <small class="text-muted">TMN</small><a class="close" id="close-' + listofcartObj[i].proPKID + '" href="#">&#10005;</a></div>' +
                    '</div>' +
                    '</div>'
                );
            }

            $("#sum-prices").text(sumPrices);


        })
        .fail(function () {

        })
        .always(function () {

        });





    $.post("/Home/getShipping")
        .done(function (res) {
            $("#shipping-options").empty();
            $("#shipping-options").append('<option class="text-muted">مقصد را انتخاب کنید</option>');
            for (var item in res) {
                $("#shipping-options").append(
                    '<option class="text-muted">' + res[item].deliveryPrice + '-' + res[item].deliveryLocation + '- TMN</option>'
                );
            }
        })
        .fail(function () {

        })
        .always(function () {

        });

    var shippingvalue = $(".shipping-class").val();
    var shippinglist = [];
    var totalprice = 0;
    //alert("shippingvalue:" + shippingvalue);
    $(".shipping-class").on("change", function () {
        shippingvalue = $(this).val();
        //alert("shippingvalue:" + shippingvalue);
        shippinglist = shippingvalue.split("-");
        if (shippinglist.length <= 1) {
            $("#total-price").empty();
            $("#total-price").text("مقصد را انتخاب کنید");
            selectedShipping = false;
        }
        else {
            shippingprice = parseInt(shippinglist[0]);
            totalprice = sumPrices + shippingprice;
            $("#total-price").empty();
            $("#total-price").text(totalprice);
            selectedShipping = true;
        }

        console.log(shippinglist);
    });

    $("#checkout").click(function () {

        if (shippingvalue == null || shippinglist.length == 1) {
            
            Swal.fire({
                text: "مقصد را انتخاب کنید",
                icon: "error"
            });
        } else {
            window.location.href = "/Home/receipt";
        }
    });

    $(document).on("click", ".close", function () {
        var idclose = $(this).attr("id").split("-");

        $("#cart-" + idclose[1]).remove();

        var index = getIndexWithPropertyListOBJ(listofcartObj, "proPKID", parseInt(idclose[1]));

        listofcartObj.splice(index, 1);
        console.log(listofcartObj);

        var sumlist = sumoflistcart(listofcartObj, 'proCount', 'proPrice');
        //alert("sumPrices:" + sumPrices);
        sumPrices = sumlist[0].sumPrices;
        $("#sum-prices").text(sumlist[0].sumPrices);
        $(".buy-basket-count").text(sumlist[0].sumItems);

        buybasketclass.resetFromCartList(listofcartObj);

        if (selectedShipping) {
            setTotalPrice(sumPrices, shippingprice, "#total-price");
        }
    })

    $(document).on("click", ".minus", function () {
        var idminus = $(this).attr("id").split("-");
        var countitem = parseInt($("#proCount-" + idminus[1]).text());
        countitem = countitem - 1;

        var index = getIndexWithPropertyListOBJ(listofcartObj, "proPKID", parseInt(idminus[1]));

        if (countitem >= 1) {
            $("#proCount-" + idminus[1]).text(countitem);
            listofcartObj[index].proCount = countitem;
            //console.log(listofcartObj);
            var sumlist = sumoflistcart(listofcartObj, 'proCount', 'proPrice');
            sumPrices = sumlist[0].sumPrices;
            $("#sum-prices").text(sumlist[0].sumPrices);
            $(".buy-basket-count").text(sumlist[0].sumItems);

            buybasketclass.resetFromCartList(listofcartObj);
        }
        else {
            $("#cart-" + idminus[1]).remove();

            listofcartObj.splice(index, 1);
            //console.log(listofcartObj);

            var sumlist = sumoflistcart(listofcartObj, 'proCount', 'proPrice');
            sumPrices = sumlist[0].sumPrices;

            $("#sum-prices").text(sumlist[0].sumPrices);
            $(".buy-basket-count").text(sumlist[0].sumItems);

            buybasketclass.resetFromCartList(listofcartObj);
        }

        if (selectedShipping) {
            setTotalPrice(sumPrices, shippingprice, "#total-price");
        }

    })

    $(document).on("click", ".pluse", function () {
        var idpluse = $(this).attr("id").split("-");
        var countitem = parseInt($("#proCount-" + idpluse[1]).text());
        countitem = countitem + 1;
        var index = getIndexWithPropertyListOBJ(listofcartObj, "proPKID", parseInt(idpluse[1]));
        if (countitem >= 4) {
            
            Swal.fire({
                text: "موجودی فروشگاه کافی نیست",
                icon: "error"
            });
        } else {
            $("#proCount-" + idpluse[1]).text(countitem);

            listofcartObj[index].proCount = countitem;
            //console.log(listofcartObj);
            var sumlist = sumoflistcart(listofcartObj, 'proCount', 'proPrice');
            sumPrices = sumlist[0].sumPrices;
            $("#sum-prices").text(sumlist[0].sumPrices);
            $(".buy-basket-count").text(sumlist[0].sumItems);

            buybasketclass.resetFromCartList(listofcartObj);
        }

        if (selectedShipping) {
            setTotalPrice(sumPrices, shippingprice, "#total-price");
        }

    })
});