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
using System.Diagnostics;
using System.Text.RegularExpressions;


public partial class SMS_Send_by_Group : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (HttpContext.Current.Session["phonedata"] != "")
        {
            txtContactNo.Text = Convert.ToString(HttpContext.Current.Session["phonedata"]);
            HttpContext.Current.Session["phonedata"] = "";
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            string msg1 = txtmessage.Text.Trim();
            //Regex.Replace(msg1,@"\r\n",@"%0A");
            msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            //msg1=msg1.Replace(@"\r\n",@"%0A");
            //msg1 = msg1.Replace(@"\n", @"%0A");
           
            //cOMMENTED nk
            // string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + txtContactNo.Text.Trim() + "&message=" + msg1);

            // string url = string.Format(@"http://businesslead.bulksmss.com/api/sendmsg.php?user=" + senderID + "&pass=" + senderPassword + "&sender=Signum&phone={0}&text={1} SMS&priority=ndnd&stype=normal", txtContactNo.Text, txtmessage.Text);


            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1,txtContactNo.Text.Trim());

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
        //  txtContactNo.Text = "";
    }
}
