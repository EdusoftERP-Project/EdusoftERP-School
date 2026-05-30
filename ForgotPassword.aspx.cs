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
using System.Net;

public partial class ForgotPassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static string SendSMS(string Mobile)
    {
        string strREsult = "";
        OperationClass operation=new OperationClass();

        string Pass = operation.ExecuteScalar4Command(string.Format(@"Select PasswordOG from tblStudentUser where Mobile='{0}'", Mobile));

        strREsult=newaddTOSessionMobile(Pass, Mobile);
        return strREsult;
    }


    
    public static string newaddTOSessionMobile(string password, string mobile)
    {
        string result = "100";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..
            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…
            string username = ConfigurationManager.AppSettings["SMSID"].ToString();


            string msg1 = "Your Register Mobile No:" + mobile + " \n And Password:" + password + ".";
            string msg2 = mobile;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

            string url = string.Format(@"http://login.signumitechnology.com/submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();
        }
        catch (Exception ex)
        {
            result = "-100";
            Console.WriteLine("StartSending", ex.Message);
        }
        return result;
    }

}