using System;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Net.Mail;

public partial class Rfid : System.Web.UI.Page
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
    public static string InsertupdateCompanyDetails(string Year)
    {
        string strResult = string.Empty;
        OperationClass moti = new OperationClass();
        try
        {
            string Acadmic_Year = moti.ExecuteScalar4Command(string.Format(@"select CompanyCode from tblcompanymaster where rfidno=1 "));
            moti.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set rfidno=0 where CompanyCode={0}", Acadmic_Year));

            string max_Acadmic_Year = moti.ExecuteScalar4Command(string.Format(@"select max(CompanyCode)  from tblcompanymaster"));
            strResult = moti.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set rfidno=1 where CompanyCode={0} begin 
select '143'
end", max_Acadmic_Year));
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
        
    }
        
}