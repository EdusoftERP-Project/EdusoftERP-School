using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TaskManagement_Documentmaster : System.Web.UI.Page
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
            if (Request.QueryString["id"] != null)
            {
                int trnid = int.Parse(Request.QueryString["id"].ToString());

                if (trnid > 0)
                {
                    actid.Value = trnid.ToString();
                    //LoadData();
                    LoadDataedit();
                }
            }
        
        }
    }
    void LoadDataedit()
    {
        string[] AruName = { "@ID" };
        object[] AruVal = { actid.Value };
        ds = AruOC.GetDataSet("DisplayDispatchdataEdit", AruName, AruVal);
        if (ds.Tables[0].Rows.Count > 0)
        {
            name.Text = ds.Tables[0].Rows[0]["Name"].ToString();
        }
    }

    public void LoadData()
        {       
            string[] AruName = {};
            object[] AruVal = {};
            ds = AruOC.GetDataSet("DisplayDispatchdata", AruName, AruVal);
            if (ds.Tables[0].Rows.Count > 0)
            {
                name.Text = ds.Tables[0].Rows[0]["Name"].ToString();           
            }
        }
    protected void Button1_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(actid.Value))
        {
            Update(actid.Value);
        }
        else
        {
            addnew();
        }


    }

    void Update( string id)
    {
        string[] AruName = { "@id", "@Name" };
        object[] AruVal = { id, convertQuotes(name.Text) };
        name.Text = AruOC.Arvind_SpReturnValue("InsertDispatchMaster", AruName, AruVal);

        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "Calls/Dispatchedmaster.aspx';", true);
    
    }

    void addnew()
    {                                    
        string[] AruName = {"@id", "@Name" };
        object[] AruVal = {"0" ,convertQuotes(name.Text)};
        name.Text = AruOC.Arvind_SpReturnValue("InsertDispatchMaster", AruName, AruVal);
        if (name.Text != "AlreadyExists")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Status Master Added successfully'); window.location='" + Request.ApplicationPath + "Calls/Dispatchedmaster.aspx';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Are Already Exists'); window.location='" + Request.ApplicationPath + "Calls/Dispatchedmaster.aspx';", true);
        }
        
    }

    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }

}

