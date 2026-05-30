using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Routing;

public partial class weblogin_weblogin : System.Web.UI.Page
{
    Encryption encryption = new Encryption();
    OperationClass opration = new OperationClass();
    protected void Page_Load(object sender, EventArgs e)
    {       
    }

    protected bool Login(string userName)
    {
        System.Collections.Generic.List<string> d = (System.Collections.Generic.List<string>)Application["UsersLoggedIn"];
        if (d != null)
        {
            lock (d)
            {
                if (d.Contains(userName))
                {
                    return false;
                }
                d.Add(userName);
            }
        }
        Session["UserLoggedIn"] = userName;
        return true;
    }



    [WebMethod]
    public static string BindAcadmicyear()
    {
        string Returnvalue = "";
        OperationClass op = new OperationClass();

        Returnvalue = op.ExecuteScalar4Command(string.Format(@" select top 1 acadmicyear from tblcompanymaster order by CompanyCode desc"));

        return Returnvalue;
    }


    [WebMethod]
    public static Int32 CheckLogIN(string UserName, string Password, string DropVal)
    {
        Int32 Returnvalue = 0;
        if (DropVal == "1" && UserName == "admin")
        {
            Returnvalue = SignIn(UserName, Password);
        }
        else
        {
            Returnvalue = studentSignIn(UserName, Password);
        }

        return Returnvalue; ;
    }



    [WebMethod]
    public static Int32 SignIn(string UserName, string Password)
    {

        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            string MysaltValue, MyEncryptPassword, NewEncryptPassword = "";
            DataTable dtsaltvalue = opration.GetTable4Command(string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
	        WHERE  Username = '{0}' AND   status =1", UserName));
            //DataTable dtstudentlogin= opration.GetTable4Command(string.Format(@"select Student_Code,logincode from tblstudentmaster where Student_Code={0} and logincode='{1}'",UserName,Password));
            if (dtsaltvalue.Rows.Count > 0)
            {
                MysaltValue = dtsaltvalue.Rows[0]["Saltvalue"].ToString();
                MyEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();
                NewEncryptPassword = encryption.CreatePasswordHash(Password, MysaltValue);

                if (MyEncryptPassword == NewEncryptPassword)
                {
                    DataTable dtuserdetails = opration.GetTable4Command(
                    string.Format(@"IF EXISTS ( SELECT Username,[Password],Saltvalue FROM tblUserMaster
	                              WHERE  Username = '{0}' AND [Password] = '{1}' AND Status = 1 )
                    begin
                        SELECT tbluserdetail.UserID,tbluserdetail.FirstName+' '+tbluserdetail.lastname as [Name],
                        tbluserdetail.GroupID, tblWorkGroupMaster.GroupName,tblUserMaster.loginstatus,tblUserMaster.userName
                        FROM   tbluserdetail INNER JOIN tblWorkGroupMaster	ON tbluserdetail.GroupId = tblWorkGroupMaster.GroupId 
			            inner join     tblUserMaster  on tbluserdetail.userid = tblUserMaster.userid
                        WHERE tbluserdetail.userid = ( SELECT distinct Userid FROM   tblusermaster WHERE  Username = '{0}' )
                    end", UserName, NewEncryptPassword));

                    if (dtuserdetails.Rows.Count > 0)
                    {
                        int intLoginStatus = Convert.ToInt32(dtuserdetails.Rows[0]["LoginStatus"]);
                        if (intLoginStatus == 0)
                        {
                            HttpContext.Current.Session["UserName"] = Convert.ToString(dtuserdetails.Rows[0]["UserName"]);
                            Returnvalue = 50;
                        }
                        else
                        {
                            HttpContext.Current.Session["UserName"] = Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Substring(0, 1).ToUpper() + Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Substring(1, Convert.ToString(dtuserdetails.Rows[0]["UserName"]).Length - 1).ToLower();
                            HttpContext.Current.Session["UserID"] = dtuserdetails.Rows[0]["UserID"].ToString();
                            HttpContext.Current.Session["Name"] = dtuserdetails.Rows[0]["Name"].ToString();
                            HttpContext.Current.Session["GroupID"] = dtuserdetails.Rows[0]["GroupId"].ToString();
                            HttpContext.Current.Session["GroupName"] = dtuserdetails.Rows[0]["GroupName"].ToString();
                            DataTable dt = opration.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where isselected=1"));

                            if (dt.Rows.Count > 0)
                            {
                                HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                                HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                                HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                                HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);

                            }
                            Returnvalue = 100;




                        }
                        string Menucount = "", Access = "";
                        if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1)
                            Menucount = opration.ExecuteScalar4Command(string.Format("SELECT isnull(count(*),0)  FROM   Access_Details  WHERE  UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                        else
                            Menucount = "1";

                        if (Menucount == "0")
                            Returnvalue = 200;
                        //To change
                        if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1)
                            Access = opration.ExecuteScalar4Command(string.Format("SELECT upper(access)  FROM   tblUserAccess  WHERE  UserId={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                        else
                            Access = "F";
                        if (Access == "N" || Access == "")
                            Returnvalue = 300;
                        //To  change end
                        HttpContext.Current.Session["Access"] = Access;
                    }
                    else
                    {
                        Returnvalue = -2;
                    }
                }
                else
                {
                    Returnvalue = -2;
                }
            }
            else
            {
                Returnvalue = -1;
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }

    [WebMethod]
    public static Int32 studentSignIn(string UserName, string Password)
    {
        OperationClass op = new OperationClass();
        Encryption encryption = new Encryption();

        Int32 Returnvalue = 0;

        try
        {
            DataTable dtLogin = op.GetTable4Command(string.Format(@"select userid, username, password, saltvalue, profilestatus, mobile, emailid, class_name, class_id from tblstudentuser where lower(username) = lower('{0}') and status = 1", UserName));
            if (dtLogin.Rows.Count == 0)
            {
                return -1;
            }

            string dbPassword = dtLogin.Rows[0]["Password"].ToString();
            string dbSalt = dtLogin.Rows[0]["SaltValue"].ToString();
            string newHash = encryption.CreatePasswordHash(Password, dbSalt);
            if (dbPassword != newHash)
            {
                return -2;
            }
            string sqlCheck = op.ExecuteScalar4Command(string.Format(@"if exists (select 1 from tblstudentuser b inner join oapclasssetting a on a.class_name = b.class_name and a.id = b.class_id and a.acadmic_year = b.acadmic_year where convert(date, getdate()) between convert(date, startdate_oap) and convert(date, tilldate_oap) and lower(b.username) = lower('{0}')) select 100 else select -10", UserName));
            if (sqlCheck != "100")
            {
                return -10;
            }
            HttpContext.Current.Session["Studentname"] = dtLogin.Rows[0]["UserName"].ToString().ToUpper();
            HttpContext.Current.Session["StudentID"] = dtLogin.Rows[0]["UserID"].ToString();
            HttpContext.Current.Session["Mobile"] = dtLogin.Rows[0]["Mobile"].ToString();
            HttpContext.Current.Session["class_name"] = dtLogin.Rows[0]["class_name"].ToString();
            HttpContext.Current.Session["class_ID"] = dtLogin.Rows[0]["class_ID"].ToString();
            HttpContext.Current.Session["EmailID"] = dtLogin.Rows[0]["EmailID"].ToString();

            HttpCookie myCookieOA = new HttpCookie("motitp");

            myCookieOA.Values["StudentnameOA"] = HttpContext.Current.Session["Studentname"].ToString();
            myCookieOA.Values["StudentIDOA"] = HttpContext.Current.Session["StudentID"].ToString();
            myCookieOA.Values["Mobile"] = HttpContext.Current.Session["Mobile"].ToString();
            myCookieOA.Values["class_name"] = HttpContext.Current.Session["class_name"].ToString();
            myCookieOA.Values["class_ID"] = HttpContext.Current.Session["class_ID"].ToString();
            myCookieOA.Values["EmailID"] = HttpContext.Current.Session["EmailID"].ToString();

            myCookieOA.Expires = DateTime.Now.AddDays(1);
            HttpContext.Current.Response.Cookies.Add(myCookieOA);

            Returnvalue = Convert.ToInt32(dtLogin.Rows[0]["ProfileStatus"]);
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }

        return Returnvalue;
    }
    [WebMethod]
    public static Int32 studentSignInold(string UserName, string Password)
    {

        OperationClass op = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            string studentlogin = op.ExecuteScalar4Command(string.Format(@"select PasswordOG from tblstudentuser where UserName='{0}' and PasswordOG='{1}'", UserName, Password));
            //new
            //string studentlogin = op.ExecuteScalar4Command(string.Format(@"select PasswordOG from tblstudentuser where UserName='{0}' and PasswordOG='{1}'", UserName, Password));
            string sql = op.ExecuteScalar4Command(string.Format(@"if exists (select * from tblstudentuser as b inner join OAPClassSetting as a on  
				a.Class_Name=b.class_name and a.Id=b.class_id and a.acadmic_year=b.acadmic_year
					 where Convert(varchar,StartDate_OAP,101) <= Convert(varchar,getdate(),101) 
                     and  Convert(varchar,TillDate_OAP,101) >= Convert(varchar,getdate(),101)
                     and UserName='{0}' and PasswordOG='{1}')
       begin select 100 end else begin select -2 end", UserName, Password));
            //end 
            if (studentlogin == Password && sql == "100")
            // if (studentlogin == Password)
            {
                string name = op.ExecuteScalar4Command(string.Format(@"select UserName as Name from tblstudentuser where UserName='{0}' and PasswordOG='{1}'", UserName, Password));

                DataTable dt = op.GetTable4Command(string.Format(@"select UserID,UserName,PasswordOG,ProfileStatus,Mobile,EmailID,class_name,class_ID from tblstudentuser  where  UserName='{0}' and PasswordOG='{1}'", UserName, Password));
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["Studentname"] = Convert.ToString(name).ToUpper();
                    HttpContext.Current.Session["StudentID"] = Convert.ToString(dt.Rows[0]["UserID"]);

                    HttpContext.Current.Session["Mobile"] = Convert.ToString(dt.Rows[0]["Mobile"]);

                    HttpContext.Current.Session["Password"] = Convert.ToString(dt.Rows[0]["PasswordOG"]);
                    HttpContext.Current.Session["class_name"] = Convert.ToString(dt.Rows[0]["class_name"]);
                    HttpContext.Current.Session["class_ID"] = Convert.ToString(dt.Rows[0]["class_ID"]);
                    HttpContext.Current.Session["EmailID"] = Convert.ToString(dt.Rows[0]["EmailID"]);
                    //Returnvalue = 400;
                    //create a cookie
                    HttpCookie myCookieOA = new HttpCookie("motitp");
                    //Add key-values in the cookie
                    myCookieOA.Values.Add("StudentnameOA", HttpContext.Current.Session["Studentname"].ToString());
                    myCookieOA.Values.Add("StudentIDOA", HttpContext.Current.Session["StudentID"].ToString());
                    myCookieOA.Values.Add("mobilenumberOA", HttpContext.Current.Session["Password"].ToString());

                    myCookieOA.Values.Add("Mobile", HttpContext.Current.Session["Mobile"].ToString());
                    myCookieOA.Values.Add("class_name", HttpContext.Current.Session["class_name"].ToString());
                    myCookieOA.Values.Add("class_ID", HttpContext.Current.Session["class_ID"].ToString());
                    myCookieOA.Values.Add("EmailID", HttpContext.Current.Session["EmailID"].ToString());



                    myCookieOA.Expires.AddDays(1);

                    //Most important, write the cookie to client.
                    HttpContext.Current.Response.Cookies.Add(myCookieOA);

                    Returnvalue = Convert.ToInt32(dt.Rows[0]["ProfileStatus"]);
                }
            }
            else           
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password && sql == "100")
                    {
                        Returnvalue = -2;
                    }
                    else if (sql == "-2" && studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else if (sql == "-2")
                    {
                        Returnvalue = -10;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }



    [WebMethod]
    public static Int32 TeacherSignIN(string UserName, string Password)
    {

        OperationClass op = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            // string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaff where StaffUSer='{0}'", UserName));
            string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaff a,tbl_HRInterviewMaster b where a.Staff_ID=b.Id and StaffType='TEACHING' and StaffUSer='{0}'", UserName));

            if (studentlogin == Password)
            {
                string name = op.ExecuteScalar4Command(string.Format(@"Select name from tbl_HRInterviewMaster where ID=(Select Staff_ID from tbl_HRStaff where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                //  string Receipt = op.ExecuteScalar4Command(string.Format(@"select Receipt_No from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year=(select max(Acadmic_Year) from tblstudentmaster where Student_Code={0})", UserName));
                //  HttpContext.Current.Session["Receipt_No"] = Convert.ToString(Receipt);
                string staffid = op.ExecuteScalar4Command(string.Format(@"Select ID from tbl_HRInterviewMaster where ID=(Select Staff_ID from tbl_HRStaff where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                DataTable dt = op.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where isselected=1"));
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["StaffName"] = Convert.ToString(name);
                    HttpContext.Current.Session["StaffID"] = staffid;
                    HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                    HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                    HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                    HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);
                    Returnvalue = 600;
                }
            }
            else
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }


    [WebMethod]
    public static Int32 nonTeacherSignIN(string UserName, string Password)
    {

        OperationClass op = new OperationClass();
        Int32 Returnvalue = 0;
        try
        {
            //  string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaff where StaffUSer='{0}'", UserName));
            string studentlogin = op.ExecuteScalar4Command(string.Format(@"select StaffPassword from tbl_HRStaff a,tbl_HRInterviewMaster b where a.Staff_ID=b.Id and StaffType='NON-TEACHING' and StaffUSer='{0}'", UserName));


            if (studentlogin == Password)
            {
                string name = op.ExecuteScalar4Command(string.Format(@"Select name from tbl_HRInterviewMaster where ID=(Select Staff_ID from tbl_HRStaff where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                //  string Receipt = op.ExecuteScalar4Command(string.Format(@"select Receipt_No from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year=(select max(Acadmic_Year) from tblstudentmaster where Student_Code={0})", UserName));
                //  HttpContext.Current.Session["Receipt_No"] = Convert.ToString(Receipt);
                string staffid = op.ExecuteScalar4Command(string.Format(@"Select ID from tbl_HRInterviewMaster where ID=(Select Staff_ID from tbl_HRStaff where StaffUSer='{0}' and StaffPassword='{1}')", UserName, Password));
                DataTable dt = op.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust, (select distinct orgname from  tblorgmaster) Sname from tblcompanymaster  where isselected=1"));
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["StaffName"] = Convert.ToString(name);
                    HttpContext.Current.Session["StaffID"] = staffid;
                    HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
                    HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
                    HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
                    HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);
                    Returnvalue = 500;
                }
            }
            else
            {
                if (studentlogin == "" && studentlogin == null)
                {
                    Returnvalue = -1;
                }
                else
                {
                    if (studentlogin != Password)
                    {
                        Returnvalue = -2;
                    }
                    else
                    {
                        Returnvalue = -3;
                    }
                }
            }
        }
        catch (Exception)
        {
            Returnvalue = -3;
        }
        return Returnvalue;
    }    
}