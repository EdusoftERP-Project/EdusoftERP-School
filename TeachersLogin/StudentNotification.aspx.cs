using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_StudentNotification : System.Web.UI.Page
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
                sql = string.Format(@" select  Id,convert(varchar,issuedate,103)as 'date',std,div,Student_code,notice from tblstudentnotice where isactive=1  order by date desc");

            }
            else
            {
                sql = string.Format(@" select  Id,convert(varchar,issuedate,103)as 'date',std,div,Student_code,notice  from tblstudentnotice where isactive=1  order by date desc");

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["Id"]);
                    bussiness.BatchFor = Convert.ToString(row["date"]);
                    bussiness.Access = Convert.ToString(row["std"]).ToUpper();
                    bussiness.ClassGroup = Convert.ToString(row["div"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Student_code"]);
                    bussiness.Address = Convert.ToString(row["notice"]);
                  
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