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
public partial class ParentsLogin_NewsCirculars : System.Web.UI.Page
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
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            // Using the requested stored procedure: EXEC isp_getPreLoginScreensData 'Circulars', 0
            string[] ParameterName = { "@flag", "@academicYear" };
            object[] ParameterValue = { "Circulars", "0" };
            DataTable dt = operation.GetTable("isp_getPreLoginScreensData", ParameterName, ParameterValue);            
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    // Handling flexibility in column names based on common SP outputs
                    buss.Date = rows.Table.Columns.Contains("Date") ? Convert.ToString(rows["Date"]) :
                                rows.Table.Columns.Contains("TodayDate") ? Convert.ToDateTime(rows["TodayDate"]).ToString("dd/MM/yyyy") : "";
                    
                    buss.Time = rows.Table.Columns.Contains("Timing") ? Convert.ToString(rows["Timing"]) : "";
                    buss.Subject = rows.Table.Columns.Contains("Subject") ? Convert.ToString(rows["Subject"]) : "";
                    buss.School = rows.Table.Columns.Contains("Description") ? Convert.ToString(rows["Description"]) : "";
                    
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