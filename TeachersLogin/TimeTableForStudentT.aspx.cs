using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Globalization;

public partial class TeachersLogin_TimeTableForStudentT : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster 
order by acadmicyear desc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static void GetBatchCode()
    {
        string acadmicyear = Convert.ToString(HttpContext.Current.Session["acadmicyear"]);
        string studentcode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
        OperationClass oc = new OperationClass();
        try
        {
            string select = string.Format(@"select a.applicant_type, a.name + ' ' + a.father_name + ' ' + a.surname as 'name',b.batchcode
from tbladmissionfeemaster a,tblbatchmaster_new b where a.acadmic_year in 
(select top 1 acadmic_year from tbladmissionfeemaster where applicant_type='{0}') 
and a.acadmic_year=b.acadmic_year and a.applicant_type='{0}' and a.batch_id=b.batch_id", studentcode);
            DataTable dtpersonal = oc.GetTable4Command(select);

            string batchcode = Convert.ToString(dtpersonal.Rows[0]["batchcode"]);
            HttpContext.Current.Session["batchcode"] = batchcode;

        }
        catch (Exception ex)
        {

        }


    }


    [WebMethod]
    public static string GetPersonal(string batchcode, string semester)
    {
        string msg = "";
        try
        {
            HttpContext.Current.Session["TextBox1"] = batchcode;
            HttpContext.Current.Session["TextBox2"] = semester;
            msg = "success";
        }
        catch (Exception ex)
        {
            msg = "error";
        }
        return msg;

    }
}