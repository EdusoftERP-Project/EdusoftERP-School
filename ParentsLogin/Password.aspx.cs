using System;
using System.Collections;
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

public partial class Parent_Password : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }

    [WebMethod]
    public static Int32 Changepassword(string Username, string oldpassword, string newpassword)
    {
        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();
        Int32 Returnvalue = 0;
        Int32 Returnvalue2 = 0;

        try
        {
            string MysaltValue, MyEncryptPassword, NewEncryptPassword,
                ChangeEnPassword, NewSaltValue = "";

            DataTable dtsaltvalue = opration.GetTable4Command(
                    string.Format(@"SELECT Student_Code,logincode  FROM   tblstudentmaster
	        WHERE  Student_Code = '{0}'", Username));

            if (dtsaltvalue.Rows.Count > 0)
            {               
                if (dtsaltvalue.Rows[0]["logincode"].ToString() == oldpassword)
                {
                    Returnvalue = Convert.ToInt32(opration.ExecuteScalar4Command(

                    string.Format(@"IF EXISTS( SELECT Student_Code,logincode FROM tblstudentmaster
 	                                    WHERE Student_Code= '{1}' AND logincode= '{2}' )
                                    BEGIN
	                                    UPDATE  tblstudentmaster 
	                                    SET 	logincode = '{0}' ,
                                        Modified_On=getdate(),Modified_By='{1}'
	                                    WHERE   Student_Code = '{1}'

	                                    SELECT 100
                                    END 
                                    ELSE
                                    BEGIN
                                          SELECT 50  
                                    END            
                                    ", newpassword,  Username, oldpassword)));
                }
                else
                {
                    Returnvalue = -2;
                    Returnvalue2 = -2;
                }
            }
            else
            {
                Returnvalue = -1;
                Returnvalue2 = -1;
            }

        }
        catch (Exception)
        {
            Returnvalue = -3;
            Returnvalue2 = -3;
        }
        return Returnvalue;

    }
}
