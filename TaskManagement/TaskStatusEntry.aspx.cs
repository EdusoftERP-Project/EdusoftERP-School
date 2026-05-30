using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TaskManagement_TaskStatusEntry : System.Web.UI.Page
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
            if (Request.QueryString["tid"] != null)
            {
                int trnid = int.Parse(Request.QueryString["tid"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    LoadData();
                }
            }
        }
    }


    public void LoadData()
    {       
        string[] AruName = {"@ID"};
        object[] AruVal = {actid.Value};
        ds = AruOC.GetDataSet("Arvind_EditTaskManagementStatusData", AruName, AruVal);
        if (ds.Tables[0].Rows.Count > 0)
        {
            name.Text = ds.Tables[0].Rows[0]["Status_Name"].ToString();           
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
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
        string[] AruName = { "@Name", "@ID", "@userid" };
        object[] AruVal = { convertQuotes(name.Text), actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
        name.Text = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTaskManagementStatus", AruName, AruVal);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "TaskManagement/TaskStatusMaster.aspx';", true);
        //con.Close();
    }

    void addnew()
    {                                    
        string[] AruName = { "@Name" , "@ID", "@userid" };
        object[] AruVal = { convertQuotes(name.Text),"0",Convert.ToInt32(HttpContext.Current.Session["UserID"])};
        name.Text = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTaskManagementStatus", AruName, AruVal);
        if (name.Text != "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Status Master Added successfully'); window.location='" + Request.ApplicationPath + "TaskManagement/TaskStatusMaster.aspx';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "TaskManagement/TaskStatusMaster.aspx';", true);
        }
        
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

}

