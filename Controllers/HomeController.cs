using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MarjaStyleShopBlog.Models;
using System.Text;
using System.Web.Security;
using System.Globalization;
using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading;

namespace MarjaStyleShopBlog.Controllers
{

    public class HomeController : Controller
    {

        public class ViewModel
        {
            public int pkID { get; set; }
            public string Name { get; set; }
            public string Price { get; set; }
            public string Image { get; set; }
            public int fkCategory { get; set; }

        }
        public class Itemm
        {

            public int proPKID { get; set; }
            public int count { get; set; }
        }
        public class Listbuybasket
        {
            public List<Itemm> buybasketObj { get; set; }
        }
        public class TotalPrice
        {
            public List<PayItems> payBuyBasket { get; set; }
        }
        public class PayItems
        {
            public int totalPrice { get; set; }
            public string Name { get; set; }
        }


        Entities context = new Entities();



        // GET: Home
        public ActionResult Index()
        {
            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
            if (cookieObject == null)
            {
                // ---Create cookie object and pass name of the cookie and value to be stored.
                HttpCookie firstcookie = new HttpCookie("LoginStatuse", "-1");
                firstcookie.Values["ValidPassword"] = "-1";
                //---- Set expiry time of cookie.
                firstcookie.Expires.AddDays(7);
                //---- Add cookie to cookie collection.
                Response.Cookies.Add(firstcookie);
            }
            

            var allProducts = context.tbl_AllProducts.Select(x => new ViewModel
            {
                pkID = x.pkID,
                Name = x.Name,
                Price = x.Price,
                Image = x.Image,
                fkCategory = x.fkCategory

            }).ToList();
            int fklang = 1;
            string langg = Request.Cookies["lang"].Value.ToString();
            if (langg == "fa")
            {
                fklang = 2;
            }
            //manage contents
            var mainbannercontents = context.tbl_MainBannerContents.ToList();

            ViewBag.mainbanner_text_1 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_1" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_text_2 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_2" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_text_3 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_3" && x.fkLang == fklang)).
               Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_img_1 = mainbannercontents.Where(x => x.tagId == "mainbanner_img_1").
                Select(x => x.tagValue).SingleOrDefault();
            var latestmencontent = context.tbl_LatestMenContent.ToList();
            ViewBag.latestmen_text_1 = latestmencontent.Where(x => (x.tagId == "latestmen_text_1" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.latestmen_text_2 = latestmencontent.Where(x => (x.tagId == "latestmen_text_2" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            return View(allProducts);
        }

        public ActionResult perIndex()
        {
            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
            if (cookieObject == null)
            {
                // ---Create cookie object and pass name of the cookie and value to be stored.
                HttpCookie firstcookie = new HttpCookie("LoginStatuse", "-1");
                firstcookie.Values["ValidPassword"] = "-1";
                //---- Set expiry time of cookie.
                firstcookie.Expires.AddDays(7);
                //---- Add cookie to cookie collection.
                Response.Cookies.Add(firstcookie);
            }

            var allProducts = context.tbl_AllProducts.Select(x => new ViewModel
            {
                pkID = x.pkID,
                Name = x.Name,
                Price = x.Price,
                Image = x.Image,
                fkCategory = x.fkCategory

            }).ToList();

            int fklang = 1;
            string langg = Request.Cookies["lang"].Value.ToString();
            if (langg == "fa")
            {
                fklang = 2;
            }
            //manage contents
            var mainbannercontents = context.tbl_MainBannerContents.ToList();

            ViewBag.mainbanner_text_1 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_1" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_text_2 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_2" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_text_3 = mainbannercontents.Where(x => (x.tagId == "mainbanner_text_3" && x.fkLang == fklang)).
               Select(x => x.tagValue).SingleOrDefault();

            ViewBag.mainbanner_img_1 = mainbannercontents.Where(x => x.tagId == "mainbanner_img_1").
                Select(x => x.tagValue).SingleOrDefault();

            var latestmencontent = context.tbl_LatestMenContent.ToList();

            ViewBag.latestmen_text_1 = latestmencontent.Where(x => (x.tagId == "latestmen_text_1" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();

            ViewBag.latestmen_text_2 = latestmencontent.Where(x => (x.tagId == "latestmen_text_2" && x.fkLang == fklang)).
                Select(x => x.tagValue).SingleOrDefault();



            return View(allProducts);
        }

        public ActionResult chnglang()
        {
            try
            {
                string langg = Request.Cookies["lang"].Value.ToString();
                switch (langg)
                {
                    case "en":
                        langg = "fa";
                        break;

                    case "fa":
                        langg = "en";
                        break;

                }

                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(langg);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(langg);
                Response.Cookies["lang"].Value = langg;
                Response.Cookies["lang"].Expires = DateTime.Now.AddDays(365);
                //statuse = 1;
                //return Json(new { statuse = statuse, message = "" }, JsonRequestBehavior.AllowGet);
                if (langg == "en")
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("perIndex");
                }
                

            }
            catch(Exception ex)
            {
                return Json(new { message = ex.Message},JsonRequestBehavior.AllowGet);
            }



           
        }

        public ActionResult shopcart()
        {
            return View();
        }

        [HttpPost]
        public ActionResult getLatestPro()
        {
            var latestPro = context.tbl_AllProducts.Select(x => new { x.pkID, x.Name, x.Image, x.Price, x.fkCategory }).ToList();
            return Json(latestPro, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult getShipping()
        {

            var shipping = context.tbl_Shipping.Select(x => new { x.pkID, x.deliveryLocation, x.deliveryPrice }).ToList();
            return Json(shipping, JsonRequestBehavior.AllowGet);
        }
        public ActionResult receipt()
        {
            return View();
        }

        public ActionResult login()
        {

            return View();
        }
        public ActionResult newlogin()
        {

            return View();
        }

        [HttpPost]
        [ActionName("sendvarifysmscus")]
        //[ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<ActionResult> SubmitAsync(string resiverphone)
        {
            try
            {

                Random random = new Random();
                int codeint = random.Next(10000, 100000);
                string textsms = "به مرجا استایل خوش آمدید" + "\n کد تایید شما: " + codeint + "\n marja-style.ir";

                if (resiverphone == null)
                {
                    Response.Redirect("~/Home/newlogin");
                    return Json("ok", JsonRequestBehavior.AllowGet);
                }
                else
                {
                   
                    var customerHandler = context.tbl_Customers.Where(x => x.customerPhone == resiverphone).SingleOrDefault();
                   
                    if (customerHandler == null)
                    {
                        var newCustomer = new tbl_Customers();
                        newCustomer.customerPhone = resiverphone;
                        newCustomer.varifyCode = codeint;

                        context.tbl_Customers.Add(newCustomer);
                        context.SaveChanges();
                                    
                    }
                    else
                    {
                        customerHandler.varifyCode = codeint;
                        context.SaveChanges();
                        
                    }

                   
                   
                }

                using (HttpClient client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
                    {
                        { "op", "send" },
                        { "uname", "09178213593" },
                        { "pass", "ShahramF@raz6881" },
                        { "message", textsms },
                        {"to" , resiverphone},
                        {"from","+983000505" }

                    };

                    var content = new FormUrlEncodedContent(values);

                    HttpResponseMessage response = await client.PostAsync("http://ippanel.com/services.jspd", content);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseString = await response.Content.ReadAsStringAsync();

                        string[] sendresult = JsonConvert.DeserializeObject<string[]>(responseString);

                        return Json(new { code = sendresult[0], content = sendresult[1], JsonRequestBehavior.AllowGet });
                    }
                    else
                    {
                        string responseString = await response.Content.ReadAsStringAsync();

                        string[] sendresult = JsonConvert.DeserializeObject<string[]>(responseString);

                        return Json(new { code = sendresult[0], content = sendresult[1], JsonRequestBehavior.AllowGet });
                    }
                }
            }
            catch (Exception ex)
            {
                //return View();
                return Json(new { code = "-1", content = ex.Message, JsonRequestBehavior.AllowGet }); ;
            }
        }


        [HttpPost]
        //[ValidateAntiForgeryToken]

        public ActionResult loginusesms(string varifycode, string customerPhone)
        {

            try
            {
                int intvarifycode = int.Parse(varifycode);

                if (customerPhone == null)
                {
                    Response.Redirect("~/Home/newlogin");
                    return Json("ok", JsonRequestBehavior.AllowGet);
                }
                else
                {
                   
                    int loginStatuse = -1;
                    var customerHandler = context.tbl_Customers.Where(x => x.customerPhone == customerPhone).SingleOrDefault();

                    if (customerHandler == null)
                    {
                        Response.Redirect("~/Home/newlogin");
                        return Json("ok", JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        if (customerHandler.varifyCode == intvarifycode)
                        {
                            loginStatuse = 1;
                            //loginMessage = "ورود با موفقیت انجام شد!";

                            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                            cookieObject.Values["ValidPassword"] = "1";
                            //---- Set expiry time of cookie.
                            cookieObject.Expires.AddDays(7);
                            //---- Add cookie to cookie collection.
                            Response.Cookies.Add(cookieObject);
                        }
                        else
                        {
                            loginStatuse = 2;
                            //loginMessage = "رمز عبور اشتباه است!";

                            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                            cookieObject.Values["ValidPassword"] = "2";
                            //---- Set expiry time of cookie.
                            cookieObject.Expires.AddDays(7);
                            //---- Add cookie to cookie collection.
                            Response.Cookies.Add(cookieObject);


                        }
                    }

                    if (loginStatuse == 0 || loginStatuse == 1)
                    {
                        var cookieText = Encoding.UTF8.GetBytes(customerHandler.pkID.ToString());
                        var encryptedValue = Convert.ToBase64String(MachineKey.Protect(cookieText, "ProtectCookie"));

                        // ---Create cookie object and pass name of the cookie and value to be stored.
                        HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                        cookieObject.Values["CustomerID"] = encryptedValue;
                        //---- Set expiry time of cookie.
                        cookieObject.Expires.AddDays(7);
                        //---- Add cookie to cookie collection.
                        Response.Cookies.Add(cookieObject);

                        //---- Decrypt Cookies:
                        //var bytes = Convert.FromBase64String(Request.Cookies["UserLogin"].Value);
                        //var output = MachineKey.Unprotect(bytes, "ProtectCookie");
                        //string result = Encoding.UTF8.GetString(output);
                        //--------------------------------------------------------------------------
                    }


                    return View();
                }

            }
            catch (Exception e)
            {
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]

        public ActionResult checklogin(string customerPassword, string customerPhone)
        {

            try
            {

                if (customerPassword == null || customerPhone == null)
                {
                    Response.Redirect("~/Home/login");
                    return Json("ok", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string loginMessage = "عملیات ورود|ثبت نام ناموفق بود!";
                    int loginStatuse = -1;
                    var customerHandler = context.tbl_Customers.Where(x => x.customerPhone == customerPhone).SingleOrDefault();

                    if (customerHandler == null)
                    {
                        var newCustomer = new tbl_Customers();
                        newCustomer.customerPhone = customerPhone;
                        newCustomer.customerPassword = customerPassword;

                        context.tbl_Customers.Add(newCustomer);
                        context.SaveChanges();
                        customerHandler = context.tbl_Customers.Where(x => x.customerPhone == customerPhone).SingleOrDefault();
                        loginStatuse = 0;
                        loginMessage = "ثبت نام با موفقیت انجام شد!";

                        HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                        cookieObject.Values["ValidPassword"] = "0";
                        //---- Set expiry time of cookie.
                        cookieObject.Expires.AddDays(7);
                        //---- Add cookie to cookie collection.
                        Response.Cookies.Add(cookieObject);

                    }
                    else
                    {
                        if (customerHandler.customerPassword == customerPassword)
                        {
                            loginStatuse = 1;
                            loginMessage = "ورود با موفقیت انجام شد!";

                            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                            cookieObject.Values["ValidPassword"] = "1";
                            //---- Set expiry time of cookie.
                            cookieObject.Expires.AddDays(7);
                            //---- Add cookie to cookie collection.
                            Response.Cookies.Add(cookieObject);
                        }
                        else
                        {
                            loginStatuse = 2;
                            loginMessage = "رمز عبور اشتباه است!";

                            HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                            cookieObject.Values["ValidPassword"] = "2";
                            //---- Set expiry time of cookie.
                            cookieObject.Expires.AddDays(7);
                            //---- Add cookie to cookie collection.
                            Response.Cookies.Add(cookieObject);


                        }
                    }

                    if (loginStatuse == 0 || loginStatuse == 1)
                    {
                        var cookieText = Encoding.UTF8.GetBytes(customerHandler.pkID.ToString());
                        var encryptedValue = Convert.ToBase64String(MachineKey.Protect(cookieText, "ProtectCookie"));

                        // ---Create cookie object and pass name of the cookie and value to be stored.
                        HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                        cookieObject.Values["CustomerID"] = encryptedValue;
                        //---- Set expiry time of cookie.
                        cookieObject.Expires.AddDays(7);
                        //---- Add cookie to cookie collection.
                        Response.Cookies.Add(cookieObject);

                        //---- Decrypt Cookies:
                        //var bytes = Convert.FromBase64String(Request.Cookies["UserLogin"].Value);
                        //var output = MachineKey.Unprotect(bytes, "ProtectCookie");
                        //string result = Encoding.UTF8.GetString(output);
                        //--------------------------------------------------------------------------
                    }


                    return View();
                }

            }
            catch (Exception e)
            {
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }

        }

        public string Decrypt(string EncryptedValue, string ProtectKey)
        {
            var bytes = Convert.FromBase64String(EncryptedValue);
            var output = MachineKey.Unprotect(bytes, ProtectKey);
            string result = Encoding.UTF8.GetString(output);

            return result;
        }

        public ActionResult getCustomerInfo()
        {
            try
            {
                // ---Create cookie object and pass name of the cookie and value to be stored.
                HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                var cusID = cookieObject.Values["CustomerID"];
                var cusPKID = Decrypt(cusID, "ProtectCookie");
                int cusPKIDint = int.Parse(cusPKID);
                var res = context.tbl_Customers.Where(x => x.pkID == cusPKIDint).Select(x => new
                {
                    pkID = x.pkID,
                    cusName = x.customerName,
                    cusFamily = x.customerFamily,
                    cusPhone = x.customerPhone,
                    cusPostal = x.customerPostalcode,
                    cusAddress = x.custumerAdress
                }).ToList();

                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult CompleteInfo(string cusname, string cusfamily, string cusaddress, string cuspostalcode)
        {
            try
            {
                // ---Create cookie object and pass name of the cookie and value to be stored.
                HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                var cusID = cookieObject.Values["CustomerID"];
                var cusPKID = Decrypt(cusID, "ProtectCookie");
                int cusPKIDint = int.Parse(cusPKID);


                var oldcustomer = context.tbl_Customers.Single(x => x.pkID == cusPKIDint);
                if (oldcustomer != null)
                {
                    // update now
                    oldcustomer.custumerAdress = cusaddress;
                    oldcustomer.customerPostalcode = cuspostalcode;
                    oldcustomer.customerName = cusname;
                    oldcustomer.customerFamily = cusfamily;

                    context.SaveChanges();
                }
                else
                {
                    // item does not exist in table. Handle as needed.
                }

                var res = context.tbl_Customers.Where(x => x.pkID == cusPKIDint).Select(x => new
                {
                    pkID = x.pkID,
                    cusName = x.customerName,
                    cusFamily = x.customerFamily,
                    cusPhone = x.customerPhone,
                    cusPostal = x.customerPostalcode,
                    cusAddress = x.custumerAdress
                }).ToList();

                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult setInvoice(string buybasket)
        {
            var statuse = -1;
            try
            {

                // ---Create cookie object and pass name of the cookie and value to be stored.
                HttpCookie cookieObject = Request.Cookies["LoginStatuse"];
                var cusID = cookieObject.Values["CustomerID"];
                var cusPKID = Decrypt(cusID, "ProtectCookie");
                int cusPKIDint = int.Parse(cusPKID);

                // ---Deserialize a  string JSON object into a List
                Listbuybasket listbuybaskett = JsonConvert.DeserializeObject<Listbuybasket>(buybasket);
                TotalPrice total = JsonConvert.DeserializeObject<TotalPrice>(buybasket);
                // ---Add a records to a table
                List<tbl_Invoice> records = new List<tbl_Invoice>();
                int factorNum = context.tbl_Invoice.Max(x => x.invoiceNumber);
                factorNum++;
                foreach (var item in listbuybaskett.buybasketObj) /*for(int i = 0; i < listbuybaskett.buybasketObj.Count; i++)*/
                {
                    tbl_Invoice ni = new tbl_Invoice();
                    ni.countProduct = item.count;
                    ni.fkProduct = item.proPKID;
                    ni.fkCustomer = cusPKIDint;
                    ni.invoiceNumber = factorNum;
                    records.Add(ni);
                }
                context.tbl_Invoice.AddRange(records);
                context.SaveChanges();
                statuse = 0;
                return Json(new { statuse = statuse, totalPrice = total.payBuyBasket[0].totalPrice, factorNum = factorNum }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }

        }
    }

}