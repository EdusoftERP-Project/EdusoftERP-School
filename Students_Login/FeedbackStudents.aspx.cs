using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;


public partial class Students_Login_FeedbackStudents : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string insertDetails(List<string> ilist)
    {

        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        //try
        //{
        //    qry = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_Studentfeedback(Studentcode,Name,EmailId,Mobile,Description,createddate) values({0},'{1}','{2}','{3}','{4}',getdate()) select 100",
        //       Convert.ToInt32(HttpContext.Current.Session["UserName"]), ilist[0], ilist[1], ilist[2], ilist[3]));
        //    strResult = operation.ExecuteScalar4Command(qry);
        //}
        //catch (Exception ex)
        //{
        //}
        return qry;
    }  
}