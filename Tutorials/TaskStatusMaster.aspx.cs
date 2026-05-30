using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TaskManagement_TaskStatusMaster : System.Web.UI.Page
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

        //var ctrlName = Request.Params[Page.postEventSourceID];
        //var args = Request.Params[Page.postEventArgumentID];

        //if (ctrlName == txtSearch.UniqueID && args == "OnKeyPress")
        //{
        //    MyTextBox_OnKeyPress(ctrlName, args);
        //}
        //else
        //{ bindrv();}
    }    
    //private void MyTextBox_OnKeyPress(string ctrlName, string args)
    //{
    //    string[] AruName = { "@TextSearch" };
    //    object[] AruVal = { txtSearch.Text.Trim() };
    //    dataTable = AruOC.Arvind_Returndt("Arvind_GetTaskManagementStatusSearchData", AruName, AruVal);
    //    GridView2.DataSource = dataTable;
    //    GridView2.DataBind();
    //}
    //protected void OnPaging(object sender, GridViewPageEventArgs e)
    //{
    //    GridView2.PageIndex = e.NewPageIndex;
    //    this.MyTextBox_OnKeyPress(txtSearch.UniqueID, "OnKeyPress");
    //}    
    private void bindrv()
    {        
        string[] AruName = {};
        object[] AruVal = {};
        dataTable = AruOC.Arvind_Returndt("Arvind_GetTaskManagementStatusData", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();
    }      
    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.bindrv();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }
    protected void updt_Command(object sender, CommandEventArgs e)
    {
        string aid = e.CommandArgument.ToString();
        Response.Redirect("~/TaskManagement/TaskStatusEntry.aspx?tid=" + aid);
    }

    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "name"));
            ImageButton lnkbtnresult = (ImageButton)e.Row.FindControl("lnkdelete");
            lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" + id + "')");
        }
    }
    protected void lnkdelete_Command1(object sender, CommandEventArgs e)
    {        
        string tss = AruOC.ExecuteScalar4Command("update tblTaskManagementMaster set sts=1 where Status_ID='" + e.CommandArgument.ToString() + "'");
        bindrv();
    }
}