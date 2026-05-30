using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_NewsAnnouncementTeachers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            details = string.Format(@"select  Id,convert(varchar,TodayDate,103)as 'date',Timing,Subject,Description,Active,
convert(varchar,Created_On,103)as 'CreatedOn'
from tbl_MasterNews
where active=1  and Acadmic_Year={0}
 order by date desc
 ", HttpContext.Current.Session["Year"]);
            DataTable dt = operation.GetTable4Command(details);
            //DataTable dt1 = operation.GetTable4Command(string.Format(@"select Active from tbl_MasterNews where Acadmic_Year={0}", HttpContext.Current.Session["Year"]));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(rows["Active"]) == "1")
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Timing"]);
                        buss.Subject = Convert.ToString(rows["Subject"]);
                        buss.School = Convert.ToString(rows["Description"]);
                        //buss.FatherName = Convert.ToString(rows["UserName"]);
                        ilist.Add(buss);
                    }
                }
            }
        }

        catch (Exception ex)
        {
        }
        return ilist;
    }



}