using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

//public partial class HR_StaffUserIDPassword : System.Web.UI.Page
//{
//    protected void Page_Load(object sender, EventArgs e)
//    {
//        //if (Session["UserName"] == null)
//        //{
//        //    Response.Redirect("~/frmlogin.aspx", false);
//        //    return;
//        //}


//        HttpCookie myCookie = Request.Cookies["myCookie"];

//        if (myCookie == null)
//        {
//            Response.Redirect("~/frmlogin.aspx", false);
//        }
//        else
//        {
//            string UName = myCookie["UName"].ToString();
//            string AC = myCookie["AC"].ToString();

//            string UI = myCookie["UI"].ToString();
//            string Name = myCookie["Name"].ToString();
//            string GroupID = myCookie["GroupID"].ToString();
//            string GroupName = myCookie["GroupName"].ToString();
//            string Year = myCookie["Year"].ToString();
//            string Sname = myCookie["Sname"].ToString();
//            string trust = myCookie["trust"].ToString();


//            //Yes userId is found. Mission accomplished.
//            HttpContext.Current.Session["UserName"] = UName;
//            HttpContext.Current.Session["acadmicyear"] = AC;

//            HttpContext.Current.Session["UserID"] = UI;
//            HttpContext.Current.Session["Name"] = Name;
//            HttpContext.Current.Session["GroupID"] = GroupID;
//            HttpContext.Current.Session["GroupName"] = GroupName;
//            HttpContext.Current.Session["Year"] = Year;
//            HttpContext.Current.Session["Sname"] = Sname;
//            HttpContext.Current.Session["trust"] = trust;
//        }

//    }
//    [WebMethod]
//    public static List<string> GetStaffName(string Name)
//    {
//        List<string> ilist = new List<string>();
//        OperationClass op = new OperationClass();
//        string FullName = string.Empty;
//        string sql = string.Empty;
//        DataTable dt;
//        try
//        {
//            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
//FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  ", Name);
//            dt = op.GetTable4Command(sql);

//            foreach (DataRow row in dt.Rows)
//            {

//                if (row["Gender"].ToString() == "1")
//                {
//                    // Male 
//                    FullName =// "MR. " +
//                              row["Name"].ToString().ToUpper();
//                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
//                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
//                }
//                else
//                {
//                    // Female
//                    if (row["MarritalStatus"].ToString() == "1")
//                    {
//                        // Married
//                        FullName =// "MRS. " +
//                                  row["Name"].ToString().ToUpper();
//                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
//                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
//                    }
//                    else
//                    {
//                        // Unmarried
//                        FullName = //"MISS. " +
//                                   row["Name"].ToString().ToUpper();
//                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
//                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
//                    }
//                }

//            }
//        }


//        catch (Exception ex)
//        {

//        }
//        return ilist;
//    }
//    [WebMethod]
//    public static string GetPostList()
//    {
//        string strResult = string.Empty;
//        OperationClass operation = new OperationClass();
//        System.Data.DataTable dt = new System.Data.DataTable();

//        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
//        dt = operation.GetTable4Command(qry);
//        strResult = operation.ConvertDataTableTojSonString(dt);

//        return strResult;
//    }
//    [WebMethod]
//    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
//    {
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        OperationClass operation = new OperationClass();
//        string condition = "";
//        if (ID != "")
//        {
//            condition += "and a.ID='" + ID + "'";
//        }
//        if (Post.ToUpper() != "YYY")
//        {
//            condition += "and a.Post='" + Post + "'";
//        }
//        if (Department.ToUpper() != "YYY")
//        {
//            condition += "and a.Department='" + Department + "'";
//        }

//        string selectStatement = string.Format(@"Select distinct a.ID,a.Name,a.Post,b.StaffUser,b.StaffPassword,a.ContactNo,isnull(a.email,'contact.edusofterp@gmail.com')email 
//from tbl_HRInterviewMasternew a,tbl_HRStaffnew b
//where a.ID=b.Staff_ID and isnull(b.iscancelled,0)!=1  {0}  and acadmic_year={1}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

//        DataTable dt = operation.GetTable4Command(selectStatement);
//        HttpContext.Current.Session["Staffpassword"] = dt;

//        if (dt.Rows.Count > 0)
//        {
//            for (int i = 0; i < dt.Rows.Count; i++)
//            {
//                BusinessEntities business = new BusinessEntities();
//                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
//                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
//                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
//                business.UserName = Convert.ToString(dt.Rows[i]["StaffUser"]);
//                business.Password = Convert.ToString(dt.Rows[i]["StaffPassword"]);
//                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
//                business.Email = Convert.ToString(Convert.ToString(dt.Rows[i]["email"] ==DBNull.Value ? "contact.edusofterp@gmail.com" : dt.Rows[i]["email"]));
//                ilist.Add(business);
//            }
//        }

//        return ilist;
//    }

//    [WebMethod]
//    public static string GetDepartment()
//    {
//        string strResult = string.Empty;
//        OperationClass operation = new OperationClass();
//        System.Data.DataTable dt = new System.Data.DataTable();

//        string qry = string.Format(@"SELECT DISTINCT Department FROM tbl_departmentmaster;");
//        dt = operation.GetTable4Command(qry);
//        strResult = operation.ConvertDataTableTojSonString(dt);

//        return strResult;
//    }   

//    [WebMethod]
//    public static string addTOSessionMobile(string data)
//    {
//        string returnStr = "a";
//        try
//        {

//            string data1 = data.Replace(" ", ",");
//            // data1 = data1.Replace(",,", ",");
//            //string[] array=data.Split();
//            if (data1.Trim() == "")
//            {
//                returnStr = "100";
//            }
//            else
//                HttpContext.Current.Session["phonedata"] = data1;
//        }
//        catch (Exception ex)
//        { }
//        return returnStr;
//    }
//}

public partial class HR_StaffUserIDPassword : System.Web.UI.Page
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
    public static Int32 SendMail(string StaffEmailID)
    {
        DataTable sanketkanagal = (DataTable)HttpContext.Current.Session["Staffpassword"];
        int returnStr = -1;

        OperationClass Aru = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            Aru.AcadmicYear();
        try
        {
            String[] email = StaffEmailID.Split(',');

            foreach (string mailID in email)
            {
                foreach (DataRow rahul in sanketkanagal.Rows)
                {
                    if (mailID.Trim() == Convert.ToString(rahul["email"].ToString().Trim()))
                    {
                        string[] AruName = { "@ID", "@Userid", "@Password" };
                        object[] AruValue = { "1", Convert.ToString(rahul["StaffUser"]), Convert.ToString(rahul["StaffPassword"]) };
                        DataTable dt = Aru.Arvind_Returndt("Arvind_SendedEmailContain", AruName, AruValue);

                        string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
                        string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
                        int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
                        var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
                        string to = Convert.ToString(mailID).Trim();
                        string subj = Convert.ToString(dt.Rows[0]["Subject"]);
                        string body = Convert.ToString(dt.Rows[0]["BobyMsg"]);
                        SmtpClient smtp = new SmtpClient
                        {
                            Host = smtpHost,
                            Port = smtpPort,
                            EnableSsl = true,
                            DeliveryMethod = SmtpDeliveryMethod.Network,
                            UseDefaultCredentials = false,
                            Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                            Timeout = 30000,

                        };
                        System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);
                        MailAddress bcc = new MailAddress(Convert.ToString(dt.Rows[0]["Bcc"]).Trim());
                        message.Bcc.Add(bcc);
                        smtp.Send(message);
                        returnStr = 143;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return returnStr;
    }

    [WebMethod(EnableSession = true)]

    public static string UpdatePassword(string userId, string newPassword)
    {
        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();

        try
        {
            
            // Validate input
            if (string.IsNullOrWhiteSpace(userId))
                return "ERROR: USERID_EMPTY";

            if (string.IsNullOrWhiteSpace(newPassword.Trim()))
                return "ERROR: PASSWORD_EMPTY";

            if (newPassword != newPassword.Trim())
                return "ERROR: PASSWORD_HAS_INVALID_SPACES";

            if (HttpContext.Current.Session["UserID"] == null || HttpContext.Current.Session["Year"] == null)
                return "ERROR: SESSION_EXPIRED";

            int modifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
            string acadYear = HttpContext.Current.Session["Year"].ToString(); // Use string because acadmic_year is varchar

            // Get user record (ignore Status = 1 filter to include staff users)
            DataTable dtsaltvalue = opration.GetTable4Command(
                string.Format(@"SELECT UserName, [Password], SaltValue  
                             FROM tblUserMaster
                             WHERE UserName = '{0}'", userId));

            if (dtsaltvalue.Rows.Count == 0)
                return "ERROR: USER_NOT_FOUND";

            string mysaltValue = dtsaltvalue.Rows[0]["SaltValue"].ToString();
            string myEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();

            // Check if new password is same as old
            string newPwdHashCheck = encryption.CreatePasswordHash(newPassword, mysaltValue);
            if (myEncryptPassword == newPwdHashCheck)
                return "ERROR: NEW_PASSWORD_SAME_AS_OLD";

            // Generate new salt & hashed password
            string newSaltValue = encryption.CreateSalt(5);
            string changeEnPassword = encryption.CreatePasswordHash(newPassword, newSaltValue);

            // Update tblUserMaster
            int ret1 = Convert.ToInt32(opration.ExecuteScalar4Command(
                string.Format(@"IF EXISTS(SELECT UserName FROM tblUserMaster WHERE UserName='{0}')
                            BEGIN
                                UPDATE tblUserMaster 
                                SET [Password]='{1}', SaltValue='{2}', LoginStatus=1, AndroidPassword='{3}', 
                                    Modified_On=GETDATE(), Modified_By='{4}'
                                WHERE UserName='{0}'
                                SELECT 100
                            END
                            ELSE SELECT 50",
                                userId, changeEnPassword, newSaltValue, newPassword, modifiedBy)));

            // Update tbl_HRStaffNew (acadmic_year is varchar, so use quotes)
            int ret2 = Convert.ToInt32(opration.ExecuteScalar4Command(
                string.Format(@"IF EXISTS(SELECT Staff_ID FROM tbl_HRStaffNew WHERE StaffUser='{0}')
                            BEGIN
                                UPDATE tbl_HRStaffNew 
                                SET StaffPassword='{2}', Modified_On=GETDATE(), Modified_By='{3}'
                                WHERE StaffUser='{0}'
                                SELECT 100
                            END
                            ELSE SELECT 50",
                                userId, acadYear, newPassword, modifiedBy)));

            // Return proper status
            if (ret1 != 100 && ret2 != 100)
                return string.Format("ERROR: BOTH_UPDATES_FAILED | ret1={0}, ret2={1}", ret1, ret2);
            if (ret1 != 100)
                return string.Format("ERROR: USERMASTER_UPDATE_FAILED | ret1={0}", ret1);
            if (ret2 != 100)
                return string.Format("ERROR: STAFF_UPDATE_FAILED | ret2={0}", ret2);

            return "OK";
        }
        catch (Exception ex)
        {
            return "ERROR: " + ex.Message;
        }
    }




    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  and isnull(b.iscancelled,0)!=1  ", Name);
          
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName =// "MR. " +
                              row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName =// "MRS. " +
                                  row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = //"MISS. " +
                                   row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                }

            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (ID != "")
        {
            condition += " and a.ID='" + ID + "'";
        }
        if (Post.ToUpper() != "YYY")
        {
            condition += " and a.Post='" + Post + "'";
        }
        if (Department.ToUpper() != "YYY")
        {
            condition += " and a.Department='" + Department + "'";
        }
        System.Diagnostics.Debug.WriteLine("Session Year: " + HttpContext.Current.Session["Year"]);


        string selectStatement = string.Format(@"
    SELECT DISTINCT 
        a.ID,
        a.Name,
        a.Post,
        b.StaffUser,
        b.StaffPassword,
        a.ContactNo,
        ISNULL(a.email,'contact.edusofterp@gmail.com') email
    FROM tbl_HRInterviewMasternew a
    INNER JOIN tbl_HRStaffnew b ON a.ID = b.Staff_ID
    WHERE isnull(b.iscancelled,0)!=1  {0}
    AND b.acadmic_year = {1}",
     condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));




        DataTable dt = operation.GetTable4Command(selectStatement);

        // Debug SQL
        System.Diagnostics.Debug.WriteLine(selectStatement);
        HttpContext.Current.Session["Staffpassword"] = dt;
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
                business.UserName = Convert.ToString(dt.Rows[i]["StaffUser"]);
                business.Password = Convert.ToString(dt.Rows[i]["StaffPassword"]);
                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
                business.Email = Convert.ToString(Convert.ToString(dt.Rows[i]["email"] == DBNull.Value ? "contact.edusofterp@gmail.com" : dt.Rows[i]["email"]));
                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Department FROM tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}