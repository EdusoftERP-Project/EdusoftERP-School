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

public partial class TaskManagement_Adddispatch : System.Web.UI.Page
{
    SqlConnection con;
    string query;
    SqlDataAdapter sda = new SqlDataAdapter();
    SqlCommand cmd = new SqlCommand();
    DataTable DTAru = new DataTable();
    DataSet ds = new DataSet();
    OperationClass AruOC = new OperationClass();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        txtDateTime.Text = DateTime.Now.ToString("yyyy-MM-dd"); // for HTML5 date input
        txtTaskTime.Text = DateTime.Now.ToString("hh:mm ");  // 12 -hour format
        if (!this.IsPostBack)
        {
            DS();
            Urgencydt();
            BindDocumentTypes();
            BindDispatchedBy();
            txtDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy");
            //TextTaskDue.Text = DateTime.Now.ToString("dd/MM/yyyy");
            

                if (Request.QueryString["AruID"] != null)
            {
                int trnid = int.Parse(Request.QueryString["AruID"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    LoadData();
                }
            }
        }
    }
    void DS()
    {
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            AruOC.AcadmicYear();
        string[] AruName = { "@Year" };
        object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["Year"])};
        ds = AruOC.GetDataSet("Arvind_GetStaffNameData", AruName, AruVal);
        //ddlStaffName.DataTextField = ds.Tables[0].Columns["name"].ToString();
        //ddlStaffName.DataValueField = ds.Tables[0].Columns["id"].ToString();
        //ddlStaffName.DataSource = ds.Tables[0];
        //ddlStaffName.DataBind();
        //ddlStaffName.Items.Insert(0, (new ListItem("--Select Staff--", "0")));

    }
    void Urgencydt()
    {    
        string[] AruName = { };
        object[] AruVal = {};
        ds = AruOC.GetDataSet("Arvind_GetTaskManagementUrgencyMasterData", AruName, AruVal);
        //TextUrgency.DataTextField = ds.Tables[0].Columns["name"].ToString();
        //TextUrgency.DataValueField = ds.Tables[0].Columns["id"].ToString();
        //TextUrgency.DataSource = ds.Tables[0];
        //TextUrgency.DataBind();
        //TextUrgency.Items.Insert(0, (new ListItem("--Select Type--", "0")));

    }

    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("usp_InsertOrUpdate_Dispatch", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                //ddlStaffName.SelectedValue = DTAru.Rows[0]["Staff_ID"].ToString();
                //if (ddlStaffName.SelectedValue == "0")
                //{                    
                //    ddlStaffName.Items.Insert(0, (new ListItem("--Select Staff--", "0")));
                //}
                txtDateTime.Text = DTAru.Rows[0]["Date"].ToString();
                txtTaskTime.Text = DTAru.Rows[0]["Time"].ToString();
                txtCustomerName.Text = DTAru.Rows[0]["Customer_Name"].ToString();
                Textaddress.Text = DTAru.Rows[0]["Customer_Name"].ToString();
                txtContactNo.Text = DTAru.Rows[0]["ContactNo"].ToString();
                ddlDocumentType.SelectedValue= DTAru.Rows[0]["Document Type"].ToString();
               if (ddlDocumentType.SelectedValue == "0")
               {
                    ddlDocumentType.Items.Insert(0, (new ListItem("--Select Type--", "0")));
               }
                ddlDispatchedBy.SelectedValue = DTAru.Rows[0]["ddlDispatchedBy"].ToString();
                if (ddlDispatchedBy.SelectedValue == "0")
                {
                    ddlDispatchedBy.Items.Insert(0, (new ListItem("--Select Type--", "0")));
                }
                //TextUrgency.SelectedValue = DTAru.Rows[0]["Urgency_ID"].ToString();
                //if (TextUrgency.SelectedValue == "0")
                //{
                //    TextUrgency.Items.Insert(0, (new ListItem("--Select Type--", "0")));
                //}
                //TextUrgency.SelectedValue = DTAru.Rows[0]["Urgency_ID"].ToString();
                //TextTaskDue.Text = DTAru.Rows[0]["Task_Due_Date"].ToString();
                //TextEndTime.Text = DTAru.Rows[0]["End_Time"].ToString();
                //TextTaskDetails.Text = DTAru.Rows[0]["Task_Details"].ToString();
                Textconsignment.Text= DTAru.Rows[0]["Consignment No"].ToString();

            }
        }
    }
    protected void submit_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(actid.Value))
        {
            Update();
        }
        else
        {
            addnew();
        }


    }

    void Update()
    {
        try
        {
            DateTime date;
            if (!string.IsNullOrWhiteSpace(txtDateTime.Text) && txtDateTime.Text != "dd/MM/yyyy")
            {
                date = DateTime.ParseExact(txtDateTime.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo);
                txtDateTime.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                txtDateTime.Text = null;
            }

            string[] AruName = {
            "@ID", "@Date", "@Time", "@Customer Name", "@Address",
            "@ContactNo", "@DocumentType", "@DispatchedBy", "@ConsignmentNo"
        };

            object[] AruVal = {
            Convert.ToInt32(actid.Value),
            txtDateTime.Text,
            txtTaskTime.Text,
            txtCustomerName.Text,
            Textaddress.Text,
            txtContactNo.Text,
            ddlDocumentType.SelectedValue,
            ddlDispatchedBy.SelectedValue,
            Textconsignment.Text
        };

            string Snky = AruOC.Arvind_SpReturnValue("usp_InsertOrUpdate_Dispatch", AruName, AruVal);

            if (Snky != "-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "TaskManagement/DispatchReport.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update failed. Please try again.');", true);
            }
        }
        catch (Exception Aru)
        {
            Console.WriteLine("Error: " + Aru.Message);
        }
    }
    void addnew()
    {
        try
        {
            DateTime date;
            if (!string.IsNullOrWhiteSpace(txtDateTime.Text) && txtDateTime.Text != "dd/MM/yyyy")
            {
                date = DateTime.ParseExact(txtDateTime.Text, "yyyy-MM-dd", DateTimeFormatInfo.InvariantInfo);
                txtDateTime.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                txtDateTime.Text = null;
            }

            string[] AruName = {
            "@ID", "@Date", "@Time", "@CustomerName", "@Address", "@ContactNo",
            "@DocumentType", "@DispatchedBy", "@ConsignmentNo"
        };

            object[] AruVal = {
            0, // New insert
            txtDateTime.Text,
            txtTaskTime.Text,
            txtCustomerName.Text,
            Textaddress.Text,
            txtContactNo.Text,
            ddlDocumentType.SelectedValue,  
            ddlDispatchedBy.SelectedValue,
            Textconsignment.Text
        };

            string Snky = AruOC.Arvind_SpReturnValue("usp_InsertOrUpdate_Dispatch", AruName, AruVal);

            if (!string.IsNullOrWhiteSpace(Snky) && Snky.Contains("DATA INSERTED"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Added successfully'); window.location='" + Request.ApplicationPath + "TaskManagement/DispatchReport.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Something went wrong. Please try again.');", true);
            }
        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
        }
    }


    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }
    private Boolean IsNull(string value, string Field)
    {
        if (!string.IsNullOrEmpty(value))
        {
            return false;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Enter " + Field + "')", true);
            return true;
        }
    }

    private Boolean IsDdlNull(string value, string Field)
    {
        if (value != "0")
        {
            return false;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Select " + Field + "')", true);
            return true;
        }
    }

    private void BindDocumentTypes()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("SELECT Name FROM tbl_Document", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlDocumentType.DataSource = dr;
            ddlDocumentType.DataTextField = "Name";
            ddlDocumentType.DataValueField = "Name"; 
            ddlDocumentType.DataBind();
        }

       
        ddlDocumentType.Items.Insert(0, new ListItem("--Select--", "0"));
    }

    private void BindDispatchedBy()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("SELECT Name FROM tbl_DispatchedMaster", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlDispatchedBy.DataSource = dr;
            ddlDispatchedBy.DataTextField = "Name";
            ddlDispatchedBy.DataValueField = "Name";
            ddlDispatchedBy.DataBind();
        }


        ddlDispatchedBy.Items.Insert(0, new ListItem("--Select--", "0"));
    }
}


