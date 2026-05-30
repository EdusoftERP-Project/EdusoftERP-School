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

public partial class Account_GSTPayment : System.Web.UI.Page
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
        }
    }

    [WebMethod]
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static void createExcel(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            //sb.Append("<tr>");
            sb.Append(dtsb);
            //sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</font></body></html>");

            // Save to file
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            string fullPath = Path.Combine(folderPath, FileName + ".xls");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/reportfiles/error_excel_log.txt"), ex.ToString());
            throw new Exception("Error while generating Excel file.");
        }
    }
    [WebMethod]
    public static List<BusinessEntities> GetDetails(string StartDate, string EndDate,string AccountHolder)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string query = "", condition = "", a = "", condition1 = "", condition2 = "";

        DateTime Start = new DateTime();
        DateTime End = new DateTime();


        Start = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        StartDate = Start.ToString("MM/dd/yyyy");

        End = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        EndDate = End.ToString("MM/dd/yyyy");

        condition = "where DateDiff(D, Convert(varchar(10), a.Date, 101), '" + StartDate + "') <= 0 and DateDiff(D, Convert(varchar(10), a.Date, 101), '" + EndDate + "') >= 0 and For_College_School='"+ AccountHolder + "'";


        string[] paramName = { "@query" };
        object[] paramValue = { condition };
        DataTable abc = operation.Arvind_Returndt("Sp_GSTSaleDataReport", paramName, paramValue);
        DataTable dt = abc;
        HttpContext.Current.Session["dt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.ID = Convert.ToInt32(rr["Bill_id"]);
                bs.Date = Convert.ToString(rr["Date"]);
                bs.Name = Convert.ToString(rr["CompanyIncome_Name"]);
                bs.Bill_Invoice_No = Convert.ToString(rr["Bill_Invoice_No"]);
                bs.Expenditure_Type = Convert.ToString(rr["Income_Type"]);
                bs.Particulars = Convert.ToString(rr["Product_Service"]);
                bs.ContactNo1 = Convert.ToString(Convert.ToDecimal(rr["CGST"]) + Convert.ToDecimal(rr["SGST"]));
                //bs.ContactNo1 = Convert.ToString(rr["billamount"]);
                bs.ContactNo2 = Convert.ToString(rr["CGST"]);
                bs.ProjectName = Convert.ToString(rr["SGST"]);
                bs.MotherName = Convert.ToString(rr["AmountToPay"]);
                bs.Sector_Name = Convert.ToString(rr["tds"] == "0" ? "0.00" : rr["tds"]);
                bs.state = Convert.ToString(rr["Concession"]);
                bs.FaxNo = Convert.ToString(rr["Paid_Amount"]);
                bs.FatherMobile = Convert.ToString(rr["Balance_Amount"]);
                bs.Acadmicyear = Convert.ToString(rr["Acadamic_Year"]);

                ilist.Add(bs);
            }
        }
        StartDate = Start.ToString("dd/MM/yyyy");
        EndDate = End.ToString("dd/MM/yyyy");       
        return ilist;
    }
    [WebMethod]
    public static string SaveIds(List<int> ids,string totalGST,string BankName,string AccountNo,string Branch,string Date,string ChequeNo_TransactionID,string PaymentMode)
    {
        OperationClass op = new OperationClass();
        string commaSeparated = string.Join(",", ids);
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();
        string[] AruName = {"@bill_id","@total","@Bank_Name","@Branch_Name","@AccountNo","@Refrence_No","@Is_Cheque_Cash","@Cheque_Date","@Userid","@year"};
        object[] AruVal = {commaSeparated,totalGST,BankName, Branch,AccountNo,ChequeNo_TransactionID, Convert.ToInt32(PaymentMode),Date, Convert.ToInt32(HttpContext.Current.Session["UserID"])==0 ? 1 : Convert.ToInt32(HttpContext.Current.Session["UserID"]),Convert.ToInt32(HttpContext.Current.Session["Year"])};
        commaSeparated = op.Arvind_SpReturnValue("Account_InsertUpdateGSTPayment", AruName, AruVal);
        return commaSeparated;
    }

}