using System;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ChangePassword : System.Web.UI.Page
{

    ArrayList mailid = new ArrayList();
    Sms mail = new Sms();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["UserName"] != null)
            {

                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:setusername('" + Convert.ToString(Session["UserName"]) + "');", true);

            }
        }
    }
    //#region [btnSubmit_Click]
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        objUserBAL = new UserBAL();
    //        objUserController = new UserController();
    //        Hashtable hstChangePassword = new Hashtable();
    //        DataSet dsPasswrod = new DataSet();
    //        Hashtable hstChekUser = new Hashtable();

    //        #region Addby Nilesh For Encrypt Password on 28/05/2010
    //        string MysaltValue, MyEncryptPassword, NewEncryptPassword, ChangeEnPassword, NewSaltValue = "";
    //        DataTable dtPassword = objUserBAL.GetSaltValue(txtUserName.Text.ToString().Trim(), txtOldPassword.Text.ToString().Trim());
    //        if (dtPassword.Rows.Count > 0)
    //        {
    //            if (dtPassword.Rows.Count > 0)
    //            {
    //                MysaltValue = dtPassword.Rows[0]["Saltvalue"].ToString();
    //                MyEncryptPassword = dtPassword.Rows[0]["Password"].ToString();
    //                NewEncryptPassword = encryption.CreatePasswordHash(txtOldPassword.Text.ToString().Trim(), MysaltValue);
    //                NewSaltValue = encryption.CreateSalt(5);
    //                ChangeEnPassword = encryption.CreatePasswordHash(txtNewPassword.Text.ToString().Trim(), NewSaltValue);

    //        #endregion Addby Nilesh For Encrypt Password on 28/05/2010
    //                if (MyEncryptPassword == NewEncryptPassword)
    //                {
    //                    hstChangePassword.Add("UserName", txtUserName.Text.Trim());
    //                    hstChangePassword.Add("OldPassword", MyEncryptPassword);
    //                    hstChangePassword.Add("NewPassword", ChangeEnPassword);
    //                    hstChangePassword.Add("SaltValue", NewSaltValue);
    //                    int intResult = objUserController.ChangePassword(hstChangePassword);
    //                    string strMessage = string.Empty;
    //                    // _objReadXml = new ReadXml();
    //                    switch (intResult)
    //                    {
    //                        case 100:
    //                            {
    //                                objCommonbal = new CommonBAL();
    //                                DataTable dt = objCommonbal.GetDataTable("SPGetAdminEmaiId");
    //                                if (dt.Rows.Count > 0)
    //                                {
    //                                    mailid.Add(dt.Rows[0]["EmailID"].ToString().Trim());
    //                                    string message = "Dear administrator,<br><br> My new Login is : <b>" + txtUserName.Text + "</b> and Password is : <b>" + txtNewPassword.Text + "<br><br> Regards,<br><br> " + txtUserName.Text + "<br><br>";
    //                                    string subject = "New Password Details";

    //                                    mail.sendMail(mailid, message, subject);
    //                                }
    //                                ClientScript.RegisterStartupScript(this.GetType(), "msg", "<script language='javascript'>alert('Updated successfully.');</script>");
    //                                Response.Redirect("FrmLogin.aspx", false);
    //                                break;
    //                            }

    //                        case -1:
    //                            {
    //                                ClientScript.RegisterStartupScript(this.GetType(), "msg", "<script language='javascript'>alert('Invalid user name or password.');</script>");
    //                                break;
    //                            }
    //                    }
    //                }
    //                else
    //                {
    //                    string strMessage = string.Empty;

    //                    ClientScript.RegisterStartupScript(this.GetType(), "msg", "<script language='javascript'>alert('Invalid user name or password.');</script>");
    //                }
    //            }
    //            else
    //            {
    //                string strMessage = string.Empty;

    //                ClientScript.RegisterStartupScript(this.GetType(), "msg", "<script language='javascript'>alert('Invalid user name or password.');</script>");
    //            }
    //        }
    //        else
    //        {
    //            string strMessage = string.Empty;

    //            ClientScript.RegisterStartupScript(this.GetType(), "msg", "<script language='javascript'>alert('Invalid user name or password.');</script>");
    //        }
    //    }
    //    catch (System.Exception)
    //    {

    //    }

    //}
    //#endregion



    #region old

//    [WebMethod]
//    public static Int32 Loginup(string Username, string oldpassword, string newpassword)
//    {
//        Encryption encryption = new Encryption();
//        OperationClass opration = new OperationClass();
//        Int32 Returnvalue = 0;
//        try
//        {
//            string MysaltValue, MyEncryptPassword, NewEncryptPassword,
//                ChangeEnPassword, NewSaltValue = "";

//            DataTable dtsaltvalue = opration.GetTable4Command(
//                    string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
//	        WHERE  Username = '{0}' AND   status =1", Username));

//            if (dtsaltvalue.Rows.Count > 0)
//            {
//                MysaltValue = dtsaltvalue.Rows[0]["Saltvalue"].ToString();
//                MyEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();
//                NewEncryptPassword = encryption.CreatePasswordHash(oldpassword, MysaltValue);
//                NewSaltValue = encryption.CreateSalt(5);
//                ChangeEnPassword = encryption.CreatePasswordHash(newpassword, NewSaltValue);


//                if (MyEncryptPassword == NewEncryptPassword)
//                {
//                    Returnvalue = Convert.ToInt32(opration.ExecuteScalar4Command(

//                    string.Format(@"IF EXISTS( SELECT Username,[password] FROM tblUserMaster
// 	                                    WHERE Username= '{3}' AND [password]= '{2}' )
//                                    BEGIN
//	                                    UPDATE  tblUserMaster 
//	                                    SET 	[password] = '{0}' ,SaltValue = '{1}',LoginStatus =1
//	                                    WHERE   Username = '{3}'
//
//	                                    SELECT 100
//                                    END 
//                                    ELSE
//                                    BEGIN
//                                          SELECT 50  
//                                    END            
//                                    ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username)));

//                    string AndroidPassUpdate = opration.ExecuteScalar4Command(string.Format(@"Update tblUserMaster set AndroidPassword='{0}' where Username='{1}' ",newpassword,Username));

//                }
//                else
//                {
//                    Returnvalue = -2;
//                }
//            }
//            else
//            {
//                Returnvalue = -1;
//            }

//        }
//        catch (Exception)
//        {
//            Returnvalue = -3;
//        }
//        return Returnvalue;
//    }

    #endregion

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

            DataTable dtsaltvalue = opration.GetTable4Command(
                    string.Format(@"SELECT Username,[Password],Saltvalue, userid   FROM   tblUserMaster
	        WHERE  Username = '{0}' AND   status =1", Username));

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
 	                                    WHERE Username= '{3}' AND [password]= '{2}' )
                                    BEGIN
	                                    UPDATE  tblUserMaster 
	                                    SET 	[password] = '{0}' ,SaltValue = '{1}',LoginStatus =1 , AndroidPassword='{4}',
                                        Modified_On=getdate(),Modified_By='{5}'
	                                    WHERE   Username = '{3}'

	                                    SELECT 100
                                    END 
                                    ELSE
                                    BEGIN
                                          SELECT 50  
                                    END            
                                    ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, dtsaltvalue.Rows[0]["userid"].ToString(),  Convert.ToInt32(HttpContext.Current.Session["UserID"]))));


                    Returnvalue2 = Convert.ToInt32(opration.ExecuteScalar4Command(

                    string.Format(@"IF EXISTS( SELECT distinct Staff_ID FROM tbl_HRStaffNew WHERE StaffUser= '{3}')
                                    BEGIN UPDATE  tbl_HRStaffNew SET StaffPassword='{4}',
                                        Modified_On=getdate(),Modified_By=Staff_ID WHERE   StaffUser = '{3}'

	                                    SELECT 100
                                    END 
                                    ELSE
                                    BEGIN
                                          SELECT 50  
                                    END            
                                    ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, dtsaltvalue.Rows[0]["userid"].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"]))));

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


    [WebMethod]
    public static Int32 test(string Username, string oldpassword, string newpassword)
    {
        return 0;
    }
}
