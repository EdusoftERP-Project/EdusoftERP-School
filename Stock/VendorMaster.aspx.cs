using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class Stock_VendorMaster : System.Web.UI.Page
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
    public static string InsertData(string VendorName, string Date, string Address, string ContactNo, string Email_ID, string Purpose, string Val, string ContactNAME)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

       if(Val=="1")
       {
           Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
           string str1 = Date1.ToString("MM/dd/yyyy");

           qry = string.Format(@"INSERT INTO tblVenderMaster (Vender_Name, Date, Address, Contact,Email, Purpose, Created_On, Created_by,Academic_year,contperson)
VALUES('{0}', '{1}', '{2}', {3}, '{4}', '{5}', GETDATE(), '{6}',{7},'{8}');
SELECT @@IDENTITY;",
                   VendorName,
                    str1,
                   Address,
                   ContactNo,
                   Email_ID,
                   Purpose,
                   Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), ContactNAME
                   );
        }
       
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }


    [WebMethod]
    public static string DisplayVendorInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select ID,Vender_Name,ISNULL(CONVERT(varchar,Date,103),'')Date,Contact as'Contact_No',Email as 'Email_ID',address as 'Address',purpose as 'Purpose' ,isnull(contperson,'') as 'ContactPerson' from tblVenderMaster");
        dt = operation.GetTable4Command(qry); 
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditVendor3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select ID, isnull(convert(varchar,Date,103),'')Date , Vender_Name, Address, Contact,Email, Purpose,contperson from tblVenderMaster where Id='{0}';", ID);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateVendorInfo(string Name, string Date, string Address, string ContactNo, string Email, string purpose, string val, string Id, string ContactNAME)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = Date1.ToString("MM/dd/yyyy");
            qry = string.Format(@"UPDATE tblVenderMaster
	SET Date = '{0}', Vender_Name = '{1}', Address = '{2}', Contact = '{3}', Email = '{4}', Purpose = '{5}',Modified_on = GETDATE(), Modified_by = '{6}',contperson='{8}'
	WHERE ID = {7};
	SELECT '200';", str1,Name, Address, ContactNo, Email, purpose,
         Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id, ContactNAME);
            dt = operation.GetTable4Command(qry);
        }
       
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string DeleteVendorMaster(string Vendorid)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tblVenderMaster  WHERE Id = {0} and academic_year={2}; 
SELECT '200';", Vendorid, Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()), Convert.ToInt32(HttpContext.Current.Session["Year"]));
        strResult = operation.ExecuteScalar4Command(qry);

        return strResult;
    }
}