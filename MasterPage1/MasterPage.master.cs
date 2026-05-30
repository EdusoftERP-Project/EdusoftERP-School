using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Routing;

public partial class MasterPage : System.Web.UI.MasterPage
{
   #region old

//    protected void Page_Load(object sender, EventArgs e)
//    {
//        HttpContext.Current.Session.Timeout = 60;

//        OperationClass opration = new OperationClass();

//        DataTable dt = opration.GetTable4Command(string.Format(@"select acadmicyear,companycode,(select distinct trust from  tblorgmaster) trust,
//(select distinct orgname from  tblorgmaster) Sname from tblusermaster  where  userid={0}", Convert.ToInt32(HttpContext.Current.Session["UserID"])));


//        HttpContext.Current.Session["acadmicyear"] = null;
//        HttpContext.Current.Session["Year"] = null;
//        if (dt.Rows.Count > 0)
//        {
//            HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]);
//            HttpContext.Current.Session["Year"] = Convert.ToString(dt.Rows[0]["companycode"]);
//            HttpContext.Current.Session["Sname"] = Convert.ToString(dt.Rows[0]["Sname"]);
//            HttpContext.Current.Session["trust"] = Convert.ToString(dt.Rows[0]["trust"]);


//            //create a cookie
//            HttpCookie myCookie = new HttpCookie("myCookie");

//            //Add key-values in the cookie
//            myCookie.Values.Add("UName", HttpContext.Current.Session["UserName"].ToString());
//            myCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());

//            myCookie.Values.Add("UI", HttpContext.Current.Session["UserID"].ToString());
//            myCookie.Values.Add("Name", HttpContext.Current.Session["Name"].ToString());
//            myCookie.Values.Add("GroupID", HttpContext.Current.Session["GroupID"].ToString());
//            myCookie.Values.Add("GroupName", HttpContext.Current.Session["GroupName"].ToString());

//            myCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
//            myCookie.Values.Add("Sname", HttpContext.Current.Session["Sname"].ToString());
//            myCookie.Values.Add("trust", HttpContext.Current.Session["trust"].ToString());



//            //set cookie expiry date-time. Made it to last for next 12 hours.
//            myCookie.Expires = DateTime.MaxValue;

//            //Most important, write the cookie to client.
//            HttpContext.Current.Response.Cookies.Add(myCookie);



//        }

//    }
#endregion
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);
        //HttpContext.Current.Session.Timeout = 30;
        //HttpCookie myCookie = Request.Cookies["myCookie"];

        //if (myCookie == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //}
        //else
        //{
        //    string UName = myCookie["UName"].ToString();
        //    string AC = myCookie["AC"].ToString();

        //    string UI = myCookie["UI"].ToString();
        //    string Name = myCookie["Name"].ToString();
        //    string GroupID = myCookie["GroupID"].ToString();
        //    string GroupName = myCookie["GroupName"].ToString();
        //    string Year = myCookie["Year"].ToString();
        //    string Sname = myCookie["Sname"].ToString();
        //    string trust = myCookie["trust"].ToString();

        //    string New_UserName_forDisplay = myCookie["New_UserName_forDisplay"].ToString();
        //    string version = myCookie["version"].ToString();

        //    HttpContext.Current.Session["New_UserName_forDisplay"] = New_UserName_forDisplay;

        //    //Yes userId is found. Mission accomplished.
        //    HttpContext.Current.Session["UserName"] = UName;
        //    HttpContext.Current.Session["acadmicyear"] = AC;

        //    HttpContext.Current.Session["UserID"] = UI;
        //    HttpContext.Current.Session["Name"] = Name;
        //    HttpContext.Current.Session["GroupID"] = GroupID;
        //    HttpContext.Current.Session["GroupName"] = GroupName;
        //    HttpContext.Current.Session["Year"] = Year;
        //    HttpContext.Current.Session["Sname"] = Sname;
        //    HttpContext.Current.Session["trust"] = trust;
        //    HttpContext.Current.Session["version"] = version;
        //}
        if (!Page.IsPostBack)
        {            
            MeriJanu();
            GetDetailsData();
            //RegisterRoutes(RouteTable.Routes);
        }
        if (Session["Name"] == null)
        {
            Response.Redirect("~/ERPLogin");            
        }        
    }

    private void RegisterRoutes(RouteCollection routes)
    {
        //throw new NotImplementedException();
    }

    private void GetDetailsData()
    {
        cmd = new SqlCommand("select supportno1,supportno2,supportemailid,accountmgrname,accountmgrmob,accountmgremailid,complaintemailiD,complaintmob,version from tblorgmaster", con);
        sda = new SqlDataAdapter(cmd);
        dt = new DataTable();
        sda.Fill(dt);
        HttpContext.Current.Session["supportno1"] = Convert.ToString(dt.Rows[0]["supportno1"]);
        HttpContext.Current.Session["supportno2"] = Convert.ToString(dt.Rows[0]["supportno2"]);
        HttpContext.Current.Session["supportemailid"] = Convert.ToString(dt.Rows[0]["supportemailid"]);
        HttpContext.Current.Session["accountmgrname"] = Convert.ToString(dt.Rows[0]["accountmgrname"]);
        HttpContext.Current.Session["accountmgrmob"] = Convert.ToString(dt.Rows[0]["accountmgrmob"]);
        HttpContext.Current.Session["accountmgremailid"] = Convert.ToString(dt.Rows[0]["accountmgremailid"]);
        HttpContext.Current.Session["complaintmob"] = Convert.ToString(dt.Rows[0]["complaintmob"]);
        HttpContext.Current.Session["complaintemailiD"] = Convert.ToString(dt.Rows[0]["complaintemailiD"]);
        HttpContext.Current.Session["version"] = Convert.ToString(dt.Rows[0]["version"]);
    }
    public string MeriJanu()
    {

        //bool result = false;
        string result = "0";
        try
        {
            Ping p = new Ping();

            // Create a kaho of 32 bytes of data to be transmitted.
            string kaho = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] chale_kay = Encoding.ASCII.GetBytes(kaho);

            // Wait 10 seconds for a reply.
            int timeout = 10000;

            // Set Hai_chalte for transmission:
            // The data can go through 64 gateways or routers
            // before it is destroyed, and the data packet
            // cannot be fragmented.
            PingOptions Hai_chalte = new PingOptions(64, true);

            // Send the request.
            PingReply motireply = p.Send("www.google.com", timeout, chale_kay, Hai_chalte);

            if (motireply.Status == IPStatus.Success)
            {
                //Console.WriteLine("Address: {0}", motireply.Address.ToString());
                //Console.WriteLine("RoundTrip time: {0}", motireply.RoundtripTime);
                //Console.WriteLine("Time to live: {0}", motireply.Options.Ttl);
                //Console.WriteLine("Don't fragment: {0}", motireply.Options.DontFragment);
                //Console.WriteLine("Buffer size: {0}", motireply.Buffer.Length);
                result = "1";//True condtion
            }
            else
            {
                Console.WriteLine(motireply.Status);
                result = "0";//false               
            }

        }
        catch
        {
            result = "0";
        }
        HttpContext.Current.Session["AA"] = result;
        return result;
    }
}
    
