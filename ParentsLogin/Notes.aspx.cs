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

public partial class ParentsLogin_Notes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
    public static List<BusinessEntities> getmotidetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dta = operation.GetTable4Command(string.Format(@"select Batch_Code, Class_Name, Division from tbladmissionfeemaster where acadmic_year={0} and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            if (dta != null && dta.Rows.Count > 0)
            {
                string batch = dta.Rows[0]["Batch_Code"].ToString();
                string classid = dta.Rows[0]["Class_Name"].ToString();
                string division = dta.Rows[0]["Division"].ToString();
                string year = HttpContext.Current.Session["Year"].ToString();

                string details = string.Format(@"exec [dbo].[api_getStudentNotes] '{0}', '{1}', '{2}', '{3}', 0", year, batch, classid, division);
                DataTable dt = operation.GetTable4Command(details);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bus = new BusinessEntities();
                        // Aligned mapping for api_getStudentNotes based on Homeworklist style
                        bus.ID = dt.Columns.Contains("id") ? Convert.ToInt32(row["id"]) : 0;
                        bus.BatchFor = dt.Columns.Contains("Date") ? row["Date"].ToString() : "";
                        bus.FatherMail = dt.Columns.Contains("subject") ? row["subject"].ToString() : "";
                        bus.SelfMail = dt.Columns.Contains("topic") ? row["topic"].ToString() : "";
                        bus.FilledDate = dt.Columns.Contains("notes") ? row["notes"].ToString() : 
                                         dt.Columns.Contains("homeworkdesciption") ? row["homeworkdesciption"].ToString() : "";
                        
                        bus.First_Sibling_Name = dt.Columns.Contains("imagepath") ? row["imagepath"].ToString() : "";
                        bus.page = dt.Columns.Contains("pdf") ? row["pdf"].ToString() : 
                                   dt.Columns.Contains("filepath") ? row["filepath"].ToString() : "";
                        
                        bus.LeaveReason = dt.Columns.Contains("Video") ? row["Video"].ToString() : 
                                          dt.Columns.Contains("Link") ? row["Link"].ToString() : "";
                        
                        bus.Name = dt.Columns.Contains("teacher_name") ? row["teacher_name"].ToString() : 
                                   dt.Columns.Contains("teachar_name") ? row["teachar_name"].ToString() : "";
                        
                        ilist.Add(bus);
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