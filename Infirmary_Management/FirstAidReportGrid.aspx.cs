using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FirstAidReportGrid : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();

    protected void Page_Load(object sender, EventArgs e)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["Sqlcon"].ConnectionString);
        if (!this.IsPostBack)
        {
            bindrv();
        }

        if (!IsPostBack)
    {
        // Set the default date format as needed
        string currentDate = DateTime.Now.ToString("dd/MM/yyyy");

        txtStartDate.Text = currentDate;
        txtEndDate.Text = currentDate;
    }
    }

    private void BindGridView()
    {

    }




    private void bindrv()
    {
        string[] AruName = { "@startdate ", "@enddate" };
        object[] AruVal = { "startdate", "enddate" };
        dataTable = AruOC.Arvind_Returndt("GetInjuryEntrysDataGrid", AruName, AruVal);
        GridView2.DataSource = dataTable;
        GridView2.DataBind();
        
    }



    protected void btnFilter_Click(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(txtStartDate.Text) || string.IsNullOrWhiteSpace(txtEndDate.Text))
        {
            // Show an alert using JavaScript
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please enter both start and end dates.');", true);
            return;
        }

        DateTime startDate;
        DateTime endDate;

        DateTime parsedStartDate;
        bool isStartDateValid = DateTime.TryParse(txtStartDate.Text, out parsedStartDate);
        if (isStartDateValid)
        {
            startDate = parsedStartDate;
        }
        else 
        {
            
            GridView2.EmptyDataText = "No records Found";
            GridView2.DataBind();

            return;
        }

        DateTime parsedEndDate;
        bool isEndDateValid = DateTime.TryParse(txtEndDate.Text, out parsedEndDate);
        if (isEndDateValid)
        {
            endDate = parsedEndDate;
        }
        else
        {
            GridView2.EmptyDataText  = "No records Found";
            GridView2.DataBind();
            return;
        }



        string[] AruName = { "@startdate", "@enddate" };
        object[] AruVal = { startDate, endDate };

        
        DataTable dataTable = AruOC.Arvind_Returndt("GetInjuryEntrysDataGrid", AruName, AruVal);
        if (dataTable == null || dataTable.Rows.Count == 0)
        {
           
            GridView2.EmptyDataText = "No records found";

        
            GridView2.DataSource = null;
            GridView2.DataBind();

            return;
        }

     
        GridView2.DataSource = dataTable;
        GridView2.DataBind();

    }



    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        btnFilter_Click(sender, e);
       // bindrv();
}

public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

    protected void updt_Command(object sender, CommandEventArgs e)
    {
        string aid = e.CommandArgument.ToString();
        Response.Redirect("../Infirmary_Management/FirstAid.aspx?" + aid);
    }

    protected void gvrecords_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "tid"));
          
        }
    }

    protected void lnkdelete_Command1(object sender, CommandEventArgs e)
    {
        string tss = AruOC.ExecuteScalar4Command("update tblStudentInfirmaryEntry set sts=1 where ID='" + e.CommandArgument.ToString() + "'");
        BindGridView();
    }
}
