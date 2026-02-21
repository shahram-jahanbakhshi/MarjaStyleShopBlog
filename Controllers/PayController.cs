using MarjaStyleShopBlog.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Mvc;

namespace hardworker.Controllers
{
    public class PayController : Controller
    {
        public class GetTransIDItems
        {
            public string status { get; set; }
            public string transid { get; set; }
        }
        public class GetTransIDError
        {
            public string status { get; set; }
            public string code { get; set; }
        }

        public class VarrifyItems
        {
            public string status { get; set; }
            public string code { get; set; }
        }

        Entities context = new Entities();
        private string GatewaySend = "https://panel.aqayepardakht.ir/api/v2/create";
        private string GatewayResult = "https://panel.aqayepardakht.ir/api/v2/verify";

        private string pin = "sandbox";
       
        private new string Redirect = "https://marja-style.ir/pay/CallBack";



        [HttpPost]
        [ActionName("submit")]
        [ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<ActionResult> SubmitAsync(string amount, string factornum)
        {
           

            try
            {

                using (HttpClient client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
                    {
                        { "pin", pin },
                        { "amount", amount },
                        { "callback", Redirect },
                        { "invoice_id", factornum },
                    };

                    var content = new FormUrlEncodedContent(values);

                    HttpResponseMessage response = await client.PostAsync(GatewaySend, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseString = await response.Content.ReadAsStringAsync();

                        GetTransIDItems transIdresult = JsonConvert.DeserializeObject<GetTransIDItems>(responseString);

                        return Json(new { message = "https://panel.aqayepardakht.ir/startpay/sandbox/" + transIdresult.transid, getTransID = true, JsonRequestBehavior.AllowGet });
                    }
                    else
                    {
                        string responseString = await response.Content.ReadAsStringAsync();

                        GetTransIDError transIdError = JsonConvert.DeserializeObject<GetTransIDError>(responseString);

                        //return View();
                        //int error = int.Parse(responseString);
                        return Json(new { message = transIdError.code, getTransID = false, JsonRequestBehavior.AllowGet });
                    }
                }
            }
            catch (Exception ex)
            {
                //return View();
                return Json(new { message = ex.Message, getTransID = "fail", JsonRequestBehavior.AllowGet });
            }
            //return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionName("CallBack")]
        public async System.Threading.Tasks.Task<ActionResult> CallBackAsync()
        {
            try
            {
                
                if (int.Parse(Request.Form["status"])==1)//!string.IsNullOrEmpty(Request.Form["transid"])
                {
                    ViewBag.PayStatuse = 1;
                    var invoceid = int.Parse(Request.Form["invoice_id"]);
                    
                    var invoceprice = context.View_InvocePrice.Where(x => x.invoiceNumber == invoceid).Select(x =>
                          new { count = x.countProduct, price = x.Price }).ToList();
                    int tprice = 0;
                    foreach(var i in invoceprice)
                    {
                        tprice = tprice + i.count * int.Parse(i.price);
                    }

                    try
                    {
                        using (HttpClient client = new HttpClient())
                        {
                            var values = new Dictionary<string, string>
                        {
                            { "pin", pin },
                            { "amount", tprice.ToString() },
                            { "transid", Request.Form["transid"].ToString() },
                        };

                            var content = new FormUrlEncodedContent(values);

                            HttpResponseMessage response = await client.PostAsync(GatewayResult, content);
                            string responseString = await response.Content.ReadAsStringAsync();
                            VarrifyItems varifyitems = JsonConvert.DeserializeObject<VarrifyItems>(responseString);
                           
                            var pay = context.tbl_Invoice.Where(x => x.invoiceNumber == invoceid).ToList();

                            foreach (var p in pay)
                            {
                                p.varifyStatuse = varifyitems.status;
                                p.varifyCode = int.Parse(varifyitems.code);
                                p.transID = Request.Form["transid"].ToString();
                                p.tracking_number = Request.Form["tracking_number"].ToString();
                                p.cardNumber = Request.Form["cardnumber"].ToString();
                            }

                            ViewBag.VarifyStatuse = varifyitems.status;
                            ViewBag.VarifyCode = varifyitems.code;
                            ViewBag.message = new string[] { "پرداخت با موفقیت انجام شد" };
                        }
                    }
                    catch (Exception ex)
                    {

                        return Json(new { message = ex.Message }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    ViewBag.PayStatuse = 0;
                    ViewBag.VarifyCode = 0;
                    ViewBag.message = new string[] { "عملیات پرداخت ناموفق بود" };
                }
                return View();
            }
            catch (Exception ex)
            {
                return Json(new { message = ex.Message, getTransID = "fail", JsonRequestBehavior.AllowGet });
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Error(string a)
        {
            ViewBag.Message = a;
            return View();
        }




        public ActionResult Invoice(string invoiceCode)
        {
            if (string.IsNullOrEmpty(invoiceCode))
                ViewBag.ShowImage = "0";
            else
            {
                ViewBag.ShowImage = "1";
                ViewBag.InvoiceCode = invoiceCode.Trim();
            }
            return View();
        }
        [HttpPost]
        public ActionResult SearchFile(string invoiceCode)
        {
            if (!Request.IsAjaxRequest())
                return Json(false);
            var relativePath = "~/UploadedImages/" + invoiceCode + ".jpg";
            var absolutePath = HttpContext.Server.MapPath(relativePath);
            return Json(System.IO.File.Exists(absolutePath));
        }
    }
}
