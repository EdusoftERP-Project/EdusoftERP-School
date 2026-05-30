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

public partial class Account_LoanAccount : System.Web.UI.Page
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
    public static string  InsertLoanAcount(LoanAccountDTO obj)
    {
        OperationClass operation = new OperationClass();
        string selectStatement = "";
        string LoanAcountNo = "";
        string strResult = "";
        string insertstatement = "";

        try
        {
            decimal openingBalance = 0;
            decimal oldLoanAmount = 0;
            decimal newLoanAmount = Convert.ToDecimal(obj.LoanAmount);
            decimal delta = 0;

            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            int userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);

            /* ============================
               1. Get current opening balance
               ============================ */
            string balQry = string.Format(@"
            SELECT ISNULL(OpeningBalance,0)
            FROM tbl_AccountBankAccount
            WHERE BankId = {0}
              AND Acadamic_Year = {1}",
                obj.BankId,
                year);

            openingBalance = Convert.ToDecimal(operation.ExecuteScalar4Command(balQry));

            /* ============================
               2. If UPDATE, get old loan amount
               ============================ */
            if (obj.radiobutton != "1") // UPDATE
            {
                string oldLoanQry = string.Format(@"
                SELECT ISNULL(LoanAmount,0)
                FROM tblLoanAccountMaster
                WHERE LoanAcountNo = '{0}'
                  AND Acadamic_Year = {1}",
                    obj.LoanAccountNno,
                    year);

                oldLoanAmount = Convert.ToDecimal(operation.ExecuteScalar4Command(oldLoanQry));
            }

            // CHeck if payment is taken or not 
            bool hasPayment = false;

            if (obj.radiobutton != "1") // UPDATE
            {
                string paymentChkQry = string.Format(@"
        SELECT COUNT(1)
        FROM tblLoanaaccountentry
        WHERE LoanAcountNo = '{0}'
          AND Acadamic_Year = {1}",
                    obj.LoanAccountNno,
                    year);

                int paymentCount = Convert.ToInt32(
                    operation.ExecuteScalar4Command(paymentChkQry)
                );

                hasPayment = paymentCount > 0;
            }

            bool amountChanged = false;

            if (obj.radiobutton != "1") // UPDATE
            {
                amountChanged = newLoanAmount != oldLoanAmount;
            }

            if (hasPayment && amountChanged)
            {
                return "-400"; // Payment exists AND amount changed → block
            }



            /* ============================
               3. Delta calculation
               ============================ */
            delta = newLoanAmount - oldLoanAmount;

            if (delta > 0 && delta > openingBalance)
                return "-300";

            /* ============================
               4. INSERT / UPDATE (RADIO BASED)
               ============================ */
            if (obj.radiobutton == "1") // ADD
            {
                // Generate new Loan Account No (ADD only)
                selectStatement = @"SELECT ISNULL(MAX(LoanAcountNo),0) + 1 FROM tblLoanAccountMaster";
                 LoanAcountNo = operation.ExecuteScalar4Command(selectStatement);
                insertstatement = string.Format(@"
IF NOT EXISTS (
    SELECT 1 
    FROM tblLoanAccountMaster 
    WHERE LoanAcountNo = '{1}'
      AND Acadamic_Year = {20}
)
BEGIN
    INSERT INTO tblLoanAccountMaster
    (
        Date,
        LoanAcountNo,
        Name,
        ContactNo,
        Address,
        Loandate,
        LoanAmount,

        InterestAmount,
        TotalLoanAmount,

        BankId,
        BankName,
        ChequeNo_Transaction,
        AccountNo,
        Branch,
        Cheque_Date,
        Is_Cheque_Cash,
        chkDepositeDate,

        EmailId,
        AccountHolderName,
        Created_On,
        Created_by,
        Acadamic_Year
    )
    VALUES
    (
        '{0}',
        '{1}',
        '{2}',
        '{3}',
        '{4}',
        '{5}',
        {6},

        {7},
        {8},

        {10},
        '{11}',
        '{14}',
        '{13}',
        '{12}',
        CONVERT(DATETIME,'{15}',103),
        {9},
        '{16}',

        '{17}',
        '{18}',
        GETDATE(),
        {19},
        {20}
    )
    SELECT 100
END
ELSE
BEGIN
    SELECT -100
END",
obj.Date,                    // 0
LoanAcountNo,                // 1
obj.Name,                    // 2
obj.ContactNo,               // 3
obj.Description,             // 4
obj.LoanDate,                // 5
obj.LoanAmount,              // 6

obj.InterestAmount,          // 7
obj.TotalLoanAmount,         // 8

obj.Is_Cheque_Cash,          // 9
obj.BankId,                  // 10
obj.BankName,                // 11
obj.Branch,                  // 12
obj.AccountNo,               // 13
obj.ChequeNo_Transaction,    // 14
obj.Cheque_Date,             // 15
obj.chkDepositeDate,        // 16

obj.EmailId,                 // 17
obj.AccountHolder,           // 18
userId,                      // 19  ✅ Created_by
year                         // 20  ✅ Acadamic_Year
);

            }
            else // UPDATE
            {
                insertstatement = string.Format(@"
IF EXISTS (
    SELECT 1 
    FROM tblLoanAccountMaster 
    WHERE LoanAcountNo = '{18}'
      AND Acadamic_Year = {19}
)
BEGIN
    UPDATE tblLoanAccountMaster SET

        /* ===== Loan Details ===== */
        Date                = '{0}',
        Name                = '{1}',
        ContactNo           = '{2}',
        Address             = '{3}',
        Loandate            = '{4}',
        LoanAmount          = {5},
        InterestAmount      = {6},
        TotalLoanAmount     = {7},

        /* ===== Payment / Bank Details ===== */
        Is_Cheque_Cash      = {8},
        BankId              = {9},
        BankName            = '{10}',
        Branch              = '{11}',
        AccountNo           = '{12}',
        ChequeNo_Transaction= '{13}',
        Cheque_Date         = CONVERT(DATETIME,'{14}',103),
        chkDepositeDate    = '{15}',

        /* ===== Other Details ===== */
        EmailId             = '{16}',
        AccountHolderName   = '{17}',

        /* ===== Audit ===== */
        Modified_On         = GETDATE(),
        Modified_By         = {20}

    WHERE LoanAcountNo = '{18}'
      AND Acadamic_Year = {19}

    SELECT 200
END
ELSE
BEGIN
    SELECT -200
END",
 /*  0 */ obj.Date,
 /*  1 */ obj.Name,
 /*  2 */ obj.ContactNo,
 /*  3 */ obj.Description,
 /*  4 */ obj.LoanDate,
 /*  5 */ obj.LoanAmount,
 /*  6 */ obj.InterestAmount,
 /*  7 */ obj.TotalLoanAmount,

 /*  8 */ obj.Is_Cheque_Cash,
 /*  9 */ obj.BankId,
 /* 10 */ obj.BankName,
 /* 11 */ obj.Branch,
 /* 12 */ obj.AccountNo,
 /* 13 */ obj.ChequeNo_Transaction,
 /* 14 */ obj.Cheque_Date,
 /* 15 */ obj.chkDepositeDate,

 /* 16 */ obj.EmailId,
 /* 17 */ obj.AccountHolder,

 /* 18 */ obj.LoanAccountNno,
 /* 19 */ year,
 /* 20 */ Convert.ToInt32(HttpContext.Current.Session["UserId"])
 );

            }

            strResult = operation.ExecuteScalar4Command(insertstatement);

            /* ============================
               5. Update opening balance
               ============================ */
            if (strResult == "100" || strResult == "200")
            {
                decimal newOpeningBalance = openingBalance - delta;
                if (newOpeningBalance < 0)
                    newOpeningBalance = 0;

                string updateBalQry = string.Format(@"
                UPDATE tbl_AccountBankAccount
                SET OpeningBalance = {0}
                WHERE BankId = {1}
                  AND Acadamic_Year = {2}",
                    newOpeningBalance,
                    obj.BankId,
                    year);

                operation.ExecuteReader4Command(updateBalQry);
            }

            if (strResult == "100")
                strResult = LoanAcountNo;

            return strResult;
        }
        catch (Exception ex)
        {
            return "ERR:" + ex.Message;
        }
    }

    //[WebMethod]
    //public static string InsertLoanAcount(LoanAccountDTO obj)
    //{
    //    OperationClass operation = new OperationClass();
    //    string selectStatement = "";
    //    string insertstatement = "";
    //    string strResult = "";

    //    try
    //    {
    //        decimal openingBalance = 0;
    //        decimal loanAmountNew = Convert.ToDecimal(obj.LoanAmount);
    //        decimal loanAmountOld = 0;
    //        decimal balanceDelta = 0;


    //        string balQry = string.Format(@"
    //SELECT ISNULL(OpeningBalance,0)
    //FROM tbl_AccountBankAccount
    //WHERE BankId = {0}
    //  AND Acadamic_Year = {1}",
    //            obj.BankId,
    //            Convert.ToInt32(HttpContext.Current.Session["Year"])
    //        );

    //        string bal = operation.ExecuteScalar4Command(balQry);
    //        openingBalance = string.IsNullOrEmpty(bal) ? 0 : Convert.ToDecimal(bal);

    //        if (obj.radiobutton != "1") // UPDATE MODE
    //        {
    //            string oldLoanQry = string.Format(@"
    //    SELECT ISNULL(LoanAmount,0)
    //    FROM tblLoanAccountMaster
    //    WHERE LoanAcountNo = '{0}'
    //      AND Acadamic_Year = {1}",
    //                obj.LoanAccountNno,
    //                Convert.ToInt32(HttpContext.Current.Session["Year"])
    //            );

    //            string oldLoan = operation.ExecuteScalar4Command(oldLoanQry);
    //            loanAmountOld = string.IsNullOrEmpty(oldLoan) ? 0 : Convert.ToDecimal(oldLoan);
    //        }

    //        // Delta = New Loan - Old Loan
    //        balanceDelta = loanAmountNew - loanAmountOld;

    //        // If extra money is needed, check balance
    //        if (balanceDelta > 0 && balanceDelta > openingBalance)
    //        {
    //            return "-300"; // Insufficient balance
    //        }


    //        // Generate new Loan Account No (ADD only)
    //        selectStatement = @"SELECT ISNULL(MAX(LoanAcountNo),0) + 1 FROM tblLoanAccountMaster";
    //        string LoanAcountNo = operation.ExecuteScalar4Command(selectStatement);

    //        /* ============================
    //           ADD MODE
    //           ============================ */
    //        if (obj.radiobutton == "1")
    //        {
    //            insertstatement = string.Format(@"
    //        IF NOT EXISTS (
    //            SELECT 1 FROM tblLoanAccountMaster 
    //            WHERE LoanAcountNo = '{1}' AND Acadamic_Year = {9}
    //        )
    //        BEGIN
    //            INSERT INTO tblLoanAccountMaster
    //            (
    //                Date,
    //                LoanAcountNo,
    //                Name,
    //                ContactNo,
    //                Address,
    //                Loandate,
    //                LoanAmount,
    //                InterestAmount,
    //                TotalLoanAmount,
    //                PaymentMode,
    //                BankId,
    //                BankName,
    //                BankBranch,
    //                BankAccountNo,
    //                ChequeNo_Transaction,
    //                PaymentDate,
    //                Created_On,
    //                Created_By,
    //                EmailId,
    //                Acadamic_Year,
    //                AccountHolderName
    //            )
    //            VALUES
    //            (
    //                '{0}',
    //                '{1}',
    //                '{2}',
    //                '{3}',
    //                '{4}',
    //                '{5}',
    //                '{6}',
    //                '{7}',
    //                '{8}',
    //                '{10}',
    //                '{11}',
    //                '{12}',
    //                '{13}',
    //                '{14}',
    //                '{15}',
    //                '{16}',
    //                GETDATE(),
    //                {17},
    //                '{18}',
    //                {9},
    //                '{19}'
    //            )
    //            SELECT 100
    //        END
    //        ELSE
    //        BEGIN
    //            SELECT -100
    //        END",
    //            obj.Date,
    //            LoanAcountNo,
    //            obj.Name,
    //            obj.ContactNo,
    //            obj.Description,
    //            obj.LoanDate,
    //            obj.LoanAmount,
    //            obj.InterestAmount,
    //            obj.TotalLoanAmount,
    //            Convert.ToInt32(HttpContext.Current.Session["Year"]),
    //            obj.PaymentMode,
    //            obj.BankId,
    //            obj.BankName,
    //            obj.BankBranch,
    //            obj.BankAccountNo,
    //            obj.ChequeNo_Transaction,
    //            obj.PaymentDate,
    //            Convert.ToInt32(HttpContext.Current.Session["UserId"]),
    //            obj.EmailId,
    //            obj.AccountHolder
    //            );
    //        }
    //        /* ============================
    //           UPDATE MODE
    //           ============================ */
    //        else
    //        {
    //            insertstatement = string.Format(@"
    //        IF EXISTS (
    //            SELECT 1 FROM tblLoanAccountMaster 
    //            WHERE LoanAcountNo = '{18}' AND Acadamic_Year = {19}
    //        )
    //        BEGIN
    //            UPDATE tblLoanAccountMaster SET
    //                Date = '{0}',
    //                Name = '{1}',
    //                ContactNo = '{2}',
    //                Address = '{3}',
    //                Loandate = '{4}',
    //                LoanAmount = '{5}',
    //                InterestAmount = '{6}',
    //                TotalLoanAmount = '{7}',
    //                PaymentMode = '{8}',
    //                BankId = '{9}',
    //                BankName = '{10}',
    //                BankBranch = '{11}',
    //                BankAccountNo = '{12}',
    //                ChequeNo_Transaction = '{13}',
    //                PaymentDate = '{14}',
    //                Modified_On = GETDATE(),
    //                Modified_By = {15},
    //                EmailId = '{16}',
    //                AccountHolderName = '{17}'
    //            WHERE LoanAcountNo = '{18}'
    //              AND Acadamic_Year = {19}

    //            SELECT 200
    //        END
    //        ELSE
    //        BEGIN
    //            SELECT -200
    //        END",
    //            obj.Date,
    //            obj.Name,
    //            obj.ContactNo,
    //            obj.Description,
    //            obj.LoanDate,
    //            obj.LoanAmount,
    //            obj.InterestAmount,
    //            obj.TotalLoanAmount,
    //            obj.PaymentMode,
    //            obj.BankId,
    //            obj.BankName,
    //            obj.BankBranch,
    //            obj.BankAccountNo,
    //            obj.ChequeNo_Transaction,
    //            obj.PaymentDate,
    //            Convert.ToInt32(HttpContext.Current.Session["UserId"]),
    //            obj.EmailId,
    //            obj.AccountHolder,
    //            obj.LoanAccountNno,
    //            Convert.ToInt32(HttpContext.Current.Session["Year"])
    //            );
    //        }

    //        strResult = operation.ExecuteScalar4Command(insertstatement);

    //        if (strResult == "100" || strResult == "200")
    //        {
    //            decimal newOpeningBalance = openingBalance - balanceDelta;

    //            // Safety clamp
    //            if (newOpeningBalance < 0)
    //                newOpeningBalance = 0;

    //            string updateBalQry = string.Format(@"
    //    UPDATE tbl_AccountBankAccount
    //    SET OpeningBalance = {0}
    //    WHERE BankId = {1}
    //      AND Acadamic_Year = {2}",
    //                newOpeningBalance,
    //                obj.BankId,
    //                Convert.ToInt32(HttpContext.Current.Session["Year"])
    //            );

    //            // ❗ FIXED METHOD
    //            operation.ExecuteReader4Command(updateBalQry);
    //        }


    //        // Return generated Loan Account No on ADD
    //        if (strResult == "100")
    //        {
    //            strResult = LoanAcountNo;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return "ERR:" + ex.Message;
    //    }

    //    return strResult;
    //}

    [WebMethod]
    public static List<BusinessEntities> DisplayAccountInformation()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        try
        {
            qry = string.Format(@"select LoanAcountNo,Name,Address,ContactNo,LoanAmount from tblLoanAccountMaster where Acadamic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(qry);
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.LocalAddress = Convert.ToString(row["LoanAcountNo"]);
                business.Name = Convert.ToString(row["Name"]);
                business.Address = Convert.ToString(row["Address"]);
                business.ContactNo = Convert.ToString(row["ContactNo"]);
                business.Amount = Convert.ToDecimal(row["LoanAmount"]);
                ilist.Add(business);
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string EditAccount2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        qry = string.Format(@"SELECT 
    Date,
    LoanAcountNo,
    Name,
    ContactNo,
    Address,
    Loandate,
    LoanAmount,
    EmailId,
    InterestAmount,
    TotalLoanAmount,
    Is_Cheque_Cash AS PaymentMode,
    BankId,
    BankName,
    Branch AS BankBranch,
    AccountNo AS BankAccountNo,
    ChequeNo_Transaction,
    CONVERT(VARCHAR(10), Cheque_Date, 103) AS PaymentDate,

    -- 🔴 NEW FLAG
    CASE 
        WHEN EXISTS (
            SELECT 1 
            FROM tblLoanaaccountentry e
            WHERE e.LoanAcountNo = m.LoanAcountNo
              AND e.Acadamic_Year = m.Acadamic_Year
        ) THEN 1 ELSE 0
    END AS HasPayment

FROM tblLoanAccountMaster m
WHERE LoanAcountNo = {0}
  AND Acadamic_Year = {1};
", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static List<string> GetBank_NamewithDetails(string Bank_Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //            string selectstatment = string.Format(@"SELECT distinct Bank_Id,UPPER(Bank_IFSC_Code)Bank_IFSC_Code,account_no,UPPER(Bank_Name)Bank_Name,
            //UPPER(Branch)Branch,UPPER(Location)Location,Contact_No,UPPER(Address)Address,Is_Cancel_Bank FROM tblBankMaster where bank_name like '{1}%' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Bank_Name);


            string selectstatment = string.Format(@"SELECT distinct a.Id,a.BankName,b.AccountNo ,c.Branch FROM tbl_accountBankList a,tbl_AccountBankAccount b ,TBL_ACCOUNTBANKMASTER c
where a.BankName like '{1}%' and a.Id=b.BankId and b.Branch=c.Branch ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Bank_Name);


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToInt32(rows["Id"]) + "|" + Convert.ToString(rows["bankname"]) + "|" + Convert.ToString(rows["Branch"]) + "|" + Convert.ToString(rows["AccountNo"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static decimal GetBankOpeningBalance(string BankId)
    {
        OperationClass operation = new OperationClass();

        try
        {
            string qry = string.Format(@"
            SELECT ISNULL(OpeningBalance,0)
            FROM tbl_AccountBankAccount
            WHERE BankId = {0}
              AND Acadamic_Year = {1}",
                Convert.ToInt32(BankId),
                Convert.ToInt32(HttpContext.Current.Session["Year"])
            );

            string result = operation.ExecuteScalar4Command(qry);

            return string.IsNullOrEmpty(result) ? 0 : Convert.ToDecimal(result);
        }
        catch
        {
            return 0;
        }
    }


    public class LoanAccountDTO
    {
        public string Date { get; set; }
        public string Name { get; set; }
        public string ContactNo { get; set; }
        public string Description { get; set; }
        public string EmailId { get; set; }
        public string LoanDate { get; set; }
        public string LoanAmount { get; set; }
        public string InterestAmount { get; set; }
        public string TotalLoanAmount { get; set; }

        /* ===== OLD FIELDS (from JS) ===== */
        public string PaymentMode { get; set; }          // will map → Is_Cheque_Cash
        public string BankId { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }            // → Branch
        public string BankAccountNo { get; set; }         // → AccountNo
        public string ChequeNo_Transaction { get; set; }
        public string PaymentDate { get; set; }           // → Cheque_Date

        /* ===== NEW LOGICAL FIELDS ===== */
        public int Is_Cheque_Cash
        {
            get { return Convert.ToInt32(PaymentMode); }
        }

        public string Branch
        {
            get { return BankBranch; }
        }

        public string AccountNo
        {
            get { return BankAccountNo; }
        }

        public string Cheque_Date
        {
            get { return PaymentDate; }   // dd/MM/yyyy
        }

        public string chkDepositeDate { get; set; }  // optional / future

        public string radiobutton { get; set; }
        public string LoanAccountNno { get; set; }
        public string AccountHolder { get; set; }
    }

}