using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;

public partial class HR_StaffLeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static IList<BusinessEntities> GetData(string Radioval)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "", AdjustmentName="";
        

        OperationClass operation = new OperationClass();
        string Condition = "";
        string StaffType = string.Format(@"Select StaffType from tblUserDetail where userid={0} ", HttpContext.Current.Session["UserID"]);
        StaffType = operation.ExecuteScalar4Command(StaffType);

        //Condition += "and StaffType='" + StaffType + "'";

        string Department = string.Format(@" Select GroupName from tblWorkGroupMaster a,tblUserDetail b where a.groupId=b.groupID and b.userid={0} ", HttpContext.Current.Session["UserID"]);
        Department = operation.ExecuteScalar4Command(Department);
        //Condition += "and Department='" + Department + "'";

        Condition += "and a.ID not in (Select distinct LeaveReqID from tbl_HRCancelRequest)";


        Condition += " and b.ID not in (Select Staff_ID from tbl_HRStaffnew where isActive=0)";

        string AdjustNameForPrint = "(Select Name from tbl_HRInterviewMasternew where ID=AdjustmentID)AdjustmentName";

        string OrderBy = " order by LeaveType,a.ID";


        if (Radioval == "1")
        {
            selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,{1}
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b
where a.StaffID=b.id and a.IsActive='1' and HodApprovoed=1 and PrincipalApprovoed=1 {0} {2}", Condition, AdjustNameForPrint, OrderBy);

        }
        else if (Radioval == "2")
        {
            selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,{1}
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b
where a.StaffID=b.id and a.IsActive!='1' {0} {2}", Condition, AdjustNameForPrint, OrderBy);

        }
       

        DataTable dt = operation.GetTable4Command(selectStatement);
        HttpContext.Current.Session["printdt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();

                AdjustmentName = operation.ExecuteScalar4Command(string.Format(@"Select Name AdjustName from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b 
where a.AdjustmentID=b.id and b.ID='{0}' ", row["AdjustmentID"]));
                if (AdjustmentName == "")
                {
                    AdjustmentName = "- -";
                }

                business.StudentCode = Convert.ToString(row["StaffID"]);
                business.Name = Convert.ToString(row["Name"]);
                business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                business.Date = Convert.ToString(row["LeaveFrom"]);
                business.Datenew = Convert.ToString(row["LeaveTill"]);
                business.MotherName = Convert.ToString(row["LeaveType"]);
                business.FatherName = Convert.ToString(row["ActiveStatus"]);
                business.Applicant = Convert.ToString(row["ID"]);

                business.FatherMail = AdjustmentName;
                business.MotherMail = Convert.ToString(row["Message"]);

                ilist.Add(business);
            }
        }

        return ilist;
    }



    [WebMethod]
    public static string getAppliedData(string Type,string ID)
    {
        string strResult = "";
        string selectStatement = "";

        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        try
        {
            selectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ID);
            dt = operation.GetTable4Command(selectStatement);


            string selectLeaveDetails = string.Format(@"Select EL,CL,ML,SL,DL,OL,TotalLeave,BalEL,BalCL,BalML,BalSL,BalDL,BalOL,BalTotalLeave,
a.Name,LeaveType,LeaveFrom,LeaveTill,isnull(ApprovedFrom,'- -')ApprovedFrom,isnull(ApprovedTill,'- -')ApprovedTill,Message,b.id as RequestID,b.StaffID as StaffID,b.Days,
MessageHOD,case when HODApprovoed=0 then 'APPROVED' when HODApprovoed=2 then 'CANCELLED' else 'PENDING' end HODStatus,isnull((Convert(varchar,HODDate,100)),'- -') LabelHOD  
from tbl_HRInterviewMasternew a,tbl_HRAppliedLeave b,tbl_HRLeave c 
where c.StaffID=b.StaffID and b.StaffID=a.id and b.ID='{0}' and c.StaffID='{1}' ", ID, dt.Rows[0]["StaffID"]);

            DataTable dtmain = operation.GetTable4Command(selectLeaveDetails);

            strResult = operation.ConvertDataTableTojSonString(dtmain);
        }
        catch (Exception acc)
        {
        }
        return strResult;
    }

   
    [WebMethod]
    public static string getAdjusting(string Type, string ID) 
    {
        string strResult = "";
        string selectStatement = "";

        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        try
        {
            selectStatement = string.Format(@"Select AdjustmentID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ID);
            dt = operation.GetTable4Command(selectStatement);


            string selectLeaveDetails = string.Format(@"Select a.Name,AdjustmentID,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' end as AdjustmentStatus
from tbl_HRInterviewMasternew a,tbl_HRAppliedLeave b
where b.AdjustmentID=a.id and b.ID='{0}' and b.AdjustmentID='{1}' ", ID, dt.Rows[0]["AdjustmentID"]);

            DataTable dtmain = operation.GetTable4Command(selectLeaveDetails);

            strResult = operation.ConvertDataTableTojSonString(dtmain);
        }
        catch (Exception acc)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static string UpdateData(string Type, string ApproveFrom, string ApproveTill, string Message, string ReqID, string ApproveDays)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal
        string strResult = "";

        string SelectStatement = "", SelectStatement1 = "";

        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        if (Type == "UpdateGrant")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal

            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();
            if(LeaveType== "BalPL")
            {
                LeaveType = "BalEL";
            }
            if (LeaveType == "BalML")
            {
                LeaveType = "BalDL";
            }

            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(ApproveDays);
            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(ApproveDays);
            int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) + Convert.ToInt32(ApproveDays);
            int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) + Convert.ToInt32(ApproveDays);

            if (BalLeave >= 0)
            {
                //Rights Has been Transferd To Principal

                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
                strResult = operation.ExecuteScalar4Command(UpdateStatement);

                strResult = "100";
            }
            else
            {
                strResult = "-10";
            }

            if (strResult == "100")
            {
                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=3,HodApprovoed=0,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',ApprovedFrom='{2}',ApprovedTill='{3}',ApprovedDays='{4}',MessageHOD='{5}',HODDate=getDate(),HOD_ID='{1}' where ID='{0}' Select 100 end else begin select -100 end",
ReqID, HttpContext.Current.Session["UserID"].ToString(), ApproveFrom, ApproveTill, ApproveDays, Message);

                strResult = operation.ExecuteScalar4Command(Update);
            }

        }
        else if (Type == "UpdateRevoke")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal
            try
            {
                SelectStatement = string.Format(@"Select StaffID,isnull(ApprovedDays,0)as ApprovedDays,LeaveType,IsActive from tbl_HRAppliedLeave where ID='{0}'", ReqID);
                dt = operation.GetTable4Command(SelectStatement);

                string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();
                strResult = "100";
               
                #region Rights Shifted to Principal
                //if (dt.Rows[0]["IsActive"].ToString() == "0")
                //{
                //        SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
                //    DataTable dt1 = operation.GetTable4Command(SelectStatement1);

                //    int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
                //    int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
                //    int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
                //    int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

                //    if (TotoalGranted < 0)
                //    {
                //        TotoalGranted = 0;
                //    }
                //    if (BalTotoalGranted < 0)
                //    {
                //        BalTotoalGranted = 0;
                //    }

                //    string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                //        dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);

                //    strResult = operation.ExecuteScalar4Command(UpdateStatement);
                //}
                //else
                //{
                //    strResult = "100";
                //}
                #endregion Rights Shifted to Principal
                
                if (strResult == "100")
                {
                    string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,HodApprovoed=2,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',MessageHOD='{2}',HODDate=getDate(),HOD_ID='{1}' where ID='{0}' Select 200 end else begin select -200 end",
    ReqID, HttpContext.Current.Session["UserID"].ToString(), Message);

                    strResult = operation.ExecuteScalar4Command(Update);
                }
            }
            catch (Exception acc)
            {
            }
        }
        return strResult;
    }


    #region of old UpdateLeave
//     [WebMethod]
//    public static string UpdateData(string Type, string ApproveFrom, string ApproveTill, string Message, string ReqID, string ApproveDays)
//    {
//        //ISActive 0==Granted 1==Applied && 2==Canceled
//        string strResult = "";

//        string SelectStatement = "", SelectStatement1 = "";

//        DataTable dt = new DataTable();
//        OperationClass operation = new OperationClass();

//        if (Type == "UpdateGrant")
//        {
//            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
//            dt = operation.GetTable4Command(SelectStatement);

//            string LeaveType = "Bal"+dt.Rows[0]["LeaveType"].ToString();

//            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
//            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

//            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(ApproveDays);
//            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(ApproveDays);
//            int TotoalGranted=Convert.ToInt32(dt1.Rows[0][3]) + Convert.ToInt32(ApproveDays);
//            int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) + Convert.ToInt32(ApproveDays);

//            if (BalLeave >= 0)
//            {
//                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
//                dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
//                strResult = operation.ExecuteScalar4Command(UpdateStatement);
//            }
//            else
//            {
//                strResult = "-10";
//            }

//            if (strResult == "100")
//            {
//                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=0,ModifiedBy='{1}',
//ModifiedOn=getDate(),ApprovedBy='{1}',ApprovedFrom='{2}',ApprovedTill='{3}',ApprovedDays='{4}',MessageHOD='{5}',ViewStatus=1 where ID='{0}' Select 100 end else begin select -100 end",
//ReqID, HttpContext.Current.Session["UserID"].ToString(), ApproveFrom, ApproveTill, ApproveDays, Message);

//                strResult = operation.ExecuteScalar4Command(Update);
//            }

//        }
//        else if (Type == "UpdateRevoke")
//         {
//             //ISActive 0==Granted 1==Applied && 2==Canceled
//             try
//             {
//                 SelectStatement = string.Format(@"Select StaffID,isnull(ApprovedDays,0)as ApprovedDays,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
//                 dt = operation.GetTable4Command(SelectStatement);

//                 string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

//                 SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
//                 DataTable dt1 = operation.GetTable4Command(SelectStatement1);

//                 int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
//                 int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
//                 int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
//                 int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

//                 string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
//                     dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);

//                 strResult = operation.ExecuteScalar4Command(UpdateStatement);

//                 if (strResult == "100")
//                 {
//                     string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,ModifiedBy='{1}',
//ModifiedOn=getDate(),ApprovedBy='{1}',MessageHOD='{2}',ViewStatus=1 where ID='{0}' Select 200 end else begin select -200 end",
//     ReqID, HttpContext.Current.Session["UserID"].ToString(),Message);

//                     strResult = operation.ExecuteScalar4Command(Update);
//                 }
//             }
//             catch (Exception acc)
//             {
//             }
//         }
//        return strResult;
//        }
   #endregion of old update leave


    //[WebMethod]
    //public static string RevokeLeave(string Type, string ReqID)
    //{
    //    string strResult = "";

    //    string SelectStatement = "", SelectStatement1 = "";

    //    DataTable dt = new DataTable();
    //    OperationClass operation = new OperationClass();

    //    try
    //    {
    //        SelectStatement = string.Format(@"Select StaffID,ApprovedDays,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
    //        dt = operation.GetTable4Command(SelectStatement);

    //        string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

    //        SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
    //        DataTable dt1 = operation.GetTable4Command(SelectStatement1);

    //        int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
    //        int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
    //        int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
    //        int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

    //        string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
    //            dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
            
    //        strResult = operation.ExecuteScalar4Command(UpdateStatement);
    //    }
    //    catch(Exception acc)
    //    {
    //    }
    //    return strResult;
    //}



    [WebMethod]
    public static IList<BusinessEntities> GetDataDateWise(string Radioval, string StartDate, string EndDate) 
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "", AdjustmentName = "";


        OperationClass operation = new OperationClass();

        string Condition = "";
        string StaffType = string.Format(@"Select StaffType from tblUserDetail where userid={0} ", HttpContext.Current.Session["UserID"]);
        StaffType = operation.ExecuteScalar4Command(StaffType);

        //Condition += " and StaffType='" + StaffType + "'";

        string Department = string.Format(@" Select GroupName from tblWorkGroupMaster a,tblUserDetail b where a.groupId=b.groupID and b.userid={0} ", HttpContext.Current.Session["UserID"]);
        Department = operation.ExecuteScalar4Command(Department);
        //Condition += " and Department='" + Department + "'";

        Condition += " and a.ID not in (Select distinct LeaveReqID from tbl_HRCancelRequest)";

        Condition += " and b.ID not in (Select Staff_ID from tbl_HRStaffnew where isActive=0)";

        DateTime datestart = DateTime.Now;
        DateTime dateend = DateTime.Now;

        datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        StartDate = datestart.ToString("MM/dd/yyyy");
        dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        EndDate = dateend.ToString("MM/dd/yyyy");

        Condition += " and DateDiff(d,COnvert(varchar(10),a.CreatedOn,101),'" + StartDate + "')<=0 and DateDiff(d,COnvert(varchar(10),a.CreatedOn,101),'" + EndDate + "')>=0 ";

        string AdjustNameForPrint = "(Select Name from tbl_HRInterviewMasternew where ID=AdjustmentID)AdjustmentName";

        string OrderBy = " order by LeaveType,a.ID";

        if (Radioval == "1")
        {
            selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,{1}
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b
where a.StaffID=b.id and a.IsActive='1' and HodApprovoed=1 and PrincipalApprovoed=1 {0} {2}", Condition, AdjustNameForPrint, OrderBy);

        }
        else if (Radioval == "2")
        {
            selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,{1}
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b
where a.StaffID=b.id and a.IsActive!='1' {0} {2} ", Condition, AdjustNameForPrint, OrderBy);

        }


        DataTable dt = operation.GetTable4Command(selectStatement);
        HttpContext.Current.Session["printdt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();

                AdjustmentName = operation.ExecuteScalar4Command(string.Format(@"Select Name AdjustName from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b 
where a.AdjustmentID=b.id and b.ID='{0}' ", row["AdjustmentID"]));
                if (AdjustmentName == "")
                {
                    AdjustmentName = "- -";
                }

                business.StudentCode = Convert.ToString(row["StaffID"]);
                business.Name = Convert.ToString(row["Name"]);
                business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                business.Date = Convert.ToString(row["LeaveFrom"]);
                business.Datenew = Convert.ToString(row["LeaveTill"]);
                business.MotherName = Convert.ToString(row["LeaveType"]);
                business.FatherName = Convert.ToString(row["ActiveStatus"]);
                business.Applicant = Convert.ToString(row["ID"]);

                business.FatherMail = AdjustmentName;
                business.MotherMail = Convert.ToString(row["Message"]);

                ilist.Add(business);
            }
        }

        return ilist;
    }


    [WebMethod]
    public static void ViewFile(string Radioval)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["printdt"];
        string RadioText = "";
        switch (Radioval)
        {
            case "1": RadioText = "PENDING";
                break;
            case "2": RadioText = "GRANTED/CANCELLED";
                break;

        }
        CreateHtml(dt, Radioval, RadioText);
    }


    public static void CreateHtml(DataTable dt, string radioval, string RadioText)
    {
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        try
        {
            DateTime printDate = DateTime.Now;
            string formattedDate = printDate.ToString("dd/MM/yyyy");


            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdright { border: solid 1px; border-right: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Book Antiqua; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<div align='center' style='width:100%;'>");

            //sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Calibri;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OEC COLLEGE LOGO.jpg")) + ")'>");
            sb.Append("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;'>");
            //sb.Append("<tr>");
            //sb.Append("<td colspan='10' style='align:center;text-align:center;'>" + orgdt.Rows[0]["TrustName"] + "</td>");
            //sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td colspan='10' style='align:center;text-align:center;'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td colspan='9' style='align:center;text-align:center;'>" + orgdt.Rows[0]["Address"] + "</td>");
            //sb.Append("</tr>");
            sb.Append("<tr>");
            //sb.Append("<td colspan='10' style='align:center;text-align:center;font-weight:bold'>Leave Details For: " + RadioText + "</td>");
            sb.Append("<td colspan='10' style='align:center;text-align:center;font-weight:bold'>Leave Details For: " + RadioText + " <br/> <span style='text-align:right;margin-left:60%;'> Printed On : " + formattedDate + " </span> </td>");
            sb.Append("</tr>");

            sb.Append("<tr style='text-align:center;font-weight:bold;'>");
            sb.Append("<td>Sr No</td>");
            sb.Append("<td>Staff Name</td>");
            sb.Append("<td>POST</td>");
            sb.Append("<td>Leave Type</td>");
            sb.Append("<td>Requested ON</td>");
            sb.Append("<td>Applied From</td>");
            sb.Append("<td>Applied Till</td>");
            sb.Append("<td>Adjusting With</td>");
            sb.Append("<td>Adjusting Status</td>");
            sb.Append("<td>Remark</td>");
            sb.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append("<tr>");
                sb.Append("<td>" + (i + 1) + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Name"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Post"] + "</td>");
                sb.Append("<td style='text-align:center;'>" + dt.Rows[i]["LeaveType"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["AppliedDate"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["LeaveFrom"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["LeaveTill"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["AdjustmentName"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["TextAdjustmentStatus"] + "</td>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
            }

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/LeaveDetailsHOD.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/LeaveDetailsHOD.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }

        }
        catch
        {
        }
    }
    



}