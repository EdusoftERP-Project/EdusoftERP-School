using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Interop.Word;
using System.IO;
using System.Text;

public partial class HR_GenerateResignationLetter : System.Web.UI.Page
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
    public static string GenerateResignationLetter(string ID)
    {

        string strResult1 = string.Empty;
        string FullName = string.Empty;
        List<string> ilist = new List<string>();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = "";

        OperationClass operation = new OperationClass();
        qry = string.Format("  select a.Id,a.Post,a.Gender,a.MarritalStatus,a.Name,convert(varchar ,d.Resignation_Date,103)Resignation_Date,CONVERT(varchar,b.Joining_Date,103)Joining_Date,b.Timing,c.CompanyName,c.Address from tbl_HRInterviewMaster a,tbl_HROfferLatter b ,tblcompanymaster c,tbl_HRresignation d  where a.Id=b.Candidate_Id and b.Candidate_Id=d.ResignationID and CompanyCode=7 and a.Id='{0}'", ID);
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
}