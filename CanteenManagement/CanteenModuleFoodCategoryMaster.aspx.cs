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

public partial class CanteenManagement_CanteenModuleFoodCategoryMaster : System.Web.UI.Page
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
            TextModuleName.Text = "";
            DDLStatus.SelectedValue = "";
            DS();                                    
        }
    }
    void DS()
    {       
        string[] AruName = {};
        object[] AruVal = {};
        DTAru = AruOC.Arvind_Returndt("Arvind_GetCanteenManagementFoodCategoryMasterData", AruName, AruVal);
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
        
        string[] AruName = { "@Name", "@Status", "@ID", "@userid" };
        object[] AruVal = { convertQuotes(TextModuleName.Text), convertQuotes(DDLStatus.Items[DDLStatus.SelectedIndex].Value), Session["ARuID"], Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
        TextModuleName.Text = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateCanteenManagementFoodCategoryMaster", AruName, AruVal);
        if (Convert.ToInt32(Session["ARuID"]) == 0 && TextModuleName.Text != "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenModuleFoodCategoryMaster.aspx';", true);
        }
        else if(TextModuleName.Text== "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenModuleFoodCategoryMaster.aspx';", true);
        }
        else if(TextModuleName.Text != "AlreadyExists" && Convert.ToInt32(Session["ARuID"]) != 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated successfully'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenModuleFoodCategoryMaster.aspx';", true);
        }
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        DS();
    }
    

    protected void updt_Command(object sender, CommandEventArgs e)
    {
        Session["ARuID"] = 0;
        TextModuleName.Text = "";
        DDLStatus.SelectedValue = "";
        int rowIndex = Convert.ToInt32(((sender as ImageButton).NamingContainer as GridViewRow).RowIndex);
        GridViewRow row = GridView2.Rows[rowIndex];
        TextModuleName.Text = (row.FindControl("Label1") as Label).Text;
        DDLStatus.SelectedValue = (row.FindControl("Label2") as Label).Text;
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
        string tss= AruOC.ExecuteScalar4Command("update tblCanteenManagementFoodCategoryMaster set sts=1 where FoodCategory_ID='" + e.CommandArgument.ToString() + "'");      
        DS();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }   
}

