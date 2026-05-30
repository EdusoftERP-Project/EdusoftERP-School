using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_NewLeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        OperationClass op = new OperationClass();
        //Session["StaffID"] = "1";
        //HttpContext.Current.Session["StaffID"] = HttpContext.Current.Session["UserID"];
        if(!IsPostBack)
        {
            HttpContext.Current.Session["StaffID"] = op.ExecuteScalar4Command(string.Format(@"
select distinct Staff_ID from tbl_HRStaffNew
inner join tblusermaster   on StaffUser=UserName and AndroidPassword=StaffPassword and UserId='{0}' 
where tbl_HRStaffNew.acadmic_year={1}", HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]));
            if (Session["StaffID"] == null)
            {
                Response.Redirect("~/frmlogin.aspx", false);
                return;
            }
        }
        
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
            string selectstatment = string.Format(@"select distinct b.Name,a.Staff_ID from tbl_HRStaffnew a, tbl_HRInterviewMasternew b where a.Staff_ID=b.Id and 
b.StaffType=(Select StaffType from tbl_HRInterviewMasternew where ID='{1}') and a.Staff_ID!='{1}'
and b.Name like '{0}%'", Name.Trim(), HttpContext.Current.Session["StaffID"].ToString());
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
        string strResult = "", selectStatement="";
        OperationClass operation = new OperationClass();

        string leavetype = ilist[0].ToUpper();
        if (ilist[6] != null)
        {
            if (ilist[6] == "")
            {
                selectStatement = string.Format(@"If not exists(Select * from tbl_HRAppliedLeave where id='-10')begin insert into tbl_HRAppliedLeave 
(StaffID,Days,LeaveFrom,LeaveTill,PreviousBalLeave,LeaveType,IsActive,HodApprovoed,PrincipalApprovoed,CreatedOn,CreatedBy,Message,AdjustmentID,AdjustmentStatus,Acadmic_Year)
values ('{0}','{1}','{2}','{3}','{4}','{5}',1,1,1,getDate(),'{0}','{6}','{7}',3,{8}) select 100 end else begin select -100 end",
        HttpContext.Current.Session["StaffID"], ilist[3], ilist[1], ilist[2], ilist[4], leavetype, ilist[5], ilist[6].Trim(), HttpContext.Current.Session["Year"]);
            }
            else
            {
                selectStatement = string.Format(@"If not exists(Select * from tbl_HRAppliedLeave where id='-10')begin insert into tbl_HRAppliedLeave 
(StaffID,Days,LeaveFrom,LeaveTill,PreviousBalLeave,LeaveType,IsActive,HodApprovoed,PrincipalApprovoed,CreatedOn,CreatedBy,Message,AdjustmentID,AdjustmentStatus,Acadmic_Year)
values ('{0}','{1}','{2}','{3}','{4}','{5}',1,1,1,getDate(),'{0}','{6}','{7}',1,{8}) select 100 end else begin select -100 end",
        HttpContext.Current.Session["StaffID"], ilist[3], ilist[1], ilist[2], ilist[4], leavetype, ilist[5], ilist[6].Trim(), HttpContext.Current.Session["Year"]);
            }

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
        #region Old
//        string selectLeaveDetails = string.Format(@"Select ID,LeaveType,LeaveFrom,LeaveTill,Message,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' end as ActiveStatus,
//case when IsActive=0 then ApprovedDays else 0 end as ApprovedDays,
//ISNULL(MessageHOD,'--')MessageHOD,ISNULL(MessagePrincipal,'--')MessagePrincipal,Convert(varchar(10),CreatedOn,103) as AppliedDate,ApprovedFrom,ApprovedTill,
//ISNULL(HodApprovoed,0)HodApprovoed,ISNULL(PrincipalApprovoed,0)PrincipalApprovoed,
//case when AdjustmentStatus=0 then 'Approved' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Canceled' when AdjustmentStatus=3 then '--' end as AdjustmentStatus,
//case when PresidentStatus=0 then 'Approved' when IsActive=4 then 'Pending' when PresidentStatus=2 then 'Cancelled' else '--' end as PresidentStatus,
//isnull(PresidentMessage,'- -')PresidentMessage
//from tbl_HRAppliedLeave where StaffID='{0}' and ID not in (Select distinct LeaveReqID from tbl_HRCancelRequest)  ", HttpContext.Current.Session["StaffID"]);

        #endregion
        #region New Add Aru

        string selectLeaveDetails = string.Format(@"Select ID,LeaveType,LeaveFrom,LeaveTill,Message,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approve' end as ActiveStatus,
case when IsActive=3 then ApprovedDays else 0 end as ApprovedDays,
ISNULL(MessageHOD,'--')MessageHOD,ISNULL(MessagePrincipal,'--')MessagePrincipal,Convert(varchar(10),CreatedOn,103) as AppliedDate,ApprovedFrom,ApprovedTill,
ISNULL(HodApprovoed,0)HodApprovoed,ISNULL(PrincipalApprovoed,0)PrincipalApprovoed,
case when AdjustmentStatus=0 then 'Approved' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Canceled' when AdjustmentStatus=3 then '--' end as AdjustmentStatus,
case when PresidentStatus=0 then 'Approved' when IsActive=4 then 'Pending' when PresidentStatus=2 then 'Cancelled' else '--' end as PresidentStatus,
isnull(PresidentMessage,'- -')PresidentMessage
from tbl_HRAppliedLeave where StaffID='{0}' and ID not in (Select distinct LeaveReqID from tbl_HRCancelRequest)  
union all
Select a.ID,b.LeaveType,LeaveFrom,LeaveTill,a.Message,
'Canceled'  as ActiveStatus,
case when b.IsActive=0 then ApprovedDays else 0 end as ApprovedDays,
ISNULL(Reason,'--')MessageHOD,ISNULL(MessagePrincipal,'--')MessagePrincipal,
Convert(varchar(10),b.CreatedOn,103) as AppliedDate,ApprovedFrom,ApprovedTill,
'Cancelled by Self' HodApprovoed,ISNULL(PrincipalApprovoed,0)PrincipalApprovoed,
case when AdjustmentStatus=0 then 'Approved' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Canceled' when AdjustmentStatus=3 then '--' end as AdjustmentStatus,
case when PresidentStatus=0 then 'Approved' when a.IsActive=4 then 'Pending' when PresidentStatus=2 then 'Cancelled' else '--' end as PresidentStatus,
isnull(PresidentMessage,'- -')PresidentMessage
from tbl_HRAppliedLeave as a inner join
tbl_HRCancelRequest as b on staffid=LeaveReqID 
and a.ID in (Select distinct LeaveReqID from tbl_HRCancelRequest)  
where LeaveReqID='{0}'  
order by LeaveFrom desc
", HttpContext.Current.Session["StaffID"]);

        #endregion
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

                business.subject1 = Convert.ToString(row["ApprovedDays"]);
                
                business.subject2 = Convert.ToString(row["PresidentStatus"]);
                business.subject3 = Convert.ToString(row["PresidentMessage"]);

                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static IList<BusinessEntities> getCancellationAutoTable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        OperationClass operation = new OperationClass();

        //New
        string LeaveStatus = string.Format(@"case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus,

case when a.IsActive=0 and PrincipalApprovoed=0 and PresidentStatus is null then 'Approved by Principal' 
when a.IsActive=2 and PrincipalApprovoed=2 then 'Cancelled by Principal'

when a.IsActive=1 and HodApprovoed=1 then 'Pending At HOD' 
when a.IsActive=2 and HodApprovoed=2 then 'Cancelled by HOD' 
when a.IsActive=3 and HodApprovoed=0 then 'Approved by HOD' 

when a.IsActive=0 and PresidentStatus=0 then 'Approved by President/DA'
when a.IsActive=2 and PresidentStatus=2 then 'Cancelled by President/DA' 

when a.IsActive=4 then 'Recommended To President/D.A' 
when a.IsActive=2 and isnull(HodApprovoed,0)!=2 and isnull(PrincipalApprovoed,0)!=2 and isnull(PresidentStatus,0)!=2 then 'Cancelled by Self' 

end as LeaveFinalStatus
");


        //        string selectLeaveDetails = string.Format(@"Select StaffID,c.LeaveType,LeaveFrom,LeaveTill,isnull(ApprovedFrom,'- -')ApprovedFrom,
        //isnull(ApprovedTill,'- -')ApprovedTill,Convert(varchar(10),c.CreatedOn,103) as CancellationAppliedDate,Reason,
        //Convert(varchar(10),c.RequestFrom,103) as CancellationAppliedFrom,Convert(varchar(10),c.RequestTill,103) as CancellationAppliedTill,
        //case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus
        //from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b,tbl_HRCancelRequest c
        //where a.StaffID=b.id and c.LeaveReqID=a.ID and StaffID='{0}' and Acadmic_year={1} ", HttpContext.Current.Session["StaffID"], HttpContext.Current.Session["Year"]);

        string selectLeaveDetails = string.Format(@"Select StaffID,c.LeaveType,LeaveFrom,LeaveTill,isnull(ApprovedFrom,'- -')ApprovedFrom,
isnull(ApprovedTill,'- -')ApprovedTill,Convert(varchar(10),c.CreatedOn,103) as CancellationAppliedDate,Reason,
Convert(varchar(10),c.RequestFrom,103) as CancellationAppliedFrom,Convert(varchar(10),c.RequestTill,103) as CancellationAppliedTill,
case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus,{2}
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b,tbl_HRCancelRequest c
where a.StaffID=b.id and c.LeaveReqID=a.ID and StaffID='{0}' and Acadmic_year={1} ",
HttpContext.Current.Session["StaffID"], HttpContext.Current.Session["Year"], LeaveStatus);


        DataTable dt = operation.GetTable4Command(selectLeaveDetails);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.MotherName = Convert.ToString(row["LeaveType"]);

                business.FatherMail = Convert.ToString(row["LeaveFrom"]);
                business.MotherMail = Convert.ToString(row["LeaveTill"]);


                if (Convert.ToString(row["LeaveFinalStatus"]) != "Cancelled by Self")
                {
                    business.Date = Convert.ToString(row["ApprovedFrom"]);
                    business.Datenew = Convert.ToString(row["ApprovedTill"]);
                }
                else {
                    business.Date = "--";
                    business.Datenew = "--";
                }

                business.CreatedDate = Convert.ToString(row["CancellationAppliedDate"]);
                business.Address = Convert.ToString(row["Reason"]);
                business.FilledDate = Convert.ToString(row["CancellationAppliedFrom"]);
                business.DueDate = Convert.ToString(row["CancellationAppliedTill"]);

                if (Convert.ToString(row["LeaveFinalStatus"]) != "Cancelled by Self")
                {
                    business.Author = Convert.ToString(row["ActiveStatus"]);
                }
                else
                {
                    business.Author = "Cancelled by Self (Reapply in case of Partial Cancellation)";
                }


                ilist.Add(business);
            }
        }

        return ilist;
    }


    #region OLD Cancellation Table Code
    
//    [WebMethod]
//    public static IList<BusinessEntities> getCancellationAutoTable()
//    {
//        List<BusinessEntities> ilist = new List<BusinessEntities>();

//        OperationClass operation = new OperationClass();

//        string selectLeaveDetails = string.Format(@"Select StaffID,c.LeaveType,LeaveFrom,LeaveTill,isnull(ApprovedFrom,'- -')ApprovedFrom,
//        isnull(ApprovedTill,'- -')ApprovedTill,Convert(varchar(10),c.CreatedOn,103) as CancellationAppliedDate,Reason,
//        Convert(varchar(10),c.RequestFrom,103) as CancellationAppliedFrom,Convert(varchar(10),c.RequestTill,103) as CancellationAppliedTill,
//        case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus
//        from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b,tbl_HRCancelRequest c
//        where a.StaffID=b.id and c.LeaveReqID=a.ID and StaffID='{0}' and Acadmic_year={1} ", HttpContext.Current.Session["StaffID"], HttpContext.Current.Session["Year"]);

//        DataTable dt = operation.GetTable4Command(selectLeaveDetails);
//        if (dt.Rows.Count > 0)
//        {
//            foreach (DataRow row in dt.Rows)
//            {
//                BusinessEntities business = new BusinessEntities();
//                business.MotherName = Convert.ToString(row["LeaveType"]);

//                business.FatherMail = Convert.ToString(row["LeaveFrom"]);
//                business.MotherMail = Convert.ToString(row["LeaveTill"]);
//                business.Date = Convert.ToString(row["ApprovedFrom"]);
//                business.Datenew = Convert.ToString(row["ApprovedTill"]);


//                business.CreatedDate = Convert.ToString(row["CancellationAppliedDate"]);
//                business.Address = Convert.ToString(row["Reason"]);
//                business.FilledDate = Convert.ToString(row["CancellationAppliedFrom"]);
//                business.DueDate = Convert.ToString(row["CancellationAppliedTill"]);
//                business.Author = Convert.ToString(row["ActiveStatus"]);


//                ilist.Add(business);
//            }
//        }

//        return ilist;
//    }
    
    #endregion OLD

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

    //For Cancellatin Form
    [WebMethod]
    public static string GetDataForCancellation(string ID)
    {
        string strResult = "";
        OperationClass operation=new OperationClass();

        string selectStatement = string.Format(@"Select LeaveFrom,LeaveTill,ApprovedFrom,ApprovedTill,IsActive from tbl_HRAppliedLeave where ID='{0}' and
Acadmic_Year='{1}' ",
            ID, HttpContext.Current.Session["Year"]);
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}