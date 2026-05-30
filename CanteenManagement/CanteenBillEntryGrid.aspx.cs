using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CanteenManagement_CanteenBillEntryGrid : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();
    string query;
    int lbl1;
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {           
           bindrv();
        }   
    }


    private void bindrv()
    {        
        string[] AruName = {};
        object[] AruVal = {};
        dataTable = AruOC.Arvind_Returndt("Arvind_GetFoodEntryDetail", AruName, AruVal);
        GridView1.DataSource = dataTable;
        GridView1.DataBind();
    }       
    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        this.bindrv();
    }    
    protected void updt_Command(object sender, CommandEventArgs e)
    {
        string aid = e.CommandArgument.ToString();
        Response.Redirect("CanteenBillEntry.aspx?AruID=" + aid);
    }

    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TID"));
            Label lnkbtnresult = (Label)e.Row.FindControl("Label2");
            lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" + id + "')");
        }
    }    
    protected void lnkdelete_Command1(object sender, CommandEventArgs e)
    {
        string tss = AruOC.ExecuteScalar4Command("update tblCanteenManagementBillEntryPage set sts=1 where ID='" + e.CommandArgument.ToString() + "'");
        string tssx = AruOC.ExecuteScalar4Command("update tblCanteenManagementSubBillEntry set sts=1 where BillEntry_ID='" + e.CommandArgument.ToString() + "'");
        bindrv();
    }
}