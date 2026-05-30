using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class HR_LeaveDestruction : System.Web.UI.Page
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
    public static string ResetLeave() 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string strQuery = string.Format(@"Insert into tbl_HRDestructLeave select a.*,getDate(),{0}  from tbl_HRLeave a Select 100",HttpContext.Current.Session["UserID"]);
        strResult = operation.ExecuteScalar4Command(strQuery);
        if (strResult == "100")
        {
            strQuery = string.Format(@"if exists (Select * from tbl_HRLeave)begin Update tbl_HRLeave set TotalLeave=EL,BalTotalLeave=TotalLeave,CL=0,ML=0,SL=0,DL=0,OL=0,BalCL=0,BalML=0,BalSL=0,BalDL=0,BalOL=0
select 100 end else select -100");
            strResult = operation.ExecuteScalar4Command(strQuery);
        }
        return strResult;
    }



}