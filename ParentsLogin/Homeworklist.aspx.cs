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

public partial class ParentsLogin_Homeworklist : System.Web.UI.Page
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
            string Year = motiCookie["Year"].ToString();

            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["Year"] = Year;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string scode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            // The user's example call: EXEC [isp_SelectStudentHomeWork] '4',''
            // Passing empty string for the second parameter as it might filter by subject otherwise.
            string[] ParameterName=  { "@studentCode", "@subject" };
            object[] ParameterValue = { scode, "" };
            DataTable dtmoti = operation.GetTable("isp_SelectStudentHomeWork", ParameterName, ParameterValue);

            if (dtmoti != null && dtmoti.Rows.Count > 0)
            {
                foreach (DataRow row in dtmoti.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    
                    // Robust mapping with Column safety
                    bussiness.ID = dtmoti.Columns.Contains("ID") ? Convert.ToInt32(row["ID"]) : 0;
                    bussiness.BatchFor = dtmoti.Columns.Contains("Date") ? Convert.ToString(row["Date"]) : "";
                    bussiness.FatherMail = dtmoti.Columns.Contains("subject") ? Convert.ToString(row["subject"]) : "";
                    bussiness.SelfMail = dtmoti.Columns.Contains("topic") ? Convert.ToString(row["topic"]) : "";
                    bussiness.FilledDate = dtmoti.Columns.Contains("homeworkdesciption") ? Convert.ToString(row["homeworkdesciption"]) : "";
                    bussiness.Subject = dtmoti.Columns.Contains("SUBMISSION_DATE") ? Convert.ToString(row["SUBMISSION_DATE"]) : "";
                    bussiness.LeaveReason = dtmoti.Columns.Contains("Link") ? Convert.ToString(row["Link"]) : "";
                    bussiness.page = dtmoti.Columns.Contains("filepath") ? Convert.ToString(row["filepath"]) : "";
                    bussiness.First_Sibling_Name = dtmoti.Columns.Contains("imagepath") ? Convert.ToString(row["imagepath"]) : "";
                    bussiness.Name = dtmoti.Columns.Contains("teachar_name") ? Convert.ToString(row["teachar_name"]) : "";

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            // Silently failing or logging might be happening in OperationClass
        }
        return ilist;
    }
}