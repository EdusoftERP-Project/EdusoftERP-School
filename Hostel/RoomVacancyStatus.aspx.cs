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

public partial class HOSTEL_RoomVacancyStatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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

    public static string Roomstatus(string RoomNo)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        //Commemted NK
        //        string qry = string.Format(@" select RoomNo,MaximumStudent,(select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.ID and b.RoomNo={0}
        //) as booked,((select (MaximumStudent) from tblBoarding_RoomMaster where RoomNo={0})-( select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.ID and b.RoomNo={0}
        //)) as vacancy from tblBoarding_RoomMaster
        //         where RoomNo={0}", RoomNo);

        //Code NK
        string qry = string.Format(@" select RoomNo,MaximumStudent,
(select count(a.RoomNo) from tblhostelregistration a,tblBoarding_RoomMaster b where a.RoomNo=b.RoomNo and b.RoomNo={0} and a.Year=b.Academic_year 
and a.Year='{1}' and in_active=0) as booked,
 MaximumStudent-(select count(a.RoomNo) from tblhostelregistration a,tblBoarding_RoomMaster b where a.RoomNo=b.RoomNo and b.RoomNo={0} and a.Year=b.Academic_year 
and a.Year='{1}' and in_active=0) 
vacancy from tblBoarding_RoomMaster
         where RoomNo={0} and Academic_year='{1}' ", RoomNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));



        //        string qry = string.Format(@" select RoomNo,MaximumStudent,(select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.ID and b.RoomNo={0}
        //) as vacant,((select (MaximumStudent) from tblBoarding_RoomMaster where RoomNo={0})-( select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.ID and b.RoomNo={0}
        //)) as booked from tblBoarding_RoomMaster
        //         where RoomNo={0}", RoomNo);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }






    [WebMethod]
    public static string GetRoomNo()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        string qry = string.Format(@"select distinct RoomNo from tblBoarding_RoomMaster where Academic_year={0}  order by RoomNo", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }
}

