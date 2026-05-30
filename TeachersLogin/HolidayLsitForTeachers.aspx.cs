using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_HolidayLsitForTeachers : System.Web.UI.Page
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
                sql = string.Format(@"select  id,convert(varchar,date,103)as 'date',today,subject,active  from tblholidaylist where active=1 ");

            }
            else
            {
                sql = string.Format(@"select id,convert(varchar,date,103)as 'date',today,subject,active from tblholidaylist where id={0} ", ID);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["id"]);
                    bussiness.BatchFor = Convert.ToString(row["date"]);
                    bussiness.Access = Convert.ToString(row["today"]).ToUpper();
                    bussiness.ClassGroup = Convert.ToString(row["subject"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["active"]);

                    ilist.Add(bussiness);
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