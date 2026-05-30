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
//using System.uri;
using System.IO;
using System.Text;
public partial class SMS_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        onload();

    }


    void onload()
    {
        string url = "http://mainadmin.dove-sms.com/balance.jsp?username=strocks&password=strocks123";
        WebRequest req = null;
        WebResponse res = null;
        req = WebRequest.Create(url);
        try
        {
            res = req.GetResponse();
            StreamReader reader = new StreamReader(res.GetResponseStream());
           Label1.Text = reader.ReadToEnd().Trim();
            res.Close();

        }
        catch (Exception eq)
        {

        }
    }
    ////protected void Button1_Click(object sender, EventArgs e)
    //{
    //    string url = "http://businesslead.bulksmss.com/api/checkbalance.php?user=sit&pass=sit123";
    //    WebRequest  req = null;
    //    WebResponse res = null;
    //    req = WebRequest.Create(url);
    //    try 
    //    {
    //        res = req.GetResponse();
    //        StreamReader reader = new StreamReader(res.GetResponseStream());
    //        Button1.Text = reader.ReadToEnd().Trim();
    //        res.Close();
        
    //    }
    //     catch(Exception eq)
    //    {
        
    //    }
    //}
}
