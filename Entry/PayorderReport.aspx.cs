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
using System.IO;
using System.Text;

public partial class Entry_PayorderReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
}

//    [WebMethod]
//    public static List<BusinessEntities> InsertUpdate(string startdate, string enddate, string SECTION, string CLASS, string DIVISION)
//    {
//        decimal GrandTotal = 0, GrandPaidFee = 0, GrandBalanceFee = 0;
//        string condition = "";
//        string insert = "";
//        string order = "";
//        string company = "";
//        OperationClass operation = new OperationClass();
//        DateTime datefrom = new DateTime();
//        DateTime dateto = new DateTime();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        DataTable dt = new DataTable();
//        DataTable dtadmission = new DataTable();
//        OperationClass op = new OperationClass();
//        try
//        {
//            if (startdate != "" && enddate == "")
//            {
//                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datefrom.ToString("MM/dd/yyyy");
//                condition = condition + "DATEDIFF(d,convert(varchar,b.Date,101),'" + startdate + "')=0";
//                order = "order by a convert(varchar,b.Date,103)asc ";
//            }
//            if (startdate != "" && enddate != "")
//            {

//                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datefrom.ToString("MM/dd/yyyy");
//                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                enddate = dateto.ToString("MM/dd/yyyy");
//                condition = condition + "DATEDIFF(d,convert(varchar,b.Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Date,101),'" + enddate + "')>=0";
//                order = "order by a convert (varchar, b.Date,103) asc";
//            }

//            if (SECTION != "")
//            {
//                if (SECTION.ToLower() != "yyy")
//                {
//                    company = company + " and  rtrim(ltrim(lower(a.CompanyExpense_Name))) ='" + SECTION.ToLower().Trim() + "'";

//                }

//                dtadmission = operation.GetTable4Command(
//             insert = string.Format(@"select paymentmode,Cheque_DD_No,Cheque_date,Branch,Bank_Name,Fee_Paid from tbladmissionfeemaster");
//            }

//        }
    

//}

