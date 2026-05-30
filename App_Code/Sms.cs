using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.IO;
using System.Web.Mail;
using System.Net;
//using System.Net.Mail;
using System.Net.Mime;


/// <summary>
/// Summary description for Sms
/// </summary>
public class Sms
{
    //mCore.SMS objSMS = new mCore.SMS();

    string str;
    Boolean flag = false;
    string username;
    string password, fromcomp;
    HttpWebRequest reqFP = (HttpWebRequest)HttpWebRequest.Create("http://www.google.com");
    //MySqlConnection con;
    public Sms()
    {

        //try
        //{
        //    //objSMS.Port = System.Configuration.ConfigurationSettings.AppSettings.GetValues("SmsPortNo")[0];
        //    //objSMS.BaudRate = mCore.BaudRate.BaudRate_19200;
        //    //objSMS.DataBits = mCore.DataBits.Eight;
        //    //objSMS.Parity = mCore.Parity.None;
        //    //objSMS.StopBits = mCore.StopBits.Two;
        //    //objSMS.FlowControl = mCore.FlowControl.None;
        //    //flag = true;  

        //}
        //catch (mCore.GeneralException)
        //{
        //    errors.Add("Dess");
        //}
    }
    //public String SmsSending(ArrayList list, String Message, String Type)
    //{

    //    String header = null, footer = null, username, password, fromcomp;
    //    try
    //    {
    //        HttpWebResponse rspFP = (HttpWebResponse)reqFP.GetResponse();
    //        if (HttpStatusCode.OK == rspFP.StatusCode)
    //        {
    //            username = System.Configuration.ConfigurationSettings.AppSettings.GetValues("Username")[0];
    //            password = System.Configuration.ConfigurationSettings.AppSettings.GetValues("Password")[0];
    //            fromcomp = System.Configuration.ConfigurationSettings.AppSettings.GetValues("From")[0];

    //            header = "http://api.myvaluefirst.com/psms/servlet/psms.Eservice2?<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?>\r\n<!DOCTYPE MESSAGE SYSTEM \"http://api.myvaluefirst.com/psms/dtd/messagev12.dtd\" >\r\n<MESSAGE VER=\"1.2\">\r\n<USER USERNAME=\"" + username + " \" PASSWORD=\"" + password + "\"/>\r\n";
    //            header = header + "<SMS  UDH=\"0\" CODING=\"1\" TEXT=\"" + Message + " \" PROPERTY=\"0\" ID=\"1\">\r\n";
    //            for (int i = 0; i < list.Count; i++)
    //            {
    //                footer = footer + "<ADDRESS FROM=\"" + fromcomp + "\" TO=\"" + list[i].ToString() + "\" SEQ=\"" + (i + 1) + "\" TAG=\"some clientside random data\" />\r\n";
    //            }
    //            footer = footer + "</SMS>\r\n</MESSAGE>&action=send";
    //            header = header + footer;
    //            string strXML;
    //            string x;
    //            MSXML2.XMLHTTP30Class xxx = new XMLHTTP30Class();
    //            xxx.open("post", header, false, null, null);
    //            xxx.send(header);
    //            strXML = (string)xxx.responseText;
    //            int cheak = strXML.IndexOf("28682");
    //            int user = strXML.IndexOf("52992");
    //            int credit = strXML.IndexOf("57090");
    //            if (cheak != -1)
    //            {
    //                return ("SMS not send to all, please check mobile numbers");
    //            }
    //            else if (user != -1)
    //            {
    //                return ("SMS error username/password incorrect");
    //            }
    //            else if (credit != -1)
    //            {
    //                return ("SMS error User Credit Expired ");
    //            }
    //        }
    //        else
    //        {
    //            return (" Internet connection not available");
    //        }
    //    }
    //    catch (Exception)
    //    {
    //        return ("SMS error Internet connection not available");
    //    }

    //    return ("SMS sent");

    //}


    //public String SmsSending(ArrayList list, String Message, String fromMobile)
    //{
    //    SqlCommand cmd;

    //    String header = null, footer = null;
    //    con = new SqlConnection(Database.ConnectionString);
    //    con.Open();
    //    try
    //    {

    //        HttpWebResponse rspFP = (HttpWebResponse)reqFP.GetResponse();
    //        if (HttpStatusCode.OK == rspFP.StatusCode)
    //        {
    //            cmd = new MySqlCommand("select sms_username,sms_password,fromcomp from sms_config", con);

    //            MySqlDataReader datareder = cmd.ExecuteReader();
    //            if (datareder.Read())
    //            {
    //                username = datareder.GetString(0);
    //                password = datareder.GetString(1);

    //            }

    //            if (fromMobile == "")

    //                fromMobile = "919999999999";

    //            else
    //                fromMobile = "91" + fromMobile;
    //            string SMSData = "<?xml version=\"1.0\" encoding=\"iso-8859-1\"?>";
    //            SMSData += "<!DOCTYPE MESSAGE SYSTEM \"http://api.myvaluefirst.com/psms/dtd/messagev12.dtd\" >";
    //            SMSData += "<MESSAGE VER=\"1.2\">";
    //            SMSData += "<USER USERNAME=\"" + username + "\" PASSWORD=\"" + password + "\"/>";
    //            SMSData += "<SMS UDH=\"0\" CODING=\"1\" TEXT=\"" + Message + "\" PROPERTY=\"0\" ID=\"1\">";
    //            for (int i = 0; i < list.Count; i++)
    //            {
    //                SMSData += "<ADDRESS FROM=\"" + fromMobile + "\" TO=\"" + list[i].ToString() + "\" SEQ=\"" + (i + 1) + "\" TAG=\"\" /> ";
    //            }
    //            SMSData += "</SMS>"; SMSData += "</MESSAGE>";
    //            string str_url = HttpUtility.UrlEncode(SMSData, System.Text.Encoding.UTF8);
    //            string url = "http://api.myvaluefirst.com/psms/servlet/psms.Eservice2?data=" + str_url.Trim() + "&action=send";
    //            WebRequest request = WebRequest.Create(url);
    //            NetworkCredential objnetworkcred = new NetworkCredential(username, password, fromcomp);
    //            request.Credentials = objnetworkcred;
    //            HttpWebResponse response1 = (HttpWebResponse)request.GetResponse();
    //            Stream dataStream = response1.GetResponseStream();
    //            StreamReader reader = new StreamReader(dataStream);
    //            string responseFromServer = reader.ReadToEnd();
    //            reader.Close();
    //            dataStream.Close();
    //            response1.Close();
    //            int cheak = responseFromServer.IndexOf("28682");
    //            int user = responseFromServer.IndexOf("52992");
    //            int credit = responseFromServer.IndexOf("57090");
    //            if (cheak != -1)
    //            {
    //                return ("SMS not send to all, please check mobile numbers");
    //            }
    //            else if (user != -1)
    //            {
    //                return ("SMS error username/password incorrect");
    //            }
    //            else if (credit != -1)
    //            {
    //                return ("SMS error User Credit Expired ");
    //            }
    //        }
    //        else
    //        {
    //            return (" Internet connection not available");
    //        }
    //    }
    //    catch (Exception)
    //    {
    //        return ("SMS error Internet connection not available");
    //    }
    //    return "SMS Sent";
    //}
    //public ArrayList  SmsSending(ArrayList list, String Message, String Type)
    //{
    //    int i;
    //    string strSendResult;
    //    if (flag)
    //    {
    //        for (i = 0; i < list.Count; i++)
    //        {
    //            try
    //            {
    //                if (list[i].ToString().Length == 10)
    //                {
    //                    strSendResult = objSMS.SendSMS("0" + list[i].ToString(), Message);
    //                }
    //                else
    //                {
    //                    strSendResult = objSMS.SendSMS(list[i].ToString(), Message);
    //                }
    //                if (objSMS.IsConnected)
    //                {
    //                    objSMS.Disconnect();
    //                }                    
    //            }
    //            catch (mCore.SMSSendException)
    //            {
    //                str = list[i].ToString();
    //                errors.Add("Message not sent to  " + str + "  because of wrong number or Insufficient Balance");
    //            }

    //            catch (mCore.GeneralException)
    //            {
    //                errors.Add("Dess");
    //                return errors;
    //            }
    //        }
    //    }
    //    else
    //    {
    //        errors.Add("Dess");  
    //    }
    //    return errors;
    //}
    public String sendMail(ArrayList mailid, string mailmessage, string subject)
    {

        string maailid = "";

        try
        {
            if (Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLogEmail"]))
            {
                HttpWebResponse rspFP = (HttpWebResponse)reqFP.GetResponse();
                if (HttpStatusCode.OK == rspFP.StatusCode)
                {
                    System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                    //          MailMessage mail = new MailMessage();
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserver",                   "202.54.119.144");
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserverport",                   "465");
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusing",                  "2");
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1");
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusername",    "naveen@dess.net");
                    //          mail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendpassword",     "chinna");
                    //          mail.Fields.Add
                    //("http://schemas.microsoft.com/cdo/configuration/smtpusessl","true");
                    //mail.From = new System.Net.Mail.MailAddress("dessmeetings@gmail.com");
                    mail.From = new System.Net.Mail.MailAddress("dmsmail1234@gmail.com");
                    for (int i = 0; i < mailid.Count; i++)
                    {
                        maailid += mailid[i].ToString() + ",";
                    }
                    //mail.To.Add(maailid.Substring(0,maailid.Length-2));
                    mail.To.Add(maailid);
                    mail.Subject = subject;
                    mail.Body = mailmessage;
                    mail.IsBodyHtml = true;
                    //SmtpMail.SmtpServer = "smtp.gmail.com:465";
                    //SmtpMail.Send(mail);
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.EnableSsl = true;
                    client.Send(mail);
                }
                else
                {
                    return ("Internet connection not available");
                }
            }
        }
        catch (HttpException ex)
        {
            int x;
            x = ex.GetHttpCode();
            int size = ex.Message.Length;
            if (size > 130 || size == 48)
            {
                return ("Mail error " + ex.Message);
            }
        }
        catch (Exception ex)
        {
            int x = ex.ToString().IndexOf("www.google.com");
            if (x != -1)
            {
                return ("Mail error Internet connection not available");
            }
            else
            {
                return ("Mail error " + ex.Message);
            }
        }
        return ("Mail sent");

    }
}












