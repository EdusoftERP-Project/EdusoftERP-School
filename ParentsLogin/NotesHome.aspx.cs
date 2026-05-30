using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;

public partial class ParentsLogin_NotesHome : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

           /* details = string.Format(@"
 select Id,convert(varchar,issuedate,103) as 'Date','0' as Timing,notice as Subject,DATENAME(dw, issuedate) AS [Weekday],isactive Active
  from tblstudentnotice where Acadmic_Year={0} order by Id desc", HttpContext.Current.Session["Year"]);*/
           // DataTable dta= operation.GetTable4Command(string.Format(@""));
            
            DataTable dta = operation.GetTable4Command(string.Format(@"select * from tbladmissionfeemaster where acadmic_year={0} and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]),Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string a= DateTime.Today.ToString("dd/MM/yyyy");
            details = string.Format(@"select * from noteshomeentry where date='{0}' and batch_code='{1}' and  class_id='{2}' and division='{3}' and acadmic_year={4}", a, dta.Rows[0]["Batch_Code"], dta.Rows[0]["Class_Name"], dta.Rows[0]["Division"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(details);
            //DataTable dt1 = operation.GetTable4Command(string.Format(@"select Active from tbl_MasterNews where Acadmic_Year={0}", HttpContext.Current.Session["Year"]));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                   
                        BusinessEntities buss = new BusinessEntities();
                      //  buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                       // buss.Time = Convert.ToString(rows["Timing"]);
                        buss.Subject = Convert.ToString(rows["BookName"]);
                        buss.School = Convert.ToString(rows["topic"]);
                        buss.Confirm = Convert.ToString(rows["notes"]);
                        buss.EnqDate = Convert.ToString(rows["Video"]);
                        buss.EnyStuName = Convert.ToString(rows["pdf"]);
                        buss.ParentName = Convert.ToString(rows["imagepath"]);
                        ilist.Add(buss);
                    
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }
}