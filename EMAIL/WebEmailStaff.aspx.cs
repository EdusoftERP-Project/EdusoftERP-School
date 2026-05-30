using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.IO;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System.Web.Services;
using System.Data;
using System.Threading.Tasks;  // ✅ YE ADD KIYA
using System.Web;

public partial class WebEmailStaff : System.Web.UI.Page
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

        if (!IsPostBack)
        {
            txtFrom.Text = ConfigurationManager.AppSettings["AdminEMail"];
        }
    }

    // ✅ UPDATED: Background email sending
    protected void btnSend_Click(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        lblStatus.CssClass = "msg";

        try
        {
            string fromEmail = txtFrom.Text.Trim();
            string toEmail = txtTo.Text.Trim();
            string ccEmail = txtCc.Text.Trim();
            string bccEmail = txtBcc.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string bodyHtml = Request.Form[txtMessage.UniqueID];

            // Basic email validation
            if (!IsValidEmail(fromEmail) || !IsValidEmailList(toEmail) || !IsValidEmailList(ccEmail) || !IsValidEmailList(bccEmail))
            {
                lblStatus.Text = "Please enter valid email addresses.";
                lblStatus.CssClass = "msg error";
                return;
            }
            // ✅ SAFE LIMIT - Production me ye use karo
            if (bccEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Length > 100)
            {
                lblStatus.Text = "❌ Too many BCC emails! Max 100 allowed.";
                return;
            }

            // ✅ BACKGROUND TASK START (IMMEDIATE RESPONSE)
            Task.Run(() => SendEmailBackground(
                fromEmail, toEmail, ccEmail, bccEmail, subject, bodyHtml
            ));

            // ✅ IMMEDIATE SUCCESS MESSAGE
            lblStatus.Text = "✅ Email sending started in background! You can continue working...";
            lblStatus.CssClass = "msg success";
            ClearFields();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Error starting email process.";
            lblStatus.CssClass = "msg error";
        }
    }

    // ✅ NEW BACKGROUND EMAIL METHOD
    private void SendEmailBackground(string fromEmail, string toEmail, string ccEmail,string bccEmail, string subject, string bodyHtml)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);

            foreach (string addr in toEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                mail.To.Add(addr.Trim());

            foreach (string addr in ccEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                mail.CC.Add(addr.Trim());

            foreach (string addr in bccEmail.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                mail.Bcc.Add(addr.Trim());

            mail.Subject = subject;
            mail.Body = bodyHtml;
            mail.IsBodyHtml = true;

            // Attachment handle (fuAttachment access ke liye workaround)
            if (fuAttachment.HasFile)
            {
                string fileName = Path.GetFileName(fuAttachment.PostedFile.FileName);
                mail.Attachments.Add(new Attachment(fuAttachment.PostedFile.InputStream, fileName));
            }

            string pass = ConfigurationManager.AppSettings["AdminName"];
            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(fromEmail, pass);
                smtp.EnableSsl = true;
                smtp.Send(mail);  // ✅ Simple sync send background me
            }
        }
        catch (Exception ex)
        {
            // Silent fail - production me logging add karo
            System.Diagnostics.Debug.WriteLine("Background email failed: {ex.Message}");
        }
    }

    // ✅ OLD METHOD REMOVED - SendEmailAsync hataya

    [WebMethod]
    public static List<string> GetBccEmailsFromDatabase(string Group)
    {
        // Aapka existing code same
        string condition = "";
        List<string> ccList = new List<string>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(connStr))
        {
            try
            {
                if (Group.ToLower() != "select" && Group != "0" && Group.ToLower() != "yyy")
                {
                    condition = " and Department = '" + Group + "'";
                }

                dt = operation.GetTable4Command(string.Format(@"select ltrim(rtrim(Email)) as BccMail from tbl_hrstaffnew where acadmic_year={0} {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
                foreach (DataRow row in dt.Rows)
                {
                    if (row["BccMail"] != DBNull.Value)
                    {
                        string BccMail = row["BccMail"].ToString();
                        if (!string.IsNullOrEmpty(BccMail))
                            ccList.Add(BccMail);
                    }
                }
            }
            catch (Exception e) { }
        }
        return ccList;
    }

    private void ClearFields()
    {
        txtTo.Text = "";
        txtCc.Text = "";
        txtBcc.Text = "";
        txtSubject.Text = "";
        txtMessage.Text = "";
        // fuAttachment.Dispose(); // Comment kiya - background me issue
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;
            var addr = new System.Net.Mail.MailAddress(email);
            return true;
        }
        catch { return false; }
    }

    private bool IsValidEmailList(string emails)
    {
        if (string.IsNullOrWhiteSpace(emails))
            return true;

        foreach (string email in emails.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!IsValidEmail(email.Trim()))
                return false;
        }
        return true;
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
}
