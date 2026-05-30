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
using System.Collections;

public partial class ParentsLogin_ContactUs : System.Web.UI.Page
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
            bool isProcedure = true;
            Hashtable hs = new Hashtable();
            hs.Add("@flag", "ContactUS");
            hs.Add("@academicYear",0);            
            DataTable dt = opration.SPFetchDatatable("isp_getPreLoginScreensData", hs, isProcedure);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                     
                    bussiness.Address = Convert.ToString(row["School_address"]);
                    bussiness.Name = Convert.ToString(row["School_Name"]);
                    bussiness.ContactNo = Convert.ToString(row["Contact_number"]==DBNull.Value ? "0" : row["Contact_number"]);
                    bussiness.ContactNo1 = Convert.ToString(row["Alternate_number"] == DBNull.Value ? "0" : row["Alternate_number"]);
                    bussiness.Email = Convert.ToString(row["Email_Id"]).ToLower();
                    bussiness.AC1 = Convert.ToString(row["acc_mang_name"]);
                    bussiness.AC = Convert.ToString(row["Manager_Number"]);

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