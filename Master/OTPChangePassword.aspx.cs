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

public partial class Master_OTPChangePassword : System.Web.UI.Page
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
    public static string CheckMail(string Emailid, string Password)
    {
        string strREsult = "", contactno = "";
        OperationClass operation = new OperationClass();
        try
        {
            string tablepassword = operation.ExecuteScalar4Command(string.Format(@"select password from ForEmailConfig"));

            if (tablepassword == Password)
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"select mobno from FORSMS"));
            }

            else {
                strREsult = "-200";
            }

            strREsult = contactno.Substring(6, 4);

        }
        catch (Exception acc)
        {
            strREsult = "-200";
        }
        return strREsult;
    }


    [WebMethod]
    public static string SendSMS(string Emailid, string Password)
    {
        string strREsult = "", query = "", contactno = "";
        OperationClass operation = new OperationClass();
        try
        {
            string tablepassword = operation.ExecuteScalar4Command(string.Format(@"select password from ForEmailConfig"));

            if (tablepassword == Password)
            {
                contactno = operation.ExecuteScalar4Command(string.Format(@"select mobno from FORSMS"));
            }

            else
            {
                strREsult = "-200";
            }

            strREsult = contactno.Substring(6, 4);

            Random generator = new Random();
            int rno = generator.Next(100000, 1000000);

            query = operation.ExecuteScalar4Command(string.Format(@"insert into tbl_ResetPassword values ('{0}','{1}','{2}','{3}',getDate())", Emailid, Password, contactno, rno));

            SendMessage(contactno, Emailid, rno);

            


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
            OperationClass operation = new OperationClass();
            string smsuser = operation.ExecuteScalar4Command("select smsuser from FORSMS ");
            string smspwd = operation.ExecuteScalar4Command("select smspwd from FORSMS ");
            string smsid = operation.ExecuteScalar4Command("select smsid from FORSMS ");



            //string username = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            //string password = ConfigurationManager.AppSettings["SMSPWD"].ToString();
            //string userid = ConfigurationManager.AppSettings["SMSID"].ToString();


            string username = smsuser;//"signumitechnology123@gmail.com";// use sender’s email id here..

            string password = smspwd;
            string userid = smsid;

            
            string msg1 = "Dear User, Your O.T.P. for password reset is " + rno + " . This OTP  is valid for 5 Min. only.";


            msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = contactno;

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");


          //  string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={1}&message={0}&senderid=GPMAND&accusage=1", msg1, msg2);

            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);
 




            //string url = string.Format(@"http://api.edusms.co.in/sendsms/urlsms.php?username=" + SMSUSER + "&pass=" + SMSPWD + "&senderid=OECBBS&dest_mobileno=" + contactno + "&message=" + msg1 + "");
            string msg;

            MakeRequest(url, out msg);
            if (msg == "")
            {
                msg = "Message Send Sucessfully!!";
            }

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
    public static string CheckOTP(string Emailid, string Password, string OTP)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

//        string selectStatement = string.Format(@"Select top 1 OTP from tbl_ResetPassword where emailid='{0}' and password='{1}' and Convert(varchar(10),CreatedON,103)=Convert(varchar(10),getDate(),103)
//order by ID desc", Emailid, Password);

        string selectStatement = string.Format(@"Select top 1 OTP ,Convert(varchar(10),CreatedON,108)CreatedON,
 Convert(varchar(10),DATEADD(minute,5,createdon),108) '+ 5 '
from tbl_ResetPassword where emailid='{0}' and password='{1}' and  DATEPART(HOUR, DATEADD(minute,5,createdon)) =DATEPART(HOUR, GETDATE()) 
and DATEPART(minute, DATEADD(minute,5,createdon)) > DATEPART(minute, GETDATE())
order by ID desc", Emailid, Password);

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
    public static string UpdatePassword(string Emailid, string Password, string OTP, string Pass)
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();

        try
        {

//            string selectStatement = string.Format(@"Select top 1 OTP from tbl_ResetPassword where LoginType='{0}' and UserID='{1}' and Convert(varchar(10),CreatedON,103)=Convert(varchar(10),getDate(),103)
//order by ID desc", Emailid, Password);

//            strREsult = operation.ExecuteScalar4Command(selectStatement);

            string newpass = operation.ExecuteScalar4Command(string.Format(@"update ForEmailConfig set password='{0}'", Pass));

            string newpass1 = operation.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set hrpassword='{0}'", Pass));

            if (newpass == newpass1)
            {
                strREsult = "200";
            }

            if (strREsult == "200")
            {
                
            }
        }
        catch (Exception acc)
        {
            strREsult = "-200";
        }

        return strREsult;
    }

}