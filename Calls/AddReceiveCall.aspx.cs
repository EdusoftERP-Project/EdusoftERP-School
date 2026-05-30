using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddReceiveCall : System.Web.UI.Page
{
   

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Set current time in HH:mm format
            TxtTime.Text = DateTime.Now.ToString("HH:mm");
            TxtDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }


    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
       // Read form values
            string name = TxtName.Text.Trim();
            string contactNo = TxtContactNo.Text.Trim();
            string type = DropDownType.SelectedItem.Text;
            string regarding = TxtRegarding.Text.Trim();
            string forWhom = ForWhom.Text.Trim();

            DateTime dateEntered = DateTime.Parse(TxtDate.Text.Trim());
            TimeSpan timeEntered = TimeSpan.Parse(TxtTime.Text.Trim());

            // Get connection string from Web.config
            string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

            // Insert into database
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO ReceiveCalls 
                         (DateEntered, TimeEntered, Name, ContactNo, Type, Regarding, ForWhom)
                         VALUES 
                         (@DateEntered, @TimeEntered, @Name, @ContactNo, @Type, @Regarding, @ForWhom)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DateEntered", dateEntered);
                    cmd.Parameters.AddWithValue("@TimeEntered", timeEntered);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Regarding", regarding);
                    cmd.Parameters.AddWithValue("@ForWhom", forWhom);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }





            //Optional: Clear form or show success message
          //  Response.Write("<script>alert('Data saved successfully.');</script>");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Data Added successfully'); window.location='" + Request.ApplicationPath + "Calls/AddReceiveCall.aspx';", true);


        TxtName.Text = "";
        TxtContactNo.Text = "";
        DropDownType.SelectedIndex = 0; // Reset DropDown to first item
        TxtRegarding.Text = "";
        ForWhom.Text = "";
        TxtDate.Text = ""; // Reset Date field
        TxtTime.Text = ""; // Reset Time field

    }

}
