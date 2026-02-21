//$.post("/Home/getAllProducts")

//    .done(function (res) {

//    })
//    .fail(function () {

//    })
//    .always(function () {

//    });

$(document).ready(function () {
    var buybasketclass = new ManageBuyBasket('buyBasket', ',');

    if (!buybasketclass.updateBuyBasketInView('buy-basket-count', 'id')) {
        console.log('undefined attribute type');
    }
    

    $(".addtocart").on("click", function (e) {
        
        var latestProID = $(this).attr("id").split("-");
        //alert(latestProID[1]);
        
        buybasketclass.setItems(latestProID[1]);

        if (!buybasketclass.updateBuyBasketInView('buy-basket-count', 'id')) {
            console.log('undefined attribute type');
        }
        
    });

    $("#shop-cart").click(function (e) {
        var basketLocal = localStorage.getItem("buyBasket");

        if (basketLocal == null) {
            let timerInterval;
            Swal.fire({
                title: "سبد خرید شما خالی است",
                //html: "I will close in <b></b> milliseconds.",
                timer: 2000,
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                    const timer = Swal.getPopup().querySelector("b");
                    timerInterval = setInterval(() => {
                        timer.textContent = `${Swal.getTimerLeft()}`;
                    }, 100);
                },
                willClose: () => {
                    clearInterval(timerInterval);
                }
            }).then((result) => {
                /* Read more about handling dismissals below */
                if (result.dismiss === Swal.DismissReason.timer) {
                    console.log("I was closed by the timer");
                }
            });
        } else {
            window.location.href = "/Home/shopcart";
        }

        
    });

    
});
