using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Calls_AddReceive : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            // Set current time in HH:mm format
            TxtTime.Text = DateTime.Now.ToString("HH:mm");
            TxtDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            BindDocumentTypes();
            BindDispatchedBy();
        }
    }
    private void BindDocumentTypes()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("SELECT id,Name FROM tbl_Document where sys!=1", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlDocumentType.DataSource = dr;
            ddlDocumentType.DataTextField = "Name";
            ddlDocumentType.DataValueField = "id";
            ddlDocumentType.DataBind();
        }


        ddlDocumentType.Items.Insert(0, new ListItem("--Select--", "0"));
    }

    private void BindDispatchedBy()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("SELECT id,Name FROM tbl_DispatchedMaster where sys!=1", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlDispatchBy.DataSource = dr;
            ddlDispatchBy.DataTextField = "Name";
            ddlDispatchBy.DataValueField = "id";
            ddlDispatchBy.DataBind();
        }


        ddlDispatchBy.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        string cs = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = "INSERT INTO tbl_ReceiveEntries (ReceiveDate, ReceiveTime, CustomerName, Address, ContactNo, DocumentType, DispatchBy, ConsignmentNo) " +
                           "VALUES (@Date, @Time, @Name, @Address, @Contact, @DocType, @DispatchBy, @ConsignNo)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@Date", TxtDate.Text.Trim());
                cmd.Parameters.AddWithValue("@Time", TxtTime.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", TxtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", TextTaskName.Text.Trim());
                cmd.Parameters.AddWithValue("@Contact", TxtContactNo.Text.Trim());
                cmd.Parameters.AddWithValue("@DocType", ddlDocumentType.SelectedValue);
                cmd.Parameters.AddWithValue("@DispatchBy", ddlDispatchBy.SelectedValue);
                cmd.Parameters.AddWithValue("@ConsignNo", TxtConsignNo.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                TxtDate.Text = "";
                TxtTime.Text = "";
                TxtName.Text = "";
                TextTaskName.Text = "";
                TxtContactNo.Text = "";
                ddlDocumentType.SelectedIndex = 0;
                ddlDispatchBy.SelectedIndex = 0;
                TxtConsignNo.Text = "";



                // Optionally show a success message
                Response.Write("<script>alert('Record inserted successfully');</script>");
            }
        }
    }
}
