using System;
using System.Collections;
using System.Collections.Generic;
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

public partial class Account_CashAccountStatement : System.Web.UI.Page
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
    public static string GetBankList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"SELECT ID,Cash_Account FROM tblCashAccount ORDER BY Cash_Account;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string NewBankEntry(string Accountname)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        string qry = string.Format(@"IF NOT EXISTS(SELECT ID FROM tblCashAccount WHERE Cash_Account = '{0}')
BEGIN
    INSERT INTO tblCashAccount (Cash_Account, CREATEDON, CREATEDBY)
    VALUES('{0}', GETDATE(), '{1}');
    SELECT @@IDENTITY;
END
ELSE
BEGIN
    SELECT '-1';
END", Accountname.ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt2 = (DataTable)HttpContext.Current.Session["Dtmain"];
            Account_CashAccountStatement dt1 = new Account_CashAccountStatement();
            dt1.createhtmlendtermattandance(dt2, "Cash_Statement", "CASH STATEMENT");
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
                    for (int i = 0; i <= columncount-1; i++)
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
    public static List<BusinessEntities> DisplayBranchInformation(string BankName, string Name, string AcadmicYear)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {


            string strResult = string.Empty;
            DataTable dt1 = new DataTable();
            string qry = string.Empty;

            OperationClass operation = new OperationClass();
            string query1 = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", BankName);
            DataTable dt1656 = operation.GetTable4Command(query1);
            string Namse = dt1656.Rows[0]["Cash_Account"].ToString();

            qry = string.Format(@"select a.AccountId,b.Cash_Account,convert(varchar, a.TransactionDate, 105)as 'TransactionDate',a.BankSlipNo,a.ChequeNo,convert(varchar, a.ChequeDate, 105)as 'ChequeDate',a.ChequeBranch,a.amount,a.Description,a.GivenBy,a.HandOverTo,a.VoucherNo 
                        from tbl_AccountTransaction a,tblCashAccount b where a.AccountId={0} and a.Acadmic_year={1}", BankName, AcadmicYear);
            DataTable dt = opration.GetTable4Command(qry);

            HttpContext.Current.Session["Dtmain"] = dt;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                        bussinesss.StudentCode = Convert.ToString(row["AccountId"]);
                        bussinesss.GRNumber = Convert.ToString(row["Cash_Account"]);
                        bussinesss.Name = Convert.ToString(row["TransactionDate"]);
                        bussinesss.CollgCode = Convert.ToString(row["BankSlipNo"]);
                        bussinesss.DueDate = Convert.ToString(row["ChequeNo"]);
                        bussinesss.Applicant = Convert.ToString(row["ChequeDate"]);
                        bussinesss.FatherName = Convert.ToString(row["ChequeBranch"]);
                        bussinesss.MotherName = Convert.ToString(row["amount"]);
                        bussinesss.SurName = Convert.ToString(row["Description"]);
                        bussinesss.FatherMail = Convert.ToString(row["GivenBy"]);
                        bussinesss.PRNNumber = Convert.ToString(row["HandOverTo"]);
                        bussinesss.MSTDate = Convert.ToString(row["VoucherNo"]);
                    
                       
                    ilist.Add(bussinesss);
                }
            }
             
        }
        catch (Exception m)
        {
        }
        return ilist;
    }


//    [WebMethod]
//    public static string DisplayBranchInformation(string BankName,string Name,string AcadmicYear)
//    {
//        string strResult = string.Empty;
//        DataTable dt = new DataTable();
//        string qry = string.Empty;

//        OperationClass operation = new OperationClass();
//        string query1 = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", BankName);
//       DataTable dt1656 = operation.GetTable4Command(query1);
//       string Namse = dt1656.Rows[0]["Cash_Account"].ToString();

//       qry = string.Format(@"select a.AccountId,b.Cash_Account,a.TransactionDate,a.BankSlipNo,a.ChequeNo,a.ChequeDate,a.ChequeBranch,a.amount,a.Description,a.GivenBy,a.HandOverTo,a.VoucherNo 
//                        from tbl_AccountTransaction a,tblCashAccount b where a.AccountId={0} and a.Acadmic_year={1}", BankName, AcadmicYear);
//        dt = operation.GetTable4Command(qry);
//        strResult = operation.ConvertDataTableTojSonString(dt);

//        return strResult;
//    }

    [WebMethod]
    public static string EditBranch2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select id, Cash_Account from tblCashAccount where id={0};", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string deleteBranch1(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tblCashAccount where id={0};", Id);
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
    public static string UpdateBank(string BankName, string Branch, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        OperationClass operation = new OperationClass();


        qry = string.Format(@"IF EXISTS(SELECT ID FROM tblCashAccount WHERE Id = '{1}' )
BEGIN
	UPDATE tblCashAccount
	SET Cash_Account = '{0}', Modified_On = GETDATE(), Modified_By = '{3}', Acadmic_year = '{2}'
	WHERE Id = {1};
	SELECT '200';
END
ELSE
BEGIN
	SELECT '-1';
END", Branch, Id, Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), Convert.ToInt32(HttpContext.Current.Session["UserID"]));


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}