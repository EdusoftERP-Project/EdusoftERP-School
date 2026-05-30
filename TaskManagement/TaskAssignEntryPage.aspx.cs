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

public partial class TaskManagement_TaskAssignEntryPage : System.Web.UI.Page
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
        if (!this.IsPostBack)
        {
            DS();
            Urgencydt();
            TextTaskDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextTaskDue.Text = DateTime.Now.ToString("dd/MM/yyyy");
            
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
        ddlStaffName.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlStaffName.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlStaffName.DataSource = ds.Tables[0];
        ddlStaffName.DataBind();
        ddlStaffName.Items.Insert(0, (new ListItem("--Select Staff--", "0")));

    }
    void Urgencydt()
    {    
        string[] AruName = { };
        object[] AruVal = {};
        ds = AruOC.GetDataSet("Arvind_GetTaskManagementUrgencyMasterData", AruName, AruVal);
        TextUrgency.DataTextField = ds.Tables[0].Columns["name"].ToString();
        TextUrgency.DataValueField = ds.Tables[0].Columns["id"].ToString();
        TextUrgency.DataSource = ds.Tables[0];
        TextUrgency.DataBind();
        TextUrgency.Items.Insert(0, (new ListItem("--Select Type--", "0")));

    }

    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditTaskAssignEntryData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                ddlStaffName.SelectedValue = DTAru.Rows[0]["Staff_ID"].ToString();
                if (ddlStaffName.SelectedValue == "0")
                {                    
                    ddlStaffName.Items.Insert(0, (new ListItem("--Select Staff--", "0")));
                }
                TextTaskDate.Text = DTAru.Rows[0]["Task_Date"].ToString();
                TextStartTime.Text = DTAru.Rows[0]["Start_Time"].ToString();
                TextTaskName.Text = DTAru.Rows[0]["Task_Name"].ToString();
                TextUrgency.SelectedValue = DTAru.Rows[0]["Urgency_ID"].ToString();
                if (TextUrgency.SelectedValue == "0")
                {
                    TextUrgency.Items.Insert(0, (new ListItem("--Select Type--", "0")));
                }
                //TextUrgency.SelectedValue = DTAru.Rows[0]["Urgency_ID"].ToString();
                TextTaskDue.Text = DTAru.Rows[0]["Task_Due_Date"].ToString();
                TextEndTime.Text = DTAru.Rows[0]["End_Time"].ToString();
                TextTaskDetails.Text = DTAru.Rows[0]["Task_Details"].ToString();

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
            DateTime date = new DateTime();
            if (TextTaskDate.Text != "null" && TextTaskDate.Text != "" && TextTaskDate.Text != "dd/MM/yyyy" && TextTaskDate.Text != null)
            {
                date = DateTime.ParseExact(TextTaskDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextTaskDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextTaskDate.Text = null;
            }
            if (TextTaskDue.Text != "null" && TextTaskDue.Text != "" && TextTaskDue.Text != "dd/MM/yyyy" && TextTaskDue.Text != null)
            {
                date = DateTime.ParseExact(TextTaskDue.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextTaskDue.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextTaskDue.Text = null;
            }
            string[] AruName = { "@Staff_ID", "@Staff_Name", "@Urgency_ID", "@Urgency", "@Task_Date", "@Start_Time", "@Task_Due_Date", "@End_Time",
            "@Task_Name", "@Task_Details", "@ID", "@userid" };
            object[] AruVal = {  ddlStaffName.Items[ddlStaffName.SelectedIndex].Value, ddlStaffName.Items[ddlStaffName.SelectedIndex].Text, TextUrgency.Items[TextUrgency.SelectedIndex].Value, TextUrgency.Items[TextUrgency.SelectedIndex].Text, TextTaskDate.Text, TextStartTime.Text,
          TextTaskDue.Text, TextEndTime.Text,TextTaskName.Text,TextTaskDetails.Text,actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTaskAssignEntry", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "TaskManagement/TaskAssignEntryGrid.aspx';", true);
        }
        catch (Exception Aru)
        {
            Console.WriteLine(Aru.Message);
        }
    }

    void addnew()
    {
        try
        {
            DateTime date = new DateTime();
            if (TextTaskDate.Text != "null" && TextTaskDate.Text != "" && TextTaskDate.Text != "dd/MM/yyyy" && TextTaskDate.Text != null)
            {
                date = DateTime.ParseExact(TextTaskDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextTaskDate.Text = date.ToString("MM/dd/yyyy");                
            }
            else
            {
                TextTaskDate.Text = null;
            }
            if (TextTaskDue.Text != "null" && TextTaskDue.Text != "" && TextTaskDue.Text != "dd/MM/yyyy" && TextTaskDue.Text != null)
            {
                date = DateTime.ParseExact(TextTaskDue.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextTaskDue.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextTaskDue.Text = null;
            }          
            string[] AruName = { "@Staff_ID", "@Staff_Name","@Urgency_ID", "@Urgency", "@Task_Date", "@Start_Time", "@Task_Due_Date", "@End_Time",
            "@Task_Name", "@Task_Details", "@ID", "@userid" };
            object[] AruVal = { ddlStaffName.Items[ddlStaffName.SelectedIndex].Value, ddlStaffName.Items[ddlStaffName.SelectedIndex].Text, TextUrgency.Items[TextUrgency.SelectedIndex].Value, TextUrgency.Items[TextUrgency.SelectedIndex].Text, TextTaskDate.Text, TextStartTime.Text,
          TextTaskDue.Text, TextEndTime.Text,TextTaskName.Text,TextTaskDetails.Text,"0", Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTaskAssignEntry", AruName, AruVal);
            if(Snky !="-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Task Assign Added successfully'); window.location='" + Request.ApplicationPath + "TaskManagement/TaskAssignEntryGrid.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('something went wrong please try again');", false);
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
}

