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

public partial class HR_AppointmentLetter : System.Web.UI.Page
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
    public static string GetAppointmentLetter(string Name)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMasternew a , tbl_HRofferlatter b where ISNULL(b.AppointmentLetter_Issued, 0)!='1' and b.Candidate_Id=a.Id and Name like '{0}%'", Name);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetCandidateName()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMasternew a , tbl_HRofferlatter b where ISNULL(b.AppointmentLetter_Issued, 0)!='1' and b.Candidate_Id=a.Id and a.AppointmentMode not like 'VISITING FACULTY%';");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string UpdateAppointmentLetter()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select a.Id,a.Post,a.Name,isnull(convert(varchar,a.Interview_Date,103),'')Interview_Date
,a.Email  from tbl_HRInterviewMasternew a , tbl_HRofferlatter b where b.Candidate_Id=a.Id and a.AppointmentMode not like 'VISITING FACULTY%';");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        //string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMaster where Post not like 'VISITING%' ORDER BY Post;");
        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
       
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string DisplayByPostInfo(string Post)
    {
        string strResult = string.Empty;
        string PostCondition = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        if (Post== "YYY" || Post=="yyy")
        {
            PostCondition = string.Format("SELECT distinct Id,Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMasternew");
        }
        else
        {
            PostCondition = string.Format("SELECT distinct Id,Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMasternew where Post like '{0}%'", Post);
        }
        
        //string qry = string.Format(@"SELECT distinct Post,Name,ISNULL(CONVERT(varchar,Interview_Date,103),'')Interview_Date,Email FROM tbl_HRInterviewMaster where {0} and Post like '{0}%'",
        //    Post, PostCondition);

        dt = operation.GetTable4Command(PostCondition);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}