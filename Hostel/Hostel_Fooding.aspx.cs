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

public partial class Hostel_Hostel_Fooding : System.Web.UI.Page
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

    // ------------- INSERT -----------------
    [WebMethod]
    public static string InsertData(string Date, string BoysFees, string GirlsFees, string Val)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        if (Val == "1")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"if not exists(select * from tblhostelfooding where Academic_year={4}) begin INSERT INTO tblhostelfooding (Date,BoysFees,GirlsFees,Created_On,Created_by,Academic_year)
VALUES( '{0}',{1},{2},GETDATE(),'{3}','{4}' )select 10 end else begin select -10 end",
Date, BoysFees, GirlsFees, Convert.ToInt32(HttpContext.Current.Session["UserId"]), Convert.ToInt32(HttpContext.Current.Session["Year"])
                    );
        }

        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

    //--------  DISPLAY ---------

    [WebMethod]
    public static string DisplayFoodInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select id,isnull(convert(varchar,Date,103),'')date,boysfees, girlsfees from tblhostelfooding");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    //------- EDIT ---------
    [WebMethod]
    public static string EditRoomInfo3(string id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,Fees,Duration,SecurityDeposite,Total from tblBoarding_RoomMaster where ID='{0}';", ID);
        //qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,BoysFees,GirlsFees,SecurityDeposite,Total from tblBoarding_RoomMaster where ID='{0}';", ID);
        qry = string.Format(@"select id,isnull(convert(varchar,Date,103),'')date,boysfees, girlsfees from tblhostelfooding where id='{0}';", id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    //------- UPDATE -----------
    [WebMethod]
    public static string UpdateFoodingInfo(string Date, string BoysFees, string GirlsFees, string Val, string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"update tblhostelfooding set Date='{0}',BoysFees={1}, GirlsFees={2}, Academic_year='{3}',Modified_by={4},Modified_on=GETDATE() where ID='{5}';
	                                                SELECT '200';", Date, BoysFees, GirlsFees, Convert.ToInt32(HttpContext.Current.Session["Year"]),
         Convert.ToInt32(HttpContext.Current.Session["UserID"]), ID);
            dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}