using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CanteenManagement_CanteenFoodBalanceReport : System.Web.UI.Page
{
    private OperationClass AruOC = new OperationClass();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCategories();
        }
    }

    private void BindCategories()
    {
        string[] AruName = { };
        object[] AruVal = { };
        DataSet ds = AruOC.GetDataSet("Arvind_GetCanteenManagementFoodCategory", AruName, AruVal);
        
        if (ds != null && ds.Tables.Count > 0)
        {
            ddlCategory.DataTextField = "name";
            ddlCategory.DataValueField = "id";
            ddlCategory.DataSource = ds.Tables[0];
            ddlCategory.DataBind();
        }
        ddlCategory.Items.Insert(0, new ListItem("--SELECT--", "0"));
    }

    protected void btnGetData_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    private void BindGrid()
    {
        string categoryId = ddlCategory.SelectedValue;
        
        // Query to calculate balance: Master Quantity - (Sold in main table + Sold in sub table)
        string query = @"
            SELECT 
                C.FoodCategory_Name AS Food_Category,
                M.Name AS Food_Name,
                (ISNULL(M.Quantity, 0) - 
                 ISNULL((SELECT SUM(Quantity_No) FROM tblCanteenManagementBillEntryPage B WHERE B.Food_ID = M.ID AND B.STS = 0), 0) - 
                 ISNULL((SELECT SUM(SubQuantity_No) FROM tblCanteenManagementSubBillEntry S WHERE S.SubFood_ID = M.ID AND S.STS = 0), 0)
                ) AS Plate
            FROM tblCanteenManagementFoodMasterEntry M
            INNER JOIN tblCanteenManagementFoodCategoryMaster C ON M.Category_ID = C.FoodCategory_ID
            WHERE M.STS = 0 " + 
            (categoryId != "0" ? " AND M.Category_ID = " + categoryId : "") + 
            " ORDER BY C.FoodCategory_Name, M.Name";

        DataTable dt = AruOC.GetTable4Command(query);
        gvFoodBalance.DataSource = dt;
        gvFoodBalance.DataBind();
    }

    protected void gvFoodBalance_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvFoodBalance.PageIndex = e.NewPageIndex;
        BindGrid();
    }
}
