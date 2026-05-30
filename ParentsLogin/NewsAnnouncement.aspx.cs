using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;
public partial class ParentsLogin_NewsAnnouncement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            
//                details = string.Format(@"select Id,convert(varchar,TodayDate,103) as 'Date',Timing,Subject,Description,Active from tbl_MasterNews 
//                              where Acadmic_Year={0} order by TodayDate desc", HttpContext.Current.Session["Year"]);

            details = string.Format(@"select Id,convert(varchar,issuedate,103) as 'Date',notice as Subject,
isactive as isactive
from tblstudentannouncement where Acadmic_Year={0} order by Date desc", HttpContext.Current.Session["Year"]);

                DataTable dt = operation.GetTable4Command(details);
                //DataTable dt1 = operation.GetTable4Command(string.Format(@"select Active from tbl_MasterNews where Acadmic_Year={0}", HttpContext.Current.Session["Year"]));

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        if (Convert.ToString(rows["isactive"]) == "1")
                        {
                            BusinessEntities buss = new BusinessEntities();
                            buss.ID = Convert.ToInt32(rows["Id"]);
                            buss.Date = Convert.ToString(rows["Date"]);
                         //   buss.Time = Convert.ToString(rows["Timing"]);
                            buss.Subject = Convert.ToString(rows["Subject"]);
                           // buss.School = Convert.ToString(rows["Description"]);
                            ilist.Add(buss);
                        }
                    }
                }
            }
     
        catch (Exception ex)
        {
        }
        return ilist;
    }
}