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



public partial class Calls_DispatchedMaster : System.Web.UI.Page
{
    SqlConnection con;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable dataTable = new DataTable();
    OperationClass AruOC = new OperationClass();
    string query;
    protected Panel FormPanel;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDispatchGrid();
        }
    }

    private void BindDispatchGrid()
    {
        try
        {
            string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT id, Name FROM tbl_DispatchedMaster WHERE SYS != 1";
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
            Response.Write("Grid Bind Error: " + ex.Message);
        }
    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        //string nameValue = name.Text.Trim();
        //string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        //if (!string.IsNullOrEmpty(nameValue))
        //{
        //    using (SqlConnection conn = new SqlConnection(connStr))
        //    {
        //        SqlCommand cmd;

        //        // Check if we're updating an existing record or inserting a new one
        //        if (!string.IsNullOrEmpty(actid.Value)) // We're updating an existing record
        //        {
        //            int id = Convert.ToInt32(actid.Value);
        //            string updateQuery = "UPDATE tbl_DispatchedMaster SET Name = @Name WHERE Id = @Id";
        //            cmd = new SqlCommand(updateQuery, conn);
        //            cmd.Parameters.AddWithValue("@Name", nameValue);
        //            cmd.Parameters.AddWithValue("@Id", id);
        //        }
        //        else // Inserting a new record
        //        {
        //            string insertQuery = "INSERT INTO tbl_DispatchedMaster (Name) VALUES (@Name)";
        //            cmd = new SqlCommand(insertQuery, conn);
        //            cmd.Parameters.AddWithValue("@Name", nameValue);
        //        }

        //        try
        //        {
        //            conn.Open();
        //            cmd.ExecuteNonQuery();
        //            name.Text = ""; // Clear the TextBox
        //            actid.Value = ""; // Clear the HiddenField
        //            submit.Text = "Submit"; // Reset the button text
        //            Response.Write("<script>alert('Data saved successfully.');</script>");
        //            BindGrid();
        //        }
        //        catch (Exception ex)
        //        {
        //            Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        //        }
        //    }
        //}
    }


    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        ContentPlaceHolder1_GridView2.PageIndex = e.NewPageIndex;
        BindDispatchGrid();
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
        Response.Redirect("../Calls/Dispatchmaster.aspx?id=" + id);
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
   string query = "UPDATE tbl_DispatchedMaster SET SYS = 1 WHERE id='" + e.CommandArgument.ToString() + "'";
   string tss = AruOC.ExecuteScalar4Command(query);
    BindDispatchGrid();
  }
    catch (Exception ex)
   {
         Response.Write("Delete Error: " + ex.Message);
       }
    }










}



