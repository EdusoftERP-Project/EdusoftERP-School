using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;



public partial class TaskManagement_DispatchedMaster : System.Web.UI.Page
{

    protected Panel FormPanel;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
           // FormPanel.Visible = true;
        }
    }

    private void BindGrid()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
        
            string query = "SELECT * FROM tbl_DispatchedMaster WHERE SYS = 0";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        string nameValue = name.Text.Trim();
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        if (!string.IsNullOrEmpty(nameValue))
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd;

                // Check if we're updating an existing record or inserting a new one
                if (!string.IsNullOrEmpty(actid.Value)) // We're updating an existing record
                {
                    int id = Convert.ToInt32(actid.Value);
                    string updateQuery = "UPDATE tbl_DispatchedMaster SET Name = @Name WHERE Id = @Id";
                    cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@Name", nameValue);
                    cmd.Parameters.AddWithValue("@Id", id);
                }
                else // Inserting a new record
                {
                    string insertQuery = "INSERT INTO tbl_DispatchedMaster (Name) VALUES (@Name)";
                    cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@Name", nameValue);
                }

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    name.Text = ""; // Clear the TextBox
                    actid.Value = ""; // Clear the HiddenField
                    submit.Text = "Submit"; // Reset the button text
                    Response.Write("<script>alert('Data saved successfully.');</script>");
                    BindGrid();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }
    }

    

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        if (e.CommandName == "EditRow")
        {
            int id = Convert.ToInt32(e.CommandArgument);
            actid.Value = id.ToString(); // Store ID in HiddenField

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Name FROM tbl_DispatchedMaster WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    name.Text = reader["Name"].ToString();
                    submit.Text = "Update"; // Change button text to 'Update'
                }
            }

            // ✅ Show the form panel when editing
           //FormPanel.Visible = true;
        }

        else if (e.CommandName == "DeleteRow")
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE tbl_DispatchedMaster SET SYS = 1 WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            BindGrid();
        }
    }








}



