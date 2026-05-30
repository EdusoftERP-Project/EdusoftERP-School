using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Text;
using System.Security.Cryptography;
using System.Configuration;

public partial class StudentDetails_OnlineStartingPayment : System.Web.UI.Page
{
    public string action = string.Empty;
    public string hash = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        //HttpCookie myCookie = Request.Cookies["myCookie"];

        //if (myCookie == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //}
        //else
        //{
        //    string STName = myCookie["stname"].ToString();
        //    string STId = myCookie["stid"].ToString();

        //    string STMobile = myCookie["stmobile"].ToString();

        //    HttpContext.Current.Session["Studentname"] = STName;
        //    HttpContext.Current.Session["StudentID"] = STId;

        //    HttpContext.Current.Session["mobilenumber"] = STMobile;
        //}
        HttpCookie myCookieOA = Request.Cookies["myCookieOA"];
        if (myCookieOA == null)
        {
            Response.Redirect("~/login.aspx", false);
        }
        else
        {
            string StudentnameOA = myCookieOA["StudentnameOA"].ToString();
            string StudentIDOA = myCookieOA["StudentIDOA"].ToString();
            string mobilenumberOA = myCookieOA["mobilenumberOA"].ToString();



            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = StudentnameOA;
            HttpContext.Current.Session["StudentID"] = StudentIDOA;
            HttpContext.Current.Session["mobilenumber"] = mobilenumberOA;

        }
    }

    [WebMethod]
    public static string StudentDetails()
    {
        string strReult = "";
        OperationClass operation = new OperationClass();

        HttpCookie myCookieOA = HttpContext.Current.Request.Cookies["myCookieOA"];

        //HardCode values are used when Data is not availble the values belongs to ARUNODAYA UNIVERSITY itself

        string query = string.Format(@"select top(1) a.lastname,b. name fathername, a.firstname, firstname+' '+fathername+' '+a.lastname 'NameOnForm',
TeliNo 'Phone',
percity 'CITY',perstate  
'Res_Address','INDIA' Country,
case when email is NULL then 'signumtechnology@gmail.com' else email end Email,
case when Percode is NULL then '400032' else Percode end as ZipCode from tbl_applicantdetails a ,tbl_FatherDetails b where 
a.studentuserid={0} and a.studentuserid=b.studentuserid", myCookieOA["StudentIDOA"]);

        DataTable detailsdt = operation.GetTable4Command(query);
        strReult = operation.ConvertDataTableTojSonString(detailsdt);

        return strReult;
    }

    //Asp button as Ajax will not be able to hold up the response
    protected void submit_Click(object sender, EventArgs e)
    {
        string api_key = ConfigurationManager.AppSettings["API_KEY"];
        string country = "IND";
        string currency = "INR";
        string return_url = ConfigurationManager.AppSettings["RETURN_URL"];

        try
        {

            //HardCode values are used when Data is not availble the values belongs to IRISH School itself
            //Using Backed Query Security will improve as the changes on front end wont affect values.

            OperationClass operation = new OperationClass();
            HttpCookie myCookieOA = HttpContext.Current.Request.Cookies["myCookieOA"];
            myCookieOA.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(myCookieOA);
            string query = string.Format(@"select top(1) a.lastname,b. name fathername, a.firstname, firstname+' '+fathername+' '+a.lastname 'NameOnForm',
TeliNo 'Phone',
percity 'CITY',perstate  
'Res_Address','INDIA' Country,
case when email is NULL then 'signumtechnology@gmail.com' else email end Email,
case when Percode is NULL then '400032' else Percode end as ZipCode from tbl_applicantdetails a ,tbl_FatherDetails b where 
a.studentuserid={0}", myCookieOA["StudentIDOA"]);

            DataTable detailsdt = operation.GetTable4Command(query);

            //string StudentCode = detailsdt.Rows[0]["Student_Code"].ToString();
            string address_line = detailsdt.Rows[0]["Res_Address"].ToString();
            string city = detailsdt.Rows[0]["CITY"].ToString();
            string description = "Student Fees";
            string Mail = detailsdt.Rows[0]["Email"].ToString();
            string FullName = detailsdt.Rows[0]["NameOnForm"].ToString();
            string Phone = detailsdt.Rows[0]["Phone"].ToString();
            string State = "MAHARASHTRA";
            string PinCode = detailsdt.Rows[0]["ZipCode"].ToString();
            string amount = "100";

            string OrderID = "";
            string Name = FullName.Substring(0, 2);
            string SecondAndTransaction = operation.ExecuteScalar4Command(string.Format(@"Select CONVERT(varchar,DATEPART(S,GETDATE()))++'T'++Cast(Count(*) as varchar) from 
tbl_PaymentGatewayDetails"));


            OrderID = Name + PinCode + SecondAndTransaction + "AY" + "1";

            string valid = CheckValid(OrderID);

            if (valid != "0")
            {
                Random r = new Random();
                int m = r.Next(10, 99);
                OrderID += m.ToString();
                valid = CheckValid(OrderID);
            }

            if (valid != "0")
            {
                Random r = new Random();
                int m = r.Next(10, 99);
                OrderID += m.ToString();
            }

            string insert = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_PaymentGatewayDetails (OrderID,AcadmicYear,Phone,PaidON,Amount,StudentCode)
values ('{0}', 1, '{1}',getDate(),'100.00','{2}') SELECT 100 ", OrderID, Phone, myCookieOA["StudentIDOA"]));

            if (insert == "100")
            {


            }

            string[] hashVarsSeq;
            string hash_string = string.Empty;

            //frmError.Visible = false;
            hashVarsSeq = ConfigurationManager.AppSettings["hashSequence"].Split('|'); // spliting hash sequence from config
            hash_string = "";

            #region Sequenced
            foreach (string hash_var in hashVarsSeq)
            {
                if (hash_var == "api_key")
                {
                    hash_string = hash_string + api_key;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "amount")
                {
                    //hash_string = hash_string + Convert.ToDecimal(Request.Form[hash_var]).ToString("g29");

                    hash_string = hash_string + Convert.ToDecimal(amount);
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "SALT")
                {
                    hash_string = hash_string + ConfigurationManager.AppSettings["SALT"];
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "mode")
                {
                    hash_string = hash_string + ConfigurationManager.AppSettings["MODE"];
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "country")
                {
                    hash_string = hash_string + country;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "currency")
                {
                    hash_string = hash_string + currency;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "return_url")
                {
                    hash_string = hash_string + return_url;
                    hash_string = hash_string + '|';
                }

                else if (hash_var == "city")
                {
                    hash_string = hash_string + city;
                    hash_string = hash_string + '|';
                }
                //This was creating SPace
                else if (hash_var == "address_line_1")
                {
                    hash_string = hash_string + address_line;
                    hash_string = hash_string + '|';
                }

                else if (hash_var == "address_line_2")
                {
                    hash_string = hash_string + address_line;
                    hash_string = hash_string + '|';
                }

                else if (hash_var == "description")
                {
                    hash_string = hash_string + description;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "email")
                {
                    hash_string = hash_string + Mail;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "order_id")
                {
                    hash_string = hash_string + OrderID;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "phone")
                {
                    hash_string = hash_string + Phone;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "zip_code")
                {
                    hash_string = hash_string + PinCode;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "name")
                {
                    hash_string = hash_string + FullName;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "state")
                {
                    hash_string = hash_string + State;
                    hash_string = hash_string + '|';
                }
                else if (hash_var == "udf1")
                {
                    hash_string = hash_string + myCookieOA["StudentIDOA"];
                    hash_string = hash_string + '|';
                }
                else
                {
                   
                }
            }

            #endregion Sequenced

            hash_string = hash_string.Substring(0, hash_string.Length - 1);
            hash = Generatehash512(hash_string).ToUpper();         //generating hash


            action = ConfigurationManager.AppSettings["AGGREPAY_URL"];// setting URL


            #region To get Data From DB
            if (!string.IsNullOrEmpty(hash))
            {


                System.Collections.Hashtable data = new System.Collections.Hashtable(); // adding values in gash table for data post
                data.Add("address_line_1", address_line);
                //data.Add("address_line_2", address_line_2.Text.Trim()); //Optional
                data.Add("address_line_2", address_line); //Optional

                string AmountForm = "100";// eliminating trailing zeros
                data.Add("amount", AmountForm);
                data.Add("api_key", api_key);
                data.Add("city", city);
                data.Add("country", country);
                data.Add("currency", currency);
                data.Add("description", description.Trim());
                data.Add("email", Mail);
                data.Add("mode", ConfigurationManager.AppSettings["MODE"]);
                data.Add("name", FullName);
                data.Add("order_id", OrderID);
                data.Add("phone", Phone.Trim());
                data.Add("return_url", return_url);
                data.Add("state", State.Trim());

                data.Add("udf1", myCookieOA["StudentIDOA"]); //Optional
                data.Add("udf2", ""); //Optional
                data.Add("udf3", ""); //Optional
                data.Add("udf4", ""); //Optional
                data.Add("udf5", ""); //Optional


                //data.Add("udf1", udf1.Text.Trim()); //Optional
                //data.Add("udf2", udf2.Text.Trim()); //Optional
                //data.Add("udf3", udf3.Text.Trim()); //Optional
                //data.Add("udf4", udf4.Text.Trim()); //Optional
                //data.Add("udf5", udf5.Text.Trim()); //Optional

                data.Add("zip_code", PinCode.Trim());
                data.Add("hash", hash);

                string strForm = PreparePOSTForm(action, data);
                Page.Controls.Add(new LiteralControl(strForm));
            }

            #endregion TO get Data From DB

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


    public string CheckValid(string OrderID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        strResult = operation.ExecuteScalar4Command(string.Format(@"Select Count(*) from  tbl_PaymentGatewayDetails where OrderID='{0}' ", OrderID));

        return strResult;
    }


    private string PreparePOSTForm(string url, System.Collections.Hashtable data)      // post form
    {
        //Set a name for the form
        string formID = "PostForm";
        //Build the form using the specified data to be posted.
        StringBuilder strForm = new StringBuilder();
        strForm.Append("<form id=\"" + formID + "\" name=\"" +
                       formID + "\" action=\"" + url +
                       "\" method=\"POST\">");


        foreach (System.Collections.DictionaryEntry key in data)
        {

            strForm.Append("<input type=\"hidden\" name=\"" + key.Key +
                           "\" value=\"" + key.Value + "\">");
        }


        strForm.Append("</form>");
        //Build the JavaScript which will do the Posting operation.
        StringBuilder strScript = new StringBuilder();
        strScript.Append("<script language='javascript'>");
        strScript.Append("var v" + formID + " = document." +
                         formID + ";");
        strScript.Append("v" + formID + ".submit();");
        strScript.Append("</script>");
        //Return the form and the script concatenated.
        //(The order is important, Form then JavaScript)
        return strForm.ToString() + strScript.ToString();
    }
}