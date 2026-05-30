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

public partial class Raise_Ticket_TicketEntryPage : System.Web.UI.Page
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
            //ddlmodule.Items.Insert(0, (new ListItem("--Select Module--", "0")));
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
        string[] AruName = {};
        object[] AruVal = {};
        ds = AruOC.GetDataSet("Arvind_GetTicketModuleMasterData", AruName, AruVal);
        ddlmodule.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlmodule.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlmodule.DataSource = ds.Tables[0];
        ddlmodule.DataBind();
        ddlmodule.Items.Insert(0, (new ListItem("--Select Module--", "0")));

    }        
    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditTicketManagementEntryPageData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                ddlmodule.SelectedValue = DTAru.Rows[0]["TicketModule_ID"].ToString();
                TextTickets.Text = DTAru.Rows[0]["TicketTo"].ToString();
                TextSubject.Text = DTAru.Rows[0]["Subject"].ToString();
                TextDescription.Text = DTAru.Rows[0]["Description_Name"].ToString();                              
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

            string[] AruName = { "@TicketModule_ID", "@TicketModule_Name", "@TicketTo", "@Subject", "@Description_Name", "@ID", "@userid"};
            object[] AruVal = { ddlmodule.Items[ddlmodule.SelectedIndex].Value, ddlmodule.Items[ddlmodule.SelectedIndex].Text,
                TextTickets.Text,TextSubject.Text,TextDescription.Text, actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"])};
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTicketManagementEntryPage", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "TicketManagement/TicketModuleGrid.aspx';", true);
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
            string[] AruName = { "@TicketModule_ID", "@TicketModule_Name", "@TicketTo", "@Subject", "@Description_Name", "@ID", "@userid" };
            object[] AruVal = { ddlmodule.Items[ddlmodule.SelectedIndex].Value, ddlmodule.Items[ddlmodule.SelectedIndex].Text,
                TextTickets.Text,TextSubject.Text,TextDescription.Text, "0", Convert.ToInt32(HttpContext.Current.Session["UserID"])};
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateTicketManagementEntryPage", AruName, AruVal);            
            if (Snky !="-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "TicketManagement/TicketModuleGrid.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('something went wrong please try again');", true);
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
}

