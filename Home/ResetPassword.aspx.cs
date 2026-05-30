using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Xml;

public partial class Home_ResetPassword : System.Web.UI.Page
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
    public static string CheckMail(string Login, string UserID)
    {
        string strREsult = "", query = "", contactno = "", lastno = "";
        OperationClass operation = new OperationClass();
        try
        {
            if (Login.ToUpper() == "SCHOOL TEAM")
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"Select a.ContactNO from tblUserDetail a,tblUserMaster b
where a.UserID=b.UserID and b.USerName='" + UserID + "'"));
            }
            else if (Login.ToUpper() == "TEACHER" || Login.ToUpper() == "NON-TEACHING")
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"Select b.ContactNo from tbl_HRINterviewMaster a,tbl_HRStaff b 
where a.ID=b.Staff_ID and b.StaffUser='" + UserID + "'"));

            }
            else
            {
                if (Login.ToUpper() == "STUDENT")
                {
                    contactno = operation.ExecuteScalar4Command(string.Format(@"Select Self_Moblie_Number from tblstudentMaster where Student_Code='" + UserID + "'"));
                    if (contactno == "")
                    {
                        contactno = operation.ExecuteScalar4Command(string.Format(@"Select ContactNo from tbladmissionfeemaster where Applicant_type='" + UserID + "'"));
                    }
                }
                else
                {
                    contactno = operation.ExecuteScalar4Command(string.Format(@"Select ContactNo from tbladmissionfeemaster where Applicant_type='" + UserID + "'"));
                    if (contactno == "")
                    {
                        contactno = operation.ExecuteScalar4Command(string.Format(@"Select Self_Moblie_Number from tblstudentMaster where Student_Code='" + UserID + "'"));
                    }
                }
            }

            strREsult = contactno.Substring(6, 4);

            Random generator = new Random();
            int rno = generator.Next(100000, 1000000);

            SendMessage(contactno, Login, rno);

            //query = string.Format(@"insert into tbl_ResetPassword values ({0},{1},{2},{3},{4},{5})", Login, contactno, rno);

            query = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_ResetPassword values ('{0}','{1}','{2}','{3}',getDate())", Login, UserID, contactno, rno));


        }
        catch (Exception acc)
        {
            strREsult = "-200";
        }
        return strREsult;
    }


    [WebMethod]
    public static string SendSMS(string Login, string UserID)
    {
        string strREsult = "", query = "", contactno = "", lastno = "";
        OperationClass operation = new OperationClass();
        try
        {
            if (Login.ToUpper() == "COLLEGE")
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"Select a.ContactNO from tblUserDetail a,tblUserMaster b
where a.UserID=b.UserID and b.USerName='" + UserID + "'"));
            }
            else if (Login.ToUpper() == "TEACHER" || Login.ToUpper() == "NON-TEACHING")
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"Select b.ContactNo from tbl_HRINterviewMaster a,tbl_HRStaff b 
where a.ID=b.Staff_ID and b.StaffUser='" + UserID + "'"));
            }
            else
            {
                if (Login.ToUpper() == "STUDENT")
                {
                    contactno = operation.ExecuteScalar4Command(string.Format(@"Select Self_Moblie_Number from tblstudentMaster where Student_Code='" + UserID + "'"));
                    if (contactno == "")
                    {
                        contactno = operation.ExecuteScalar4Command(string.Format(@"Select ContactNo from tbladmissionfeemaster where Applicant_type='" + UserID + "'"));
                    }
                }
                else
                {
                    contactno = operation.ExecuteScalar4Command(string.Format(@"Select ContactNo from tbladmissionfeemaster where Applicant_type='" + UserID + "'"));
                    if (contactno == "")
                    {
                        contactno = operation.ExecuteScalar4Command(string.Format(@"Select Self_Moblie_Number from tblstudentMaster where Student_Code='" + UserID + "'"));
                    }
                }
            }

            strREsult = contactno.Substring(6, 4);

            Random generator = new Random();
            int rno = generator.Next(100000, 1000000);

            SendMessage(contactno, Login, rno);

            //query = string.Format(@"insert into tbl_ResetPassword values ({0},{1},{2},{3},{4},{5})", Login, contactno, rno);

            string sanket, sanket1 = "";

            sanket = operation.ExecuteScalar4Command(string.Format(@"select password from tblemaildata"));

            sanket1 = operation.ExecuteScalar4Command(string.Format(@"select meailid from tblemaildata"));

            query = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_ResetPassword values ('{5}','{4}','{2}','{3}',getDate(),'{0}','{1}')", Login, UserID, contactno, rno, sanket, sanket1));


        }
        catch (Exception acc)
        {
            strREsult = "-200";
        }
        return strREsult;
    }



    public static void SendMessage(string contactno, string Login, int rno)
    {
        try
        {
            //Not Working Through Config File OF Web
            //string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..
            //string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…
            //string username = ConfigurationManager.AppSettings["SMSID"].ToString();


            string SMSUSER = "mishra";
            string SMSPWD = "123456";
            string username = "";

            string msg1 = "Dear User, Your O.T.P. for password reset is " + rno + " . This OTP  is valid for 5 min. only.";


            msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = contactno;

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");


            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);


          //  string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={1}&message={0}&senderid=GPMAND&accusage=1", msg1, );
            string msg;

            MakeRequest(url, out msg);
            if (msg == "")
            {
                msg = "Message Send Sucessfully!!";
            }

            //return;

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
    }


    public static void MakeRequest(string url, out string msg)
    {
        Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }



    [WebMethod]
    public static string CheckOTP(string Login, string UserID, string OTP)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"Select top 1 OTP from tbl_ResetPassword where LoginType='{0}' and UserID='{1}' and Convert(varchar(10),CreatedON,103)=Convert(varchar(10),getDate(),103)
order by ID desc", Login, UserID);

        strREsult = operation.ExecuteScalar4Command(selectStatement);
        if (strREsult == OTP)
        {
            strREsult = "100";
        }
        else
        {
            strREsult = "-100";
        }

        return strREsult;
    }

    [WebMethod]
    public static string UpdatePassword(string Login, string UserID, string OTP, string Pass)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        try
        {

            string selectStatement = string.Format(@"Select top 1 OTP from tbl_ResetPassword where LoginType='{0}' and UserID='{1}' and Convert(varchar(10),CreatedON,103)=Convert(varchar(10),getDate(),103)
order by ID desc", Login, UserID);

            strREsult = operation.ExecuteScalar4Command(selectStatement);
            if (strREsult == OTP)
            {
                strREsult = "200";
            }

            if (strREsult == "200")
            {
                if (Login.ToUpper() == "COLLEGE")
                {
                    string Password = "", SaltValue = "";
                    Encryption encryption = new Encryption();
                    SaltValue = encryption.CreateSalt(5);
                    Password = encryption.CreatePasswordHash(Pass, SaltValue);
                    strREsult = operation.ExecuteScalar4Command(string.Format(@"Update tblUserMaster set password='{0}',SaltValue = '{1}' where  USerName='{2}'", Password, SaltValue, UserID));
                }
                else if (Login.ToUpper() == "TEACHER" || Login.ToUpper() == "NON-TEACHING")
                {
                    strREsult = operation.ExecuteScalar4Command(string.Format(@"Update tbl_HRStaff set StaffPassword='{0}' where StaffUser='{1}' ", Pass, UserID));
                }
                else if (Login.ToUpper() == "STUDENT")
                {
                    strREsult = operation.ExecuteScalar4Command(string.Format(@"Update tblstudentMaster Set PasswordRaw='{0}' where Student_Code='{1}' ", Pass, UserID));
                }
                else
                {
                    strREsult = operation.ExecuteScalar4Command(string.Format(@"Update tblstudentMaster Set ParentsPassword='{0}' where Student_Code='{1}' ", Pass, UserID));
                }
            }
        }
        catch (Exception acc)
        {
            strREsult = "-200";
        }

        return strREsult;
    }

}