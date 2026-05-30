using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TaskManagement_Documenttype : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();
    string query;

    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);

        if (!IsPostBack)
        {
            bindrv();
        }
    }

    private void bindrv()
    {
        try
        {
            string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM tbl_document WHERE SYS != 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ContentPlaceHolder1_GridView2.DataSource = dt;
                ContentPlaceHolder1_GridView2.DataBind();
            }
        }
        catch (Exception ex)
        {
            Response.Write("Error: " + ex.Message);
        }
    }

    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        ContentPlaceHolder1_GridView2.PageIndex = e.NewPageIndex;
        bindrv();
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

    protected void updt_Command(object sender, CommandEventArgs e)
    {
        string[] args = e.CommandArgument.ToString().Split('|');
        string id = args[0];
        string name = args.Length > 1 ? args[1] : "";
        string encodedName = Server.UrlEncode(name);
        Response.Redirect("../TaskManagement/Documentmaster.aspx?id=" + id);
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
        try
        {
            string id = e.CommandArgument.ToString();
            string query = "UPDATE tbl_document SET SYS = 1 WHERE id='" + e.CommandArgument.ToString() + "'";
            string tss = AruOC.ExecuteScalar4Command(query);
            bindrv();
        }
        catch (Exception ex)
        {
            Response.Write("Delete Error: " + ex.Message);
        }
    }
}