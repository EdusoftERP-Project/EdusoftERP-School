using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class HR_Payroll : System.Web.UI.Page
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
    public static IList<BusinessEntities> GetStaff(string Month, string post, string Date) 
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass operation = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();

            condition += "and Datepart(MM,AttendanceDate)='" + Month + "' ";

            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and Post='" + post + "'";
            }
          

            selectstatement = string.Format(@"SELECT distinct StaffAttendanceID from tbl_HRAttendance a,tbl_HRInterviewMaster b,tbl_HRStaff c 
where a.StaffAttendanceID=b.id and c.Staff_ID=b.id and c.IsActive='1' and StaffAttendanceID in ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and SalaryMonth='{2}') {0}", condition, HttpContext.Current.Session["year"], Month);
            DataTable dt1 = operation.GetTable4Command(selectstatement);

            if (dt1.Rows.Count > 0)
            {
                for (int z = 0; z < dt1.Rows.Count; z++)
                {
                    condition1 = "and StaffAttendanceID=" + dt1.Rows[z][0] + "";

                    selectstatement = string.Format(@"SELECT StaffAttendanceID,Upper(Name)Name,Upper(Post)Post,
(Select count(AttendanceDate) from tbl_HRAttendance a,tbl_HRInterviewMaster b where a.StaffAttendanceID=b.id {0} {1})as TotalDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='P' and a.StaffAttendanceID=b.id {0} {1} )as PresentDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='A' and a.StaffAttendanceID=b.id {0} {1} )as AbsentDays,
Granted,Payble,Gross,TotalDeduct,NetPayble
FROM tbl_HRAttendance a,tbl_HRInterviewMaster b,tbl_HRAppliedLeave c,tbl_HRLeave d,tbl_HRStaffSalaryReceipt e 
where a.StaffAttendanceID=b.id and b.ID=d.StaffID and b.ID=e.StaffID
{0} {1} group by Name,Post,StaffAttendanceID,Gross,TotalDeduct,NetPayble,Granted,Payble", condition, condition1, dt1.Rows[z][0].ToString());


                    dtmain = operation.GetTable4Command(selectstatement);
                    dt.Merge(dtmain);
                }
            }

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Applicant = Convert.ToString(row["StaffAttendanceID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.FatherName = Convert.ToString(row["Post"]);
                    business.ContactNo = Convert.ToString(row["TotalDays"]);
                    business.MotherOccupation = Convert.ToString(row["PresentDays"]);
                    business.MotherName = Convert.ToString(row["AbsentDays"]);
                    business.AccountNo = Convert.ToString(row["Granted"]);
                    business.StudentCode = Convert.ToString(row["Payble"]);
                    business.FatherMail = Convert.ToString(row["Gross"]);
                    business.MotherMail = Convert.ToString(row["TotalDeduct"]);
                    business.SelfMail = Convert.ToString(row["NetPayble"]);
                    
                    ilist.Add(business);
                }
            }
        }
        catch
        {
        }
        return ilist;

    }



}
