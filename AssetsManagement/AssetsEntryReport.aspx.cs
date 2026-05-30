using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AssetsManagement_AssetsEntryReport : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();
    DataSet ds = new DataSet();
    string query;
    int lbl1;
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {
            Location();
            Category();
            ddlAssetType.Items.Insert(0, (new ListItem("--ALL--", "0")));
            ddlAssetType.Items.Insert(1, (new ListItem("Purchased", "1")));
            ddlAssetType.Items.Insert(2, (new ListItem("Donated", "2")));
            ddlAssetType.Items.Insert(3, (new ListItem("Acquired", "3")));           
        }   
    }

    void Location()
    {
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetAssetsLocationMasterData", AruName, AruVal);
        ddlLocation.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlLocation.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlLocation.DataSource = ds.Tables[0];
        ddlLocation.DataBind();
        ddlLocation.Items.Insert(0, (new ListItem("--ALL--", "0")));

    }
    void Category()
    {
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetAssetsCategoryMasterData", AruName, AruVal);
        ddlCategory.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlCategory.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlCategory.DataSource = ds.Tables[0];
        ddlCategory.DataBind();
        ddlCategory.Items.Insert(0, (new ListItem("--ALL--", "0")));

    }
    private void bindrv()
    {        
        string[] AruName = {};
        object[] AruVal = {};
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAssetsManagementEntrysData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();
    }

   
    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.bindrv();
    } 
    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Asset_Name"));          
        }
    }

    protected void Btn_GetData(object sender, EventArgs e)
    {        
        string[] AruName = { "@Location_ID" , "@Category_ID", "@Asset_TypeID" };
        object[] AruVal = { ddlLocation.Items[ddlLocation.SelectedIndex].Value, ddlCategory.Items[ddlCategory.SelectedIndex].Value, ddlAssetType.Items[ddlAssetType.SelectedIndex].Value };
        dataTable = AruOC.Arvind_Returndt("Arvind_GetAssetsManagementEntryReportData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();      
    }
}