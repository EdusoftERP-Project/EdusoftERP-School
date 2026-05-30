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

public partial class Retrieval_ReceiptViewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
        {
        if (!IsPostBack)
        {
            string fn = Request.QueryString[0];
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Request.Cookies.Clear();
        
            string FileName = Convert.ToString(Session["FileName"]); //Convert.ToString(Request.QueryString["FileName"]);
            if (FileName == "")
                FileName = fn;
            ifrmPrint.Attributes["src"] = "../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName;
        }
    }
}
