using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;

public partial class HR_LeaveInMonthReport : System.Web.UI.Page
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
    public static IList<BusinessEntities> GetStaffListLoad()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();      
        string query = string.Format(@"Select b.ID,b.Name,Convert(varchar,HODDate,103) as Date,HODDate,
Upper(b.Department)Department,b.Post,a.LeaveType,a.ApprovedFrom,a.ApprovedTill,a.ApprovedDays
,ApprovedBy=isnull((Select distinct FirstName from tblUserDetail where Convert(varchar,UserId)=Convert(varchar,HOD_ID)),'-'),isnull(MessageHOD,'-')MessageHOD
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b where a.StaffID=b.ID
and isnull(a.isActive,0)=3  and b.ID not in (Select distinct Staff_ID from tbl_HRStaffnew where 
isnull(isActive,0)=3 and isnull(iscancelled,0)=0) order by Name,HODDate,(Convert(datetime,a.ApprovedFrom,105)) ");

        DataTable dt = operation.GetTable4Command(query);
        HttpContext.Current.Session["Approveddt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.StudentCode = Convert.ToString(row["ID"]);
                bs.Date = Convert.ToString(row["Date"]);
                bs.Name = Convert.ToString(row["Name"]);
                bs.GroupName = Convert.ToString(row["Department"]);
                bs.GroupMemberName = Convert.ToString(row["Post"]);
                bs.Subject = Convert.ToString(row["LeaveType"]);
                bs.subject1 = Convert.ToString(row["ApprovedFrom"]);
                bs.subject2 = Convert.ToString(row["ApprovedTill"]);
                bs.subject3 = Convert.ToString(row["ApprovedDays"]);
                bs.subject4 = Convert.ToString(row["ApprovedBy"]);
                bs.subject5 = Convert.ToString(row["MessageHOD"]);
                ilist.Add(bs);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static IList<BusinessEntities> GetStaffList(string StartDate, string EndDate, string Department, string Post, string StaffID, string Leave)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";

        DateTime datestart = DateTime.Now;
        DateTime dateend = DateTime.Now;

        datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        StartDate = datestart.ToString("MM/dd/yyyy");
        dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        EndDate = dateend.ToString("MM/dd/yyyy");

        condition += " and DateDiff(d,COnvert(varchar(10),(Convert(datetime,a.ApprovedFrom,105)),101),'" + StartDate + "')<=0 and DateDiff(d,COnvert(varchar(10),(Convert(datetime,a.ApprovedTill,105)),101),'" + EndDate + "')>=0 ";

        if (Department.ToUpper() != "YYY") 
        {
            condition += " and b.Department='"+Department+"' ";
        }
        if (Post.ToUpper() != "YYY")
        {
            condition += " and b.Post='" + Post + "' ";
        }
        if (StaffID.ToUpper() != "YYY")
        {
            condition += " and b.ID='" + StaffID + "' ";
        }
        if (Leave.ToUpper() != "YYY")
        {
            condition += " and a.LeaveType='" + Leave + "' ";
        }

        string query = string.Format(@"Select b.ID,b.Name,Convert(varchar,HODDate,103) as Date,HODDate,
Upper(b.Department)Department,b.Post,a.LeaveType,a.ApprovedFrom,a.ApprovedTill,a.ApprovedDays
,ApprovedBy=isnull((Select distinct FirstName from tblUserDetail where Convert(varchar,UserId)=Convert(varchar,HOD_ID)),'-'),isnull(MessageHOD,'-')MessageHOD
from tbl_HRAppliedLeave a,tbl_HRInterviewMasternew b where a.StaffID=b.ID
and isnull(a.isActive,0)=3  and b.ID not in (Select distinct Staff_ID from tbl_HRStaffnew where isnull(isActive,0)=3 and isnull(iscancelled,0)=0)
{0} order by Name,HODDate,(Convert(datetime,a.ApprovedFrom,105)) ", condition);

        DataTable dt = operation.GetTable4Command(query);
        HttpContext.Current.Session["Approveddt"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach(DataRow row in dt.Rows)
            {
            BusinessEntities bs = new BusinessEntities();
            bs.StudentCode = Convert.ToString(row["ID"]);
            bs.Date = Convert.ToString(row["Date"]);
            bs.Name = Convert.ToString(row["Name"]);
            bs.GroupName = Convert.ToString(row["Department"]);
            bs.GroupMemberName = Convert.ToString(row["Post"]);
            bs.Subject = Convert.ToString(row["LeaveType"]);
            bs.subject1 = Convert.ToString(row["ApprovedFrom"]);
            bs.subject2 = Convert.ToString(row["ApprovedTill"]);
            bs.subject3 = Convert.ToString(row["ApprovedDays"]);
            bs.subject4 = Convert.ToString(row["ApprovedBy"]);
            bs.subject5 = Convert.ToString(row["MessageHOD"]);
                ilist.Add(bs);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string StartDate, string EndDate)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["Approveddt"];
        CreateHTML(dt, StartDate, EndDate);
    }

    public static void CreateHTML(DataTable dt, string StartDate, string EndDate) 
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
            sb.Append("<tr>");
            sb.Append("<td colspan='12' style='align:center;text-align:center;'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td colspan='12' style='align:center;text-align:center;font-weight:bold'>Approved Leave Details Between " + StartDate + " - " + EndDate + " </td>");
            sb.Append("</tr>");

            sb.Append("<tr style='text-align:center;font-weight:bold;'>");
            sb.Append("<td>Sr No</td>");
            sb.Append("<td>Date</td>");
            sb.Append("<td>Staff ID</td>");
            sb.Append("<td>Staff Name</td>");            
            sb.Append("<td>Designation</td>");
            sb.Append("<td>Leave Type</td>");
            sb.Append("<td>Approved From</td>");
            sb.Append("<td>Approved Till</td>");
            sb.Append("<td>Approved Days</td>");
            sb.Append("<td>Approved By</td>");
            sb.Append("<td>Approved Reason</td>");
            sb.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append("<tr>");
                sb.Append("<td>" + (i + 1) + "</td>");
                sb.Append("<td>" + dt.Rows[i]["Date"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["ID"] + "</td>");                
                sb.Append("<td>" + dt.Rows[i]["Name"] + "</td>");                
                sb.Append("<td>" + dt.Rows[i]["Post"] + "</td>");
                sb.Append("<td style='text-align:center;'>" + dt.Rows[i]["LeaveType"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["ApprovedFrom"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["ApprovedTill"] + "</td>");
                sb.Append("<td style='text-align:center;'>" + dt.Rows[i]["ApprovedDays"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["ApprovedBy"] + "</td>");
                sb.Append("<td>" + dt.Rows[i]["MessageHOD"] + "</td>");
                //sb.Append("<td></td>");
                sb.Append("</tr>");
            }

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/ApprovedLeaveDetails.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/ApprovedLeaveDetails.html"), false))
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