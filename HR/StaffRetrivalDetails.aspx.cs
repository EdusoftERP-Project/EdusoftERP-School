using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_StaffRetrivalDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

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

        string StaffID = "";
        if (Request.QueryString["StaffRetrivalID"] != null)
        {
            StaffID = Request.QueryString["StaffRetrivalID"].ToString();
        }
        //GetDetails(StaffID);
        Session["StaffDetailsID"] = StaffID;
    }

    [WebMethod]
    public static string GetDetails(string StaffID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectstatement = string.Format(@"Select a.Name,a.Address,b.ContactNo,case when b.Gender=1 then 'Male' when b.Gender=2 then 'Female'  when b.Gender=3 then 'Other' end as Gender,
a.Email,b.Reference,b.Post,b.Experience,b.Education,case when b.MarritalStatus=1 then 'Married' when b.MarritalStatus=2 then 'UnMarried' end as MarritalStatus,b.Appointmentmode,isnull(iscancelled,0)iscancelled,
b.bloodgroup,Convert(varchar(10),b.DOB,103) as DOB from  tbl_HRinterviewmasternew a,tbl_HRStaffnew b where a.id=b.staff_id and a.id='{0}'  and acadmic_year={1}  ", StaffID,Convert.ToString(HttpContext.Current.Session["Year"]));

        DataTable dt = operation.GetTable4Command(selectstatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetSalary(string StaffID)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"Select a.StaffSalaryID,Name,Post,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,
ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal from  tbl_HRStaffSalary a,tbl_HRInterviewMaster b where a.StaffSalaryID=b.ID and a.StaffSalaryID='{0}' ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetLeave(string StaffID) 
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"Select * from tbl_HRLeave where StaffID='{0}' ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static IList<BusinessEntities> GetPaySlip(string StaffID) 
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = string.Format(@"Select TotalDays,Present,Absent,Granted,Payble,Gross,NetPayble,
case 
when SalaryMonth=1 then 'JANUARY' when SalaryMonth=2 then 'FEBRUARY'
when SalaryMonth=3 then 'MARCH' when SalaryMonth=4 then 'APRIL'
when SalaryMonth=5 then 'MAY' when SalaryMonth=6 then 'JUNE'
when SalaryMonth=7 then 'JULY' when SalaryMonth=8 then 'AUGUST'
when SalaryMonth=9 then 'SEPTEMBER' when SalaryMonth=10 then 'OCTOBER'
when SalaryMonth=11 then 'NOVEMBER' when SalaryMonth=12 then 'DECEMBER'
end MonthName,
SalaryMonth from tbl_HRStaffSalaryReceipt where StaffID='{0}'
order by SalaryMonth desc ", StaffID);

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.ContactNo = Convert.ToString(row["TotalDays"]);
                business.MotherOccupation = Convert.ToString(row["Present"]);
                business.MotherName = Convert.ToString(row["Absent"]);
                business.AccountNo = Convert.ToString(row["Granted"]);
                business.StudentCode = Convert.ToString(row["Payble"]);
                business.calenderfee = Convert.ToDecimal(row["Gross"]);
                business.monthfee = Convert.ToDecimal(row["NetPayble"]);
                business.FatherName = Convert.ToString(row["MonthName"]);
                ilist.Add(business);
            }
        }

        return ilist;
    }


    public static string AttendenceDetails(string StaffID)
    {
        string selectStatement = "";
        String strResult = "";
        //List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        DataTable dtmain = new DataTable();
        string zz = "";
        string January = "January", February = "February", March = "March", April = "April", May = "May", June = "June",
               July = "July", August = "August", September = "September", October = "October", November = "November", December = "December";
        for (int i = 1; i <= 12; i++)
        {
            for (i = 1; i <= 12; i++)
            {
                switch (i)
                {
                    case 1:
                        zz = Convert.ToString(January);
                        break;
                    case 2:
                        zz = Convert.ToString(February);
                        break;
                    case 3:
                        zz = Convert.ToString(March);
                        break;
                    case 4:
                        zz = Convert.ToString(April);
                        break;
                    case 5:
                        zz = Convert.ToString(May);
                        break;
                    case 6:
                        zz = Convert.ToString(June);
                        break;
                    case 7:
                        zz = Convert.ToString(July);
                        break;
                    case 8:
                        zz = Convert.ToString(August);
                        break;
                    case 9:
                        zz = Convert.ToString(September);
                        break;
                    case 10:
                        zz = Convert.ToString(October);
                        break;
                    case 11:
                        zz = Convert.ToString(November);
                        break;
                    case 12:
                        zz = Convert.ToString(December);
                        break;
                }


                selectStatement = string.Format(@"
select count(present)Total,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present !='A' and attendencemonth='{2}')Present,
(select count(present) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1} and Present='A' and   attendencemonth='{2}')Absent
from tblstudentattendencedetails 
where StudentCode={0} and Acadmic_year={1} 
and attendencemonth='{2}' ",StaffID,  zz);

                DataTable dt = opration.GetTable4Command(selectStatement);
                dtmain.Merge(dt);

            }
        }
        strResult = opration.ConvertDataTableTojSonString(dtmain);

        //foreach (DataRow row in dtmain.Rows)
        //{
        //    BusinessEntities bs = new BusinessEntities();
        //    bs.subject1 = Convert.ToString(row["Total"]);
        //    bs.subject2 = Convert.ToString(row["Present"]);
        //    bs.subject3 = Convert.ToString(row["Absent"]);
        //    ilist.Add(bs);
        //}


        return strResult;
    }

}