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

public partial class PlacementManagement_PlacementModuleForOrganisationMaster : System.Web.UI.Page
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
            Session["ARuID"]=0 ;
            TextOrganisationName.Text = "";
            DS();                                    
        }
    }
    void DS()
    {
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            AruOC.AcadmicYear();
        string[] AruName = {};
        object[] AruVal = {};
        DTAru = AruOC.Arvind_Returndt("Arvind_GetPlacementManagementOrganisationMasterData", AruName, AruVal);
        GridView2.DataSource = DTAru;
        GridView2.DataBind();


    }
    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.DS();
    }    
    protected void submit_Click(object sender, EventArgs e)
    {
        
        string[] AruName = { "@Name", "@ID", "@userid" };
        object[] AruVal = { convertQuotes(TextOrganisationName.Text), Session["ARuID"], Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
        TextOrganisationName.Text = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdatePlacementManagementOrganisationMasterEntry", AruName, AruVal);
        if (Convert.ToInt32(Session["ARuID"]) == 0 && TextOrganisationName.Text != "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "PlacementManagement/PlacementModuleForOrganisationMaster.aspx';", true);
        }
        else if(TextOrganisationName.Text== "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "PlacementManagement/PlacementModuleForOrganisationMaster.aspx';", true);
        }
        else if(TextOrganisationName.Text != "AlreadyExists" && Convert.ToInt32(Session["ARuID"]) != 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated Master successfully'); window.location='" + Request.ApplicationPath + "PlacementManagement/PlacementModuleForOrganisationMaster.aspx';", true);
        }
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        DS();
    }
    

    protected void updt_Command(object sender, CommandEventArgs e)
    {
        Session["ARuID"] = 0;
        TextOrganisationName.Text = "";
        int rowIndex = Convert.ToInt32(((sender as ImageButton).NamingContainer as GridViewRow).RowIndex);
        GridViewRow row = GridView2.Rows[rowIndex];
        TextOrganisationName.Text = (row.FindControl("Label1") as Label).Text;                
        ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModal();", true);
        Session["ARuID"] = e.CommandArgument.ToString();
        SendSessionVariables(Session["ARuID"]);
    }
    private void SendSessionVariables(object p)
    {
        // Your database code here
        Session["ARuID"] = Session["ARuID"];
    }
    protected void lnkdelete_Command1(object sender, CommandEventArgs e)
    {             
        string tss= AruOC.ExecuteScalar4Command("update tblPlacementManagementOrganisationMaster set sts=1 where Organisation_ID='" + e.CommandArgument.ToString() + "'");      
        DS();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }    
}

