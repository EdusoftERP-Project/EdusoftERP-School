using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_LeaveCancellation : System.Web.UI.Page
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
        //ISActive 0==Granted Cancellation 1==Applied cancallation && 2==Canceled Cancellation

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "";


        OperationClass operation = new OperationClass();

        string Condition = "";

        if (Radioval == "0")
        {
            Condition += "and c.IsActive=1";
        }
        else if (Radioval == "2")
        {
            Condition += "and c.IsActive=0";
        }

        //if (HttpContext.Current.Session["GroupName"].ToString() == "Principal")
        if (HttpContext.Current.Session["GroupName"].ToString().ToLower() == "principals office")
        {
            Condition += "and StaffType='TEACHING' ";
        }
        else
        {
            Condition += "and StaffType='NON-TEACHING' ";
        }

        selectStatement = string.Format(@"Select c.*,Convert(varchar(10),c.CreatedOn,103) as AppliedDate,Name,isnull(ApprovedFrom,'- -')ApprovedFrom,isnull(ApprovedTill,'- -')ApprovedTill,StaffID,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Canceled' when c.IsActive=3 then 'Approved By HOD' end as LeaveStatus,
case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus
from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b,tbl_HRCancelRequest c
where a.StaffID=b.id and c.LeaveReqID=a.ID {0}", Condition);
         


        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();

                business.StudentCode = Convert.ToString(row["StaffID"]);
                business.Name = Convert.ToString(row["Name"]);
                business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                business.Date = Convert.ToString(row["ApprovedFrom"]);
                business.Datenew = Convert.ToString(row["ApprovedTill"]);
                business.MotherName = Convert.ToString(row["LeaveType"]);
                business.FatherName = Convert.ToString(row["LeaveStatus"]);
                business.FatherMail = Convert.ToString(row["ActiveStatus"]);
               // business.Applicant = Convert.ToString(row["ID"]);
                business.Applicant = Convert.ToString(row["LeaveReqID"]);
                ilist.Add(business);
            }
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

            string selectLeaveDetails = string.Format(@"Select c.*,Convert(varchar(10),c.CreatedOn,103) as AppliedDate,Name,isnull(ApprovedFrom,'- -')ApprovedFrom,isnull(ApprovedTill,'- -')ApprovedTill,
a.StaffID,EL,CL,ML,SL,DL,OL,TotalLeave,BalEL,BalCL,BalML,BalSL,BalDL,BalOL,BalTotalLeave,
case when a.IsActive=0 then 'Granted' when a.IsActive=1 then 'Applied' when a.IsActive=2 then 'Canceled' when c.IsActive=3 then 'Approved By HOD' end as LeaveStatus,
case when c.IsActive=0 then 'Approved' when c.IsActive=1 then 'Applied' when c.IsActive=2 then 'Canceled' end as ActiveStatus
from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b,tbl_HRCancelRequest c,tbl_HRLeave d
where a.StaffID=b.id and c.LeaveReqID=a.ID and a.StaffID=d.StaffID and LeaveReqID={0}", ID);
       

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
            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType,IsActive from tbl_HRAppliedLeave where ID='{0}'", ReqID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

            if (dt.Rows[0]["IsActive"].ToString() == "0")
            {
                SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
                DataTable dt1 = operation.GetTable4Command(SelectStatement1);

                int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(ApproveDays);
                int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(ApproveDays);
                int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(ApproveDays);
                int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(ApproveDays);

                if (TotoalGranted < 0)
                {
                    TotoalGranted = 0;
                }
                if (BalTotoalGranted < 0)
                {
                    BalTotoalGranted = 0;
                }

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
            }
            else
            {
                strResult = "100";
            }
                if (strResult == "100")
                {
                    string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,ModifiedBy='{1}',
ModifiedOn=getDate() where ID='{0}' Select 100 end else begin select -100 end",
    ReqID, HttpContext.Current.Session["UserID"].ToString());

                    strResult = operation.ExecuteScalar4Command(Update);
                }

                if (strResult == "100")
                {
                    string Update = string.Format(@"if exists(Select * from tbl_HRCancelRequest where LeaveReqID='{0}')begin Update tbl_HRCancelRequest set IsActive=0,
ModifiedBy='{1}',ModifiedOn=getDate(),Message='{2}',CanceledFrom='{3}',CanceledTill='{4}',CanceledDays='{5}' where LeaveReqID='{0}' Select 100 end else begin select -100 end",
    ReqID, HttpContext.Current.Session["UserID"].ToString(), Message, ApproveFrom, ApproveTill, ApproveDays);

                    strResult = operation.ExecuteScalar4Command(Update);
                }           

        }
        else if (Type == "UpdateRevoke")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled
            string Update = string.Format(@"if exists(Select * from tbl_HRCancelRequest where LeaveReqID='{0}')begin Update tbl_HRCancelRequest set IsActive=2,
ModifiedBy='{1}',ModifiedOn=getDate(),Message='{2}' where LeaveReqID='{0}' Select 100 end else begin select -100 end",
 ReqID, HttpContext.Current.Session["UserID"].ToString(), Message);

            strResult = operation.ExecuteScalar4Command(Update);
            
        }
        return strResult;
    }



}