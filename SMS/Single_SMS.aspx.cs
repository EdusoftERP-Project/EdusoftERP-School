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
using System.Text.RegularExpressions;


public partial class SMS_SMS_EMAIL_Single_SMS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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
            OperationClass operation = new OperationClass();

            //string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            //string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            //string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            string SMSUSER = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

            string username = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSID='IRISNL'"));

            string allcontact = Convert.ToString(HttpContext.Current.Session["phonedata"]);

            string[] allcontacht = allcontact.Split(',');
           // for(int x=0;x)
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = txtmessage.Text.Trim();


            msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = txtContactNo.Text.Trim();

            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");
            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=" + SMSUSER + "&key=ed989ac038XX&mobile=" + msg2 + "&message=" + msg1 + "&senderid=" + username + "&accusage=1");
            //     string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + msg2 + "&message=" + msg1);
            //Response.Redirect(url);

            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, txtContactNo.Text.Trim());
 
            string msg;

            if ((!(string.IsNullOrEmpty(txtContactNo.Text) & string.IsNullOrEmpty(txtmessage.Text))))
            {

                MakeRequest(url, out msg);

                if (msg == "")
                {

                    msg = "Message Send Sucessfully!!";
                }
                Label1.Text = msg;
                // Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "AnotherFunction('" + msg + "');", true);
            }


            //return;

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
