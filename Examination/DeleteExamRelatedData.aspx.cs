using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Examination_DeleteExamRelatedData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static string DataCourse(string Standerd,string Semester,string month,string StudentCode,string Condition,string Otp)
    {
        if(Convert.ToString(HttpContext.Current.Session["OTP"]) != Otp)
        {
            return "0";
        }
        try
        {
            OperationClass Aru = new OperationClass();
            string[] AruName = { "@Standerd", "@Semester", "@month", "@StudentCode", "@Condition", "@AcadmicYear" };
            object[] AruValue = { Standerd, Semester, month, StudentCode, Condition, Convert.ToInt32(HttpContext.Current.Session["Year"]) };
            DataTable dt = Aru.Arvind_Returndt("Sp_DeleteMarksSubjectAttendence", AruName, AruValue);
            return dt.Rows[0][0].ToString();
        }
        catch(Exception ex)
        {
            return "Please contact the Administrator.";
        }
       
      
    }
        [WebMethod]
    public static string GetSendOTP()
    {
        string Email = "robonicinfotech@gmail.com", EmailC = "", UserName = "", StudentPassword = "";
        string Returnvalue = "";
        OperationClass opration = new OperationClass();
        Encryption encryption = new Encryption();
        try
        {
            Returnvalue = "0";
            OperationClass Aru = new OperationClass();
            string[] AruName = { "@UserName", "@Email" };
            //object[] AruValue = { Convert.ToString(UserName), Convert.ToString(Email) };
            object[] AruValue = { "Purna", Email };
            DataTable dt = Aru.Arvind_Returndt("Arvind_SendEmailForVerification", AruName, AruValue);
            string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
            string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
            int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
            var smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
            string to = Convert.ToString(Email).Trim();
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
            Returnvalue = "143";
            HttpContext.Current.Session["OTP"] = Convert.ToString(dt.Rows[0]["otp"]);
        }
        catch (Exception ex)
        {

        }
        return Returnvalue;
    }

}