using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReceiveCallReport : System.Web.UI.Page
{
  

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Set current time in HH:mm format
            TextTillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void BindGrid()
    {
        DateTime startDate, endDate;

        if (!DateTime.TryParse(TextStartDate.Text.Trim(), out startDate) ||
            !DateTime.TryParse(TextTillDate.Text.Trim(), out endDate))
        {
            // You could show a message here if needed
            return;
        }

        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            // Change the query to call the stored procedure
            using (SqlCommand cmd = new SqlCommand("GetReceiveCallsByDateRange", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters for the stored procedure
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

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



    protected void Btn_GetData(object sender, EventArgs e)
    {

        BindGrid();
    }
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView1.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        BindGrid();
    }

    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
        GridViewRow row = GridView1.Rows[e.RowIndex];

        string name = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
        string contactNo = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
        string type = ((TextBox)row.Cells[5].Controls[0]).Text.Trim();
        string regarding = ((TextBox)row.Cells[6].Controls[0]).Text.Trim();
        string forWhom = ((TextBox)row.Cells[7].Controls[0]).Text.Trim();

        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "UPDATE ReceiveCalls SET Name = @Name, ContactNo = @ContactNo, Type = @Type, Regarding = @Regarding, ForWhom = @ForWhom WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@ContactNo", contactNo);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@Regarding", regarding);
            cmd.Parameters.AddWithValue("@ForWhom", forWhom);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        GridView1.EditIndex = -1;
        BindGrid();
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "DELETE FROM ReceiveCalls WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        BindGrid();
     
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow &&
            (e.Row.RowState & DataControlRowState.Edit) > 0)
        {
            int colIndex = 2; // ContactNo column index

            TextBox txt = e.Row.Cells[colIndex].Controls[0] as TextBox;

            if (txt != null)
            {
                txt.Attributes.Add("maxlength", "10");
                txt.Attributes.Add("onkeypress", "return isNumberKey(event);");
            }
        }
    }

}
