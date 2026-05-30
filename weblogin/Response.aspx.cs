using System;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Net.Mail;
using System.Web;
using System.Web.Services;
using System.Data;

public partial class Response : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        OperationClass operation = new OperationClass();

        NameValueCollection nvc = Request.Form;
        byte[] iv = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        int iterations = 65536;
        int keysize = 256;
        // string plaintext = "{\"payInstrument\":{\"headDetails\":{\"version\":\"OTSv1.1\",\"payMode\":\"SL\",\"channel\":\"ECOMM\",\"api\":\"SALE\",\"stage\":1,\"platform\":\"WEB\"},\"merchDetails\":{\"merchId\":8952,\"userId\":\"\",\"password\":\"Test@123\",\"merchTxnId\":\"1234567890\",\"merchType\":\"R\",\"mccCode\":562,\"merchTxnDate\":\"2019-12-24 20:46:00\"},\"payDetails\":{\"prodDetails\":[{\"prodName\": \"NSE\",\"prodAmount\": 10.00}],\"amount\":10.00,\"surchargeAmount\":0.00,\"totalAmount\":10.00,\"custAccNo\":null,\"custAccIfsc\":null,\"clientCode\":\"12345\",\"txnCurrency\":\"INR\",\"remarks\":null,\"signature\":\"7c643bbd9418c23e972f5468377821d9f0486601e1749930816c409fddbc7beb5d2943d832b6382d3d4a8bd7755e914922fb85aa8c234210bf2993566686a46a\"},\"responseUrls\":{\"returnUrl\":\"http://172.21.21.136:9001/payment/ots/v1/merchresp\",\"cancelUrl\":null,\"notificationUrl\":null},\"payModeSpecificData\":{\"subChannel\":[\"BQ\"],\"bankDetails\":null,\"emiDetails\":null,\"multiProdDetails\":null,\"cardDetails\":null},\"extras\":{\"udf1\":null,\"udf2\":null,\"udf3\":null,\"udf4\":null,\"udf5\":null},\"custDetails\":{\"custFirstName\":null,\"custLastName\":null,\"custEmail\":\"test@gm.com\",\"custMobile\":null,\"billingInfo\":null}}} ";
        string hashAlgorithm = "SHA1";
        string encdata = nvc["encdata"];
        string passphrase1 = "D0F3F09B701285F06FEF43BAEF2CC341";
        string salt1 = "D0F3F09B701285F06FEF43BAEF2CC341";
        //string passphrase1 = "75AEF0FA1B94B3C10D4F5B268F757F11";
        //string salt1 = "75AEF0FA1B94B3C10D4F5B268F757F11";
        string Decryptval = decrypt(encdata, passphrase1, salt1, iv, iterations);

        //   Decryptval = "{\"merchDetails\":{\"merchId\":8952,\"merchTxnId\":\"test000123\",\"merchTxnDate\":\"2021-12-03T15:24:35\"},\"payDetails\":{\"atomTxnId\":11000000174314,\"prodDetails\":[{\"prodName\":\"NSE\",\"prodAmount\":100.0}],\"amount\":100.00,\"surchargeAmount\":1.18,\"totalAmount\":101.18,\"custAccNo\":\"213232323\",\"clientCode\":\"1234\",\"txnCurrency\":\"INR\",\"signature\":\"2b12c8bfc0e3a8268eddb6f406bf4187d4d0a0064d0355446986511453922c27e38367a97fff85863d48c147a8218e9e2d5003ab121f6f61ce3914030c60caac\",\"txnInitDate\":\"2021-12-03 15:24:36\",\"txnCompleteDate\":\"2021-12-03 15:24:40\"},\"payModeSpecificData\":{\"subChannel\":[\"NB\"],\"bankDetails\":{\"otsBankId\":2001,\"bankTxnId\":\"qjUiPQ2bMQhjPXmzE1on\",\"otsBankName\":\"Atom Bank\"}},\"extras\":{\"udf1\":\"\",\"udf2\":\"\",\"udf3\":\"\",\"udf4\":\"\",\"udf5\":\"\"},\"custDetails\":{\"custEmail\":\"sagar.gopale@atomtech.in\",\"custMobile\":\"8976286911\",\"billingInfo\":{}},\"responseDetails\":{\"statusCode\":\"OTS0000\",\"message\":\"SUCCESS\",\"description\":\"TRANSACTION IS SUCCESSFUL.\"}}";
        Payresponse.Rootobject root = new Payresponse.Rootobject();
        Payresponse.Parent objectres = new Payresponse.Parent();
        objectres = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Payresponse.Parent>(Decryptval);
        string message = objectres.payInstrument.responseDetails.message;
        string statusCode = objectres.payInstrument.responseDetails.statusCode;
        string bankTxnId = objectres.payInstrument.payModeSpecificData.bankDetails.bankTxnId;
        string atomTxnId = objectres.payInstrument.payDetails.atomTxnId;
        string bankname = objectres.payInstrument.payModeSpecificData.bankDetails.otsBankName;
        string txnCompleteDate = objectres.payInstrument.payDetails.txnCompleteDate;
        string amount = objectres.payInstrument.payDetails.amount;
        string Sendcontactpayreq = objectres.payInstrument.payDetails.custAccNo;
        string merchoid = objectres.payInstrument.merchDetails.merchTxnId;
        string messageDescripton = objectres.payInstrument.responseDetails.description;
        string statuscode = objectres.payInstrument.responseDetails.statusCode;
        //txtatomTxnId.Text = atomTxnId;
        //txtbankTxnId.Text = bankTxnId;
        //txtamount.Text = amount;
        //txtdate.Text = txnCompleteDate;
        //txtstatusCode.Text = statusCode;
        //txtmessage.Text = message;
        if (statusCode == "OTS0000" || statusCode == "OTS0002")//OTS0000 SUCCESS TRANSACTION IS SUCCESSFUL / FORCE SUCCESS *
        {

            operation.ExecuteScalar4Command(string.Format(@"update Arvind_tblPaymentGatewayDetailsForBTS set TransactionID='{0}',ResponseCode='{1}',ResponseMessage='{2}',Status='{3}',
        ConfirmationON='{4}',ConfirmationDate=getdate() where OrderID='{5}'", atomTxnId, statuscode, messageDescripton,
message, txnCompleteDate, merchoid, Sendcontactpayreq));

            operation.ExecuteScalar4Command(string.Format(@"update tbl_RegistrationformBackToSchool set startingamounttransactionid='{0}',Status='{1}',startingamount={3}
        ,PaymentStatus=1 where ContactNo='{2}'", atomTxnId,
message, Sendcontactpayreq, amount));
            DataTable dtextonics = operation.GetTable4Command(string.Format(@"select ID,EmailId,FName from tbl_RegistrationformBackToSchool where  ContactNo='{0}' order by ID desc", Sendcontactpayreq));
            string emailto = Convert.ToString(dtextonics.Rows[0]["EmailId"]);
            string ID = Convert.ToString(dtextonics.Rows[0]["ID"]);
            string FName = Convert.ToString(dtextonics.Rows[0]["FName"]);
            String todaydate = DateTime.Now.ToString("dd/MM/yyyy");
            addTOSession(FName, ID, txnCompleteDate, emailto);

        }

        else
        {
            operation.ExecuteScalar4Command(string.Format(@"update Arvind_tblPaymentGatewayDetailsForBTS set TransactionID='{0}',ResponseCode='{1}',ResponseMessage='{2}',Status='{3}',
        ConfirmationON='{4}',ConfirmationDate=getdate() where OrderID='{5}'", atomTxnId, statuscode, messageDescripton,
message, txnCompleteDate, merchoid, Sendcontactpayreq));

            operation.ExecuteScalar4Command(string.Format(@"update tbl_RegistrationformBackToSchool set startingamounttransactionid='{0}',Status='{1}',startingamount={3} where ContactNo='{2}'", atomTxnId,
message, Sendcontactpayreq, amount));

        }




        Label1.Attributes.CssStyle.Add("font-size", "20px");
    }

    public String Encrypt(String plainText, String passphrase, String salt, Byte[] iv, int iterations)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        string data = ByteArrayToHexString(Encrypt(plainBytes, GetSymmetricAlgorithm(passphrase, salt, iv, iterations))).ToUpper();


        return data;
    }
    public String decrypt(String plainText, String passphrase, String salt, Byte[] iv, int iterations)
    {
        byte[] str = HexStringToByte(plainText);

        string data1 = Encoding.UTF8.GetString(decrypt(str, GetSymmetricAlgorithm(passphrase, salt, iv, iterations)));
        return data1;
    }
    public byte[] Encrypt(byte[] plainBytes, SymmetricAlgorithm sa)
    {
        return sa.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length);

    }
    public byte[] decrypt(byte[] plainBytes, SymmetricAlgorithm sa)
    {
        return sa.CreateDecryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length);
    }
    public SymmetricAlgorithm GetSymmetricAlgorithm(String passphrase, String salt, Byte[] iv, int iterations)
    {
        var saltBytes = new byte[16];
        var ivBytes = new byte[16];
        Rfc2898DeriveBytes rfcdb = new System.Security.Cryptography.Rfc2898DeriveBytes(passphrase, Encoding.UTF8.GetBytes(salt), iterations, HashAlgorithmName.SHA512);
        saltBytes = rfcdb.GetBytes(32);
        var tempBytes = iv;
        Array.Copy(tempBytes, ivBytes, Math.Min(ivBytes.Length, tempBytes.Length));
        var rij = new RijndaelManaged(); //SymmetricAlgorithm.Create();
        rij.Mode = CipherMode.CBC;
        rij.Padding = PaddingMode.PKCS7;
        rij.FeedbackSize = 128;
        rij.KeySize = 128;

        rij.BlockSize = 128;
        rij.Key = saltBytes;
        rij.IV = ivBytes;
        return rij;
    }
    protected static byte[] HexStringToByte(string hexString)
    {
        try
        {
            int bytesCount = (hexString.Length) / 2;
            byte[] bytes = new byte[bytesCount];
            for (int x = 0; x < bytesCount; ++x)
            {
                bytes[x] = Convert.ToByte(hexString.Substring(x * 2, 2), 16);
            }
            return bytes;
        }
        catch
        {
            throw;
        }
    }
    public static string ByteArrayToHexString(byte[] ba)
    {
        StringBuilder hex = new StringBuilder(ba.Length * 2);
        foreach (byte b in ba)
            hex.AppendFormat("{0:x2}", b);
        return hex.ToString();
    }

    [WebMethod]
    public static bool addTOSession(string name, string Id, string date, string emailto)
    {
         
        //    string Name,  ContactNo,  data;
        //    string returnStr = "a";
        bool status = true;
        try
        {
            OperationClass opr = new OperationClass();
            // string moti = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}%0ALC+Sr.No%3A+{3}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", 'Extonians', name,Id, date);
              string moti = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data={0}Name%3A{1}%0AUseride%3A{2}%0ADate%3A+{3}%0ALC&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", "ExTONIANS", name, Id, date);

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
            string To = emailto;
           // string CEmaiID = "dsouzajoanna4@gmail.com";

            var smtpHost = opr.ExecuteScalar4Command(string.Format(@"select smtpHost from tblemailsms"));
            smtpHost = "smtp.gmail.com";
            int smtpPort = 587; //FOR WITHOUT HOSTING
                                //int smtpPort = 25;  //FOR HOSTING

            string body = @"<html>
                              <body>
                                <table width=""100%"">
                                <tr>
                                    <td colspan=2 style=""font-style:arial; color:Black; font-weight:bold"">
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
                                    
 </td></tr><tr>
<td style='width:450px; height:450px;'><img src=cid:myImageID style='height:450px;width:450px;'></td>";
       body += "<td><img style='width:135px; height:128px; margin-top:73px; padding-left:149px;background-ground:grey;' src='" + moti + "'/></td></tr></table></body></html>";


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
            var path = HttpContext.Current.Server.MapPath("~/Images/Extonics.jpeg");
            LinkedResource theEmailImage = new LinkedResource(path);
            theEmailImage.ContentId = "myImageID";
            //LinkedResource qrimage = new LinkedResource(moti);
            //qrimage.ContentId = "Mbarcode";
            //Add the Image to the Alternate view
            htmlView.LinkedResources.Add(theEmailImage);

            //Add view to the Email Message
            mm.AlternateViews.Add(htmlView);
            mm.CC.Add(new MailAddress("dsouzajoanna4@gmail.com"));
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
