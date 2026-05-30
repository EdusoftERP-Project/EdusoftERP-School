using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;


public class Notification
{
    public Notification()
    {
       
    }


    public static string SendNotificationdata(string Subject, string description,DataTable dt,string SenderAndModelNotice)
    {
        string result = "1";
        string url = "";
        try
        {
            string msg1 = "Subject : " + Subject + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", "");
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in dt.Rows)
                {
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&{3}&ProjectID=EDUDEM",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1, SenderAndModelNotice);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }
}