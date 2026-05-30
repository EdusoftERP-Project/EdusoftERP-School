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

public partial class ParentsLogin_MyNotice : System.Web.UI.Page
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

            details = string.Format(@"select  convert(varchar(10), issuedate, 103)issuedate,subject,notice,image_path  from tblstudentnotice
where  Acadmic_Year={0} and ( section='all' or std='all')  and student_code='all' and isnull(isactive,0)!=0 order by issuedate desc", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]);
            DataTable dt = operation.GetTable4Command(details);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    BusinessEntities buss = new BusinessEntities();

                    buss.Date = Convert.ToString(rows["issuedate"]);
                    buss.Subject = Convert.ToString(rows["subject"]);
                    buss.School = Convert.ToString(rows["notice"]);
                    if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(rows["image_path"]))))
                    {
                        buss.Imagepath = Convert.ToString(rows["image_path"]);
                    }
                    else
                    {
                        buss.Imagepath = "";
                    }                    
                    ilist.Add(buss);
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }
}