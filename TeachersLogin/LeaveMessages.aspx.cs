using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_LeaveMessages : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static IList<BusinessEntities> getMessages()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation=new OperationClass();

        string selectStatement = string.Format(@"Select ID,StaffID,IsActive,isnull(ViewStatus,0) as ViewStatus,
case when MessagePrincipal is null then Upper(MessageHOD) else Upper(MessagePrincipal)  end as MessageHOD,ApprovedFrom,ApprovedTill
from tbl_HRAppliedLeave where StaffID='{0}' order by ModifiedOn desc ", HttpContext.Current.Session["StaffID"]);

        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(row["ID"]);
                business.StudentCode = Convert.ToString(row["IsActive"]);
                business.MotherName = Convert.ToString(row["ViewStatus"]);
                business.Name = Convert.ToString(row["MessageHOD"]);
                business.subject1 = Convert.ToString(row["ApprovedFrom"]);
                business.subject2 = Convert.ToString(row["ApprovedTill"]);
                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string UpdateViewStatus(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult="";

        string updateStatement = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where StaffID='{0}' and ID='{1}')begin
Update tbl_HRAppliedLeave set ViewStatus=0 where StaffID='{0}' and ID='{1}' select 100 end else begin select -100 end",
HttpContext.Current.Session["StaffID"],ID);

        strResult = operation.ExecuteScalar4Command(updateStatement);

        return strResult;
    }

}