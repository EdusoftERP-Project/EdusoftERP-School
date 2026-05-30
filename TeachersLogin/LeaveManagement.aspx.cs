using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_LeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    //[WebMethod]
    //public static string getMessages()
    //{
    //    string strResult = ""; 
    //    OperationClass operation = new OperationClass();

    //    string selectstatement = string.Format(@"Select Count(*) as ViewStatus from tbl_HRAppliedLeave where ViewStatus=1 and StaffID='{0}' ", HttpContext.Current.Session["StaffID"]);
    //    DataTable dt = operation.GetTable4Command(selectstatement);
    //    strResult = operation.ConvertDataTableTojSonString(dt);

    //    return strResult;
    //}

    [WebMethod]
    public static string GetBalLeave()
    {
        string strResult = ""; 
        OperationClass operation=new OperationClass();

        string selectstatement = string.Format(@"Select BalELPL,BalCL,BalMLSL,BalSL,BalDL,BalOL from tbl_HRLeave where StaffID='{0}' ",HttpContext.Current.Session["StaffID"]);
        DataTable dt = operation.GetTable4Command(selectstatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }





    [WebMethod]
    public static string SendRequest(string btnid, string from, string till, string days, string baldays, string mssg)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string leavetype = btnid.ToUpper();

        string selectStatement = string.Format(@"If not exists(Select * from tbl_HRAppliedLeave where id='-10')begin insert into tbl_HRAppliedLeave 
(StaffID,Days,LeaveFrom,LeaveTill,PreviousBalLeave,LeaveType,IsActive,HodApprovoed,PrincipalApprovoed,CreatedOn,CreatedBy,Message) values ('{0}','{1}','{2}','{3}','{4}','{5}',1,1,1,getDate(),'{0}','{6}')
select 100 end else begin select -100 end", HttpContext.Current.Session["StaffID"], days, from, till, baldays, leavetype, mssg);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }




    [WebMethod]
    public static IList<BusinessEntities> getAutoTableData()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "";


        OperationClass operation = new OperationClass();
        string selectLeaveDetails = string.Format(@"Select LeaveType,LeaveFrom,LeaveTill,Message,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' end as ActiveStatus,
ISNULL(MessageHOD,'--')MessageHOD,ISNULL(MessagePrincipal,'--')MessagePrincipal,Convert(varchar(10),CreatedOn,103) as AppliedDate,ApprovedFrom,ApprovedTill,
ISNULL(HodApprovoed,0)HodApprovoed,ISNULL(PrincipalApprovoed,0)PrincipalApprovoed
from tbl_HRAppliedLeave where StaffID='{0}' ", HttpContext.Current.Session["StaffID"]);

        DataTable dt = operation.GetTable4Command(selectLeaveDetails);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
               // business.StudentCode = Convert.ToString(row["StaffID"]);
               // business.Name = Convert.ToString(row["Name"]);
                business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                business.Date = Convert.ToString(row["LeaveFrom"]);
                business.Datenew = Convert.ToString(row["LeaveTill"]);
                business.MotherName = Convert.ToString(row["LeaveType"]);
                business.FatherName = Convert.ToString(row["ActiveStatus"]);
                business.Address = Convert.ToString(row["Message"]);
                business.CompanyAddress = Convert.ToString(row["MessageHOD"]);
                business.LocalAddress = Convert.ToString(row["MessagePrincipal"]);
                business.StudentCode = Convert.ToString(row["HodApprovoed"]);
                business.Applicant = Convert.ToString(row["PrincipalApprovoed"]);
                business.FilledDate = Convert.ToString(row["ApprovedFrom"]);
                business.DueDate = Convert.ToString(row["ApprovedTill"]);
                ilist.Add(business);
            }
        }

        return ilist;
    }
    

}