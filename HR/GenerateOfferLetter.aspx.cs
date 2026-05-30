using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_GenerateOfferLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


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
    public static string GenerateOfferLetter(int ID)
    {

        string strResult1 = string.Empty;
        string FullName = string.Empty;
        List<string> ilist = new List<string>();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = "";

        OperationClass operation = new OperationClass();
        //        qry = string.Format(@"select a.Id,a.Post,a.Gender,b.Address as StaffAdr,a.MarritalStatus,a.Name,convert(varchar ,a.Interview_Date,103)Interview_Date,
        //        CONVERT(varchar,b.Joining_Date,103)Joining_Date,b.Timing,c.OrgName,c.Address,c.trust 
        //from tbl_HRInterviewMaster a,tbl_HROfferLatter b ,tblorgmaster c  where a.id=b.Id and a.Id='{0}'", ID, HttpContext.Current.Session["Year"]);
        //        dt = operation.GetTable4Command(qry);
        qry = string.Format(@"SELECT a.Id, [dbo].[Arvind_InitCap](b.Post)Post,[dbo].[Arvind_InitCap](b.Address) as StaffAdr,CASE
        WHEN DAY(b.Interview_Date) IN (11, 12, 13) THEN 
            LOWER(CONVERT(VARCHAR, DAY(b.Interview_Date))) + 'th ' + [dbo].[Arvind_InitCap](FORMAT(b.Interview_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 1 THEN 
            LOWER(CONVERT(VARCHAR, DAY(b.Interview_Date))) + 'st ' + [dbo].[Arvind_InitCap](FORMAT(b.Interview_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 2 THEN 
            LOWER(CONVERT(VARCHAR, DAY(b.Interview_Date))) + 'nd ' + [dbo].[Arvind_InitCap](FORMAT(b.Interview_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 3 THEN 
            LOWER(CONVERT(VARCHAR, DAY(b.Interview_Date))) + 'rd ' + [dbo].[Arvind_InitCap](FORMAT(b.Interview_Date, 'MMMM yyyy'))
        ELSE 
            LOWER(CONVERT(VARCHAR, DAY(b.Interview_Date))) + 'th ' + [dbo].[Arvind_InitCap](FORMAT(b.Interview_Date, 'MMMM yyyy'))
    END AS Interview_Date, [dbo].[Arvind_InitCap](b.Name)Name, b.Gender, b.MarritalStatus,CASE WHEN DAY(a.Joining_Date) IN (11, 12, 13) THEN 
            LOWER(CONVERT(VARCHAR, DAY(a.Joining_Date))) + 'th ' + [dbo].[Arvind_InitCap](FORMAT(a.Joining_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 1 THEN 
            LOWER(CONVERT(VARCHAR, DAY(a.Joining_Date))) + 'st ' + [dbo].[Arvind_InitCap](FORMAT(a.Joining_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 2 THEN 
            LOWER(CONVERT(VARCHAR, DAY(a.Joining_Date))) + 'nd ' + [dbo].[Arvind_InitCap](FORMAT(a.Joining_Date, 'MMMM yyyy'))
        WHEN DAY(b.Interview_Date) % 10 = 3 THEN 
            LOWER(CONVERT(VARCHAR, DAY(a.Joining_Date))) + 'rd ' + [dbo].[Arvind_InitCap](FORMAT(a.Joining_Date, 'MMMM yyyy'))
        ELSE 
            LOWER(CONVERT(VARCHAR, DAY(a.Joining_Date))) + 'th ' + [dbo].[Arvind_InitCap](FORMAT(a.Joining_Date, 'MMMM yyyy'))
    END as 'Joining_Date', a.Package, 
a.Timing, c.acadmicyear, [dbo].[Arvind_InitCap](c.CompanyName)CompanyName, c.Address,d.trust,Convert(varchar,a.Created_On,103)As OfferDate
FROM tbl_HROfferLatter a, tbl_HRInterviewMasternew b, tblcompanymaster c,tblorgmaster d
where a.Candidate_Id = b.Id AND a.Candidate_Id = {0} 
and a.AcademicYear= c.CompanyCode", ID);
        dt = operation.GetTable4Command(qry);
        //foreach (DataRow row in dt.Rows)
        //{
        //    if (row["Gender"].ToString() == "1")
        //    {
        //        FullName = "Mr. " + row["Name"].ToString().ToLower();
        //        dt.Rows[0]["Name"] = FullName;
        //    }
        //    else
        //    {
        //        if (row["MarritalStatus"].ToString() == "1")
        //        {
        //            FullName = "Mrs. " + row["Name"].ToString().ToLower();
        //            dt.Rows[0]["Name"] = FullName;
        //        }
        //        else
        //        {
        //            FullName = "Miss. " + row["Name"].ToString().ToLower();
        //            dt.Rows[0]["Name"] = FullName;
        //        }
        //    }
        //}

        strResult1 = operation.ConvertDataTableTojSonString(dt);
        return strResult1;

    }

    [WebMethod]
    public static string DownloadAppointmentLetter(string Id)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@" SELECT  Name FROM tbl_HRInterviewMaster ORDER BY Name;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}