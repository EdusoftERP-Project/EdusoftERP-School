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
using System.Text;
using System.IO;
using System.Globalization;

public partial class SearchEngine : System.Web.UI.Page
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
    public static List<BusinessEntities> getName(string Search)
    {        
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToString(HttpContext.Current.Session["UserName"].ToString().ToUpper()) != "ADMIN" && Convert.ToString(HttpContext.Current.Session["UserName"].ToString().ToUpper()) != "SUPERADMIN")
            {
                string selectstatment = (string.Format(@"select Menu_Name,url From menu_master as a left outer join Access_Details as b on b.Menu_ID=a.Menu_ID 
and a.Parent_Menu_ID=a.Parent_Menu_ID where UserId={0} and menu_name like '%{1}%'", Convert.ToInt32(HttpContext.Current.Session["UserID"]), Search));
                DataTable dt = operation.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Name = Convert.ToString(rows["Menu_Name"]);
                        business.L = Convert.ToString(rows["url"]);
                        ilist.Add(business);
                    }
                }
            }
            else if (Convert.ToString(HttpContext.Current.Session["UserName"].ToString().ToUpper()) == "ADMIN" || Convert.ToString(HttpContext.Current.Session["UserName"].ToString().ToUpper()) == "SUPERADMIN")
            {
                string selectstatment = (string.Format(@"select Distinct Menu_Name,url From Menu_master where Menu_Name like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Search));
                DataTable dt = operation.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dt;
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Name = Convert.ToString(rows["Menu_Name"]);
                        business.L = Convert.ToString(rows["url"]);
                        ilist.Add(business);
                    }
                }
            }
        }

        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetMenusAccess()//moti start
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = new DataTable();
            if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1)

                dtmenudetails = operation.GetTable4Command(string.Format(@"SELECT Menu_ID,Parent_Menu_ID  FROM   Access_Details  WHERE  UserId={0} and Parent_Menu_ID=1 "
                    , HttpContext.Current.Session["UserID"]));

            if (dtmenudetails.Rows.Count > 0)
            {
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    bussiness.ParentID = Convert.ToString(rows["Parent_Menu_ID"]);

                    ilist.Add(bussiness);
                }
            }
           
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    //moti start
   

}
