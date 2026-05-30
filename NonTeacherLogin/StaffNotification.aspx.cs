using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class NonTeacherLogin_StaffNotification : System.Web.UI.Page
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
                sql = string.Format(@"Select Subject,Messg,Convert(varchar(10),a.CreatedOn,105)as Date,Upper(UserName)UserName from tblTeacherNotification a,tblusermaster b  where IsActive=1 and a.CreatedBy=b.UserID order by Date desc");

            }
            else
            {
                sql = string.Format(@"Select Subject,Messg,Convert(varchar(10),a.CreatedOn,105)as Date,Upper(UserName)UserName from tblTeacherNotification a,tblusermaster b  where IsActive=1 and a.CreatedBy=b.UserID and id={0} order by Date desc");

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchFor = Convert.ToString(row["Date"]);
                    bussiness.Name = Convert.ToString(row["Subject"]);
                    bussiness.Address = Convert.ToString(row["Messg"]);
                    bussiness.FatherName = Convert.ToString(row["UserName"]);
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