using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_NewLeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string GetBalLeave()
    {
        string strResult = "";
        string selectStatement = "";

        string ID = HttpContext.Current.Session["StaffID"].ToString();

        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        try
        {

            string selectLeaveDetails = string.Format(@"Select EL,CL,ML,SL,DL,OL,TotalLeave,BalEL,BalCL,BalML,BalSL,BalDL,BalOL,BalTotalLeave
from tbl_HRLeave where StaffID='{0}'", ID);

            DataTable dtmain = operation.GetTable4Command(selectLeaveDetails);

            strResult = operation.ConvertDataTableTojSonString(dtmain);
        }
        catch (Exception acc)
        {
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year  FROM tblbatchmaster_new where acadmic_year={0} and batchCode like '{1}%' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            string selectstatment = string.Format(@"select distinct b.Name,a.Staff_ID from tbl_HRStaff a, tbl_HRInterviewMaster b where a.Staff_ID=b.Id and 
b.StaffType=(Select StaffType from tbl_HRInterviewMaster where ID='{1}') and b.Name like '{0}%'", Name.Trim(), HttpContext.Current.Session["StaffID"].ToString());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    //ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
                    ilist.Add(Convert.ToString(rows["Name"]) + " | " + Convert.ToString(rows["Staff_ID"]));
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    #region Old SendReq

//    [WebMethod]
//    public static string SendRequest(List<string> ilist)
//    {
//        string strResult = "";
//        OperationClass operation = new OperationClass();

//        //string leavetype = btnid.ToUpper();
//        string leavetype = ilist[0].ToUpper();

//        string selectStatement = string.Format(@"If not exists(Select * from tbl_HRAppliedLeave where id='-10')begin insert into tbl_HRAppliedLeave 
//(StaffID,Days,LeaveFrom,LeaveTill,PreviousBalLeave,LeaveType,IsActive,HodApprovoed,PrincipalApprovoed,CreatedOn,CreatedBy,Message,AdjustmentID,AdjustmentStatus) values 
//('{0}','{1}','{2}','{3}','{4}','{5}',1,1,1,getDate(),'{0}','{6}','{7}',1)
//select 100 end else begin select -100 end", HttpContext.Current.Session["StaffID"], ilist[3], ilist[1], ilist[2], ilist[4], leavetype, ilist[5], ilist[6]);

//        strResult = operation.ExecuteScalar4Command(selectStatement);

//        return strResult;
//    }

    #endregion Old SendReq


    [WebMethod]
    public static string SendRequest(List<string> ilist)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string leavetype = ilist[0].ToUpper();
        if (ilist[6] != null)
        {
            string selectStatement = string.Format(@"If not exists(Select * from tbl_HRAppliedLeave where id='-10')begin insert into tbl_HRAppliedLeave 
(StaffID,Days,LeaveFrom,LeaveTill,PreviousBalLeave,LeaveType,IsActive,HodApprovoed,PrincipalApprovoed,CreatedOn,CreatedBy,Message,AdjustmentID,AdjustmentStatus,Acadmic_Year)
values ('{0}','{1}','{2}','{3}','{4}','{5}',1,1,1,getDate(),'{0}','{6}','{7}',1,{8}) select 100 end else begin select -100 end",
    HttpContext.Current.Session["StaffID"], ilist[3], ilist[1], ilist[2], ilist[4], leavetype, ilist[5], ilist[6].Trim(), HttpContext.Current.Session["Year"]);

            strResult = operation.ExecuteScalar4Command(selectStatement);
        }
        else
        {
            strResult = "-100";
        }
        

        return strResult;
    }




    [WebMethod]
    public static IList<BusinessEntities> getAutoTableData()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "";


        OperationClass operation = new OperationClass();
        string selectLeaveDetails = string.Format(@"Select ID,LeaveType,LeaveFrom,LeaveTill,Message,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' end as ActiveStatus,
ISNULL(MessageHOD,'--')MessageHOD,ISNULL(MessagePrincipal,'--')MessagePrincipal,Convert(varchar(10),CreatedOn,103) as AppliedDate,ApprovedFrom,ApprovedTill,
ISNULL(HodApprovoed,0)HodApprovoed,ISNULL(PrincipalApprovoed,0)PrincipalApprovoed,
case when AdjustmentStatus=0 then 'Approved' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Canceled' end as AdjustmentStatus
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
                business.Author = Convert.ToString(row["AdjustmentStatus"]);
                business.AccountNo = Convert.ToString(row["ID"]);
                ilist.Add(business);
            }
        }

        return ilist;
    }



    [WebMethod]
    public static string ApplyCancellation(string ReqID,string Type,string CancelFrom,string CancelTill,string Days,string CancelReason)
    {
        OperationClass operation=new OperationClass();
        string strResult = "";

        string insertStatement = string.Format(@"if not exists(Select * from tbl_HRCancelRequest where LeaveReqID='{0}') begin
insert into tbl_HRCancelRequest (LeaveReqID,RequestFrom,RequestTill,Days,LeaveType,IsActive,Reason,CreatedOn,CreatedBy) values
('{0}','{1}','{2}','{3}','{4}',1,'{5}',getDate(),{6}) select 100 end else begin select -100 end",
ReqID, CancelFrom, CancelTill, Days, Type, CancelReason, HttpContext.Current.Session["StaffID"]);

        strResult = operation.ExecuteScalar4Command(insertStatement);

        return strResult;
    }



}