using System;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using Ganss.Xss;
using System.Web;

public partial class SMS_Send_by_Group : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // If session has phone data, prefill the email textbox
        if (HttpContext.Current.Session["phonedata"] != null && HttpContext.Current.Session["phonedata"].ToString() != "")
        {
            txtemail.Text = Convert.ToString(HttpContext.Current.Session["phonedata"]);
            HttpContext.Current.Session["phonedata"] = "";
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string to = txtemail.Text.Trim();

            // Validate email address format
            try
            {
                var mailAddress = new MailAddress(to); // Validates email format
            }
            catch (FormatException)
            {
                Label1.Text = "Invalid email address.";
                Label1.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Capture and sanitize input, allowing all tags and attributes
            string subj = txtSubject.Text.Trim();
            var sanitizer = new HtmlSanitizer();           
            sanitizer.AllowDataAttributes = true; // Allow data attributes (if needed)

            // Sanitize and decode the message
            string body = sanitizer.Sanitize(txtmessage.Text);

            // Use HtmlDecode to safely decode HTML special characters if necessary
            body = HttpUtility.HtmlDecode(body);

            // Email configuration from Web.config
            string senderID = ConfigurationManager.AppSettings["AdminEMail"];
            string senderPassword = ConfigurationManager.AppSettings["AdminName"];
            var smtpHost = ConfigurationManager.AppSettings["SMTPHost"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);

            // Send Email
            using (MailMessage message = new MailMessage(senderID, to, subj, body))
            {
                message.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient
                {
                    Host = smtpHost,
                    Port = smtpPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(senderID, senderPassword),
                    Timeout = 30000,
                })
                {
                    smtp.Send(message);
                }
            }

            // Display success message and clear input fields
            Label1.Text = "Mail sent successfully.";
            Label1.ForeColor = System.Drawing.Color.Green;
            txtemail.Text = "";
            txtSubject.Text = "";
            txtmessage.Text = "";
        }
        catch (Exception ex)
        {
            // Log the exception (optionally, you can log this to a file/database)
            System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);

            // Display a generic error message
            Label1.Text = "An error occurred while sending the email. Please try again later.";
            Label1.ForeColor = System.Drawing.Color.Red;
        }
    }
}
