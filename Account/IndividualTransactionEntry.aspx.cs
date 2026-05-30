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

public partial class Account_IndividualTransactionEntry : System.Web.UI.Page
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
    public static string GetIncomeList(string HolderName)
     {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dtBanks = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Expenditure_code,Expenditure_Name FROM dbo.tblIncomeMaster where is_Cancel_Expenditure=0 and AccountHolderName='{0}' 
                              and Acadamic_Year={1}", HolderName, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static string GetBankList1()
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
    public static string GetBranchList(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

       qry = string.Format(@"SELECT distinct Branch FROM tbl_AccountBankMaster WHERE BankName = '{0}' and  Acadmic_year={1} ", BankId, Convert.ToInt32(HttpContext.Current.Session["Year"]));
       // qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = '{0}' and  Acadmic_year={1} ", BankId, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetAccountNumbers(string BankId, string BranchId)
        {
        string strResult = string.Empty;
        string qry = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch = '{1}' and Acadamic_Year={2};", BankId, BranchId, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertCashTransfers(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string GivenBy, string HandOverTo, string IFISCode, string Amount, string Description, string ChequeNo, string ChequeBankName, string ChequeBranchName, string SlipNo, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {

            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            //if (Status == "2")
            //{
            //    chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ChequeDate = "01/01/2018";      // Default date if date not available
            //}

            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", AccountNo, BranchId, BankId));
            if (Convert.ToDecimal(maibalance) >= Convert.ToDecimal(Amount))
            {


                if (Account == 1)
                {
                    qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, ChequeNo, BankSlipNo, TransferBank, TransferBranch, Amount, [Description], GivenBy, TransferAcctNo, IFISCode, CreatedOn, CreatedBy, Acadmic_year,SectionName,IncomeType) VALUES
('" + TransDate + "', " + TransType + ", " + TransMode + ",'" + BankId + "', '" + BranchId + "', '" + AccountNo + "',  '" + ChequeNo + "','" + SlipNo + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + GivenBy.ToUpper() + "', '" + HandOverTo.ToUpper() + "', '" + IFISCode.ToUpper() + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + ", " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "'); SELECT @@IDENTITY;");

                    decimal convertamount = Convert.ToDecimal(Amount);

                    string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));

                    string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));
                }
                else
                {
                    string name = (string)HttpContext.Current.Session["name"];

                    qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "',  '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

                    decimal convertamount = Convert.ToDecimal(Amount);

                    string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));

                    string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                }
            }

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string RegisterDeposits(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string BankSlip, string Amount, string Description, string ChequeNo, string ChequeDate, string ChequeBankName, string ChequeBranchName, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;


        string updateopenbalance = "";

        OperationClass operation = new OperationClass();
        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            if (Status == "2")
            {
                chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            }
            else
            {
                ChequeDate =DateTime.Now.ToString("MM/dd/yyyy") /*"01/01/2018"*/;      // Default date if date not available
            }



            if (Account == 1)
            {
                qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, IFISCode, AccountId, BankSlipNo, ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName,IncomeType,BranchId)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankId + "', '" + BranchId + "', '" + Account/*AccountNo*/ + "', '" + BankSlip.ToUpper() + "', '" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "','" + BranchId + "'); SELECT @@IDENTITY;");

                decimal convertamount = Convert.ToDecimal(Amount);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and AccountNo='{2}'", BankId, BranchId, AccountNo));

                updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and AccountNo='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                // updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountTransaction set totalamount={0}+{3} where bankid={4} and branchid='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

            }
            else
            {
                string name = (string)HttpContext.Current.Session["name"];

                qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName,BranchId)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + BranchId + "'); SELECT 10;");

                decimal convertamount = Convert.ToDecimal(Amount);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and AccountNo='{2}'", BankId, BranchId, AccountNo));


                updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set Fopeningbalance={0}+{3} where bankid={4} and branch='{1}' and AccountNo='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

                //updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountTransaction set totalamount={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));

            }

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception a)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string RegisterWithdrawls(string Status, string TransDate, string CashAccount, int Account, string TransType, string TransMode, string BankId, string BranchId, string AccountNo, string BankSlip, string Amount, string Description, string ChequeNo, string ChequeDate, string ChequeBankName, string ChequeBranchName, string Section, string IncomeType)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        if (Account == 2)
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", CashAccount);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            DateTime TransactionDate = new DateTime();
            DateTime chequeDate = new DateTime();

            TransactionDate = DateTime.ParseExact(TransDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            TransDate = TransactionDate.ToString("MM/dd/yyyy");
            if (Status == "2")
            {
                chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            }
            else
            {
                ChequeDate = "01/01/1900";      // Default date if date not available
            }
            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", AccountNo, BranchId, BankId));
            if (Convert.ToDecimal(maibalance) >= Convert.ToDecimal(Amount))
            {
                //   for Bank
                if (Account == 1)
                {
                    qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, BankSlipNo, ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year,SectionName,IncomeType)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + BankId + "', '" + BranchId + "', '" + AccountNo + "', '" + BankSlip.ToUpper() + "', '" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + Section + "','" + IncomeType + "'); SELECT @@IDENTITY;");

                    decimal convertamount = Convert.ToDecimal(Amount);

                    string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", BankId, BranchId, AccountNo));
                    string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}-{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, BranchId, AccountNo, convertamount, BankId));


                }
                else//  for Cash Account
                {
                    string name = (string)HttpContext.Current.Session["name"];

                    qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, ChequeDate, ChequeBankName, ChequeBranch, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + TransDate + "', '" + TransType + "', '" + TransMode + "', '" + CashAccount + "','" + name.ToUpper() + "','" + ChequeNo + "', '" + ChequeDate.ToUpper() + "', '" + ChequeBankName.ToUpper() + "', '" + ChequeBranchName.ToUpper() + "', '" + Amount + "', '" + Description.ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");


                }
                strResult = operation.ExecuteScalar4Command(qry);
            }
        }
        catch (Exception a)
        {
        }
        return strResult;
    }



    [WebMethod]
    public static string Getsection(string AccountNumber)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
//        string qry = string.Format(@"
//
//select b.id,PettyCashType from tbl_accountbankaccount a,tbl_PettyCashEntry b  where a.id={0}
//  and b.Id=a.AccountHolderName and a.Acadamic_Year=b.Acadamic_Year ", AccountNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
//        dt = operation.GetTable4Command(qry);
//        strResult = operation.ConvertDataTableTojSonString(dt);
//        return strResult;

        string qry = string.Format(@"
select AccountHolderName 'id',AccountHolderName1 'PettyCashType' from tbl_AccountBankAccount where Acadamic_Year={1} and  AccountNo='{0}' ", AccountNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertupdateCourseDetails(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        string maibalance = "";

        DateTime TransactionDate = new DateTime();
        DateTime chequeDate = new DateTime();
        if (ilist[2] == "2")
        {
            string accountname = string.Format(@"select Cash_Account from tblCashAccount where ID={0}", ilist[7]);
            DataTable name = operation.GetTable4Command(accountname);
            string CashierName = name.Rows[0]["Cash_Account"].ToString();
            HttpContext.Current.Session["name"] = CashierName;
        }
        try
        {
            TransactionDate = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[0] = TransactionDate.ToString("MM/dd/yyyy");
            //if (Status == "2")
            //{
            //    chequeDate = DateTime.ParseExact(ChequeDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ChequeDate = chequeDate.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    ChequeDate = "01/01/2018";      // Default date if date not available
            //}
            maibalance = operation.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where id='{0}' 
             and branch='{1}' and bankid ='{2}'", ilist[7], ilist[6], ilist[5]));

            //   if (Convert.ToDecimal(maibalance) <= Convert.ToDecimal(ilist[15]))
            //if (Convert.ToDecimal(ilist[15]) <= Convert.ToDecimal(maibalance))
            //{
            if (ilist[2] == "1")
            {
                qry = string.Format(@"INSERT INTO tbl_AccountTransaction 
(TransactionDate, TransactionType, TransactionMode, BankId, BranchId, AccountId, ChequeNo, BankSlipNo, TransferBank, TransferBranch, Amount, [Description],  CreatedOn, CreatedBy, Acadmic_year,SectionName,IncomeType) VALUES
('" + ilist[0] + "', " + ilist[3] + ", " + ilist[4] + ",'" + ilist[5] + "', '" + ilist[6] + "', '" + ilist[7] + "',  '" + ilist[14] + "','" + ilist[8] + "','','','" + ilist[15] + "', '" + ilist[17].ToUpper() + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + ", " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + ",'" + ilist[13] + "','" + ilist[16] + "'); SELECT @@IDENTITY;");

                decimal convertamount = Convert.ToDecimal(ilist[15]);
                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));
                string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));
            }
            else
            {
                string name = (string)HttpContext.Current.Session["name"];

                qry = string.Format(@"INSERT INTO tblCashTransaction 
(TransactionDate, TransactionType, TransactionMode, AccountId,Cashname,ChequeNo, Amount, [Description], CreatedBy, CreatedOn, Acadmic_year)
VALUES 
('" + ilist[0] + "', '" + ilist[3] + "', '" + ilist[4] + "', '" + ilist[7] + "','" + name.ToUpper() + "','" + ilist[11] + "','" + ilist[9] + "', '" + ilist[10].ToUpper() + "', '" + Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()) + "', GETDATE(), " + Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()) + "); SELECT 10;");

                decimal convertamount = Convert.ToDecimal(ilist[15]);

                string checkprevopenbalance = operation.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_AccountBankAccount where bankId={0} and Branch='{1}' and Id='{2}'", ilist[5], ilist[6], ilist[7]));

                string updateopenbalance = operation.ExecuteScalar4Command(string.Format(@"update tbl_AccountBankAccount set openingbalance={0}+{3} where bankid={4} and branch='{1}' and Id='{2}'", checkprevopenbalance, ilist[6], ilist[7], convertamount, ilist[5]));

            }
            //}

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }




}