using System;
using System.Collections;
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
using System.Net;
using System.IO;
using System.Text;
using System.Net.Mail;

public partial class SMS_Single_SMS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //string from = "suhas@signumitechnology.com";
        string to = txtemail.Text;
        string subj = txtSubject.Text;
        string body = txtmessage.Text;

        string senderID = ConfigurationManager.AppSettings["AdminEMail"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

        string senderPassword = ConfigurationManager.AppSettings["AdminName"].ToString(); //"signum123"; // sender password here…
        int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
        var smtpHost = ConfigurationManager.AppSettings["smtpServer"].ToString();
        
        try
        {
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost, // smtp server address here…
                Port = smtpPort,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                Timeout = 30000,

            };
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id
            smtp.Send(message);
            Label1.Text = "mail send Sucessfully";
            txtmessage.Text = "";
            txtemail.Text = "";
            txtSubject.Text = "";
        }
       
        catch (Exception ex)
        {
            Label1.Text = "" + ex.ToString();
        }




        //try
        //{
        //    var fromEmailAddress = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();
        //    var fromEmailDisplayName = ConfigurationManager.AppSettings["FromEmailDisplayName"].ToString();
        //    var fromEmailPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString();
        //    var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
        //    var smtpPort = ConfigurationManager.AppSettings["SMTPPort"].ToString();

        //    string body = "Your registration has been done successfully. Thank you.";
        //    MailMessage message = new MailMessage(
        //                            new MailAddress(fromEmailAddress, fromEmailDisplayName),
        //                            new MailAddress(to, to));
        //    message.Subject = "Thank You For Your Registration";
        //    message.IsBodyHtml = true;
        //    message.Body = body;

        //    var client = new SmtpClient();
        //    client.Credentials = new NetworkCredential(fromEmailAddress, fromEmailPassword);
        //    client.Host = smtpHost;
        //    client.EnableSsl = true;
        //    client.Port = !string.IsNullOrEmpty(smtpPort) ? Convert.ToInt32(smtpPort) : 0;
        //    client.Send(message);
        //}
        //catch (Exception ex)
        //{
           
        //}




        
    }
    
}
