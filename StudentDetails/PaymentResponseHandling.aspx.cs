using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;
using System.Threading;

public partial class StudentDetails_PaymentResponseHandling : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        try
        {
            OperationClass operation = new OperationClass();
            string hash = string.Empty;
            string[] keys = Request.Form.AllKeys;
            Array.Sort(keys);
            string hash_string = string.Empty;
            hash_string = ConfigurationManager.AppSettings["SALT"];
            foreach (string hash_var in keys)
            {
                if (Request.Form[hash_var] != "" && hash_var != "hash")
                {
                    hash_string = hash_string + '|';
                    hash_string = hash_string + Request.Form[hash_var];
                }
            }
            hash = Generatehash512(hash_string).ToUpper();         //generating hash
            // Response.Write(Request.Form);
            string b = Request.Form["hash"];
            if (Request.Form["hash"] == hash)
            {

                string payment_channel = Request.Form["payment_channel"];

                string TransactionID = Request.Form["transaction_id"];
                string OrderID = Request.Form["order_id"];
                string PaymentTime = Request.Form["payment_datetime"];
                string ResponseCode = Request.Form["response_code"];
                string ResponseMesage = Request.Form["response_message"];
                string Phone = Request.Form["response_message"];
                string sanketbane = Request.Form["udf1"];
                string Status = "";
                HttpContext.Current.Session["Transationid"] = TransactionID;
                HttpContext.Current.Session["idddd"] = ResponseCode;

                string inputFormat = PaymentTime;
                DateTime date = new DateTime();

                date = DateTime.ParseExact(PaymentTime, "yyyy-MM-dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                PaymentTime = date.ToString("dd/MM/yyyy");

                HttpContext.Current.Session["date"] = PaymentTime;
                HttpContext.Current.Session["sucessss"] = payment_channel;
                HttpContext.Current.Session["phonemsg"] = Phone;
                //Label3.Text = "The server timed out waiting for 5sec the request to click to Submit buttion";
                if (Request.Form["response_code"] == "0")
                {
                    operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set ProfileStatus=6 where UserId='{0}'", sanketbane));
                    operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set startingamount='100.00', startingamounttransactionid='{1}' where UserId='{0}' ", sanketbane, TransactionID));
                    //Response.Write("Transaction is Successful");
                    Label1.Text = "Transaction is Successful";
                    Label2.Text = "<span style='padding-left:10px;'> Your Transaction ID was : " + TransactionID + "</span> <span style='padding-left:40px;'>Applicant No: OA" + sanketbane + "</span><br /> <span style='padding-left:10px;'>Application Form No.: DSOA" + sanketbane + "</span><br /><br /><span style='padding-left:50px; font-size:20px;'>Please logout and then login again for download Your Application Form.</span>";
                    Status = "Successful";
                }
                else if (Request.Form["response_code"] != "0")
                {

                    //Response.Write("Transaction is unsuccessful");
                    Label1.Text = "Transaction is failed!";
                    Label2.Text = "Your Transaction ID was :" + TransactionID;
                    Status = "Unsuccessful";
                }
                else
                {
                    string response_message = Request.Form["response_message"];
                    int startIndex = response_message.IndexOf(" - ") + 2;
                    int length = response_message.Length - startIndex;
                    response_message = response_message.Substring(startIndex, length);
                    //Response.Write("Correct the below error <br />");
                    Label1.Text = "Transaction is Unsuccessful";
                    Label2.Text = "Your Transaction ID was :" + TransactionID;
                    Status = "Unsuccessful";

                    //Response.Write(response_message);
                }

                SaveData(TransactionID, OrderID, PaymentTime, ResponseCode, ResponseMesage, Status, sanketbane);
            }

            else
            {
                Response.Write("Hash value did not matched");
            }
        }

        catch (Exception ex)
        {
            Response.Write("<span style='color:red'>" + ex.Message + "</span>");

        }

    }

    public string Generatehash512(string text)
    {

        byte[] message = Encoding.UTF8.GetBytes(text);

        UnicodeEncoding UE = new UnicodeEncoding();
        byte[] hashValue;
        SHA512Managed hashString = new SHA512Managed();
        string hex = "";
        hashValue = hashString.ComputeHash(message);
        foreach (byte x in hashValue)
        {
            hex += String.Format("{0:x2}", x);
        }
        return hex;

    }


    public static void SaveData(string TransactionID, string OrderID, string PaymentTime, string ResponseCode, string ResponseMesage, string Status, string sanketbane)
    {
        OperationClass operation = new OperationClass();
        HttpCookie fathercookie = HttpContext.Current.Request.Cookies["myCookie"];
        operation.ExecuteScalar4Command(string.Format(@"update tbl_PaymentGatewayDetails set TransactionID='{0}',ResponseCode='{1}',ResponseMessage='{2}',Status='{3}',
ConfirmationON='{4}',ConfirmationDate=getdate() ,StudentCode='{6}' where OrderID='{5}' and AcadmicYear=1 ", TransactionID, ResponseCode, ResponseMesage,
                                                                                                             Status, PaymentTime, OrderID,
sanketbane, HttpContext.Current.Session["Acadmicyear"]));

    }
}