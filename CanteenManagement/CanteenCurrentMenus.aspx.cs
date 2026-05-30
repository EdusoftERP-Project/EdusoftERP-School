using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CanteenManagement_CanteenCurrentMenus : System.Web.UI.Page
{
    OperationClass operation = new OperationClass();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCurrentMenus();
        }
    }

    private void BindCurrentMenus()
    {
        try
        {
            // Query to fetch available food grouped by category
            string query = @"
                SELECT 
                    ISNULL(Category_Name, 'Uncategorized') as CategoryName, 
                    Name AS FoodName, 
                    CAST(Rate AS DECIMAL(18,2)) AS Rate 
                FROM 
                    tblCanteenManagementFoodMasterEntry 
                WHERE 
                    STS = 0 
                    AND (StatusName = 'Available' OR StatusName IS NULL)
                ORDER BY 
                    Category_ID, ID";

            DataTable dt = operation.GetTable4Command(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                StringBuilder sb = new StringBuilder();

                // Group by CategoryName
                var categories = dt.AsEnumerable().GroupBy(row => row.Field<string>("CategoryName"));

                foreach (var categoryGroup in categories)
                {
                    // Print Category Header
                    sb.Append("<div class='category-block'>");
                    sb.AppendFormat("<div class='category-title'>{0} :</div>", categoryGroup.Key);
                    
                    sb.Append("<table class='food-table'>");
                    
                    int index = 1;
                    foreach (DataRow row in categoryGroup)
                    {
                        var foodName = row["FoodName"].ToString();
                        var rate = Convert.ToDecimal(row["Rate"]).ToString("0.00");

                        sb.Append("<tr>");
                        sb.AppendFormat("<td class='sr-col'>{0}.</td>", index++);
                        sb.AppendFormat("<td class='name-col'>{0}</td>", foodName);
                        sb.AppendFormat("<td class='rate-col'>{0}</td>", rate);
                        sb.Append("</tr>");
                    }

                    sb.Append("</table>");
                    sb.Append("</div>"); // close category-block
                }

                litMenus.Text = sb.ToString();
            }
            else
            {
                litMenus.Text = "<div style='color:red; text-align:center;'>No current menus available at the moment.</div>";
            }
        }
        catch (Exception ex)
        {
            litMenus.Text = "<div style='color:red;'>Error loading menus: " + ex.Message + "</div>";
        }
    }
}
