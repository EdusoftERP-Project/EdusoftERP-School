using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Globalization;
using System.Net;
using System.IO;
using PdfToImage;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data.Common;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.Reflection;

public partial class weblogin_Registration : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static string BindAcadmicyear()
    {
        string Returnvalue = "";
        OperationClass op = new OperationClass();

        Returnvalue = op.ExecuteScalar4Command(string.Format(@" select top 1 acadmicyear from tblcompanymaster order by CompanyCode desc"));


        string year = op.ExecuteScalar4Command(string.Format(@" select top 1 CompanyCode from tblcompanymaster order by CompanyCode desc"));

        HttpContext.Current.Session["OnlineYear"] = year;

        return Returnvalue;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStandard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("Select Id, Class_Name from OAPClassSetting where Acadmic_year=(select max(CompanyCode) from tblcompanymaster)");
            DataTable dtstandard = operation.GetTable4Command(sql);

            if (dtstandard != null && dtstandard.Rows.Count > 0)
            {
                for (int i = 0; i < dtstandard.Rows.Count; i++)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(dtstandard.Rows[i]["Id"]);
                    business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Class_Name"]);
                    ilist.Add(business);
                }
            }            
        }
        catch (Exception ex)
        {           
            Console.WriteLine(ex.Message);
        }
        return ilist;
    }
    [WebMethod]
    public static string GetCheckLink(string ID)
    {
        string Returnvalue = "Expired"; // Default value
        OperationClass operation = new OperationClass();
        try
        {
          
            string query = string.Format(@"
            IF EXISTS (
                SELECT 1 FROM OAPClassSetting 
                WHERE Acadmic_year = (SELECT MAX(CompanyCode) FROM tblcompanymaster)
                AND id = {0} 
                AND CAST(GETDATE() AS DATE) <= CAST(TillDate_OAP AS DATE)
            )
            BEGIN
                SELECT 'Active'
            END
            ELSE
            BEGIN
                SELECT 'Expired'
            END", Convert.ToInt32(ID));

            Returnvalue = operation.ExecuteScalar4Command(query);
        }
        catch (Exception ex)
        {
            // Log error
            Returnvalue = "Error: " + ex.Message;
        }
        return Returnvalue;
    }

    [WebMethod]
    public static string registernew(string UserName, string mobile,string EmailID, string StudentPassword, string RePassword, string ClassName, string ClassID)
    {
        string Returnvalue = "";
        OperationClass opration = new OperationClass();
        Encryption encryption = new Encryption();
        try
        {
            string password = "", pass1 = "", mobi = "";
            string ChangeEnPassword = "", NewSaltValue = "";

            pass1 = UserName.Substring(1, 3);
            // mobi=mobile.Substring(5,3);
            mobi = mobile.Substring(mobile.Length - 4, 4);

            //  password = "On"+pass1+"ad"+mobi+"";
            password = "" + StudentPassword + "";

            if (password != "")
            {
                NewSaltValue = encryption.CreateSalt(5);
                ChangeEnPassword = encryption.CreatePasswordHash(password, NewSaltValue);
            }

            string academicyear = opration.ExecuteScalar4Command(string.Format(@"select MAX(CompanyCode)as academicyear from tblcompanymaster"));

            string insert = opration.ExecuteScalar4Command(string.Format(@"IF NOT EXISTS( SELECT Username,mobile FROM tblstudentuser
 	          WHERE Username= '{0}' and PasswordOG= '{2}')
              BEGIN
              insert into tblstudentuser(UserName,Mobile,PasswordOG,Password,Createdon,Createdby,Status,SaltValue,LoginStatus,ProfileStatus,IsInterviewd,Admission,Password1,RePassword,EmailID,class_name,class_id,acadmic_year) 
              values ('{0}','{1}','{2}','{3}',getdate(),1,1,'{4}',1,1,0,0,'{5}','{6}','{8}','{9}','{10}','{7}')   select @@identity
                end else 
                begin 
                select 20
                end", UserName, mobile, password, ChangeEnPassword, NewSaltValue, StudentPassword, RePassword, academicyear,EmailID, ClassName,ClassID));

            Returnvalue = insert;
            if (insert != null && Returnvalue != null && Returnvalue != "20")
            {
                Returnvalue = UserName + '/' + password + '/' + Returnvalue;
                SendMailErrorEventArgs(Returnvalue, EmailID, mobile, Returnvalue);
                // string userpswd = UserName + " " + password;
                //  Returnvalue = userpswd;

            }
            else
            {
                Returnvalue = insert;
            }

        }
        catch (Exception ex)
        {

        }


        return Returnvalue;
    }
    private static void SendMailErrorEventArgs(string UserPassword,string EmailID,string mobile,string Userid)
    {
        OperationClass Aru = new OperationClass();

        string[] Split = UserPassword.Split('/');
        string[] AruName = { "@Userid", "@Password", "@Url" };     
        string virtualPath = "../BackToSchool/OnlineStartingPayment.aspx";
        string filePath = HttpContext.Current.Server.MapPath(virtualPath);

        // Now you can append query parameters to form the URL
        string url = filePath + "?EmailID=" + EmailID + "&mobile=" + mobile + "&Userid=" + Userid;

        object[] AruValue = { Convert.ToString(Split[0]), Convert.ToString(Split[1]), url };

        DataTable dt = Aru.Arvind_Returndt("Arvind_OAPSendedEmailForPayment", AruName, AruValue);
        string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
        string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
        int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
        var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
        string to = Convert.ToString(EmailID).Trim();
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
        //returnStr = 143;
    }
    [WebMethod]
    public static string newaddTOSessionMobile(string username1, string password, string mobile)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            //string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            //string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            //string username = ConfigurationManager.AppSettings["SMSID"].ToString();


            string SMSUSER = "IRISNL";//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = "123456"; //"signum123"; // sender password here…

            string username = "mishra";



            string msg1 = "Your Login Details are UserName:" + username1 + " \n Register Mobile No:" + mobile + " \n Password:" + password + ".";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = mobile;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

            string url = string.Format(@"http://103.233.79.246//submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();



        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", ex.Message);
        }
        return result;
    }
}