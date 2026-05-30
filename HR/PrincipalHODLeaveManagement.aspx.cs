using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_PrincipalHODLeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

    }

    [WebMethod]
    public static IList<BusinessEntities> GetData(string Radioval)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "";
      //  string AdjustmentName = "";

        OperationClass operation = new OperationClass();
        try
        {
        if (Radioval == "0")
        {
            if (HttpContext.Current.Session["GroupName"].ToString().ToLower() == "principals office")
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='1'  and HodApprovoed=1 and PrincipalApprovoed=1 ");
                // and StaffType='TEACHING'
            }
            else
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='1'  and HodApprovoed=1 and PrincipalApprovoed=1 ");
                // and StaffType='NON-TEACHING'

            }

        }
        else if (Radioval == "1")
        {
            if (HttpContext.Current.Session["GroupName"].ToString().ToLower() == "principals office")
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -'  end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='3'  and HodApprovoed=0 and PrincipalApprovoed=1 ");
            }
            else
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -'  end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='3'  and HodApprovoed=0 and PrincipalApprovoed=1 ");

            }

        }
        else if (Radioval == "2")
        {
            if (HttpContext.Current.Session["GroupName"].ToString().ToLower() == "principals office")
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -'  end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='2'   ");
            }
            else
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -'  end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID and a.IsActive='2' ");
            }
        }
        else if (Radioval == "3")
        {
            if (HttpContext.Current.Session["GroupName"].ToString().ToLower() == "principals office")
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -'  end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID  ");
            }
            else
            {
                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Cancelled' when a.IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus,
case when PreviousBalLeave='null' then '0'  when PreviousBalLeave is null then '0' else PreviousBalLeave end PreviousBalLeave1
from tbl_HRAppliedLeave a,tbl_HRstaffnew b
where a.StaffID=b.Staff_ID  ");
            }
        }

      
        

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                string AdjustmentName = "";
                BusinessEntities business = new BusinessEntities();
                if (row["AdjustmentID"].ToString() != "null")
                {
                    AdjustmentName = operation.ExecuteScalar4Command(string.Format(@"Select Name AdjustName from tbl_HRAppliedLeave a,tbl_HRstaffnew b 
where a.AdjustmentID=b.staff_id and b.staff_id='{0}' ", row["AdjustmentID"]));
                }
                if (AdjustmentName == "")
                {
                    AdjustmentName = "- -";
                }
                
                if (Convert.ToString(row["LeaveType"]) == "EL" && Convert.ToInt32(row["PreviousBalLeave1"] == "" ? "0" : row["PreviousBalLeave1"] == "null" ? "0" : row["PreviousBalLeave1"] == DBNull.Value ? "0" : row["PreviousBalLeave1"]) < 7)
                {
                    business.StudentCode = Convert.ToString(row["StaffID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                    business.Date = Convert.ToString(row["LeaveFrom"]);
                    business.Datenew = Convert.ToString(row["LeaveTill"]);
                    business.MotherName = Convert.ToString(row["LeaveType"]);
                    business.FatherName = Convert.ToString(row["ActiveStatus"]);
                    business.Applicant = Convert.ToString(row["ID"]);

                    business.FatherMail = AdjustmentName;
                    business.MotherMail = Convert.ToString(row["TextAdjustmentStatus"]);
                    ilist.Add(business);
                }
                else if (Convert.ToString(row["LeaveType"]) != "EL")
                {
                    business.StudentCode = Convert.ToString(row["StaffID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                    business.Date = Convert.ToString(row["LeaveFrom"]);
                    business.Datenew = Convert.ToString(row["LeaveTill"]);
                    business.MotherName = Convert.ToString(row["LeaveType"]);
                    business.FatherName = Convert.ToString(row["ActiveStatus"]);
                    business.Applicant = Convert.ToString(row["ID"]);

                    business.FatherMail = AdjustmentName;
                    business.MotherMail = Convert.ToString(row["TextAdjustmentStatus"]);
                    ilist.Add(business);
                } 

                
            }
        }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static string getAppliedData(string Type, string ID)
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
Name,LeaveType,LeaveFrom,LeaveTill,upper(Message) Message,ApprovedFrom,ApprovedTill,upper(MessageHOD) MessageHOD, upper(MessagePrincipal) MessagePrincipal,b.id as RequestID,b.StaffID as StaffID,b.IsActive 
from tbl_HRstaffnew a,tbl_HRAppliedLeave b,tbl_HRLeave c 
where c.StaffID=b.StaffID and b.StaffID=a.Staff_ID and b.ID='{0}' and c.StaffID='{1}' ", ID, dt.Rows[0]["StaffID"]);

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
        //ISActive 0==Granted 1==Applied && 2==Canceled
        string strResult = "";

        string SelectStatement = "", SelectStatement1 = "";

        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        if (Type == "UpdateGrant")
        {
            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(ApproveDays);
            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(ApproveDays);
            int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) + Convert.ToInt32(ApproveDays);
            int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) + Convert.ToInt32(ApproveDays);

            if (BalLeave >= 0)
            {
                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
                strResult = operation.ExecuteScalar4Command(UpdateStatement);
            }
            else
            {
                strResult = "-10";
            }

            if (strResult == "100")
            {
                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=0,PrincipalApprovoed=0,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',ApprovedFrom='{2}',ApprovedTill='{3}',ApprovedDays='{4}',MessagePrincipal='{5}',ViewStatus=1 where ID='{0}' Select 100 end else begin select -100 end",
ReqID, HttpContext.Current.Session["UserID"].ToString(), ApproveFrom, ApproveTill, ApproveDays, Message);

                strResult = operation.ExecuteScalar4Command(Update);
            }

        }
        else if (Type == "UpdateRevoke")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled
            try
            {
                SelectStatement = string.Format(@"Select StaffID,isnull(ApprovedDays,0)as ApprovedDays,LeaveType,IsActive from tbl_HRAppliedLeave where ID='{0}'", ReqID);
                dt = operation.GetTable4Command(SelectStatement);

                string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

                if (dt.Rows[0]["LeaveType"].ToString() == "0")
                {
                    SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
                    DataTable dt1 = operation.GetTable4Command(SelectStatement1);

                    int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
                    int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
                    int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
                    int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

                    if (TotoalGranted < 0 || BalTotoalGranted < 0)
                    {
                        strResult = "-10";
                    }

                    if (strResult == "100")
                    {
                        string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                            dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);

                        strResult = operation.ExecuteScalar4Command(UpdateStatement);
                    }
                }
                else
                {
                    strResult = "100";
                }
                if (strResult == "100")
                {
                    string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,PrincipalApprovoed=2,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',MessagePrincipal='{2}',ViewStatus=1 where ID='{0}' Select 200 end else begin select -200 end",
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



}