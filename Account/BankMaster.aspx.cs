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

public partial class Account_BankMaster : System.Web.UI.Page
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

        string qry = string.Format(@"SELECT ID, BANKNAME FROM TBL_ACCOUNTBANKLIST ORDER BY BANKNAME;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string NewBankEntry(string BankName)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        string qry = string.Format(@"IF NOT EXISTS(SELECT ID FROM TBL_ACCOUNTBANKLIST WHERE BANKNAME = '{0}')
BEGIN
    INSERT INTO TBL_ACCOUNTBANKLIST (BANKNAME, CREATEDON, CREATEDBY)
    VALUES('{0}', GETDATE(), '{1}');
    SELECT @@IDENTITY;
END
ELSE
BEGIN
    SELECT '-1';
END", BankName.ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

    [WebMethod]
    public static string NewBankMasterEntry(string BankName, string Branch, string Address, string ContactNumber, string val, string IFSC)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        // string insertstatment = "";
        try
        {


            //Address = Address.Replace("'", "''");
            if (val == "-1")
            {
                strResult = "-1";

            }
            else if (val == "1")
            {
                Int32 year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
                Int32 id = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
                qry = string.Format(@"IF NOT EXISTS
(SELECT Id FROM tbl_AccountBankMaster WHERE IFSCCode = '{6}')
BEGIN
	INSERT INTO TBL_ACCOUNTBANKMASTER 
	(BankName, Branch, Address, ContactNumber, Created_On,Created_By, Acadmic_year,IFSCCode)
	VALUES ('{0}', '{1}', '{2}', '{3}',GETDATE(),'{4}','{5}','{6}');	
    SELECT @@IDENTITY;
END
ELSE
BEGIN
	SELECT '-1';
END", BankName, Branch.ToUpper(), Address.ToUpper(), ContactNumber.ToUpper(), id, year, IFSC);
            }
            else if (val == "2")
            {
                qry = string.Format(@"IF NOT EXISTS(SELECT id FROM tbl_AccountBankMaster WHERE BankName = '{0}')
BEGIN
    UPDATE tbl_AccountBankMaster SET bankName = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
    SELECT '200';
END
ELSE
BEGIN
	SELECT '-1';
END", BankName,
    Branch.ToUpper(),
    Address.ToUpper(),
    ContactNumber.ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
    Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()));
            }
            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception e)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayBranchInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        // Added Academic Year Condition
        qry = string.Format(@"select a.Id, b.BankName,branch,address,contactnumber from tbl_AccountBankMaster a,tbl_accountBankList b 
where b.BankName=a.BankName and acadmic_year={0} 
order by BankName;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string EditBranch2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select id, bankName,branch,address,contactnumber,IFSCCode from tbl_AccountBankMaster where id={0}  and Acadmic_year={1} ;", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string UpdateBank(string BankName, string Branch, string Address, string ContactNumber, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        OperationClass operation = new OperationClass();


        qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_AccountBankMaster WHERE IFSCCode = '{0}' )
        BEGIN
        	UPDATE tbl_AccountBankMaster
        	SET Branch = '{1}', Address = '{2}', ContactNumber = '{3}', Modified_On = GETDATE(), Modified_By = '{5}', Acadmic_year = {4}
        	WHERE Id = {6} and Acadmic_year = {4};
        	SELECT '200';
        END
        ELSE
        BEGIN
        	SELECT '-1';
        END", BankName, Branch, Address, ContactNumber, Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string Deletebatch(string Id)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            //strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbl_AccountBankMaster where id={0}sdf and Acadmic_year={1} ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            strresult = opration.ExecuteScalar4Command(string.Format(@"IF NOT EXISTS
(SELECT Id FROM tbl_AccountBankAccount WHERE Branch = '{0}' and Acadamic_Year={1})
BEGIN
	delete from tbl_AccountBankMaster where id={0} and Acadmic_year={1}
SELECT '1';
END
ELSE
BEGIN
	SELECT '-1';
END", Id, Convert.ToInt32(HttpContext.Current.Session["Year"])));
        }
        catch (Exception ex)
        {
            return null;
        }
        return strresult;
    }

    [WebMethod]
    public static string TransferBanksToNextYear(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        try
        {
            if (HttpContext.Current.Session["Year"] == null)
                return "Error: Session Year is missing.";

            int currentYear = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            int nextYear = 0;

            // 🔹 Step 1: Get next academic year ID
            string qryNext = string.Format(@"SELECT TOP 1 CompanyCode 
                                         FROM tblcompanymaster 
                                         WHERE CompanyCode > {0} 
                                         ORDER BY CompanyCode ASC", currentYear);
            DataTable dtNext = operation.GetTable4Command(qryNext);
            if (dtNext.Rows.Count == 0)
                return "Next academic year not found.";

            nextYear = Convert.ToInt32(dtNext.Rows[0]["CompanyCode"]);

            // 🔹 Step 2: Split selected IDs (comma-separated)

            //  (This is the original commented-out code, left as-is)
            //  string[] arr = Id.Split(',');
            //  foreach (string bankId in arr)
            //  {
            //      if (string.IsNullOrWhiteSpace(bankId)) continue;
            //      ... (rest of original commented code) ...
            //  }

            // 🔹 Split selected bank IDs
            string[] arr = Id.Split(',');
            foreach (string bankId in arr)
            {
                if (string.IsNullOrWhiteSpace(bankId)) continue;

                // 1️⃣ Fetch bank info from year-specific table
                string qryBank = string.Format("SELECT BankName, Branch, Address, ContactNumber, IFSCCode FROM tbl_AccountBankMaster WHERE Id={0} AND Acadmic_year={1}", bankId, currentYear);
                dt = operation.GetTable4Command(qryBank);
                if (dt.Rows.Count == 0) continue;

                DataRow row = dt.Rows[0];
                string bankName = row["BankName"].ToString();
                string ifscCode = row["IFSCCode"].ToString();

                // 2️⃣ Get or insert global BankId
                string qryGlobal = string.Format("SELECT Id FROM tbl_accountBankList WHERE BankName='{0}'", bankName);
                DataTable dtGlobal = operation.GetTable4Command(qryGlobal);
                int globalBankId;
                if (dtGlobal.Rows.Count == 0)
                {
                    string insertGlobal = string.Format("INSERT INTO tbl_accountBankList (BankName, CreatedOn, CreatedBy) VALUES ('{0}', GETDATE(), 1); SELECT SCOPE_IDENTITY()", bankName);
                    globalBankId = Convert.ToInt32(operation.ExecuteScalar4Command(insertGlobal));
                }
                else
                {
                    globalBankId = Convert.ToInt32(dtGlobal.Rows[0]["Id"]);
                }

                // 🔹 Check if bank or its accounts already exist in next year by IFSC
                string qryCheckNext = string.Format(@"
    SELECT 
        (SELECT COUNT(*) FROM tbl_AccountBankMaster WHERE IFSCCode = '{0}' AND Acadmic_year = {1}) +
        (SELECT COUNT(*) FROM tbl_AccountBankAccount WHERE IFSCCode = '{0}' AND Acadamic_Year = {1}) 
    AS TotalCount", ifscCode, nextYear);

                DataTable dtCheckNext = operation.GetTable4Command(qryCheckNext);
                int totalCount = 0;

                if (dtCheckNext.Rows.Count > 0)
                {
                    totalCount = Convert.ToInt32(dtCheckNext.Rows[0]["TotalCount"]);
                }

                if (totalCount > 0)
                {
                    // Immediately return if it exists in either table
                    return string.Format("Bank '{0}' (IFSC: {1}) or its accounts already exist in the {2} academic year.", bankName, ifscCode, nextYear);
                }

                // 3️⃣ Insert into tbl_AccountBankMaster for next year if IFSC not exists
                // (Declaring dtCheck here as it was missing in the original)
                DataTable dtCheck = new DataTable();
                string qryCheckMaster = string.Format("SELECT COUNT(*) AS Cnt FROM tbl_AccountBankMaster WHERE IFSCCode='{0}' AND Acadmic_year={1}", ifscCode, nextYear);
                dtCheck = operation.GetTable4Command(qryCheckMaster);
                if (Convert.ToInt32(dtCheck.Rows[0]["Cnt"]) == 0)
                {
                    string qryInsertMaster = string.Format(@"
                INSERT INTO tbl_AccountBankMaster
                (BankName, Branch, Address, ContactNumber, IFSCCode, Created_On, Created_By, Acadmic_year)
                VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', GETDATE(), 1, {5})",
                        bankName, row["Branch"], row["Address"], row["ContactNumber"], ifscCode, nextYear);

                    operation.GetTable4Command(qryInsertMaster);
                }

                // 4️⃣ Insert corresponding account records for next year using IFSC
                string qryInsertAccount = string.Format(@"
                INSERT INTO tbl_AccountBankAccount
                (BankId, Branch, AccountNo, AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode,
                 DateOfOpening, OpeningBalance, Created_On, Created_By, IsSelected, Address, MainBalance,
                 TransactionType, chkDepositeDate, Acadamic_Year, AccountHolderName1, Bankname)
                SELECT {0}, Branch, AccountNo, AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode,
                       DateOfOpening, OpeningBalance, GETDATE(), 1, 1, Address, MainBalance,
                       TransactionType, chkDepositeDate, {1}, AccountHolderName1, Bankname
                FROM tbl_AccountBankAccount
                WHERE IFSCCode='{2}' AND Acadamic_Year={3}",
                        globalBankId, nextYear, ifscCode, currentYear);

                operation.GetTable4Command(qryInsertAccount);
            }


            strResult = "Selected bank(s) successfully transferred to next academic year.";
        }
        catch (Exception ex)
        {
            strResult = "Error: " + ex.Message;
        }

        return strResult;
    }



}









