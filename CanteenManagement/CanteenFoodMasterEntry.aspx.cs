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

public partial class CanteenManagement_CanteenFoodMasterEntry : System.Web.UI.Page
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
            Categorydt();            
            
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
    void Categorydt()
    {      
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetCanteenManagementFoodCategory", AruName, AruVal);
        ddlCategoryName.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlCategoryName.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlCategoryName.DataSource = ds.Tables[0];
        ddlCategoryName.DataBind();
        ddlCategoryName.Items.Insert(0, (new ListItem("--Select Category--", "0")));

    }   
    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditCanteenManagementFoodMasterEntryData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                TextName.Text = DTAru.Rows[0]["Name"].ToString();
                TextQuantity.Text = DTAru.Rows[0]["Quantity"].ToString();
                TextRate.Text = DTAru.Rows[0]["Rate"].ToString();
                ddlCategoryName.SelectedValue = DTAru.Rows[0]["Category_ID"].ToString();
                if (ddlCategoryName.SelectedValue == "0")
                {
                    ddlCategoryName.Items.Insert(0, (new ListItem("--Select Category--", "0")));
                }
                DDLStatus.SelectedValue = DTAru.Rows[0]["StatusName"].ToString();                

            }
        }
    }
    protected void submit_Click(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(actid.Value))
        {
            try
            {
                string[] AruName = { "@Name", "@Quantity", "@Rate", "@Category_ID", "@Category_Name", "@StatusName", "@ID", "@userid" };
                object[] AruVal = {convertQuotes(TextName.Text),TextQuantity.Text,TextRate.Text, ddlCategoryName.Items[ddlCategoryName.SelectedIndex].Value, ddlCategoryName.Items[ddlCategoryName.SelectedIndex].Text,
            DDLStatus.Items[DDLStatus.SelectedIndex].Value,actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
                string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateCanteenManagementFoodMasterEntry", AruName, AruVal);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenFoodMasterGrid.aspx';", true);
            }
            catch (Exception Aru)
            {
                Console.WriteLine(Aru.Message);
            }
        }
        else
        {
            try
            {
                string[] AruName = { "@Name", "@Quantity", "@Rate", "@Category_ID", "@Category_Name", "@StatusName", "@ID", "@userid" };
                object[] AruVal = {TextName.Text,TextQuantity.Text,TextRate.Text, ddlCategoryName.Items[ddlCategoryName.SelectedIndex].Value, ddlCategoryName.Items[ddlCategoryName.SelectedIndex].Text,
            DDLStatus.Items[DDLStatus.SelectedIndex].Value,"0", Convert.ToInt32(HttpContext.Current.Session["UserID"]) };
                string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateCanteenManagementFoodMasterEntry", AruName, AruVal);
                if (Snky != "-1")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Added successfully'); window.location='" + Request.ApplicationPath + "CanteenManagement/CanteenFoodMasterGrid.aspx';", true);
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


    }
    public string convertQuotes(string str)
    {
        return str.Replace("'", "''");
    }
}
