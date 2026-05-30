using System;
using System.Collections;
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

public partial class Home_Password : System.Web.UI.Page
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
    public static Int32 Loginup(string Username, string oldpassword, string newpassword)
    {
        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();
        Int32 Returnvalue = 0;
        Int32 Returnvalue2 = 0;

        try
        {
            string MysaltValue, MyEncryptPassword, NewEncryptPassword,
                ChangeEnPassword, NewSaltValue = "";

            //   DataTable dtsaltvalue = opration.GetTable4Command(
            //           string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
            //WHERE  Username = '{0}' AND   status =1", Username));
            DataTable dtsaltvalue = opration.GetTable4Command(
                    string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
	        WHERE  Username = (select ContactNo from tblUserDetail where FirstName='{0}') AND   status =1", Username));
            if (dtsaltvalue.Rows.Count > 0)
            {
                MysaltValue = dtsaltvalue.Rows[0]["Saltvalue"].ToString();
                MyEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();
                NewEncryptPassword = encryption.CreatePasswordHash(oldpassword, MysaltValue);
                NewSaltValue = encryption.CreateSalt(5);
                ChangeEnPassword = encryption.CreatePasswordHash(newpassword, NewSaltValue);


                if (MyEncryptPassword == NewEncryptPassword)
                {
                    Returnvalue = Convert.ToInt32(opration.ExecuteScalar4Command(

                    string.Format(@"IF EXISTS( SELECT Username,[password] FROM tblUserMaster
 	                                    WHERE Username= (select ContactNo from tblUserDetail where FirstName='{3}') AND [password]= '{2}' )
                                    BEGIN
	                                    UPDATE  tblUserMaster 
	                                    SET 	[password] = '{0}' ,SaltValue = '{1}',LoginStatus =1 , AndroidPassword='{4}',
                                        Modified_On=getdate(),Modified_By='{5}'
	                                    WHERE   Username = (select ContactNo from tblUserDetail where FirstName='{3}')

	                                    SELECT 100
                                    END 
                                    ELSE
                                    BEGIN
                                          SELECT 50  
                                    END            
                                    ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]))));


                    Returnvalue2 = Convert.ToInt32(opration.ExecuteScalar4Command(

                    string.Format(@"IF EXISTS( SELECT Staff_ID FROM tbl_HRStaffNew WHERE name= '{3}' and acadmic_year={6})
                                    BEGIN UPDATE  tbl_HRStaffNew SET StaffPassword='{4}',
                                        Modified_On=getdate(),Modified_By='{5}' WHERE   name = '{3}'

	                                    SELECT 100
                                    END 
                                    ELSE
                                    BEGIN
                                          SELECT 50  
                                    END            
                                    ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]))));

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
