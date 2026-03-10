using CCA.Util;
using LG_Customer.Models;
using LG_CustomerDataHelper;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Web.Mvc;


namespace LG_Customer.Controllers
{

    public class PaymentController : Controller
    {
        private readonly ODbHelper _IODbHelper;
        string orderid = "";
        string amount;
        string tracking_ids = "";
        string bank_ref = "";
        DateTime TRANS_DATE = DateTime.Now;
        string format = "dd/MM/yyyy HH:mm:ss";
        string AMOUNT = "";
        string encdata = "";
        public PaymentController()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }

        public ActionResult Index()
        {
            try
            {
                //string HashData = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["HashValue"]);
                string message = "";
                CCACrypto ccaCrypto = new CCACrypto();
                string workingKeys = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["workingkey"].ToString());//put in the 32bit alpha numeric key in the quotes provided here 	
                                                                                                                                      // ViewBag.encdata = Request.Form["encResp"];
              //  string encResponse = ccaCrypto.Decrypt("798d8a2305d05117fb80f9c925833e14a07539033c170baea39af8129d530cae75ef98378c237d149409c38d316c536c4f95d0304e9a5107dfd4d60c2f38c583bb56a4f9d735a22f233db23cf50f01902ff61a99d9a279b66c25354e2dedd0930425f9e04d0f7b93716531ff672e233c1df800bc1b22b62606cd07b96c0df56de08e8925a14a4ed6cb91b00ab3354c6ac7364786948c591035bd57c15549caa9e75acc149d4080d8e9eaf71995ef6cfcfccd423d0c29024c714d629d8aea601c0406ca4708b3d693267681afcb2ca1fedd15bb952b291bf4ebb33565d2b8f475eac589dd970ed305a2a47890b167805d84230d08bc6c2ed024209944faeacbf2c1ee70403de25d3599b65053d741393c61c26bd4c57bab24b2275efac706a568c1c838b5f77e4b4ab1ba7346e4091b06c79d4bbecae115b7fbadb582bba79744ebdb15550e2a47c33aa0083084e4b0311b10a2b1bde4c1951f354a8f650be1eda0bee4f3728fd4f08a3fef2a1ec90dc3aa9afcec4bc3f58bb69d0e779181874cd7575208cbca6e2a71d2f8b316ff7c210a3496a2b84ee51d8fcb108d697141e04488b3a492b4c659a9a0b23b90dd3798050049cd5488f8f37629ddd83be2341b4ea74cabd1e86c392b361a02dc0799f16fbe8f463b95ed72cdb08535c9b566215db99c69cb2e5bdc50d29e88e017e5616be2cb8d71bb9a40025bc608926082303a3d1f3e593da648be987ef56aa515245aa4d934df2775c84c18c9d2a601d1fb12b16ca73cb1e039bd53b0831eaf33b82028f4dc6b2a02eb989ee1555eb11a63887b2687dc917bb6d2165ca4779c0ab6d441f2a0d3fba27a7088ac9ab4c1b68c95c2bb1e49f463b1b66fe96163ba7bbd2cadc707bd37165d34f8e463a4622e17d92db515cf153c9a8636409d07d441f222d8dcb7a6c92d16c54aeb1acc83a7161430519495e2d3bb4f9e68723eeb11c0f3a2417fb335cb92fffddaa16b973dbf8f2d9a767c5252fd8007f8e543c63e77", workingKeys);
               string encResponse = ccaCrypto.Decrypt(Request.Form["encResp"], workingKeys);

                NameValueCollection Params = new NameValueCollection();
                string[] segments = encResponse.Split('&');
                string secureHash = "";

                foreach (string seg in segments)
                {
                    string[] parts = seg.Split('=');
                    if (parts.Length > 0)
                    {

                        if (parts[0].Trim() != "")
                        {
                            string Key = parts[0].Trim();
                            string Value = parts[1].Trim();
                            Params.Add(Key, Value);
                            if (Key == "order_id")
                            {
                                orderid = Value;
                            }
                            if (Key == "amount")
                            {
                                amount = Value;

                            }
                            if (Key == "tracking_id")
                            {
                                tracking_ids = Value;
                            }



                        }

                    }
                }

                if (orderid != "")
                {
                    OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("p_order_id",orderid)
                   };
                    var returnCode = string.Empty;
                    var datatable1 = _IODbHelper.ExecuteDataSet("LGCA_HDFC_PAY_ISORDER_EXISTS", oracleParam);
                    returnCode = Convert.ToString(datatable1.Tables[1]);
                    message = Convert.ToString(datatable1.Tables[2]);
                    var order_ids = ""; var request_amount = ""; var tracking_id = ""; var pay_status = "";
                    if (returnCode == "1")
                    {
                        var item = datatable1.Tables[0].Rows[0];
                        order_ids = Convert.ToString(item.Field<string>("order_id"));
                        request_amount = Convert.ToString(item.Field<decimal>("request_amount"));
                        tracking_id = Convert.ToString(item.Field<string>("tracking_id"));
                        pay_status = Convert.ToString(item.Field<string>("pay_status"));


                    }//|| Convert.ToInt32(request_amount.Trim()) != Convert.ToInt32(amount.Trim())
                    if (orderid.Trim() != order_ids.Trim()  || pay_status.Trim() != "0")
                    {
                        ViewBag.result = "Failed";                      
                        return View();
                    }
                    ViewBag.orderid = orderid.Trim();
                }
                string order_id = "";
                PaymentModel objPay = new PaymentModel();
                List<GetValues> _GetValues = new List<GetValues>();
                List<PaymentModel> payList = new List<PaymentModel>();
                for (int i = 0; i < Params.Count; i++)
                {
                    // Response.Write(Params.Keys[i] + " = " + Params[i] + "<br>");
                    GetValues _GV = new GetValues();
                    //if (Params.Keys[i] == "order_id" || (Params.Keys[i] == "amount"))
                    //{
                    //    Response.Write(Params.Keys[i] + " = " + Params[i] + "<br>");
                    //}

                    _GV.Header = Params.Keys[i];
                    _GV.Values = Params[i];
                    _GetValues.Add(_GV);

                }
                List<string> headers = new List<string>();
                List<string> values = new List<string>();
                foreach (GetValues _gv in _GetValues)
                {
                    //headers.Add(_gv.Header);
                    //values.Add(_gv.Values);

                    if (order_id == "")
                    {

                        OracleParameter[] oracleParam = new OracleParameter[]
                        { new OracleParameter("p_order_id",Convert.ToString(orderid)),
                    new OracleParameter("p_column", Convert.ToString(_gv.Header)),
                    new OracleParameter("p_value",Convert.ToString(_gv.Values)),
                    new OracleParameter("p_type",Convert.ToInt32(0))

                        };
                        var returnCode = string.Empty;
                        var datatable = _IODbHelper.ExecuteDataSet("LGCA_HDFC_PAYMENTGATWAY", oracleParam);
                        order_id = Convert.ToString(orderid);

                    }

                    else
                    {
                        OracleCommand command = new OracleCommand();
                        if (Convert.ToString(_gv.Header) == "order_status")
                        {
                            message = Convert.ToString(_gv.Values);
                        }
                        if (Convert.ToString(_gv.Header) == "bank_ref_no")
                        {
                            bank_ref = Convert.ToString(_gv.Values);
                        }
                        if (Convert.ToString(_gv.Header) == "trans_date")
                        {
                            DateTime dTime = DateTime.ParseExact(_gv.Values, format, CultureInfo.InvariantCulture);
                            TRANS_DATE = dTime;
                        }
                        if (Convert.ToString(_gv.Header) == "amount")
                        {
                            AMOUNT = Convert.ToString(_gv.Values); ;
                        }

                        OracleParameter[] oracleParam = new OracleParameter[]
                        {
                         new OracleParameter("p_order_id",Convert.ToString(orderid)),
                         new OracleParameter("p_column" , Convert.ToString(_gv.Header)),
                         new OracleParameter("p_value", Convert.ToString(_gv.Values)),
                         new OracleParameter("p_type",Convert.ToInt32(1))
                        };
                        var returnCode = string.Empty;
                        var datatable = _IODbHelper.ExecuteDataSet("LGCA_HDFC_PAYMENTGATWAY", oracleParam);
                        returnCode = Convert.ToString(datatable.Tables[1]);
                        //message = Convert.ToString(datatable.Tables[2]);
                    }

                }
                //ViewBag.HeaderItems = headers;
                //ViewBag.ValueItems = values;
                //return View();
                
                OracleParameter[] oracleParams = new OracleParameter[]
                {
                  new OracleParameter("p_order_id",Convert.ToString(orderid)),
                  new OracleParameter("p_merchant_id",Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["merchant_id"].ToString())),
                  new OracleParameter("p_AccessCode",Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["strAccessCode"].ToString())),
                  new OracleParameter("p_workingkey",Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["workingkey"].ToString())),
                };
                var datatables = _IODbHelper.ExecuteDataSet("LGCA_HDFC_TO_PINE", oracleParams);
                ViewBag.result = message;
                ViewBag.refno = bank_ref;
                ViewBag.amount = AMOUNT;
                ViewBag.dateon = TRANS_DATE.ToString("dd MMMM yyyy HH:mm:ss");
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.result = ex.Message;
                ViewBag.refno = "0";
                return View();
            }
        }



    }
}