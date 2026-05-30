using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OAPNotices : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {        
    }

    [WebMethod]
    public static bool addTOSession()
    {
    //    string Name,  ContactNo,  data;
    //    string returnStr = "a";
      bool status = true;
        try
        {
                  OperationClass opr = new OperationClass();
            string moti = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}%0ALC+Sr.No%3A+{3}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", "1", "reriieur", "1343", "13423");
            
            //        DataTable dt = new DataTable();
            //        DataTable dt1 = new DataTable();
            //        DataTable dt2 = new DataTable();


            //        dt = opr.GetTable4Command(string.Format(@"select distinct UserId,stud_Surname 'Surname',stud_Firstname 'name',stud_Fathername 'FatherName',stud_Mothername 'MotherName',
            //stud_Email 'EmailId' ,Mobile 'Mobail',ProfileStatus 'ProfileStatus' ,CounselorProfileStatus 'CounselorProfileStatus' from tblstudentuser where mobile={0} and stud_Firstname='{1}' and stud_Email='{2}'", ContactNo, Name, data));
            //        string Surname = Convert.ToString(dt.Rows[0]["Surname"]);
            //        string NAme = Convert.ToString(dt.Rows[0]["name"]);
            //        string FatherName = Convert.ToString(dt.Rows[0]["FatherName"]);
            //        string MotherName = Convert.ToString(dt.Rows[0]["MotherName"]);
            //        string MobailNumber = Convert.ToString(dt.Rows[0]["Mobail"]);
            //        string EmailId = Convert.ToString(dt.Rows[0]["EmailId"]);
            //        string ProfileStatus = Convert.ToString(dt.Rows[0]["ProfileStatus"]);
            //        string UserId = Convert.ToString(dt.Rows[0]["UserId"]);
            //        string ProfileStatus1 = Convert.ToString(dt.Rows[0]["CounselorProfileStatus"]);

            //        dt1 = opr.GetTable4Command(string.Format(@"Select distinct passwordOG 'password' from tblstudentuser  where mobile={0} and stud_Firstname='{1}' and stud_Email='{2}'", ContactNo, Name, data));
            //        string Mobileno = Convert.ToString(dt1.Rows[0]["password"]);

            //        returnStr = "499";

            //        string Body = "";

            //        Body = @"<p style='font-weight: bold;'>Your form is saved successfully.</p>" +
            //        "<p style='font-family: Calibri; font-size: 1.em;'>Please use the PIN :- <u> " + Mobileno + "</u> to reopen your saved form.<br/>" +
            //        "<p style='font-family: Calibri; font-size: 1.em;'>Please do not share it with anybody.<br/></p>";


            //        iTextSharp.text.html.simpleparser.StyleSheet styles = new iTextSharp.text.html.simpleparser.StyleSheet();
            //        //PdfPTable table = new PdfPTable(3);
            //        //table.TotalWidth = 400f;
            //byte[] bytes = memoryStream.ToArray();
            //memoryStream.Close();
            DataTable smsemaildt = opr.GetTable4Command(string.Format(@"select * from tblemailsms"));
            //string SenderID = opr.ExecuteScalar4Command(string.Format(@"select senderID from tblemailsms"));
            //string SenderID = Convert.ToString(smsemaildt.Rows[0]["senderID"]);//string SenderID = "contact.edusofterp@gmail.com";
            string SenderID = "contact.edusofterp@gmail.com";                                                                  // string To = "signumtechnology@gmail.com";
            string To = "contact.edusofterp@gmail.com";
            string CEmaiID = SenderID;

            var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
            smtpHost = "smtp.gmail.com";
            int smtpPort = 587; //FOR WITHOUT HOSTING
                                //int smtpPort = 25;  //FOR HOSTING

            string body = @"<html>
                              <body>
                                <table width=""100%"">
                                <tr>
                                    <td style=""font-style:arial; color:Black; font-weight:bold"">
                                   Dearest Alumni of St. Anthony High School,<br/><br/><br/>
It brings immense joy to reach out and reconnect with our beloved ex-students to form
this alumni community. The objective of this reunion is to reconnect and rebuild lost
connections and rekindle the memories etched in the hearts of all.<br/><br/>
Please find attached the Pass for the reunion. Kindly note NO PASS NO ENTRY! It is
mandatory to display the entry pass to security at the entrance without which there is no
entry. Kindly also carry any photo ID that helps us to verify your details.<br/><br/>
We hope you have a great time meeting your ex teachers and old friends! Help us to
spread a word for the reunion by sending them the registration form sent on our
WhatsApp Community.<br/><br/>
Dress code: Dress modestly in Black and Gold<br>
                                    
                                    </td><td></td></tr><tr>
<td><img src=cid:myImageID style='height:450px;width:450px;'></td><td><img style='width:135px; height:128px; margin-top:73px; padding-left:149px;background-ground:grey;' src='" + moti + "'/></td></tr></table></body></html>"; 
            string body1 = "";
            //body = @"" + sanket + "";
           
            MailMessage mm = new MailMessage(SenderID, To);

            mm.Subject = "Back to School- Reunion Pass";
           

            mm.Body = " " + body + "";
           // mm.Attachments.Add(new Attachment(new MemoryStream(bytes), "ApplicationForm.pdf"));
            mm.IsBodyHtml = true;

            //create Alrternative HTML view
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            //Add Image
            var path = HttpContext.Current.Server.MapPath("~/Images/Backtoschool.jpeg");
            LinkedResource theEmailImage = new LinkedResource(path);
            theEmailImage.ContentId = "myImageID";
            //LinkedResource qrimage = new LinkedResource(moti);
            //qrimage.ContentId = "Mbarcode";
            //Add the Image to the Alternate view
            htmlView.LinkedResources.Add(theEmailImage);

            //Add view to the Email Message
            mm.AlternateViews.Add(htmlView);

            SmtpClient smtp = new SmtpClient();
            //smtp.Host = smtpHost;
            smtp.Host = "smtp.gmail.com";
            smtp.EnableSsl = true;
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            //NetworkCred.UserName = SenderID;
            NetworkCred.UserName = "contact.edusofterp@gmail.com";// NetworkCred.UserName = "contact.edusofterp@gmail.com";//"Sender's mail id"
                                                                  //   NetworkCred.Password = "sit@123456";//"password"
                                                                  // NetworkCred.Password = "sdcuuhomgxbzxbqu"; 
            NetworkCred.Password = "yoqi vemt qsoj uvtz";
            //NetworkCred.Password = Convert.ToString(smsemaildt.Rows[0]["senderPassword"]);
            smtp.UseDefaultCredentials = true;
            smtp.Credentials = NetworkCred;
            smtp.Port = smtpPort;
            smtp.Send(mm);
            status = true;
        
        }
        catch (Exception ex)
        {
            status = false;
        }
return status;

    }

}