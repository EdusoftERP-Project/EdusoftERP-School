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

public partial class ParentsLogin_PaymentConfirmation : System.Web.UI.Page
{
    public string action = string.Empty;
    public string hash = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        string Amount = "";
        if (Request.QueryString["Amount"] != null)
        {
            Amount = Request.QueryString["Amount"].ToString();
        }
        Session["Amount"] = Amount;
    }

    
    

    [WebMethod]
    public static string StudentDetails()
    {
        string strReult = "";
        OperationClass operation = new OperationClass();

        //HardCode values are used when Data is not availble the values belongs to IRISH School itself

        string query = string.Format(@"Select Student_Code,Name,Father_Name,Surname,Name+' '+Father_Name+' '+Surname 'NameOnForm',
case when Father_Mobile_Number='0' then '8087015008' else Father_Mobile_Number end Phone,
case when city='' then 'PALGHAR' else Upper(city) end as CITY,case when Res_Address!='' then Per_Address end Res_Address,'INDIA' Country,
case when Father_Email_Address='' then 'demoschool@gmail.com' else Father_Email_Address end Email,
case when Pincode='0' then '401209' else Pincode end as ZipCode from tblstudentmaster where Student_Code='{0}'", HttpContext.Current.Session["StudentCode"] );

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
        string return_url = ConfigurationManager.AppSettings["RETURN_URLSL"];

        try
        {

            //HardCode values are used when Data is not availble the values belongs to IRISH School itself
            //Using Backed Query Security will improve as the changes on front end wont affect values.

            OperationClass operation = new OperationClass();
            string query = string.Format(@"Select Student_Code,Name,Father_Name,Surname,Name+' '+Father_Name+' '+Surname 'NameOnForm',
case when Father_Mobile_Number='0' then '8087015008' else Father_Mobile_Number end Phone,
case when city='' then 'PALGHAR' else Upper(city) end as CITY,case when Res_Address!='' then Per_Address end Res_Address,'INDIA' Country,
case when Father_Email_Address='' then 'demoschool@gmail.com' else Father_Email_Address end Email,
case when Pincode='0' then '401209' else Pincode end as ZipCode from tblstudentmaster where Student_Code='{0}'", HttpContext.Current.Session["StudentCode"]);

            DataTable detailsdt = operation.GetTable4Command(query);

            string StudentCode = detailsdt.Rows[0]["Student_Code"].ToString();
            string address_line = detailsdt.Rows[0]["Res_Address"].ToString();
            string city = detailsdt.Rows[0]["CITY"].ToString();
            string description = "Student Fees";
            string Mail = detailsdt.Rows[0]["Email"].ToString();
            string FullName = detailsdt.Rows[0]["NameOnForm"].ToString();
            string Phone = detailsdt.Rows[0]["Phone"].ToString();
            string State = "MAHARASHTRA";
            string PinCode = detailsdt.Rows[0]["ZipCode"].ToString();
            string amount = HttpContext.Current.Session["Amount"].ToString();

            string OrderID = "";
            string Name = FullName.Substring(0,2);
            string SecondAndTransaction = operation.ExecuteScalar4Command(string.Format(@"Select CONVERT(varchar,DATEPART(S,GETDATE()))++'T'++Cast(Count(*) as varchar) from 
tbl_PaymentGatewayDetails where StudentCode='{0}' ", StudentCode));


            OrderID = Name + StudentCode + SecondAndTransaction + "AY" + HttpContext.Current.Session["Year"].ToString();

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

            string insert = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_PaymentGatewayDetails (OrderID,StudentCode,AcadmicYear,Phone,PaidON,Amount)
values ('{0}','{1}','{2}','{3}',getDate(),'{4}') SELECT 100 ", OrderID, StudentCode, HttpContext.Current.Session["Acadmicyear"], Phone, Convert.ToDecimal(amount)));

            if(insert=="100")
            {

                
            }

            string[] hashVarsSeq;
            string hash_string = string.Empty;

            //frmError.Visible = false;
            hashVarsSeq = ConfigurationManager.AppSettings["hashSequence"].Split('|'); // spliting hash sequence from config
            hash_string = "";

            #region OLD

            //foreach (string hash_var in hashVarsSeq)
            //{
            //    if (hash_var == "api_key")
            //    {
            //        hash_string = hash_string + api_key;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "amount")
            //    {
            //        hash_string = hash_string + Convert.ToDecimal(Request.Form[hash_var]).ToString("g29");
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "SALT")
            //    {
            //        hash_string = hash_string + ConfigurationManager.AppSettings["SALT"];
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "mode")
            //    {
            //        hash_string = hash_string + ConfigurationManager.AppSettings["MODE"];
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "country")
            //    {
            //        hash_string = hash_string + country;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "currency")
            //    {
            //        hash_string = hash_string + currency;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "return_url")
            //    {
            //        hash_string = hash_string + return_url;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "city")
            //    {
            //        hash_string = hash_string + city;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "address_line_1")
            //    {
            //        hash_string = hash_string + address_line;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "description")
            //    {
            //        hash_string = hash_string + description;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "email")
            //    {
            //        hash_string = hash_string + Mail;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "order_id")
            //    {
            //        hash_string = hash_string + OrderID;
            //        hash_string = hash_string + '|';
            //    }
            //    else if (hash_var == "phone")
            //    {
            //        hash_string = hash_string + Phone;
            //        hash_string = hash_string + '|';
            //    }
            //    else
            //    {
            //        //if (Request.Form[hash_var] != "")
            //        //{
            //        //    hash_string = hash_string + Request.Form[hash_var];
            //        //    hash_string = hash_string + '|';
            //        //}
            //    }
            //}


            #endregion OLD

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
                //else if (hash_var == "address_line_1")
                //{
                //    hash_string = hash_string + address_line;
                //    hash_string = hash_string + '|';
                //}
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
                else
                {
                    //if (Request.Form[hash_var] != "" && Request.Form[hash_var].ToString() !="")
                    //{
                    //    //hash_string = hash_string + Request.Form[hash_var];
                    //    hash_string = hash_string + "";
                    //    hash_string = hash_string + '|';
                    //}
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
                data.Add("address_line_2", ""); //Optional
                
                string AmountForm = Convert.ToDecimal(HttpContext.Current.Session["Amount"]).ToString("g29");// eliminating trailing zeros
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

                data.Add("udf1", ""); //Optional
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

            #region Code Given From AggrePay
            
            //if (!string.IsNullOrEmpty(hash))
            //{


            //    System.Collections.Hashtable data = new System.Collections.Hashtable(); // adding values in gash table for data post
            //    data.Add("address_line_1", address_line_1.Text.Trim());
            //    //data.Add("address_line_2", address_line_2.Text.Trim()); //Optional
            //    string AmountForm = Convert.ToDecimal(HttpContext.Current.Session["Amount"]).ToString("g29");// eliminating trailing zeros
            //    data.Add("amount", AmountForm);
            //    data.Add("api_key", api_key);
            //    data.Add("city", city.Text.Trim());
            //    data.Add("country", country);
            //    data.Add("currency", currency);
            //    data.Add("description", description.Text.Trim());
            //    data.Add("email", email.Text.Trim());
            //    data.Add("mode", ConfigurationManager.AppSettings["MODE"]);
            //    data.Add("name", name.Text.Trim());
            //    data.Add("order_id", order_id.Text.Trim());
            //    data.Add("phone", phone.Text.Trim());
            //    data.Add("return_url", return_url);
            //    data.Add("state", state.Text.Trim());
            //    data.Add("udf1", udf1.Text.Trim()); //Optional
            //    data.Add("udf2", udf2.Text.Trim()); //Optional
            //    data.Add("udf3", udf3.Text.Trim()); //Optional
            //    data.Add("udf4", udf4.Text.Trim()); //Optional
            //    data.Add("udf5", udf5.Text.Trim()); //Optional
            //    data.Add("zip_code", zip_code.Text.Trim());
            //    data.Add("hash", hash);

            //    string strForm = PreparePOSTForm(action, data);
            //    Page.Controls.Add(new LiteralControl(strForm));
            //}
            
            #endregion Code Given From AggrePay
        }

        catch (Exception ex)
        {
            Response.Write("<span style='color:red'>" + ex.Message + "</span>");
            //Response.Write("<span style='color:red'>" + ex.Message + "</span>");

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

        strResult = operation.ExecuteScalar4Command(string.Format(@"Select Count(*) from  tbl_PaymentGatewayDetails where OrderID='{0}' ",OrderID));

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