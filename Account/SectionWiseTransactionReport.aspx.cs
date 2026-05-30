using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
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
using System.Globalization;
using System.IO;
using System.Text;

public partial class Account_SectionWiseTransactionReport : System.Web.UI.Page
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
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        if (BankId == "0")
        {
            qry = string.Format(@"SELECT distinct Id, AccountNo FROM tbl_AccountBankAccount", BankId, BranchId);
        }
        else
        {
            qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0};", BankId, BranchId);
        }
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        if (BankId == "0")
        {
            qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster;", BankId);
        }
        else
        {
            qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = {0};", BankId);
        }
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string DropdownlistForAcademic()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode ,acadmicyear from tblcompanymaster order by isselected desc;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dtmain"];
            Account_SectionWiseTransactionReport dt1 = new Account_SectionWiseTransactionReport();
            dt1.createhtmlendtermattandance(dt2, "Collection_Statement", "COLLECTION STATEMENT");
        }
        catch (Exception m)
        {
            throw;
        }
    }

    public void createhtmlendtermattandance(System.Data.DataTable dtmain, string FileName, string HearderName)
    {
        try
        {
            //string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 
            sb.Append("<tr><b style=' font-size: 27px; padding-left: 369px;'>" + HearderName + "</b></tr>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri; background:white; '> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            // sb.Append("<tr><b>"+HearderName+"</b></tr>");
            Int32 columncount = dtmain.Columns.Count;
            //    
            //foreach (DataRow row in dtmain.Rows)
            //{
            sb.Append("<tr>");
            for (Int32 z = 0; z < columncount; z++)
            {
                if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 5)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dtmain.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
            }
            sb.Append("</tr>");// 
            //}
            // Get DataTable Column's Row 
            foreach (DataRow row in dtmain.Rows)
            {
                //Write in new row 
                sb.Append("<tr>");// 
                for (int i = 0; i <= columncount - 1; i++)
                {
                    if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                        sb.Append("</Td>");
                    }
                }
                sb.Append("</tr>");// 
            }

            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    [WebMethod]
    public static string GetAccountsDetails(string StartDate, string Enddate, string BankId, string AccountId, string section)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DateTime datestart = new DateTime();
        DataTable data1 = new DataTable();
        DateTime dateend = new DateTime();
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        string condition = "";
        string condition1 = "";
        string condition2 = "";
        if (StartDate != "" && StartDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");


        }
        if (StartDate != "" && Enddate != "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");


            dateend = DateTime.ParseExact(Enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            Enddate = dateend.ToString("MM/dd/yyyy");
        }

        condition = " and  DATEDIFF(d,convert(varchar,a.TransactionDate,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,a.TransactionDate,101),'" + Enddate + "')>=0";

        condition1 = " and  DATEDIFF(d,convert(varchar,Created_on,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,Created_on,101),'" + Enddate + "')>=0";
        if (section != "0")
        {
            condition2 = " and  batchName='" + section + "'";
        }
            qry = string.Format(@"
SELECT  distinct AccountNo,CONVERT(VARCHAR, TransactionDate, 103) AS 'TransactionDate',[BatchName],
convert(decimal,Amount) as Amount, a.TransactionType,a.TransactionMode,convert(nvarchar(50),ChequeNo) as ChequeNo,ChequeDate Date,case when a.TransactionMode=2 then 'By Cheque'
when a.TransactionMode=1 then 'By Cash'
when a.TransactionMode=3 then 'By Online' when a.TransactionMode=4 then 'Pay Order'  end 	PARTICULARS,SectionName 'Account holder',batchName 'Section Name'
FROM tbl_AccountTransaction a,tbl_AccountBankAccount b
WHERE  b.BankId = {0} AND AccountId = {1}{2}{4} 
and a.BankId=b.BankId and a.BranchId=b.Branch and a.AccountId=b.Id and  a.TransactionType=1  ;", BankId, AccountId, condition, condition1, condition2);

           
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        data1 = dt.DefaultView.ToTable(true, "TransactionDate", "BatchName", "PARTICULARS", "Amount");
        HttpContext.Current.Session["dtmain"] = data1;
        return strResult;
    }

    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select distinct BatchCode from tblbatchcodemaster   order by BatchCode asc;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


}