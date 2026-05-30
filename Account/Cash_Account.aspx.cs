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

public partial class Account_Cash_Account : System.Web.UI.Page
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
    public static string DisplayBranchInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id,Cash_Account from tblCashAccount order by Cash_Account;");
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
END", Branch,Id, Convert.ToInt32(HttpContext.Current.Session["Year"].ToString()), Convert.ToInt32(HttpContext.Current.Session["UserID"]));


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}