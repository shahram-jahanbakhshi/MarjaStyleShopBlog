

function getIndexWithPropertyListOBJ(ListOBJ, Property, PropertyValue) {
    var Index = -1;
    for (var i = 0; i < ListOBJ.length; i++) {
        if (ListOBJ[i][Property] === PropertyValue) {
            Index = i;
        }
    }

    return Index;
}

function createListOfCartOBJ(buybasketObj, latestProducts) {
    let listofcartObj = [];

    for (var i = 0; i < buybasketObj.length; i++) {
        var index = getIndexWithPropertyListOBJ(latestProducts, "pkID", buybasketObj[i].proPKID);
        listofcartObj.push({
            proPKID: buybasketObj[i].proPKID, proCount: buybasketObj[i].count, proName: latestProducts[index].Name,
            proPrice: latestProducts[index].Price, proimage: latestProducts[index].Image
        })
    }

    return listofcartObj;
}

class ManageBuyBasket {
    constructor(localStorageName, seperatorChar) {
        this.Name = localStorageName;
        this.seperatorChar = seperatorChar;
    }

    getListofItems() {
        if (localStorage.getItem(`${this.Name}`) == null) {
            return null;
        }
        else {

            return localStorage.getItem(`${this.Name}`).split(`${this.seperatorChar}`).map(num => parseInt(num));
        }
    }

    getNumberofItems() {
        if (this.getListofItems() == null) {
            return -1;
        }
        else {
            return this.getListofItems().length;
        }

    }

    setItems(newvalue) {
        if (localStorage.getItem(`${this.Name}`) == null) {
            localStorage.setItem(`${this.Name}`, newvalue);
        }
        else {
            localStorage.setItem(`${this.Name}`, localStorage.getItem(`${this.Name}`) + `${this.seperatorChar}` + newvalue);
        }
    }

    updateBuyBasketInView(attributeName, attributeType) {
        let updated = false;
        switch (attributeType) {
            case 'id':
                if (localStorage.getItem(`${this.Name}`) == null) {
                    $("#" + attributeName).text("");
                }
                else {

                    $("#" + attributeName).text(this.getNumberofItems());
                }
                updated = true;
                break;
            case 'class':
                if (localStorage.getItem(`${this.Name}`) == null) {
                    $("." + attributeName).text("");
                }
                else {

                    $("." + attributeName).text(this.getNumberofItems());
                }
                updated = true;
                break;
        }

        return updated;
    }

    convertList2OBJ() {

        const intBuyBasket = this.getListofItems();


        // Define an array to hold objects
        let listOfObjects = [];
        listOfObjects.push({ proPKID: intBuyBasket[0], count: 1 });
        for (var i = 1; i < intBuyBasket.length; i++) {
            var newproPKID = intBuyBasket[i];
            var existproPKID = false;
            for (var j = 0; j < listOfObjects.length; j++) {
                if (newproPKID == listOfObjects[j].proPKID) {
                    listOfObjects[j].count = listOfObjects[j].count + 1;
                    existproPKID = true;
                }
            }
            if (!existproPKID) {
                listOfObjects.push({ proPKID: intBuyBasket[i], count: 1 });
            }
        }

        return listOfObjects;
    }

    resetFromCartList(listofcartObj) {
        localStorage.removeItem(`${this.Name}`);
        for (var i = 0; i < listofcartObj.length; i++) {
            for (var j = 1; j <= listofcartObj[i].proCount; j++) {
                this.setItems(listofcartObj[i].proPKID);
            }
        }
    }

}


function sumoflistcart(list, proCount, proPrice) {
    var sumoflist = [];
    var sumprice = 0;
    var sumitems = 0;
    for (var i = 0; i < list.length; i++) {
        sumprice = sumprice + list[i][proCount] * list[i][proPrice];
        sumitems = sumitems + list[i][proCount];
    }
    sumoflist.push({ sumPrices: sumprice, sumItems: sumitems });
    return sumoflist;
}

function removefromCartList(listofcartObj, IDvalue) {
    var index = getIndexWithPropertyListOBJ(listofcartObj, "proPKID", IDvalue);

    listofcartObj.splice(index, 1);

}

function setTotalPrice(sumPrices, shippingprice,tagId) {
    var totalprice = sumPrices + shippingprice;
    $(tagId).empty();
    $(tagId).text(totalprice);
}

