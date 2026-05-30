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

public partial class TaskManagement_StaffTaskShowPage : System.Web.UI.Page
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
        }
    }
    void DS()
    {
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            AruOC.AcadmicYear();
        string[] AruName = { };
        object[] AruVal = { };
        DTAru = AruOC.Arvind_Returndt("Arvind_GetStaffTaskAssignData", AruName, AruVal);
        GridView2.DataSource = DTAru;
        GridView2.DataBind();


    }
    protected void OnPageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.DS();
    }
    protected void lnkviewInvoice_Click(object sender, EventArgs e)
    {
        int rowIndex = Convert.ToInt32(((sender as LinkButton).NamingContainer as GridViewRow).RowIndex);
        GridViewRow row = GridView2.Rows[rowIndex];

        lblstudentid.Text = (row.FindControl("HiddenField1") as HiddenField).Value;
        lblmonth.Text = (row.FindControl("Label9") as Label).Text;
        Label143.Text = (row.FindControl("TID") as HiddenField).Value;

        ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModal();", true);

        // Load Status Dropdown
        string[] AruName = { };
        object[] AruVal = { };

        ds = AruOC.GetDataSet("Arvind_GetSatusNameData", AruName, AruVal);

        ddlStatusName.DataTextField = "name";
        ddlStatusName.DataValueField = "id";
        ddlStatusName.DataSource = ds.Tables[0];
        ddlStatusName.DataBind();

        ddlStatusName.Items.Insert(0, new ListItem("--Select Status--", "0"));

        // Fetch existing status and description
        string[] pName = { "@ID" };
        object[] pVal = { Label143.Text };

        DataTable dt = AruOC.Arvind_Returndt("Arvind_GetTaskStatusByID", pName, pVal);

        if (dt.Rows.Count > 0)
        {
            string statusId = dt.Rows[0]["status_id"].ToString();

            if (ddlStatusName.Items.FindByValue(statusId) != null)
            {
                ddlStatusName.SelectedValue = statusId;
            }


            txtdesc.Text = dt.Rows[0]["Staff_Desc"].ToString();
        }
    }

    protected void submit_Click(object sender, EventArgs e)
    {
        string[] AruName = { "@status_id", "@status_Name", "@ID", "@Staff_Desc" };

        object[] AruVal = {
        ddlStatusName.SelectedValue,
        ddlStatusName.SelectedItem.Text,
        Convert.ToInt32(Label143.Text),
        txtdesc.Text.Replace("'","''").Trim()
    };

        string Snky = AruOC.Arvind_SpReturnValue("Arvind_UpdateTaskStatusAssign", AruName, AruVal);

        DS();
    }
}

