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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Net.Mail;
using System.Net.Mime;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class Email : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //string from = "suhas@signumitechnology.com";
        string to = txtemail.Text;
        string subj = txtSubject.Text;
        string body = txtmessage.Text;

        string senderID = ConfigurationManager.AppSettings["AdminEMail"].ToString();//"arvindkushwaha506@gmail.com";// use sender’s email id here..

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
           
            //byte[] bytes = memoryStream.ToArray();
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id            

            //message.Attachments.Add(new Attachment(new MemoryStream(bytes), HttpContext.Current.Server.MapPath("~/reportfiles/Superadmin/StaffMakeSalarySlip.pdf")));

            MemoryStream file = new MemoryStream(PDFGenerate(HttpContext.Current.Server.MapPath("~/reportfiles/Superadmin/StaffMakeSalarySlip.pdf"), HttpContext.Current.Server.MapPath("~/Images/Picture3.png")).ToArray());

            file.Seek(0, SeekOrigin.Begin);
            Attachment data = new Attachment(file, "RunTime_Attachment.pdf", "application/pdf");
            ContentDisposition disposition = data.ContentDisposition;
            disposition.CreationDate = System.DateTime.Now;
            disposition.ModificationDate = System.DateTime.Now;
            disposition.DispositionType = DispositionTypeNames.Attachment;
            message.Attachments.Add(data);//Attach the file  



            //Add Image
            message.AlternateViews.Add(GetEmbeddedImage(HttpContext.Current.Server.MapPath("~/Images/Picture3.png")));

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


    }
    private MemoryStream PDFGenerate(string message, string ImagePath)
    {
        MemoryStream output = new MemoryStream();
        Document pdfDoc = new Document(PageSize.A4, 25, 10, 25, 10);
        PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, output);
        pdfDoc.Open();
        Paragraph Text = new Paragraph(message);
        pdfDoc.Add(Text);
        byte[] file;
        file = System.IO.File.ReadAllBytes(ImagePath);
        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(file);
        jpg.ScaleToFit(550F, 200F);
        pdfDoc.Add(jpg);
        pdfWriter.CloseStream = false;
        pdfDoc.Close();
        output.Position = 0;
        return output;
    }
    private AlternateView GetEmbeddedImage(String filePath)
    {
        LinkedResource res = new LinkedResource(filePath);
        res.ContentId = Guid.NewGuid().ToString();
        string htmlBody = @"<img src='cid:" + res.ContentId + @"'/>";
        AlternateView alternateView = AlternateView.CreateAlternateViewFromString(htmlBody, null, MediaTypeNames.Text.Html);
        alternateView.LinkedResources.Add(res);
        return alternateView;
    }
}