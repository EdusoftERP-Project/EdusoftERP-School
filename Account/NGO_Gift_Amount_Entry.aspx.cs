using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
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
public partial class Account_NGO_Gift_Amount_Entry : System.Web.UI.Page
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
    public static List<string> GetBankName1(string BankName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select Bank_ID,Bank_name,Branch,Address from tblbankmaster  where Bank_name like '%{0}%'", BankName);

            DataTable dt = operation.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(rows["Bank_ID"]) + "|" + Convert.ToString(rows["Bank_name"]) + "|" + Convert.ToString(rows["Branch"]) + "|" + Convert.ToString(rows["Address"]));
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
    [WebMethod]
    public static string InsertDetialeUpdate(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        string result = "";
        DateTime d1 = DateTime.ParseExact(ilist[0].Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        string convertdate1 = d1.ToString("dd/MM/yyyy");
        DateTime d2 = DateTime.ParseExact(ilist[8].Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        string convertdate2 = d2.ToString("dd/MM/yyyy");
        if (ilist[12] == "" || ilist[12] == "0")
        {
            ilist[12] = "0";
        }
        try
        {
            if (ilist[10] == "1")
            {
                result = operation.ExecuteScalar4Command(string.Format(@"insert into tblNgoandGiftAmountEntry(Date,Name,Address,Contact,EmailId,Amount,PaymentMode,BankId,BankName,BankBrach,ChequeNo,ChequeDate,Created_On,Created_By,Acadmic_Year)
 values(convert(datetime,'{0}',103),'{1}','{2}',{3},'{4}',{5},{6},{7},'{8}','{9}','{10}',convert(datetime,'{11}',103),getdate(),{12},{13}) select 100 ", convertdate1, ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[11], ilist[12], ilist[6], ilist[7], ilist[9], convertdate2, Convert.ToInt32(HttpContext.Current.Session["UserId"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                if (result == "" || result == null)
                {
                    result = "150";
                }
            }
            else
            {
                result = operation.ExecuteScalar4Command(string.Format(@"update tblNgoandGiftAmountEntry set Date=convert(datetime,'{0}',103),Name='{1}',Address='{2}',Contact={3},EmailId='{4}',Amount={5},PaymentMode={6},BankId={7},BankName='{8}',BankBrach='{9}',ChequeNo='{10}',ChequeDate=convert(datetime,'{11}',103),Modified_On=getdate(),Modified_By={12},Acadmic_Year={13} where ID={14}
  select 50", convertdate1, ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[11], ilist[12], ilist[6], ilist[7], ilist[9], convertdate2, Convert.ToInt32(HttpContext.Current.Session["UserId"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[13]));
                if (result == "" || result == null)
                {
                    result = "200";
                }
            }
            string getdata = operation.ExecuteScalar4Command(string.Format(@"select Max(ID) as ID from tblNgoandGiftAmountEntry"));
            string Alldata = string.Format(@"select * from tblNgoandGiftAmountEntry where ID={0}", getdata);
            DataTable dtBanks = operation.GetTable4Command(Alldata);

            HttpContext.Current.Session["Id"] = getdata;
            HttpContext.Current.Session["dt"] = dtBanks;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> getexistingdetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            dt = operation.GetTable4Command(string.Format(@"select ID,UPPER(Name) as Name,CONVERT(varchar,Created_On,103) as Date,
Amount,
case
when PaymentMode=5 then 'CASH'
when PaymentMode=6 then 'CHEQUE'
end 'PaymentMode',
case
when BankId=0 then '-'
when BankId!=0 then UPPER(BankName)
end 'BankName',
case
when BankId=0 then '-'
when BankId!=0 then ChequeNo
end 'Cheque'
from tblNgoandGiftAmountEntry"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["ID"]);
                    buss.Name = Convert.ToString(dr["Name"]);
                    buss.Date = Convert.ToString(dr["Date"]);
                    buss.Amount = Convert.ToInt32(dr["Amount"]);
                    buss.Arrival_AMPM = Convert.ToString(dr["PaymentMode"]);
                    buss.BankName = Convert.ToString(dr["BankName"]);
                    buss.Departure_AMPM = Convert.ToString(dr["Cheque"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt2 = (DataTable)HttpContext.Current.Session["dt"];
            string ID = (string)HttpContext.Current.Session["Id"];
            Account_NGO_Gift_Amount_Entry dt1 = new Account_NGO_Gift_Amount_Entry();
            dt1.createhtmlendtermattandance(dt2, "NGO_Gift_Amount_Receipt", "NGO Gift Amount Receipt",ID);
        }
        catch (Exception m)
        {
            throw;
        }
    }

    public void createhtmlendtermattandance(System.Data.DataTable dtmain, string FileName, string HearderName,string ID)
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
                // if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 5 || z == 6 || z == 7 || z == 8)
                // {
                //Write in new column 
                sb.Append("<Td style='border:1px solid black;'>");
                //Get column headers  and make it as bold in excel columns 
                sb.Append("<B>");
                sb.Append(dtmain.Columns[z].ColumnName);
                sb.Append("</B>");
                sb.Append("</Td>");
                // }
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
                    //  if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 6 || i == 7 || i == 8)
                    // {
                    sb.Append("<Td style='border:1px solid black;'>");
                    //sb.Append(row[i].ToString());
                    //sb.Append("</Td>");
                    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString() == "NA" ? "-" : row[i].ToString());
                    sb.Append("</Td>");
                    // }
                }
                sb.Append("</tr>");// 
            }

            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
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
    public static List<BusinessEntities> getexistingdetailsbyId(int ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            dt = operation.GetTable4Command(string.Format(@"select ID,CONVERT(varchar,Date,103) as Date,Name,Address,Contact,EmailId,Amount,PaymentMode,BankId,BankName,BankBrach,ChequeNo, CONVERT(varchar,ChequeDate,103) as ChequeDate from tblNgoandGiftAmountEntry where ID={0}", ID));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(ID);
                    buss.Date = Convert.ToString(dr["Date"]);
                    buss.Name = Convert.ToString(dr["Name"]);
                    buss.Address = Convert.ToString(dr["Address"]);
                    buss.ContactNo = Convert.ToString(dr["Contact"]);
                    buss.Email = Convert.ToString(dr["EmailId"]);
                    buss.Amount = Convert.ToInt32(dr["Amount"]);
                    buss.Arrival_AMPM = Convert.ToString(dr["PaymentMode"]);
                    buss.ID = Convert.ToInt32(dr["BankId"]);
                    buss.BankName = Convert.ToString(dr["BankName"]);
                    buss.BranchName = Convert.ToString(dr["BankBrach"]);
                    buss.Departure_AMPM = Convert.ToString(dr["ChequeNo"]);
                    buss.ChequeDate = Convert.ToString(dr["ChequeDate"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
}