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

public partial class AssetsManagement_LocationMasterPage : System.Web.UI.Page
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
            TextLocationName.Text = "";
            DS();                                    
        }
    }
    void DS()
    {
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            AruOC.AcadmicYear();
        string[] AruName = {};
        object[] AruVal = {};
        DTAru = AruOC.Arvind_Returndt("Arvind_GetAssetsManagementLocationMasterData", AruName, AruVal);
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
        object[] AruVal = { convertQuotes(TextLocationName.Text), Session["ARuID"], Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
        TextLocationName.Text = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateAssetsManagementLocationMasterEntry", AruName, AruVal);
        if (Convert.ToInt32(Session["ARuID"]) == 0 && TextLocationName.Text != "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Location Master Added successfully'); window.location='" + Request.ApplicationPath + "AssetsManagement/LocationMasterPage.aspx';", true);
        }
        else if(TextLocationName.Text== "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "AssetsManagement/LocationMasterPage.aspx';", true);
        }
        else if(TextLocationName.Text != "AlreadyExists" && Convert.ToInt32(Session["ARuID"]) != 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated Location Master successfully'); window.location='" + Request.ApplicationPath + "AssetsManagement/LocationMasterPage.aspx';", true);
        }
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        DS();
    }
    

    protected void updt_Command(object sender, CommandEventArgs e)
    {
        Session["ARuID"] = 0;
        TextLocationName.Text = "";
        int rowIndex = Convert.ToInt32(((sender as ImageButton).NamingContainer as GridViewRow).RowIndex);
        GridViewRow row = GridView2.Rows[rowIndex];
        TextLocationName.Text = (row.FindControl("Label1") as Label).Text;                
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
        string tss= AruOC.ExecuteScalar4Command("update tblAssetsManagementLocationMaster set sts=1 where Location_ID='" + e.CommandArgument.ToString() + "'");      
        DS();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }    
}

