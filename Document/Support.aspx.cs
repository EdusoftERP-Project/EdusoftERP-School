using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
//using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
//using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class Document_Support : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
        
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
        if (!this.IsPostBack)
        {
            GetDetailsData();

        }        
    }
    private void GetDetailsData()
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);
        SqlCommand cmd = new SqlCommand("select supportno1,supportno2,supportemailid,accountmgrname,accountmgrmob,accountmgremailid,complaintemailiD,complaintmob from tblorgmaster", con);
        SqlDataAdapter  sda = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        HttpContext.Current.Session["supportno1"] = Convert.ToString(dt.Rows[0]["supportno1"]);
        HttpContext.Current.Session["supportno2"] = Convert.ToString(dt.Rows[0]["supportno2"]);
        HttpContext.Current.Session["supportemailid"] = Convert.ToString(dt.Rows[0]["supportemailid"]);
        HttpContext.Current.Session["accountmgrname"] = Convert.ToString(dt.Rows[0]["accountmgrname"]);
        HttpContext.Current.Session["accountmgrmob"] = Convert.ToString(dt.Rows[0]["accountmgrmob"]);
        HttpContext.Current.Session["accountmgremailid"] = Convert.ToString(dt.Rows[0]["accountmgremailid"]);
        HttpContext.Current.Session["complaintmob"] = Convert.ToString(dt.Rows[0]["complaintmob"]);
        HttpContext.Current.Session["complaintemailiD"] = Convert.ToString(dt.Rows[0]["complaintemailiD"]);        
    }
}
