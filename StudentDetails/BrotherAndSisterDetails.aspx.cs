using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class StudentDetails_BrotherAndSisterDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookieOA = Request.Cookies["myCookieOA"];
        if (myCookieOA == null)
        {
            Response.Redirect("~/login.aspx", false);
        }
        else
        {
            string StudentnameOA = myCookieOA["StudentnameOA"].ToString();
            string StudentIDOA = myCookieOA["StudentIDOA"].ToString();
            string mobilenumberOA = myCookieOA["mobilenumberOA"].ToString();



            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = StudentnameOA;
            HttpContext.Current.Session["StudentID"] = StudentIDOA;
            HttpContext.Current.Session["mobilenumber"] = mobilenumberOA;

        }
    }


    [WebMethod]
    public static string InsertBrother(string Sibling, string Brother, string Sister, string brothername, string Sistername)
    {
        HttpCookie myCookieOA1 = HttpContext.Current.Request.Cookies["myCookieOA"];
        string strREsult = "",strQuery="";
        OperationClass operation = new OperationClass();

        strQuery = string.Format(@"Update tbl_MotherDetails set IsBrother='{0}',BrotherNO='{1}',SisterNO='{2}',Created_On_Brother=getDate() ,brotherName='{4}',sisterName='{5}'
where StudentUserID='{3}' ", Sibling, Brother, Sister, myCookieOA1["StudentIDOA"], brothername, Sistername);

        strREsult = operation.ExecuteScalar4Command(strQuery);

        operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set ProfileStatus=5 where UserId='{0}' ", myCookieOA1["StudentIDOA"]));

        return strREsult;
    }


}