using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;



public partial class Entry_ExpencesEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}

        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
        }


    }

    [WebMethod]
    public static string InsertupdateExpencesDetails(List<string> ilist)
    {
        DateTime date = new DateTime();
        date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        ilist[1] = date.ToString("MM/dd/yyyy");
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";
            if (ilist[10] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblExpencesEntry where  expencesDate='{1}' and
           lower(rtrim(ltrim(expencesType)))=lower(rtrim(ltrim('{2}')))  ) begin insert into tblExpencesEntry
           (expencesDate,expencesType,Amount,paymentType,Who,bankName,branchName,chequeNo,isActive,createdOn,createdBy,Acadmic_year,Description)values
           ('{1}','{2}',{3},{4},'{5}','{6}','{7}','{8}',{9},getdate(),{10},{11},'{12}')select @@identity end else begin select 150 end ",
           ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[11]);

              


            }
            else
            {
                insertstatement = string.Format(@"if  exists(select * from tblExpencesEntry where lower(rtrim(ltrim(expencesId)))=lower(rtrim(ltrim({0}))))
                begin update tblExpencesEntry set expencesDate='{1}', expencesType='{2}', Amount={3}, paymentType={4}, Who='{5}', bankName='{6}',branchName='{7}',chequeNo='{8}', IsActive={9}, ModifiedOn=getdate(), ModifiedBy={10}, Description='{12}' where expencesId={0} and acadmic_year={11}
                select {0} end else begin select 150 end ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[11]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            string display = string.Format(@"select expencesId,Who,CONVERT(varchar,expencesDate,103)expencesDate,bankname,branchName,chequeNo,expencesType,Amount from tblExpencesEntry
            where expencesId={0} and Acadmic_year={1}", strResult, HttpContext.Current.Session["Year"]);
            DataTable dt1 = operationclass.GetTable4Command(display);
            HttpContext.Current.Session["display"] = dt1;
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpencesDetailsForAddTables()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select expencesId,convert(varchar,expencesDate,103) as expencesDate,expencesType,Amount,paymentType,Who,bankName,branchName,chequeNo,isActive,Description  from tblExpencesEntry where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(row["expencesId"]);
                    business.Date = Convert.ToString(row["expencesDate"]);
                    business.DayStatus = Convert.ToString(row["expencesType"]);
                    business.Amount = Convert.ToDecimal(row["Amount"]);
                    business.PaidFee = Convert.ToInt32(row["paymentType"]);
                    business.Email = Convert.ToString(row["Who"]).ToUpper();
                    business.BankName = Convert.ToString(Convert.ToString(row["bankName"]) == "" ? "N/A" : Convert.ToString(row["bankName"])).ToUpper();
                    business.BranchName = Convert.ToString(Convert.ToString(row["branchName"]) == "" ? "N/A" : Convert.ToString(row["branchName"])).ToUpper();
                    business.ChequeNo = Convert.ToInt32(Convert.ToString(row["chequeNo"]) == "" ? "0" : Convert.ToString(row["chequeNo"]));
                    business.isbounced = Convert.ToInt32(row["isActive"]);
                    business.Author = Convert.ToString(row["Description"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }

        return ilist;
    }

    [WebMethod]
    public static List<string> GetExpenditureDetails(string expences)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select expenditure_code,expenditure_name from tblexpendituremaster where expenditure_name like '{0}%' and acadamic_year={1}", expences, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["expenditure_code"]) + "|" + Convert.ToString(rows["expenditure_name"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpencesDetails(int expencesId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select expencesId,convert(varchar,expencesDate,103) as expencesDate,expencesType,Amount,paymentType,Who,bankName,branchName,chequeNo,isActive,Description  from tblExpencesEntry where expencesId={0} and acadmic_year={1}", expencesId, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(row["expencesId"]);
                    business.Date = Convert.ToString(row["expencesDate"]);
                    business.DayStatus = Convert.ToString(row["expencesType"]);
                    business.Amount = Convert.ToDecimal(row["Amount"]);
                    business.AmountToPay = Convert.ToInt32(row["paymentType"]);
                    business.Email = Convert.ToString(row["Who"]);
                    business.BankName = Convert.ToString(Convert.ToString(row["bankName"]) == "" ? "N/A" : Convert.ToString(row["bankName"]));
                    business.BranchName = Convert.ToString(Convert.ToString(row["branchName"]) == "" ? "N/A" : Convert.ToString(row["branchName"]));
                    //business.ChequeNo = Convert.ToInt32(Convert.ToString(row["chequeNo"]) == "" ? "0" : Convert.ToString(row["chequeNo"]));
                    business.cheque = Convert.ToString(Convert.ToString(row["chequeNo"]) == "" ? "0" : Convert.ToString(row["chequeNo"]));
                    business.isbounced = Convert.ToInt32(row["isActive"]);
                    business.Author = Convert.ToString(row["Description"]);
                    ilist.Add(business);

                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void viewfile(string number)
    {
        try
        {
            OperationClass operation=new OperationClass();
            displayprint print = new displayprint();

                           DataTable ditto=(DataTable)(HttpContext.Current.Session["display"]);
                           print.displayrecords(ditto, "Expenceentry", "Expence Entry", 0,number);

            
        }
        catch (Exception)
        {
        }
     
    }

    class displayprint
    {
        public void displayrecords(DataTable dt1, string FileName, string HearderName, Int32 MinusColumn,string number)
        {
            StringBuilder sb =new StringBuilder();
            OperationClass operation = new OperationClass();
            string address = string.Format(@"select * from tblcompanymaster where Isselected='1'");
            DataTable dt = operation.GetTable4Command(address);
            
sb.Append("<table border='0' align='center'>");
             sb.Append("<tr style='font-size:30px;'>");
             sb.Append("<td align='center' style=text-transform: capitalize;>" + Convert.ToString(dt.Rows[0]["CompanyName"]) + "</td>");
sb.Append("</tr>");

sb.Append("<tr align='center'>");
sb.Append("<td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</td>");
sb.Append("</tr>");

sb.Append("<tr align='center'>");
sb.Append("<td align='center'>Contact No:" + Convert.ToString(dt.Rows[0]["phonenumber"]) + "</td>");
sb.Append("</tr>");

sb.Append("<tr align='center'>");
sb.Append("<td>");
 sb.Append("<b><u>Expence Voucher</u><b>");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("</table>");


sb.Append("<table border='0' align='left' style=width:100%;>");
sb.Append("<tr>");
sb.Append("<td align='left' style=width:15%>Expense ID");

sb.Append("</td>");
sb.Append("<td align='left' style=width:2%>:");

sb.Append("</td>");

sb.Append("<td>" + Convert.ToInt32(dt1.Rows[0]["expencesId"]) + "</td>");


sb.Append("<td>");
sb.Append("</td>");
sb.Append("<td align='right' style=width:20%;>Date");

sb.Append("</td>");

sb.Append("<td colspan='2' style=width:80%;>:"+ Convert.ToString(dt1.Rows[0]["expencesDate"]) + "</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");


sb.Append("<tr>");
sb.Append("<td style=width:20%; align='left'>Paid To");

sb.Append("</td>");
sb.Append("<td>:");

sb.Append("</td>");
sb.Append("<td style=width:40%;>" +Convert.ToString(dt1.Rows[0]["Who"]).ToUpper()+ "</td>");

sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td style=width:20%; align='left'>Expence Type");

sb.Append("</td>");
sb.Append("<td>");
sb.Append(":");
sb.Append("</td>");
sb.Append("<td style='width:40%;'>" + Convert.ToString(dt1.Rows[0]["expencesType"]).ToUpper() + "</td>");

sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");


sb.Append("<tr>");
sb.Append("<td style=width:20%; align='left'>Amount");

sb.Append("</td>");
sb.Append("<td>:");

sb.Append("</td>");
sb.Append("<td style=width:40%;>" + Convert.ToDecimal(dt1.Rows[0]["Amount"]) +"</td>");


if (Convert.ToString(dt1.Rows[0]["bankname"]) != "")
{
    sb.Append("<td align='right' style=width:20%;>" + "[By Cheque]" + "</td>");
}
else
{
    sb.Append("<td align='right' style=width:80%;>" + "[By Cash]" + "</td>");
}
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;&emsp;");
sb.Append("</td>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("<td>&nbsp;");
sb.Append(number.ToUpper());
sb.Append("</td>");
sb.Append("</tr>");
if (Convert.ToString(dt1.Rows[0]["bankname"]) != "")
{
    sb.Append("<tr>");
    sb.Append("<td style=width:20%; align='right'>Cheque No");

    sb.Append("</td>");
    sb.Append("<td style=width:5%; align='right'>");

    sb.Append("</td>");
    sb.Append("<td>" + Convert.ToString(dt1.Rows[0]["chequeNo"]) + "</td>");



    sb.Append("<td>Bank Name:");

    sb.Append("</td>");
    sb.Append("<td style='width:20%;'>" + Convert.ToString(dt1.Rows[0]["bankname"]).ToUpper() + "</td>");


    sb.Append("<td>branch:");

    sb.Append("</td>");
    sb.Append("<td>" + Convert.ToString(dt1.Rows[0]["branchName"]).ToUpper() + "</td>");
    sb.Append("</tr>");
}
else
{
}



sb.Append("<tr>");
sb.Append("<td width:'100%'>");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>&nbsp;");
sb.Append("</td>");
sb.Append("</tr>");

sb.Append("<tr>");
sb.Append("<td>_____________&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;");

sb.Append("</td>");
sb.Append("<td>");

sb.Append("</td>");
sb.Append("<td align='center'; colspan='1'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;_____________");

sb.Append("</td>");


sb.Append("<td align='left'; colspan='1'>");
sb.Append("</td>");
sb.Append("<td align='left'; colspan='1'>");
sb.Append("</td>");

sb.Append("<td align='left'; colspan='1'>_____________");


sb.Append("</td>");           
           
sb.Append("</tr>");


sb.Append("<tr>");
sb.Append("<td align='center'>Purchaser");

sb.Append("</td>");
sb.Append("<td>");

sb.Append("</td>");
sb.Append("<td align='center'; colspan='1'>Verified by");

sb.Append("</td>");


sb.Append("<td align='left'; colspan='1'>");
sb.Append("</td>");
sb.Append("<td align='left'; colspan='1'>");
sb.Append("</td>");

sb.Append("<td align='center'; colspan='1'>Received by");


sb.Append("</td>");

sb.Append("</tr>");
sb.Append("</table>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }

    }

    [WebMethod]
    public static string NumberToWords(int number)
    {
        if (number == 0)
            return "zero";

        if (number < 0)
            return "minus " + NumberToWords(Math.Abs(number));

        string words = "";

        if ((number / 1000000) > 0)
        {
            words += NumberToWords(number / 1000000) + " million ";
            number %= 1000000;
        }

        if ((number / 1000) > 0)
        {
            words += NumberToWords(number / 1000) + " thousand ";
            number %= 1000;
        }

        if ((number / 100) > 0)
        {
            words += NumberToWords(number / 100) + " hundred ";
            number %= 100;
        }

        if (number > 0)
        {
            if (words != "")
                words += "and ";

            var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
            var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += "-" + unitsMap[number % 10];
            }
        }

        return words;
    }
}
