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

public partial class AssetsManagement_AssetsEntryPage : System.Web.UI.Page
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
            Location();
            Category();
            ddlAssetType.Items.Insert(0, (new ListItem("--Select--", "0")));
            ddlAssetType.Items.Insert(1, (new ListItem("Purchased", "1")));
            ddlAssetType.Items.Insert(2, (new ListItem("Donated", "2")));
            ddlAssetType.Items.Insert(3, (new ListItem("Acquired", "3")));
            TextPurchaseDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            TextWarrantyDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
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
    void Location()
    {       
        string[] AruName = { };
        object[] AruVal = { };
        ds = AruOC.GetDataSet("Arvind_GetAssetsLocationMasterData", AruName, AruVal);
        ddlLocation.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlLocation.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlLocation.DataSource = ds.Tables[0];
        ddlLocation.DataBind();
        ddlLocation.Items.Insert(0, (new ListItem("--Select--", "0")));

    }
    void Category()
    {        
        string[] AruName = {};
        object[] AruVal = {};
        ds = AruOC.GetDataSet("Arvind_GetAssetsCategoryMasterData", AruName, AruVal);
        ddlCategory.DataTextField = ds.Tables[0].Columns["name"].ToString();
        ddlCategory.DataValueField = ds.Tables[0].Columns["id"].ToString();
        ddlCategory.DataSource = ds.Tables[0];
        ddlCategory.DataBind();
        ddlCategory.Items.Insert(0, (new ListItem("--Select--", "0")));

    }
    public void LoadData()
    {
        if (actid.Value != null)
        {
            string[] AruName = { "@ID" };
            object[] AruVal = { actid.Value };
            DTAru = AruOC.GetTable("Arvind_EditAssetsManagementEntryPageData", AruName, AruVal);
            if (DTAru.Rows.Count > 0)
            {
                TextAssetName.Text = DTAru.Rows[0]["Asset_Name"].ToString();
                ddlStaffName.SelectedValue = DTAru.Rows[0]["Staff_ID"].ToString();
                TextAssetNo.Text = DTAru.Rows[0]["Asset_No"].ToString();
                TextQuantity.Text = DTAru.Rows[0]["Quantity_No"].ToString();
                ddlAssetType.SelectedValue = DTAru.Rows[0]["Asset_TypeID"].ToString();
                TextAmount.Text = DTAru.Rows[0]["Amount"].ToString();
                TextSerialNo.Text = DTAru.Rows[0]["Asset_SerialNo"].ToString();
                TextPurchaseDate.Text = DTAru.Rows[0]["Purchase_Date"].ToString();
                TextWarrantyDate.Text = DTAru.Rows[0]["Warranty_Date"].ToString();
                ddlLocation.SelectedValue = DTAru.Rows[0]["Location_ID"].ToString();
                ddlCategory.SelectedValue = DTAru.Rows[0]["Category_ID"].ToString();
                TextSpecification.Text = DTAru.Rows[0]["Specification_Name"].ToString();               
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
            if (TextPurchaseDate.Text != "null" && TextPurchaseDate.Text != "" && TextPurchaseDate.Text != "dd/MM/yyyy" && TextPurchaseDate.Text != null)
            {
                date = DateTime.ParseExact(TextPurchaseDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextPurchaseDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextPurchaseDate.Text = null;
            }
            if (TextWarrantyDate.Text != "null" && TextWarrantyDate.Text != "" && TextWarrantyDate.Text != "dd/MM/yyyy" && TextWarrantyDate.Text != null)
            {
                date = DateTime.ParseExact(TextWarrantyDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextWarrantyDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextWarrantyDate.Text = null;
            }
            string[] AruName = {"@Asset_Name", "@Staff_ID", "@Staff_Name", "@Asset_No", "@Quantity_No", "@Asset_TypeID", "@Asset_TypeName", "@Asset_SerialNo",
            "@Purchase_Date", "@Warranty_Date", "@Location_ID","@Location_Name","@Category_ID","@Category_Name","@Specification_Name","@ID", "@userid","@Amount" };
            object[] AruVal = { TextAssetName.Text,ddlStaffName.Items[ddlStaffName.SelectedIndex].Value, ddlStaffName.Items[ddlStaffName.SelectedIndex].Text,
                TextAssetNo.Text,TextQuantity.Text,ddlAssetType.Items[ddlAssetType.SelectedIndex].Value, ddlAssetType.Items[ddlAssetType.SelectedIndex].Text
          ,TextSerialNo.Text,TextPurchaseDate.Text,TextWarrantyDate.Text,ddlLocation.Items[ddlLocation.SelectedIndex].Value, ddlLocation.Items[ddlLocation.SelectedIndex].Text,
              ddlCategory.Items[ddlCategory.SelectedIndex].Value, ddlCategory.Items[ddlCategory.SelectedIndex].Text,TextSpecification.Text, actid.Value, Convert.ToInt32(HttpContext.Current.Session["UserID"]),TextAmount.Text};
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateAssetsManagementEntryPage", AruName, AruVal);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "AssetsManagement/AssetsEntryGrid.aspx';", true);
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
            if (TextPurchaseDate.Text != "null" && TextPurchaseDate.Text != "" && TextPurchaseDate.Text != "dd/MM/yyyy" && TextPurchaseDate.Text != null)
            {
                date = DateTime.ParseExact(TextPurchaseDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextPurchaseDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextPurchaseDate.Text = null;
            }
            if (TextWarrantyDate.Text != "null" && TextWarrantyDate.Text != "" && TextWarrantyDate.Text != "dd/MM/yyyy" && TextWarrantyDate.Text != null)
            {
                date = DateTime.ParseExact(TextWarrantyDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                TextWarrantyDate.Text = date.ToString("MM/dd/yyyy");
            }
            else
            {
                TextWarrantyDate.Text = null;
            }
            string[] AruName = {"@Asset_Name", "@Staff_ID", "@Staff_Name", "@Asset_No", "@Quantity_No", "@Asset_TypeID", "@Asset_TypeName", "@Asset_SerialNo",
            "@Purchase_Date", "@Warranty_Date", "@Location_ID","@Location_Name","@Category_ID","@Category_Name","@Specification_Name","@ID", "@userid","@Amount" };
            object[] AruVal = { TextAssetName.Text,ddlStaffName.Items[ddlStaffName.SelectedIndex].Value, ddlStaffName.Items[ddlStaffName.SelectedIndex].Text,
                TextAssetNo.Text,TextQuantity.Text,ddlAssetType.Items[ddlAssetType.SelectedIndex].Value, ddlAssetType.Items[ddlAssetType.SelectedIndex].Text
          ,TextSerialNo.Text,TextPurchaseDate.Text,TextWarrantyDate.Text,ddlLocation.Items[ddlLocation.SelectedIndex].Value, ddlLocation.Items[ddlLocation.SelectedIndex].Text,
              ddlCategory.Items[ddlCategory.SelectedIndex].Value, ddlCategory.Items[ddlCategory.SelectedIndex].Text,TextSpecification.Text, "0", Convert.ToInt32(HttpContext.Current.Session["UserID"]),TextAmount.Text};
            string Snky = AruOC.Arvind_SpReturnValue("Arvind_InsertUpdateAssetsManagementEntryPage", AruName, AruVal);
            if (Snky !="-1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Asset Added successfully'); window.location='" + Request.ApplicationPath + "AssetsManagement/AssetsEntryGrid.aspx';", true);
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

