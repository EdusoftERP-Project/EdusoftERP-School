using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GoodsManagement_copmuterpartsretraval : System.Web.UI.Page
{
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    DataSet ds = new DataSet();
    OperationClass AruOC = new OperationClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {
            //bindrv();
            //Btn_GetData(sender , e);
        }


    }
    //private void bindrv()
    //{
    //    string[] AruName = { };
    //    object[] AruVal = { };
    //    dataTable = AruOC.Arvind_Returndt("SearchComputerParts", AruName, AruVal);
    //    GridView2.DataSource = dataTable;
    //    GridView2.DataBind();
    //}
    //protected void Btn_GetData (object sender, EventArgs e)
    //{
    //      string[] AruName = { "@sreialnumber"};
    //      object[] AruVal = { Textserial.Text,};
    //      dataTable = AruOC.Arvind_Returndt("SearchComputerParts", AruName, AruVal);
    //      GridView2.DataSource = dataTable;
    //    GridView2.DataBind();
    //    //bindrv();


    //}


    protected void Btn_GetData(object sender, EventArgs e)
    {
        try
        {
            string[] parameterNames = { "@SerialNumber" };
            object[] parameterValues = { Textserial.Text };

            DataTable dataTable = AruOC.Arvind_Returndt("SearchComputerParts", parameterNames, parameterValues);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                GridView2.DataSource = dataTable;
                GridView2.DataBind();
            }
            else
            {
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }


    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.Btn_GetData(sender, e);
        //this.bindrv();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }
    //protected void updt_Command(object sender, CommandEventArgs e)
    //{
    //    string aid = e.CommandArgument.ToString();
    //    Response.Redirect("~/GoodsManagement/goodsmasterentry.aspx?id=" + aid);
    //}

    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Parts_Name"));
            //ImageButton lnkbtnresult = (ImageButton)e.Row.FindControl("lnkdelete");
            //lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" + id + "')");
        }
    }
    
}

