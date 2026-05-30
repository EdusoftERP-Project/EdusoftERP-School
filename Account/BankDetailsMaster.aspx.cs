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

public partial class Accounts_BankDetailsMaster : System.Web.UI.Page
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
    public static string DisplayBankInfo(string Id)
       {
           string strResult = string.Empty;
           OperationClass operation = new OperationClass();
           DataTable dt = new DataTable();

        //           string qry = string.Format(@"select UPPER(LEFT(a.BankName,1))+UPPER(SUBSTRING(a.BankName,2,LEN(a.BankName))) BankName ,c.BankId, UPPER(LEFT(b.Branch,1))+UPPER(SUBSTRING(b.Branch,2,LEN(b.Branch))) Branch,AccountNo,OpeningBalance 
        //from tbl_AccountBankAccount c,tbl_AccountBankMaster b ,tbl_accountBankList a where  a.BankName=c.BankName and b.IFSCCode=c.Branch 
        //and a.Id='{0}'
        //and Acadamic_Year={1}", Id,Convert.ToInt32(HttpContext.Current.Session["year"]));
        string qry = string.Format(@"select UPPER(LEFT(a.BankName,1))+UPPER(SUBSTRING(a.BankName,2,LEN(a.BankName))) BankName ,c.BankId, UPPER(LEFT(b.Branch,1))+UPPER(SUBSTRING(b.Branch,2,LEN(b.Branch))) Branch,AccountNo,OpeningBalance 
from tbl_AccountBankAccount c,tbl_AccountBankMaster b ,tbl_accountBankList a where  a.BankName=c.BankName and b.IFSCCode=c.IFSCCode 
and a.Id='{0}'
and Acadamic_Year={1}", Id, Convert.ToInt32(HttpContext.Current.Session["year"]));

        dt = operation.GetTable4Command(qry);
           strResult = operation.ConvertDataTableTojSonString(dt);
           return strResult;
       }
}