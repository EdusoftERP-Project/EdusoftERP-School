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

public partial class GoodsManagement_BillMasterentry : System.Web.UI.Page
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
            Category();
            TextBillDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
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
    
    void Category()
    {        
        string[] AruName = {};
        object[] AruVal = {};
        ds = AruOC.GetDataSet("selectshopname", AruName, AruVal);
        ddlBillName.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlBillName.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlBillName.DataSource = ds.Tables[0];
        ddlBillName.DataBind();
       ddlBillName.Items.Insert(0, (new ListItem("--Select--", "0")));

    }
    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };

            DataTable DTAru = AruOC.GetTable("EditEntryPageData", AruName, AruVal);

            if (DTAru.Rows.Count > 0)
            {
                TextBillDate.Text = DTAru.Rows[0]["startdate"].ToString();
                TextBillno.Text = DTAru.Rows[0]["BillNO"].ToString();
                ddlBillName.SelectedValue = DTAru.Rows[0]["shopId"].ToString();
               
               
            }
            else
            {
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
            if (TextBillDate.Text != "null" && TextBillDate.Text != "" && TextBillDate.Text != "dd/MM/yyyy" && TextBillDate.Text != null)
            {
                date = DateTime.ParseExact(TextBillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextBillDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextBillDate.Text = null;
            }
        
            string[] AruName = { "@startdate", "@BillNO", "@shopname","@Created_by ", "@Acadamic_Year", "@ID", "@shopId"};
            object[] AruVal = { TextBillDate.Text, TextBillno.Text, ddlBillName.Items[ddlBillName.SelectedIndex].Text,Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), actid.Value, ddlBillName.Items[ddlBillName.SelectedIndex].Value };
            string Snky = AruOC.Arvind_SpReturnValue("sp_updateinsertBillmaster", AruName, AruVal);
            if (Snky != "-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "../GoodsManagement/BillMaster.aspx';", true);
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

 public void addnew()
    {
        try
        {
            DateTime date = new DateTime();
            if (TextBillDate.Text != "null" && TextBillDate.Text != "" && TextBillDate.Text != "dd/MM/yyyy" && TextBillDate.Text != null)
            {
                date = DateTime.ParseExact(TextBillDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextBillDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextBillDate.Text = null;
            }
            
            string[] AruName = { "@startdate", "@BillNO", "@shopname", "@shopId", "@Created_by ", "@Acadamic_Year", "@ID" };
            object[] AruVal = { TextBillDate.Text, TextBillno.Text, ddlBillName.Items[ddlBillName.SelectedIndex].Text, ddlBillName.Items[ddlBillName.SelectedIndex].Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]),"0" };
            string Snky = AruOC.Arvind_SpReturnValue("sp_updateinsertBillmaster", AruName, AruVal);
            if (Snky !="-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New bill Added successfully'); window.location='" + Request.ApplicationPath + "../GoodsManagement/BillMaster.aspx';", true);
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

