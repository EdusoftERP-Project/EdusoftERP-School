using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

public partial class Tutorials_TutorialsMaster : System.Web.UI.Page
{
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable DTAru = new DataTable();
    DataSet ds = new DataSet();
    OperationClass AruOC = new OperationClass();
    protected void Page_Load(object sender, EventArgs e)
    {       
        if (!this.IsPostBack)
        {
            if (Request.QueryString["tid"] != null)
            {
                int trnid = int.Parse(Request.QueryString["tid"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    LoadData();
                }
            }
        }
    }
    protected string GetEmbedUrl(object url)
    {
        if (url == null || string.IsNullOrEmpty(url.ToString()))
            return "";

        string videoUrl = url.ToString();
        string videoId = videoUrl.Contains("v=") ? videoUrl.Split(new[] { "v=" }, StringSplitOptions.None)[1] : videoUrl;

        // Handle any additional parameters (like "t=" for start time) if necessary
        if (videoId.Contains("&"))
        {
            videoId = videoId.Split('&')[0]; // Get just the video ID
        }

        return "https://www.youtube.com/embed/" + videoId;

    }

    public void LoadData()
    {       
        string[] AruName = {"@ID"};
        object[] AruVal = {actid.Value};
        ds = AruOC.GetDataSet("ERP_EditTutorialGrid", AruName, AruVal);
        if (ds.Tables[0].Rows.Count > 0)
        {
            name.Text = ds.Tables[0].Rows[0]["MAST_NAME"].ToString();           
            txtSubName.Text = ds.Tables[0].Rows[0]["Sub_master"].ToString();           
            txtURL.Text = ds.Tables[0].Rows[0]["url_1"].ToString();           
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(actid.Value))
        {
            Update();
        }
        else
        {
            addnew();
        }


    }

    void Update()
    {

        string embedUrl = ConvertToEmbedUrl(txtURL.Text);
        string[] AruName = { "@Name", "@SubMaster", "@URL", "@ID", "@userid"};
        object[] AruVal = { convertQuotes(name.Text), convertQuotes(txtSubName.Text), embedUrl, actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
        name.Text = AruOC.Arvind_SpReturnValue("ERP_InsertUpdateTutorial", AruName, AruVal);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "Tutorials/TutorialsMasterGrid.aspx';", true);
       
    }

    void addnew()
    {
        try
        {
            string embedUrl = ConvertToEmbedUrl(txtURL.Text);
            string[] AruName = { "@Name", "@SubMaster", "@URL", "@ID", "@userid" };
            object[] AruVal = { convertQuotes(name.Text), convertQuotes(txtSubName.Text), embedUrl, "0", Convert.ToInt32(HttpContext.Current.Session["UserID"]) };




            string Snky = AruOC.Arvind_SpReturnValue("ERP_InsertUpdateTutorial", AruName, AruVal);
            if (Snky != "AlreadyExists")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Master Added successfully'); window.location='" + Request.ApplicationPath + "Tutorials/TutorialsMasterGrid.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "Tutorials/TutorialsMasterGrid.aspx';", true);
            }
        }
        catch(exception e)
        {
            Console.WriteLine(e);
        }
        
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

    static string ConvertToEmbedUrl(string url)
    {
        // Regex to match the YouTube URL and extract the video ID
        var regex = new Regex(@"(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/(?:[^\/\n\s]+\/\S+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/)([^""&?]{11})", RegexOptions.IgnoreCase);
        var match = regex.Match(url);

        if (match.Success)
        {
            string videoId = match.Groups[1].Value;
            return "https://www.youtube.com/embed/" + videoId;
        }

        throw new ArgumentException("Invalid YouTube URL.");
    }

}

