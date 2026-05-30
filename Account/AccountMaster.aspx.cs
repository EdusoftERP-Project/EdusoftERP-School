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

public partial class Accounts_AccountMaster : System.Web.UI.Page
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
    public static string NewAccountEntry(string Bankname, string BankId, string Branch, string AccountNo, string Address, string AccountHolderName, string BankMobile, string BankEmail, string AccountType, string IFSCCode, string DateOfOpening, string OpeningBalance, string IsSelected, string val,string AccountHolderNameVal)
    {
        string strResult = string.Empty; string strResult11 = string.Empty;

        string AccountHolderName1;
        string strResult22 = string.Empty;

        string qry = "";
        string qry22 = "";
        OperationClass operation = new OperationClass();
        //DateTime dtOpeningDate = new DateTime();
        //dtOpeningDate = DateTime.ParseExact(DateOfOpening, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        //DateOfOpening = dtOpeningDate.ToString("MM/dd/yyyy");

        if (val == "-1")
        {
            strResult = "-1";

        }
        else if (val == "1")
        {


            qry22 = string.Format(@" SELECT COALESCE(MAX(
    CASE 
         WHEN ISNUMERIC(AccountHolderName) =  NULL THEN 0
        ELSE AccountHolderName END), 0) AS MaxAccountHolderName
FROM tbl_AccountBankAccount
WHERE Acadamic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            strResult22 = operation.ExecuteScalar4Command(qry22);
            //return strResult22;

            int acountholdername = Convert.ToInt32(strResult22);
            if (acountholdername != 1)
                acountholdername = acountholdername + 1;
            //AccountHolderName1 = acountholdername.ToString();
            AccountHolderName1 = AccountHolderNameVal.ToString();



            qry = string.Format(@"IF NOT EXISTS
(SELECT Id,convert(decimal(10,2), mainbalance),convert(decimal(10,2),OpeningBalance) FROM tbl_AccountBankAccount WHERE BankId = '{0}' AND Branch = '{1}' and AccountNo='{2}')
BEGIN
	INSERT INTO tbl_AccountBankAccount 
	(BankId, Branch, AccountNo,Address,AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening,mainbalance,IsSelected,Created_On, Created_By,OpeningBalance,TransactionType,chkDepositeDate,Acadamic_Year,AccountHolderName1,Bankname)
	VALUES ('{0}', '{1}', '{2}', '{3}','{4}','{5}','{6}','{7}','{8}','{9}',{10},'{11}', GETDATE(), '{12}',{13},1,'{9}',{14},'{15}','{16}')	
    SELECT @@IDENTITY
END
ELSE
BEGIN 
	SELECT '-1'
END",
  BankId, //0
  Branch.ToUpper(),
  AccountNo.ToUpper(),
  Address.ToUpper(),
 AccountHolderName1.ToUpper(),

  BankMobile.ToUpper(),
  BankEmail,
  AccountType,
  IFSCCode,
  DateOfOpening,
  OpeningBalance == "" ? "0" : OpeningBalance,
  IsSelected,

  Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
  OpeningBalance == "" ? "0" : OpeningBalance, Convert.ToInt32(HttpContext.Current.Session["Year"]), AccountHolderName, Bankname);
            #region
            //            if (OpeningBalance!="0")
            //            {
            //                string qry1 = string.Format(@"INSERT INTO tbl_AccountBankAccount 
            //	(BankId, Branch, AccountNo,Address,AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening, OpeningBalance,IsSelected,Created_On, Created_By)
            //	VALUES ('{0}', '{1}', '{2}', '{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}', GETDATE(), '{12}')	
            //    SELECT @@IDENTITY
            //END
            //ELSE
            //BEGIN 
            //	SELECT '-1'
            //END",
            //      BankId,
            //      Branch.ToUpper(),
            //      AccountNo.ToUpper(),
            //      Address.ToUpper(),
            //      AccountHolderName.ToUpper(),
            //      BankMobile.ToUpper(),
            //      BankEmail,
            //      AccountType,
            //      IFSCCode,
            //      dtOpeningDate,
            //      OpeningBalance == "" ? "0" : OpeningBalance,
            //      IsSelected,

            //      Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
            //            }
            //            strResult11 = operation.ExecuteScalar4Command(qry1);

            #endregion

        }
        else if (val == "2")
        {

            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_AccountBankAccount WHERE BankId = '{0}' and Acadamic_Year={10} )
BEGIN
    UPDATE tbl_AccountBankAccount SET BankId = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2} and Acadamic_Year={10}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END", BankId,
Branch.ToUpper(),
AccountNo.ToUpper(),
AccountHolderName.ToUpper(),
BankMobile.ToUpper(),
BankEmail,
AccountType.ToUpper(),
IFSCCode.ToUpper(),
DateOfOpening,
OpeningBalance.ToUpper(),
Convert.ToInt32(HttpContext.Current.Session["Year"]),
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), OpeningBalance.ToUpper());

        }
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }




    [WebMethod]
    public static string DisplayAccountInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        //qry = string.Format(@"select a.Id, b.BankName,c.Id,c.Branch,AccountNo,a.AccountHolderName,a.AccountHolderName1,
        //case when AccountType=1 then 'SAVING' when AccountType=2 then 'CURRENT'  end AccountType,
        // cast (mainbalance as decimal(10,2)) as OpeningBalance  from tbl_AccountBankAccount a,tbl_accountBankList b ,tbl_accountBankMaster c,tbl_PettyCashEntry d
        //where b.Id=a.BankId and c.Id=a.Branch and a.Acadamic_Year={0} and convert(varchar(10),d.ID)=a.AccountHolderName", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        //dt = operation.GetTable4Command(qry);


        //        qry = string.Format(@"select a.Id, b.BankName,c.Id,c.Branch,AccountNo,a.AccountHolderName,a.AccountHolderName1,
        //case when AccountType=1 then 'SAVING' when AccountType=2 then 'CURRENT'  end AccountType,
        // cast (mainbalance as decimal(10,2)) as OpeningBalance  from tbl_AccountBankAccount a,tbl_accountBankList b ,tbl_accountBankMaster c,tbl_PettyCashEntry d
        //where b.Id=a.BankId and  c.IFSCCode=a.IFSCCode  and d.PettyCashType=a.AccountHolderName1", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        int academicYear = Convert.ToInt32(HttpContext.Current.Session["Year"]);

        qry = string.Format(@"
SELECT DISTINCT 
    a.Id AS AccountId,
    b.BankName,
    c.Id AS BankMasterId,
    c.Branch,
    a.AccountNo,
    a.AccountHolderName,
    a.AccountHolderName1,
    CASE 
        WHEN a.AccountType = 1 THEN 'SAVING'
        WHEN a.AccountType = 2 THEN 'CURRENT'
    END AS AccountType,
    CAST(a.MainBalance AS DECIMAL(10,2)) AS OpeningBalance
FROM 
    tbl_AccountBankAccount a
INNER JOIN 
    tbl_AccountBankList b ON b.Id = a.BankId
INNER JOIN 
    tbl_AccountBankMaster c ON c.IFSCCode = a.IFSCCode AND c.Acadmic_year = a.Acadamic_Year
INNER JOIN 
    tbl_PettyCashEntry d ON d.PettyCashType = a.AccountHolderName1
WHERE 
    a.Acadamic_Year = {0}", academicYear);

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

        qry = string.Format(@"select a.Id, BankId, Branch, AccountNo, a.Address, a.AccountHolderName,PettyCashType, BankMobile, 
BankEmail, AccountType, IFSCCode,isnull(convert(varchar,a.DateOfOpening,103),'')DateOfOpening, 
MainBalance,IsSelected from tbl_AccountBankAccount a,tbl_PettyCashEntry b  where a.id='{0}' and convert(varchar(10),b.ID)=a.AccountHolderName;", Id);
        dt = operation.GetTable4Command(qry);



        //DataColumn idColumn = dt.Columns.Add("Id", typeof(string));


        //HttpContext.Current.Session["UserName"] = dt;
        //HttpContext.Current.Session["IdColumn"] = idColumn;

        HttpContext.Current.Session["ankit"] = dt.Rows[0]["Id"].ToString();

        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string UpdateAccount(string Bankname, string BankId, string Branch, string AccountNo, string Address, string AccountHolderName, string BankMobile, string BankEmail, string AccountType, string IFSCCode, string DateOfOpening, string OpeningBalance, string IsSelected, string val)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";


        OperationClass operation = new OperationClass();


        qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_AccountBankAccount WHERE BankId = '{0}'  and Acadamic_Year={15}  )
        BEGIN
        	UPDATE tbl_AccountBankAccount
        	SET BankId = '{0}', Branch = '{1}', AccountNo = '{2}', AccountHolderName = '{3}', BankMobile = '{4}', BankEmail = '{5}', AccountType = {6}, IFSCCode = '{7}', DateOfOpening ='{8}', OpeningBalance = {9}, IsSelected = {10},Modified_On = GETDATE(), Modified_By = '{11}', MainBalance={13}, Address='{14}' 
        	WHERE Id = {12} and Acadamic_Year={15} ;
        	SELECT '200';
        END
        ELSE
        BEGIN
        	SELECT '-1';
        END", BankId, Branch, AccountNo, AccountHolderName, BankMobile, BankEmail, AccountType, IFSCCode, DateOfOpening, OpeningBalance, IsSelected,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(HttpContext.Current.Session["ankit"]), OpeningBalance, Address, Convert.ToInt32(HttpContext.Current.Session["Year"]));


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string DropdownlistForBranch(string Id)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();


        string qry = string.Format(@"select distinct a.IFSCCode 'id',branch from tbl_AccountBankMaster a,tbl_accountBankList b
            where b.BankName=a.BankName and b.Id='{0}' and Acadmic_year='{1}';", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string Dropdownlistofifsc(string ifsc)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();


        string qry = string.Format(@"select distinct a.IFSCCode 'id',IFSCCode from tbl_AccountBankMaster a,tbl_accountBankList b
            where b.BankName=a.BankName and a.IFSCCode='{0}' and Acadmic_year='{1}';", ifsc, Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
            strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbl_AccountBankAccount where id={0} and Acadamic_Year={1} ", Id, Convert.ToInt32(HttpContext.Current.Session["Year"])));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }


    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();

        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select AccountHolderName as ID,PettyCashType from tbl_PettyCashEntry   where Acadamic_Year={0} order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}

