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

public partial class Calls_DispatchReport : System.Web.UI.Page
{           
    DataTable dataTable=new DataTable();
    OperationClass AruOC = new OperationClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["Date"] = DateTime.Now.ToString("dd/MM/yyyy");
        TextTillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        TextStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    }

    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        this.BindGetData();
    }
    void BindGetData()
    {
        if (!string.IsNullOrWhiteSpace(TextStartDate.Text) && !string.IsNullOrWhiteSpace(TextTillDate.Text))
        {
            DateTime StartDate = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime EndDate = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            string[] paramNames = { "@Start_Date", "@Till_Date" };
            object[] paramValues = { StartDate, EndDate };  // Pass as DateTime, not string

            dataTable = AruOC.Arvind_Returndt("sp_GetDispatchByDate", paramNames, paramValues);
            GridView1.DataSource = dataTable;
            GridView1.DataBind();
        }
    }
    protected void Btn_GetData(object sender, EventArgs e)
    {
        try
        {
            // Parse input dates (from dd/MM/yyyy to DateTime)
            DateTime startDate = DateTime.ParseExact(TextStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime endDate = DateTime.ParseExact(TextTillDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetDispatchByDate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();

                        lblMessage.Text = dt.Rows.Count == 0 ? "No records found." : "";
                    }
                }
            }
        }
        catch (FormatException)
        {
            lblMessage.Text = "Please enter valid dates in dd/MM/yyyy format.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Error: " + ex.Message;
        }
    }

    private void BindGrid()
    {
        DateTime StartDate, EndDate;

        if (!DateTime.TryParse(TextStartDate.Text.Trim(), out StartDate) ||
            !DateTime.TryParse(TextTillDate.Text.Trim(), out EndDate))
        {
            // You could show a message here if needed
            return;
        }

        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            // Change the query to call the stored procedure
            using (SqlCommand cmd = new SqlCommand("sp_GetDispatchByDate", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters for the stored procedure
                cmd.Parameters.AddWithValue("@Start_Date", StartDate);
                cmd.Parameters.AddWithValue("@End_Date", EndDate);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }
    }
}