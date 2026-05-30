using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_TeacherNotification : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select  Id,convert(varchar,CreatedOn,103)as 'date', convert(varchar,CreatedOn,108)as 'Timing',Subject,Messg
from tblTeacherNotification
where IsActive=1  and ForDepartment='teacher'
 order by date desc
 ", HttpContext.Current.Session["Year"]);

            }
            else
            {
                sql = string.Format(@"select  Id,convert(varchar,TodayDate,103)as 'date',Timing,Subject,Description,Active,
convert(varchar,Created_On,103)as 'CreatedOn'
from tbl_MasterNews
where active=1  and Acadmic_Year={0}
 order by date desc
 ", HttpContext.Current.Session["Year"]);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(row["Id"]);
                    buss.Date = Convert.ToString(row["date"]);
                    buss.Time = Convert.ToString(row["Timing"]);
                    buss.Subject = Convert.ToString(row["Subject"]);
                    buss.School = Convert.ToString(row["Messg"]);
                    //buss.FatherName = Convert.ToString(rows["UserName"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }


}