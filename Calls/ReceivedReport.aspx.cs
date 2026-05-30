using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization; // Important for parsing custom date formats
using System.Web.UI;

public partial class ReceivedReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Do not call BindGrid() here unless dates are pre-filled
        if (!IsPostBack)
        {
            TextTillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void Btn_GetData(object sender, EventArgs e)
    {
        DateTime startDate, endDate;

        // Parse the custom format dd/MM/yyyy
        if (!DateTime.TryParseExact(TextStartDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate) ||
            !DateTime.TryParseExact(TextTillDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
        {
            // Optionally show error
            Response.Write("<script>alert('Please enter valid dates in DD/MM/YYYY format.');</script>");
            return;
        }

        BindGrid(startDate, endDate);
    }

    private void BindGrid(DateTime startDate, DateTime endDate)
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand("Sp_ReceiveReportByDateRange", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy/dd/MM"));
                cmd.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy/dd/MM"));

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
