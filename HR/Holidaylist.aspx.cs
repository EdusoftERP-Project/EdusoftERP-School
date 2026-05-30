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
using System.Text;
using System.IO;

public partial class HR_Holidaylist : System.Web.UI.Page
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
    public static string Insert(string Date,string Name,string ID, string Radioval)
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        DateTime dateend = new DateTime();

        dateend = DateTime.ParseExact(Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        Date = dateend.ToString("MM/dd/yyyy");

        if (Radioval == "1")
        {
            statement = string.Format(@"if not exists (Select * from tblholidayhr where date='{0}')begin insert into  tblholidayhr 
(Date,Name,Created_on,Created_by) values ('{0}','{1}',getDate(),'{2}') select 100 end else begin select -100 end", Date, Name, Convert.ToInt32(HttpContext.Current.Session["UserId"]));
        }
        else
        {
            statement = string.Format(@"if exists (Select * from tblholidayhr where ID='{2}')begin update tblholidayhr set 
Date='{0}',Name='{1}',Modified_ON=getDate(),Modified_By={2} where id='{3}' select 200 end else begin select -200 end", Date, Name, Convert.ToInt32(HttpContext.Current.Session["UserId"]), ID);
        }
        strResult = operation.ExecuteScalar4Command(statement);
        return strResult;
    }

//    [WebMethod]
//    public static string Deletebatch(string ID)
//    {
//        string strresult = "0";
//        try
//        {
//            OperationClass opration = new OperationClass();
//            strresult = opration.ExecuteScalar4Command(
//            string.Format(@"delete from tblDesignationMaster where DesignationCode={0} 
//                                 ", ID));
//        }
//        catch (Exception ex)
//        {
//            return "-1";
//        }
//        return strresult;
//    }

    [WebMethod]
    public static string GetholidayList()
    {
        string strResult = "", statement = "";
        OperationClass operation = new OperationClass();
        statement = string.Format(@"Select ID,convert(varchar,Date,104)Date,Name from tblholidayhr order by CONVERT(DateTime, Date,101) asc");
        DataTable dt = operation.GetTable4Command(statement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        //DataTable dt1 = new DataTable();
        //dt.DefaultView.Sort = "date asc";
        //dt1 = dt.DefaultView.ToTable();

        return strResult;
    }

    [WebMethod]
    public static string EditHR2(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select ID,convert(varchar,Date,103)Date,Name from tblholidayhr where Id='{0}'", ID);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}