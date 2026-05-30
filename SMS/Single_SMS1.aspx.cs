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
using System.Diagnostics;
using System.Xml;

public partial class SMS_SMS_EMAIL_Single_SMS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Session["phonedata"] != "")
        {
            txtContactNo.Text = Convert.ToString(HttpContext.Current.Session["phonedata"]);
            //HttpContext.Current.Session["phonedata"] = "";
        }

    }






    protected void btnSubmit_Click(object sender, EventArgs e)
    {


        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            string url = string.Format(@"http://mainadmin.dove-sms.com/SMSAPI.jsp?username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno={0}&message={1}", txtContactNo.Text, txtmessage.Text);

            // string url = string.Format(@"http://businesslead.bulksmss.com/api/sendmsg.php?user=" + senderID + "&pass=" + senderPassword + "&sender=Signum&phone={0}&text={1} SMS&priority=ndnd&stype=normal", txtContactNo.Text, txtmessage.Text);
            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            try
            {
                res = req.GetResponse();
                StreamReader reader = new StreamReader(res.GetResponseStream());
                Label1.Text = "Message Send Sucessfully ";
                res.Close();

            }
            catch (Exception eq)
            {
                Label1.Text = "Error While Sending Message " + eq;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
        
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtmessage.Text = "";
        Label1.Text = "";
        //  txtContactNo.Text = "";
    }

    public void MakeRequest(string url, out string msg)
    {
        Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }
}
