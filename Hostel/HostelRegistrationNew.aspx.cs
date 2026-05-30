using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Hostel_HostelRegistrationNew : System.Web.UI.Page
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
    public static string GetRoomNo() 
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select  ID ,RoomNo from tblBoarding_RoomMaster where Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetStudentOnCodeEnter(string ID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"Select Applicant_Type,a.Name,a.SurName,a.Father_Name,b.BatchCOde,Gender,a.roll_number
from tbladmissionfeemaster a, tblbatchmaster_new b,tblstudentmaster c
where a.batch_id=b.batch_id and a.Applicant_Type=c.Student_Code and a.acadmic_year={1} and lower(applicant_type)!='new' and applicant_type={0}",
ID,HttpContext.Current.Session["Year"]);
        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        else
        {
            strResult = "-10";
        }
        return strResult;
    }



    [WebMethod]
    public static string GetRommDetails(string RoomNO, string Gender) 
    {
        string strResult = "",selectStatement="";
        string condition="where RoomNo="+RoomNO+"";
        OperationClass operation = new OperationClass();
        if (Gender == "1")
        {
            selectStatement = string.Format(@"Select Vacant,SecurityDeposite,BoysFees Fee,Total TotalFee from tblBoarding_RoomMaster {0}",condition);
        }
        else if (Gender == "2")
        {
            selectStatement = string.Format(@"Select Vacant,SecurityDeposite,GirlsFees Fee,TotalGirlFee TotalFee from tblBoarding_RoomMaster {0}", condition);
        }
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}