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

public partial class PlacementManagement_PlacementScheduleMasterEntry : System.Web.UI.Page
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
            Orgndt();            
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
    void Orgndt()
    {      
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetOrganisationMasterData", AruName, AruVal);
        ddlOrganisationName.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlOrganisationName.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlOrganisationName.DataSource = ds.Tables[0];
        ddlOrganisationName.DataBind();
        ddlOrganisationName.Items.Insert(0, (new ListItem("--Select Organisation Name--", "0")));

    }

    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditPlacementScheduledateMasterEntryData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                ddlOrganisationName.SelectedValue = DTAru.Rows[0]["Organisation_ID"].ToString();
                if (ddlOrganisationName.SelectedValue == "0")
                {
                    ddlOrganisationName.Items.Insert(0, (new ListItem("--Select Organisation Name--", "0")));
                }               
                TextStartTime.Text = DTAru.Rows[0]["Start_Time"].ToString();                
                TextDepartmentName.Text = DTAru.Rows[0]["Department_Name"].ToString();                              
                TextDate.Text = DTAru.Rows[0]["Date"].ToString();
                TextEndTime.Text = DTAru.Rows[0]["End_Time"].ToString();                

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
            string[] AruName = { "@Ogan_ID", "@Ogan_Name", "@Dept_Name", "@Date", "@Start_Time", "@End_Time", "@ID", "@userid" };
            object[] AruVal = {  ddlOrganisationName.Items[ddlOrganisationName.SelectedIndex].Value, ddlOrganisationName.Items[ddlOrganisationName.SelectedIndex].Text, TextDepartmentName.Text, TextDate.Text, TextStartTime.Text,
            TextEndTime.Text,actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateScheduledateMasterEntry", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "PlacementManagement/PlacementScheduleMasterGrid.aspx';", true);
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
            string[] AruName = { "@Ogan_ID", "@Ogan_Name", "@Dept_Name", "@Date", "@Start_Time", "@End_Time", "@ID", "@userid" };
            object[] AruVal = {  ddlOrganisationName.Items[ddlOrganisationName.SelectedIndex].Value, ddlOrganisationName.Items[ddlOrganisationName.SelectedIndex].Text, TextDepartmentName.Text,TextDate.Text, TextStartTime.Text,
              TextEndTime.Text,"0", Convert.ToInt32(HttpContext.Current.Session["UserID"]) };            
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateScheduledateMasterEntry", AruName, AruVal);
            if (Snky != "-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "PlacementManagement/PlacementScheduleMasterGrid.aspx';", true);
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
      
}
