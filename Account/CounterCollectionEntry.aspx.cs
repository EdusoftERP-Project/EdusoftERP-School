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

public partial class Account_CounterCollectionEntry : System.Web.UI.Page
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
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }



    [WebMethod]
    public static string GetAccountNumbers(string BankName)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"
SELECT a.Id, a.AccountNo FROM tbl_AccountBankAccount a, TBL_ACCOUNTBANKLIST b, tbl_AccountBankMaster c
WHERE b.BankName = '{0}'  and c.BankName=b.id AND  A.BankId=B.Id;", BankName);
            dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertCashTransfers(string Status, string TransDate, int Account, string TransType, string TransMode, string BankName, string AccountNo, string Amount, string Description)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        DateTime TransactionDate = new DateTime();
        
        try
        {

            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            
            if (Account == 1)
            {
                qry = string.Format(@"INSERT INTO tblcountercollection 
(TransactionDate, TransactionType, TransactionMode, BankId, AccountId, Amount, CreatedBy, CreatedOn, Acadmic_year, Description)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankName + "', '" + AccountNo + "', '" + Amount + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ", '" + Description + "'); SELECT @@IDENTITY;");

            }
            else
            {
                
            }

            strResult = operation.ExecuteScalar4Command(qry);

        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string RegisterDeposits(string Status, string TransDate, int Account, string TransType, string TransMode, string BankName, string AccountNo, string Amount, string Description , string Chequeno)
    {
        string strResult = string.Empty;
        string qry = string.Empty;

        OperationClass operation = new OperationClass();
        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        
        try
        {

            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            
            if (Account == 1)
            {
                qry = string.Format(@"INSERT INTO tblcountercollection 
(TransactionDate, TransactionType, TransactionMode, BankId, AccountId, Amount, CreatedBy, CreatedOn, Acadmic_year, chequeno)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankName + "', '" + AccountNo + "', '" + Amount + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ", '" + Chequeno + "'); SELECT @@IDENTITY;");

            }
            else
            {
                string name = (string)HttpContext.Current.Session["name"];

//                qry = string.Format(@"INSERT INTO tblCashTransaction 
//(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
//VALUES 
//('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

            }

            strResult = operation.ExecuteScalar4Command(qry);

        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string RegisterWithdrawls(string Status, string TransDate, int Account, string TransType, string TransMode, string BankName, string AccountNo, string Amount, string Description)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        
        try
        {
            DateTime TransactionDate = new DateTime();
            
            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            
            //   for Bank
            if (Account == 1)
            {
                qry = string.Format(@"INSERT INTO tblcountercollection 
(TransactionDate, TransactionType, TransactionMode, BankId, AccountId, Amount, CreatedBy, CreatedOn, Acadmic_year, Description)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankName + "', '" + AccountNo + "', '" + Amount + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ", '" + Description + "'); SELECT @@IDENTITY;");

            }
            else//  for Cash Account
            {
                
            }
            strResult = operation.ExecuteScalar4Command(qry);

        }
        catch (Exception a)
        {
        }
        return strResult;
    }

//=========================================================
    [WebMethod]
    public static string DisplayAccountInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select  a.Id,convert(varchar,a.TransactionDate,103) as TransactionDate , case when a.TransactionType='1' then 'Bank' when a.TransactionType='2' then 'Petty Cash' 
 when a.TransactionType='3' then 'Management'
 end TransactionType,a.BankId,a.AccountId,a.Amount ,case when a.TransactionMode='1' then 'Cash' when a.TransactionMode='2' then 'Cheque' 
 when a.TransactionMode='3' then 'DD' end TransactionMode from tblcountercollection a   ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



    [WebMethod]
    public static string EditAccount2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select  Id,convert(varchar,a.TransactionDate,103) as TransactionDate ,a.TransactionType,a.BankId,a.AccountId,a.Amount , case when a.TransactionMode='1' then 'Cash' when a.TransactionMode='2' then 'Cheque' 
 when a.TransactionMode='3' then 'DD' end TransactionMode,Description from tblcountercollection a where Id={0}  ", Id);

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }





}