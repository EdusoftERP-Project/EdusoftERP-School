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

public partial class ParentsLogin_Feedbackpage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static string insertDetails(List<string> ilist)
    {
      
        string strResult = string.Empty;
        string qry = "";       
        OperationClass operation = new OperationClass();
        try
        {
            qry = operation.ExecuteScalar4Command(string.Format(@"insert into tblfeedback(Studentcode,Name,EmailId,Mobile,Description,createddate) values({0},'{1}','{2}','{3}','{4}',getdate()) select 100", HttpContext.Current.Session["StudentCode"], ilist[0], ilist[1], ilist[2], ilist[3]));
        }
        catch (Exception ex)
        {
        }
        return qry;
    }  
}