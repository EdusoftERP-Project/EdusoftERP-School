using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;

public partial class Groupanduser_CreateUser : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
        if (!Page.IsPostBack)
        {
            HiddenGroupID.Value = Convert.ToString(Request.QueryString["GroupID"]);
            HiddenUserID.Value = Convert.ToString(Request.QueryString["UserID"]);
            if (HiddenUserID.Value != "")
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:GetUserdetails('" + HiddenUserID.Value + "');", true);
            }
            else
                txtFirstName.Focus();
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetGroups()
    {
        List<BusinessEntities> IList = new List<BusinessEntities>();
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtGroups = operation.GetTable4Command(@"select distinct GroupID,GroupName,Description 
	from tblWorkGroupMaster  where status= 1
	order by GroupID");
            if (dtGroups.Rows.Count > 0)
            {
                foreach (DataRow row in dtGroups.Rows)
                {
                    BusinessEntities groupBE = new BusinessEntities();
                    groupBE.GroupName = Convert.ToString(row["GroupName"]).ToUpper();
                    groupBE.GroupId = Convert.ToInt64(row["GroupId"]);
                    IList.Add(groupBE);
                }
            }
        }
        catch (Exception ed)
        {
            return null;
        }

        return IList;
    }

    [WebMethod]
    public static List<BusinessEntities> GetuserDetails(string UserID)
    {
        List<BusinessEntities> Ilist = new List<BusinessEntities>();
        try
        {
            OperationClass opration = new OperationClass();
            DataTable dtUsers = opration.GetTable4Command(string.Format(@"select tblusermaster.UserName,tblusermaster.[password],tblusermaster.status,
tbluserdetail.firstname,tbluserdetail.lastname,
tbluserdetail.highestqualification,tbluserdetail.address,tbluserdetail.EmailId,
tbluserdetail.ContactNo ,GroupId,tblusermaster.UserId
from tblusermaster inner join tbluserdetail
on tblusermaster.userid= tbluserdetail.userid
where tblusermaster.userid={0}", UserID));
            if (dtUsers.Rows.Count > 0)
            {
                foreach (DataRow row in dtUsers.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();
                    userBE.UserId = Convert.ToInt64(row["UserId"]);
                    userBE.Name = Convert.ToString(row["FirstName"]);
                    userBE.SurName = Convert.ToString(row["LastName"]);
                    userBE.HighestQualification = Convert.ToString(row["highestqualification"]);
                    userBE.Email = Convert.ToString(row["EmailId"]);
                    userBE.Address = Convert.ToString(row["address"]);
                    userBE.ContactNo = Convert.ToString(row["contactno"]);
                    userBE.UserName = Convert.ToString(row["username"]);
                    userBE.Password = Convert.ToString(row["Password"]);
                    userBE.GroupId = Convert.ToInt64(row["GroupId"]);
                    userBE.Status = Convert.ToString(row["status"]);
                    Ilist.Add(userBE);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return Ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> CheckuserExistsInGroup(string strGroupID)
    {
        Int32 intCount = 0;
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtuser = opration.GetTable4Command(string.Format(@"select tblusermaster.Status, tblUserDetail.userid, tblUserDetail.FirstName,tblUserDetail.lastname,tblusermaster.username,tblUserDetail.highestqualification,
tblUserDetail.address,tblUserDetail.contactNo,tblUserDetail.emailid,GroupName from tblUserDetail
 inner join tblusermaster
on tbluserdetail.userid = tblusermaster.userid inner join tblWorkGroupMaster on  tblUserDetail.GroupId = tblWorkGroupMaster.GroupId where tbluserdetail.GroupId={0}  
and tblusermaster.status = 1", strGroupID));
            BusinessEntities userBE = new BusinessEntities();

            if (dtuser.Rows.Count > 0)
                userBE.UserCount = dtuser.Rows.Count;
            else
                userBE.UserCount = 0;

            ilist.Add(userBE);
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static Int32 InsertUpdateUserDetails(string FName, string LName, string HighestQualification, string Address, string ContactNo, string UserName, string EmailID,
                                                 string password, string GroupID, string UserID, Int32 Status)
    {
        ArrayList mailid = new ArrayList();

        OperationClass operation = new OperationClass();
        Sms mail = new Sms();
        int intResult = 0;
        try
        {
            int intStatus; string Password = "", AndroidPassword = "", SaltValue = "";

            Encryption encryption = new Encryption();
            SaltValue = encryption.CreateSalt(5);
            Password = encryption.CreatePasswordHash(password, SaltValue);
            AndroidPassword = password;
            if (UserID == "")
            {
                DataTable maxid = operation.GetTable4Command(string.Format("select max(userid)+1 as 'id' from tblUserMaster"));

                DataTable dtgetacadmicyear = operation.GetTable4Command(string.Format("select CompanyCode, acadmicyear from tblcompanymaster where Isselected=1"));

                string insertstatement = string.Format(@"
DECLARE @UserId BIGINT

IF not EXISTS(SELECT userid,username FROM tblusermaster 
	       WHERE username = '{1}' and (status = 0 or status = 1) )
BEGIN
	INSERT INTO tblUserMaster  	(username,[password],CreatedBy,Status,SaltValue,LoginStatus,CreatedOn, CompanyCode, acadmicyear, Isselected,AndroidPassword)
	VALUES		('{8}','{9}',{10},{11},'{12}',1,getdate(), {13}, '{14}',1 ,'{15}')
	SET @UserId= @@IDENTITY
	
	INSERT INTO tblUserDetail(UserId,  FirstName,LastName, HighestQualification,Address,ContactNo,EmailId,GroupId)
	VALUES  ('{0}',  '{1}','{2}','{3}','{4}','{5}','{6}',{7})

	INSERT INTO tblUserRoleDetail(UserId,RoleId)VALUES(@UserId,{7})
    select 100
end
ELSE
BEGIN
    UPDATE tblusermaster SET  status = 1,LoginStatus=1 WHERE  username = '{1}' and status=0
    SELECT 150
END

", maxid.Rows[0]["id"].ToString(), FName, LName, HighestQualification, Address, ContactNo, EmailID, GroupID, UserName, Password,
Convert.ToInt64(HttpContext.Current.Session["UserID"]), Status, SaltValue, dtgetacadmicyear.Rows[0]["CompanyCode"], dtgetacadmicyear.Rows[0]["acadmicyear"], AndroidPassword);

                intResult = Convert.ToInt32(operation.ExecuteScalar4Command(insertstatement));
                switch (intResult)
                {
                    case 100:
                        {
                            mailid.Add(EmailID);
                            string message = "Dear User,<br><br> Your Login is : <b>" + UserName + "</b> and Password is : <b>" + password + "<br><br> Regards,<br><br> Administrator<br><br>";
                            string subject = "Login Details";

                            mail.sendMail(mailid, message, subject);
                            break;
                        }
                }
                #region Auto Transfer  Group into Group All Data to Access Control.
                DataTable menuTable = operation.GetTable4Command(string.Format("SELECT DISTINCT Menu_ID, Parent_Menu_ID FROM Access_Details WHERE GroupID = {0}", GroupID));
                if (menuTable != null && menuTable.Rows.Count > 0)
                {
                    foreach (DataRow row in menuTable.Rows)
                    {
                        string menuID = row["Menu_ID"].ToString();
                        string parentID = operation.ExecuteScalar4Command(string.Format("SELECT DISTINCT Parent_Menu_ID FROM Access_Details WHERE Menu_ID = '{0}' and Parent_Menu_ID='{1}'", row["Menu_ID"].ToString(), row["Parent_Menu_ID"].ToString()));
                        if (!string.IsNullOrEmpty(parentID))
                        {
                            string insertQuery = string.Format(@"if not Exists(Select * From Access_Details WHERE Menu_ID = '{0}' AND UserID = '{2}' and Parent_Menu_ID='{1}')
                BEGIN INSERT INTO Access_Details (Menu_ID, Parent_Menu_ID, UserID, GroupID, Created_Date, Created_By) VALUES ({0}, {1}, {2}, {3}, GETDATE(), {4});SELECT 100;END ELSE BEGIN SELECT 50;END", menuID, row["Parent_Menu_ID"].ToString(), maxid.Rows[0]["id"].ToString(), GroupID, Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                            operation.ExecuteScalar4Command(insertQuery);
                        }
                    }
                }
                #endregion
            }
            else
            {

                string updatestatement =
                    string.Format(@"UPDATE tblusermaster SET    status = {11} WHERE  userid = {0} 
                                	UPDATE  tblUserDetail SET  FirstName = '{1}',LastName = '{2}',HighestQualification = '{3}',
		                                    Address  = '{4}',  ContactNo = '{5}',EmailId='{6}',	GroupId ={7}
	                                        WHERE   userid = {0}
                                    UPDATE tblUserRoleDetail	Set RoleId={7}    where userid = {0} select 50", UserID == "" ? "0" : UserID, FName, LName, HighestQualification, Address, ContactNo, EmailID, GroupID, UserName, Password,
                                Convert.ToInt64(HttpContext.Current.Session["UserID"]), Status, SaltValue);

                intResult = Convert.ToInt32(operation.ExecuteScalar4Command(updatestatement));
            }
        }
        catch (System.Exception ex)
        {
            string strEx = ex.StackTrace;
            return -1;
        }
        return intResult;
    }
    [WebMethod]
    public static string CheckUserName(string Username, string code)
    {
        string strMessage = "", slqmm = "";

        OperationClass oc = new OperationClass();
        try
        {
            OperationClass operation = new OperationClass();
            if (Convert.ToString(code) != "" && Convert.ToInt32(code) != 0)
            {
                slqmm = string.Format(@"if exists(select * from tblusermaster where username='{0}' and userid != {1}) 
begin select 100 end else begin select -2 end", Username, code);
            }
            else
            {
                slqmm = string.Format(@"if exists(select * from tblusermaster where username='{0}') 
begin select 100 end else begin select -2 end", Username);
            }
            strMessage = oc.ExecuteScalar4Command(slqmm);
        }
        catch (Exception ed)
        {
            return null;
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckEmail(string Emailid, string code)
    {
        string strMessage = "", slqmm = "";
        OperationClass oc = new OperationClass();
        try
        {
            OperationClass operation = new OperationClass();

            if (Convert.ToString(code) != "" && Convert.ToInt32(code) != 0)
            {
                slqmm = string.Format(@"if exists(select * from tbluserdetail where EmailID='{0}' and userid != {1}) 
begin select 100 end else begin select -2 end", Emailid, code);
            }
            else
            {
                slqmm = string.Format(@"if exists(select * from tbluserdetail where EmailID='{0}') 
begin select 100 end else begin select -2 end", Emailid);
            }
            strMessage = oc.ExecuteScalar4Command(slqmm);
        }
        catch (Exception ed)
        {
            return null;
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckMobile(string MobileNO, string code)
    {
        string strMessage = "", slqmm = "";
        OperationClass oc = new OperationClass();
        try
        {
            OperationClass operation = new OperationClass();
            if (Convert.ToString(code) != "" && Convert.ToString(code) != "0")
            {
                slqmm = string.Format(@"if exists(select * from tbluserdetail where ContactNo='{0}' and userid !={1}) 
begin select 100 end else begin select -2 end", MobileNO, code);
            }
            else
            {
                slqmm = string.Format(@"if exists(select * from tbluserdetail where ContactNo='{0}') 
begin select 100 end else begin select -2 end", MobileNO);
            }
            strMessage = oc.ExecuteScalar4Command(slqmm);
        }
        catch (Exception ed)
        {
            return null;
        }
        return strMessage;
    }

    [WebMethod]
    public static List<string> GetStaffDetails(string Staff, string GroupID)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        string cond = "";
        if (GroupID == "1")
        {
            cond = "and Department like '%Admin%'";
        }
        if (GroupID == "2")
        {
            cond = "and Department like '%Teacher%'";
        }
        if (GroupID == "3")
        {
            cond = "and Department like '%Other%'";
        }
        try
        {
            string selectstatment = string.Format(@"
select distinct staff_id 'Teacher_Code',name 'Teacher_Name',email 'Email_Id' from tbl_HRStaffnew  where  staff_id like '%{1}%' or name like '%{1}%' and acadmic_year={0} {2}",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), Staff, cond);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Teacher_Code"]) + '|' + Convert.ToString(rows["Teacher_Name"]) + '|' + Convert.ToString(rows["Email_Id"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStafftEnter(string Staff)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (Staff.Trim() != "")
            {
                string sqlTution = string.Format(@"select staff_id 'Teacher_Code',Name 'Teacher_Name',Email 'Email_Id',address,ContactNo 'Mobile_no',
'Qualification' Qualification,StaffUser,StaffPassword 
from tbl_HRStaffnew where staff_id={0}  ", Staff);
                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Code = Convert.ToString(row["Teacher_Code"]);
                        //bussiness.SurName = Convert.ToString(row["Surname"]).ToUpper();
                        bussiness.Name = Convert.ToString(row["Teacher_Name"]).ToUpper();
                        bussiness.Email = Convert.ToString(row["Email_Id"]);
                        bussiness.Address = Convert.ToString(row["address"]);
                        bussiness.SelfMobile = Convert.ToString(row["Mobile_no"]);
                        bussiness.HighestQualification = Convert.ToString(row["Qualification"]);
                        bussiness.UserName = Convert.ToString(row["StaffUser"]);
                        bussiness.Password = Convert.ToString(row["StaffPassword"]);


                        ilist.Add(bussiness);

                    }
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string verifieduser(string Username, string code)
    {
        string strMessage = "", slqmm = "";

        OperationClass oc = new OperationClass();
        try
        {
            OperationClass operation = new OperationClass();
            if (Convert.ToString(code) != "" && Convert.ToInt32(code) != 0)
            {
                slqmm = string.Format(@"if exists(select * from tblusermaster where username='{0}' and userid != {1}) 
begin select 100 end else begin select -2 end", Username, code);
            }

            strMessage = oc.ExecuteScalar4Command(slqmm);
        }
        catch (Exception ed)
        {
            return null;
        }
        return strMessage;
    }


}
