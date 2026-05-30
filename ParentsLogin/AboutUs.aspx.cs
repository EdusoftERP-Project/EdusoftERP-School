using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Web.Services;

public partial class ParentsLogin_AboutUs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingBoardDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select AboutUs from tblPrincipleMsg");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();                    
                    bussiness.Code = Convert.ToString(row["AboutUs"]);                   
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

}