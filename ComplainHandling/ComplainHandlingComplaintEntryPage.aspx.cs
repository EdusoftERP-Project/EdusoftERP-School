using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ComplainHandling_ComplainHandlingComplaintEntryPage : System.Web.UI.Page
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
            CT();
            ST();
            TextDate.Text = DateTime.Now.ToString("dd/MM/yyyy");            
            
            if (Request.QueryString["AruID"] != null)
            {
                int trnid = int.Parse(Request.QueryString["AruID"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    LoadData();
                }
            }
        }
    }
    void CT()
    {        
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetComplaintTypeData", AruName, AruVal);
        ddlComplaintType.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlComplaintType.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlComplaintType.DataSource = ds.Tables[0];
        ddlComplaintType.DataBind();
        ddlComplaintType.Items.Insert(0, (new ListItem("--Select complaint type--", "0")));

    }
    void ST()
    {    
        string[] AruName = { };
        object[] AruVal = {};
        ds = AruOC.GetDataSet("Arvind_GetSourseData", AruName, AruVal);
        ddlSource.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlSource.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlSource.DataSource = ds.Tables[0];
        ddlSource.DataBind();
        ddlSource.Items.Insert(0, (new ListItem("--Select Source--", "0")));

    }

    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditComplaintEntryData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                TextDate.Text = DTAru.Rows[0]["Date"].ToString();
                TextTime.Text = DTAru.Rows[0]["Time"].ToString();
                TextComplainerName.Text = DTAru.Rows[0]["ComplainerName"].ToString();
                TextContactNo.Text = DTAru.Rows[0]["ContactNumber"].ToString();
                TextRemarkscomplainer.Text = DTAru.Rows[0]["RAcomplainer"].ToString();
                ddlComplaintType.SelectedValue = DTAru.Rows[0]["ComplaintType_ID"].ToString();
                if (ddlComplaintType.SelectedValue == "0")
                {                    
                    ddlComplaintType.Items.Insert(0, (new ListItem("--Select complaint type--", "0")));
                }
                    
                ddlSource.SelectedValue = DTAru.Rows[0]["Source_ID"].ToString();
                if (ddlSource.SelectedValue == "0")
                {
                    ddlSource.Items.Insert(0, (new ListItem("--Select Source--", "0")));
                }
                TextDescription.Text = DTAru.Rows[0]["Description"].ToString();

            }
        }
    }
    protected void submit_Click(object sender, EventArgs e)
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
        try
        {
            DateTime date = new DateTime();
            if (TextDate.Text != "null" && TextDate.Text != "" && TextDate.Text != "dd/MM/yyyy" && TextDate.Text != null)
            {
                date = DateTime.ParseExact(TextDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextDate.Text = null;
            }                     
            string[] AruName = { "@Source_ID", "@ComplaintType_ID", "@Date", "@Time", "@ComplainerName", "@ContactNumber", "@RAcomplainer", "@Description", "@ID", "@userid" };
            object[] AruVal = {  ddlSource.Items[ddlSource.SelectedIndex].Value,ddlComplaintType.Items[ddlComplaintType.SelectedIndex].Value,TextDate.Text, TextTime.Text,
           convertQuotes(TextComplainerName.Text),TextContactNo.Text,convertQuotes(TextRemarkscomplainer.Text),convertQuotes(TextDescription.Text),actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateComplaintEntry", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "ComplainHandling/ComplainHandlingComplaintEntryPageGrid.aspx';", true);
        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
        }
    }

    void addnew()
    {
        try
        {
            DateTime date = new DateTime();
            if (TextDate.Text != "null" && TextDate.Text != "" && TextDate.Text != "dd/MM/yyyy" && TextDate.Text != null)
            {
                date = DateTime.ParseExact(TextDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextDate.Text = date.ToString("MM/dd/yyyy");                
            }
            else
            {
                TextDate.Text = null;
            }                    
            string[] AruName = { "@Source_ID", "@ComplaintType_ID", "@Date", "@Time", "@ComplainerName", "@ContactNumber", "@RAcomplainer", "@Description", "@ID", "@userid" };
            object[] AruVal = {  ddlSource.Items[ddlSource.SelectedIndex].Value,ddlComplaintType.Items[ddlComplaintType.SelectedIndex].Value,TextDate.Text, TextTime.Text,
           convertQuotes(TextComplainerName.Text),TextContactNo.Text,convertQuotes(TextRemarkscomplainer.Text),convertQuotes(TextDescription.Text),"0", Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateComplaintEntry", AruName, AruVal);
            if(Snky !="-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "ComplainHandling/ComplainHandlingComplaintEntryPageGrid.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('something went wrong please try again');", false);
            }
            
        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
        }
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }
    private Boolean IsNull(string value, string Field)
    {
        if (!string.IsNullOrEmpty(value))
        {
            return false;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Enter " + Field + "')", true);
            return true;
        }
    }

    private Boolean IsDdlNull(string value, string Field)
    {
        if (value != "0")
        {
            return false;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Select " + Field + "')", true);
            return true;
        }
    }
}

