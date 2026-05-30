using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class HR_MakeSalary : System.Web.UI.Page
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
    }


    [WebMethod]
    public static List<BusinessEntities> GetAttendanceRecord(string Radioval, string month, string post, string Eid)
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass oap = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            string TotalDays = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();

            // string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
            // string[] year = acadmicyear.Split('-');
            //acadmicyear = year[1];
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                oap.AcadmicYear();

            //condition += "and Datepart(MM,AttendenceDate)='" + month + "' ";


            TotalDays = oap.ExecuteScalar4Command(string.Format(@"SELECT DAY(EOMONTH(DATEFROMPARTS(YEAR(GETDATE()), {0}, 1))) AS TotalDays;", month));
            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and b.Department='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and staff_id='" + Eid + "'";
            }

            if (Radioval == "1")
            {
                //coding by jaishreeram
                selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode not in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} 
and  SalaryMonth='{2}'
) {0}
", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);
                DataTable dt1 = oap.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and staffcode=" + dt1.Rows[z][0] + " and a.Acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + "";
                        //coding by jaishreeram
                        #region OLD
                        //                        selectstatement = string.Format(@"select staffcode,C.NetSal,isnull(d.BalTotalLeave,0) BalTotalLeave,C.ProTax,
                        //(Select count(AttendenceDate) from tblstaffattendence a,tbl_HRInterviewMasternew b 
                        //where a.staffcode=b.id {1})as TotalDays, 
                        //(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b 
                        //where upper(Present) not in ('A') and a.staffcode=b.id {1} )as PresentDays, 
                        //(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b 
                        //where upper(Present) in ('A') and a.staffcode=b.id {1} )as AbsentDays,
                        //isnull(BalTotalGranted,0) as BalTotalGranted,
                        //b.Name,b.Post FROM tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRLeave d ,tbl_HRStaffSalary C where a.staffcode=b.id and
                        //b.ID=d.StaffID AND A.staffcode = c.StaffSalaryId
                        //--{0} 
                        //{1} group by b.Name,b.Post,staffcode,BalTotalGranted,NetSal,BalTotalLeave,ProTax", condition, condition1, dt1.Rows[z][0].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"]));

                        #endregion
                        #region nEW
                        selectstatement = string.Format(@"


DECLARE @Month INT = {4};         -- You can replace with MONTH(GETDATE()) for current month
DECLARE @Year INT  = YEAR(GETDATE());

SELECT 
    staffcode,
    C.NetSal,
    ISNULL(d.BalTotalLeave, 0) AS BalTotalLeave,
    C.ProTax,

    -- ✅ Total attendance records for that month
    (
        SELECT COUNT(AttendenceDate)
        FROM tblstaffattendence a
        JOIN tbl_HRInterviewMasternew b ON a.staffcode = b.id
        WHERE AttendenceMonth = DATENAME(MONTH, DATEFROMPARTS(@Year, @Month, 1)) {1}
    )
	+ 
    -- ✅ Add Sundays in that month (even if not in attendance table)
    (
        SELECT COUNT(*) 
        FROM (
            SELECT DATEADD(DAY, n - 1, DATEFROMPARTS(@Year, @Month, 1)) AS d
            FROM (SELECT TOP (DAY(EOMONTH(DATEFROMPARTS(@Year, @Month, 1)))) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
                  FROM sys.objects) AS Numbers
            WHERE DATENAME(WEEKDAY, DATEADD(DAY, n - 1, DATEFROMPARTS(@Year, @Month, 1))) = 'Sunday'
        ) AS Sundays
    ) AS TotalDays,
	

    -- ✅ PresentDays = Present + All Sundays in that month
    (
        SELECT 
            COUNT(*) 
        FROM tblstaffattendence a
        JOIN tbl_HRInterviewMasternew b ON a.staffcode = b.id
        WHERE  AttendenceMonth = DATENAME(MONTH, DATEFROMPARTS(@Year, @Month, 1)) {1}
            AND UPPER(a.Present) NOT IN ('A')
    ) 
    + 
    -- ✅ Add Sundays in that month (even if not in attendance table)
    (
        SELECT COUNT(*) 
        FROM (
            SELECT DATEADD(DAY, n - 1, DATEFROMPARTS(@Year, @Month, 1)) AS d
            FROM (SELECT TOP (DAY(EOMONTH(DATEFROMPARTS(@Year, @Month, 1)))) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
                  FROM sys.objects) AS Numbers
            WHERE DATENAME(WEEKDAY, DATEADD(DAY, n - 1, DATEFROMPARTS(@Year, @Month, 1))) = 'Sunday'
        ) AS Sundays
    ) AS PresentDays,

    -- ✅ Absent count
    (
        SELECT COUNT(*) 
        FROM tblstaffattendence a
        JOIN tbl_HRInterviewMasternew b ON a.staffcode = b.id
        WHERE AttendenceMonth = DATENAME(MONTH, DATEFROMPARTS(@Year, @Month, 1))
           {1}  
            AND UPPER(a.Present) IN ('A')
    ) AS AbsentDays,

    ISNULL(BalTotalGranted, 0) AS BalTotalGranted,
    b.Name,
    b.Post
FROM tblstaffattendence a
JOIN tbl_HRInterviewMasternew b ON a.staffcode = b.id
JOIN tbl_HRLeave d ON b.ID = d.StaffID
JOIN tbl_HRStaffSalary C ON A.staffcode = C.StaffSalaryId
{1}
GROUP BY b.Name, b.Post, staffcode, BalTotalGranted, NetSal, BalTotalLeave, ProTax;
", condition, condition1, dt1.Rows[z][0].ToString(), Convert.ToInt32(HttpContext.Current.Session["Year"]), month);

                        #endregion

                        dtmain = oap.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                //HttpContext.Current.Session["dt"] = dt;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal debit = 0;
                        decimal Payble = 0;
                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["staffcode"]);
                        business.SGPA3 = Convert.ToString(row["TotalDays"]);
                        business.ContactNo = TotalDays;
                        business.MotherOccupation = Convert.ToString(row["PresentDays"]);
                        //business.MotherName = Convert.ToString(row["AbsentDays"]);
                        business.MotherName = Convert.ToString(Convert.ToInt32(row["AbsentDays"]) + Convert.ToInt32(TotalDays) - Convert.ToInt32(row["PresentDays"]));
                        business.Name = Convert.ToString(row["Name"]);
                        business.FatherName = Convert.ToString(row["Post"]);
                        business.StudentCode = Convert.ToString(row["BalTotalGranted"]);
                        business.totalcardAmount = Convert.ToDecimal(row["BalTotalLeave"] == DBNull.Value ? 0 : row["BalTotalLeave"]);
                        business.Sector_Name = Convert.ToString(row["ProTax"]);

                        business.state = Convert.ToString(row["NetSal"]);
                        //business.SGPA3 = Convert.ToString(row["TotalLeave"]);
                        //debit = (Convert.ToDecimal(row["NetSal"]) / Convert.ToDecimal(TotalDays)) * Convert.ToDecimal(row["TotalDays"]);
                        debit = (Convert.ToDecimal(row["NetSal"]) / Convert.ToDecimal(TotalDays)) * Convert.ToDecimal(business.MotherName);
                        debit = Math.Round(debit, 2, MidpointRounding.AwayFromZero);
                        business.GrandPaid = debit;

                        Payble = (Convert.ToDecimal(row["NetSal"]) - debit);
                        Payble = Math.Round(Payble, 2, MidpointRounding.AwayFromZero);
                        business.GrandOther = Payble;
                        ilist.Add(business);
                    }
                }

            }

            else if (Radioval == "2")
            {
                //coding by jaishreeram
                selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode  in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and 
SalaryMonth='{2}') {0}
", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);

                DataTable dt1 = oap.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and staffid=" + dt1.Rows[z][0] + "";
                        //coding by jaishreeram
                        #region
                        //                        selectstatement = string.Format(@"SELECT staffcode,C.NetSal,d.TotalLeave,C.ProTax,
                        //(Select count(AttendenceDate) from tblstaffattendence a,tbl_HRInterviewMasternew b where a.staffcode=b.id {0} {1})as TotalDays, 
                        //(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='P' and a.staffcode=b.id {0} {1} )as PresentDays, 
                        //(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='A' and a.staffcode=b.id {0} {1} )as AbsentDays,
                        //isnull(BalTotalGranted,0) as BalTotalGranted,
                        //b.Name,b.Post,e.Granted FROM tblstaffattendence a,tbl_HRInterviewMasternew b,--tbl_HRAppliedLeave c,
                        //tbl_HRLeave d,tbl_HRStaffSalaryReceipt e 
                        //where a.staffcode=b.id and b.ID=d.StaffID and b.Id=e.StaffID
                        //{0} {1} group by b.Name,b.Post,staffcode,BalTotalGranted,Granted", condition, condition1, dt1.Rows[z][0].ToString());
                        #endregion
                        selectstatement = string.Format(@"select StaffID ,name,TotalDays,present,Absent,HD_LATE,LeaveBalance,Granted,TotalPayDay,NetPayble as 'Salary',TotalDeduct,PT,Payble 
from tbl_HRStaffSalaryReceipt where SalaryMonth={0} 
and AcadmicYear={2} {1} order by StaffID", month, condition1, Convert.ToString(HttpContext.Current.Session["Year"]));

                        dtmain = oap.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                //HttpContext.Current.Session["dt"] = dt;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["StaffID"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.SGPA3 = Convert.ToString(row["TotalDays"]);
                        business.MotherOccupation = Convert.ToString(row["present"]);
                        business.MotherName = Convert.ToString(row["Absent"]);
                        business.StudentCode = Convert.ToString(row["HD_LATE"]);
                        business.FatherName = Convert.ToString(row["LeaveBalance"]);
                        business.AccountNo = Convert.ToString(row["Granted"]);
                        business.Sector_Name = Convert.ToString(row["TotalPayDay"]);
                        business.state = Convert.ToString(row["Salary"]);
                        business.Total_Workbook = Convert.ToString(row["TotalDeduct"]);
                        business.page = Convert.ToString(row["PT"]);
                        business.Paper1 = Convert.ToString(row["Payble"]);
                        ilist.Add(business);
                    }
                }

            }
            HttpContext.Current.Session["dt"] = dt;


        }
        catch
        {
        }

        return ilist;
    }



    [WebMethod]
    public static string InsertSalaryReceipt(string RadioVal, string StaffID, string Totaldays, string PresentDays, string AbsentDays, string GrantedDays, string Payble, string Month)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        int daysofmonth = 0;
        if (Month == "1" || Month == "3" || Month == "5" || Month == "7" || Month == "9" || Month == "11")
        {
            daysofmonth = 31;
        }
        else if (Month == "4" || Month == "6" || Month == "8" || Month == "10" || Month == "12")
        {
            daysofmonth = 30;
        }
        else if (Month == "2")
        {
            daysofmonth = 28;
        }

        if (RadioVal == "1")
        {
            string selectSatement = string.Format(@"Select * from tbl_HRStaffSalary where StaffSalaryID='{0}'", StaffID);
            dt = operation.GetTable4Command(selectSatement);

            int NetSal = Convert.ToInt32(dt.Rows[0]["NetSal"]);
            //int salPerDay=NetSal/Convert.ToInt32(Totaldays);
            int salPerDay = NetSal / daysofmonth;
            int absentaftergrant = 0;

            if (Convert.ToInt32(GrantedDays) >= Convert.ToInt32(AbsentDays))
            {
                absentaftergrant = Convert.ToInt32(GrantedDays) - Convert.ToInt32(AbsentDays);
            }
            else
            {
                absentaftergrant = Convert.ToInt32(AbsentDays) - Convert.ToInt32(GrantedDays);
            }

            int deductsal = salPerDay * Convert.ToInt32(absentaftergrant);
            int totalpayble = NetSal - deductsal;
            int totalless = Convert.ToInt32(dt.Rows[0]["TotalLess"]) + deductsal;


            //            string insertStatement = string.Format(@"if not exists(Select * from tbl_HRStaffSalaryReceipt where StaffID='{0}' and AcadmicYear='{1}' and
            //DatePart(MM,CreatedOn)={2}) begin insert into tbl_HRStaffSalaryReceipt
            //(StaffID,AcadmicYear,TotalDays,Present,Absent,Granted,Payble,Gross,PF,ESI,ProTax,TDSIT,LIC,Other,NetPayble,TotalDeduct,CreatedBy,CreatedOn,SalaryMonth) values 
            //({0},{1},'{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}',getDate(),{18})
            //select 100 end else begin  select -100 end",
            //StaffID, HttpContext.Current.Session["Year"], Month, Totaldays, PresentDays, AbsentDays, GrantedDays, Payble,
            //Convert.ToInt32(dt.Rows[0]["GrossSalary"]), Convert.ToInt32(dt.Rows[0]["PF"]),
            //Convert.ToInt32(dt.Rows[0]["ESI"]), Convert.ToInt32(dt.Rows[0]["ProTax"]),
            //Convert.ToInt32(dt.Rows[0]["TDSIT"]), Convert.ToInt32(dt.Rows[0]["LIC"]),
            //Convert.ToInt32(dt.Rows[0]["SubOther"]), totalpayble, deductsal,
            //Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),Month);

            string insertStatement = string.Format(@"if not exists(Select * from tbl_HRStaffSalaryReceipt where StaffID='{0}' and AcadmicYear='{1}' and
DatePart(MM,CreatedOn)={2}) begin insert into tbl_HRStaffSalaryReceipt
(StaffID,AcadmicYear,TotalDays,Present,Absent,Granted,Payble,Gross,PF,ESI,ProTax,TDSIT,LIC,Other,NetPayble,TotalDeduct,CreatedBy,CreatedOn,SalaryMonth) values 
({0},{1},'{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}',getDate(),{18})
select 100 end else begin  select -100 end",
StaffID, HttpContext.Current.Session["Year"], Month, Totaldays, PresentDays, AbsentDays, GrantedDays, Payble,
Convert.ToInt32(dt.Rows[0]["GrossSalary"]), Convert.ToInt32(dt.Rows[0]["PF"]),
Convert.ToInt32(dt.Rows[0]["ESI"]), Convert.ToInt32(dt.Rows[0]["ProTax"]),
Convert.ToInt32(dt.Rows[0]["TDSIT"]), Convert.ToInt32(dt.Rows[0]["LIC"]),
Convert.ToInt32(dt.Rows[0]["SubOther"]), totalpayble, deductsal,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), Month);


            strResult = operation.ExecuteScalar4Command(insertStatement);
        }
        else
        {
            string selectSatement = string.Format(@"Select * from tbl_HRStaffSalary where StaffSalaryID='{0}'", StaffID);
            dt = operation.GetTable4Command(selectSatement);

            int NetSal = Convert.ToInt32(dt.Rows[0]["NetSal"]);
            //int salPerDay = NetSal / Convert.ToInt32(Totaldays);

            int salPerDay = NetSal / daysofmonth;

            int absentaftergrant = 0;

            if (Convert.ToInt32(GrantedDays) >= Convert.ToInt32(AbsentDays))
            {
                absentaftergrant = Convert.ToInt32(GrantedDays) - Convert.ToInt32(AbsentDays);
            }
            else
            {
                absentaftergrant = Convert.ToInt32(AbsentDays) - Convert.ToInt32(GrantedDays);
            }

            int deductsal = salPerDay * Convert.ToInt32(absentaftergrant);
            int totalpayble = NetSal - deductsal;
            int totalless = Convert.ToInt32(dt.Rows[0]["TotalLess"]) + deductsal;

            //            string insertStatement = string.Format(@"if exists(Select * from tbl_HRStaffSalaryReceipt where StaffID='{0}' and AcadmicYear='{1}' and
            //DatePart(MM,CreatedOn)={2}) begin update tbl_HRStaffSalaryReceipt
            //(StaffID,AcadmicYear,TotalDays,Present,Absent,Granted,Payble,Gross,PF,ESI,ProTax,TDSIT,LIC,Other,NetPayble,TotalDeduct,CreatedBy,CreatedOn) values 
            //({0},{1},'{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}',getDate())
            //select 100 end else begin  select -100 end",
            //StaffID, HttpContext.Current.Session["Year"], Month, Totaldays, PresentDays, AbsentDays, GrantedDays, Payble,
            //Convert.ToInt32(dt.Rows[0]["GrossSalary"]), Convert.ToInt32(dt.Rows[0]["PF"]),
            //Convert.ToInt32(dt.Rows[0]["ESI"]), Convert.ToInt32(dt.Rows[0]["ProTax"]),
            //Convert.ToInt32(dt.Rows[0]["TDSIT"]), Convert.ToInt32(dt.Rows[0]["LIC"]),
            //Convert.ToInt32(dt.Rows[0]["SubOther"]), totalpayble, deductsal,
            //Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

            string insertStatement = string.Format(@"if exists(Select * from tbl_HRStaffSalaryReceipt where StaffID='{0}' and AcadmicYear='{1}' and
SalaryMonth={2}) begin update tbl_HRStaffSalaryReceipt
set AcadmicYear={1},TotalDays={3},Present={4},Absent={5},Granted={6},Payble={7},Gross={8},PF={9},ESI={10},ProTax={11},TDSIT={12},LIC={13},Other={14},
NetPayble={15},TotalDeduct={16},ModifiedBy={17},ModifiedOn=getDate() where StaffID={0} and SalaryMonth={2}
select 100 end else begin  select -100 end",
StaffID, HttpContext.Current.Session["Year"], Month, Totaldays, PresentDays, AbsentDays, GrantedDays, Payble,
Convert.ToInt32(dt.Rows[0]["GrossSalary"]), Convert.ToInt32(dt.Rows[0]["PF"]),
Convert.ToInt32(dt.Rows[0]["ESI"]), Convert.ToInt32(dt.Rows[0]["ProTax"]),
Convert.ToInt32(dt.Rows[0]["TDSIT"]), Convert.ToInt32(dt.Rows[0]["LIC"]),
Convert.ToInt32(dt.Rows[0]["SubOther"]), totalpayble, deductsal,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

            strResult = operation.ExecuteScalar4Command(insertStatement);

        }
        return strResult;
    }

    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
       
        OperationClass operationclass = new OperationClass();
        string strResult = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand com = new SqlCommand("Arvind_InsertUpdateStaffSalaryReceipt", con);
            com.CommandType=CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@StaffID",ilist[0]);
            com.Parameters.AddWithValue("@Name", ilist[1]);
            com.Parameters.AddWithValue("@TotalDays", ilist[2]);
            com.Parameters.AddWithValue("@Present", ilist[3]);
            com.Parameters.AddWithValue("@Absent", ilist[4]);
            com.Parameters.AddWithValue("@HD_LATE", ilist[11]);
            com.Parameters.AddWithValue("@LeaveBalance", ilist[12]);
            com.Parameters.AddWithValue("@Granted", ilist[5]);
            com.Parameters.AddWithValue("@TotalPayDay", ilist[6]);
            com.Parameters.AddWithValue("@Salary", ilist[7]);
            com.Parameters.AddWithValue("@Debit", ilist[8]);
            com.Parameters.AddWithValue("@PT", ilist[9]);
            com.Parameters.AddWithValue("@Payble", ilist[10]);
            com.Parameters.AddWithValue("@AcadmicYear", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            com.Parameters.AddWithValue("@userid", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            com.Parameters.AddWithValue("@SalaryMonth", ilist[14]);
            com.Parameters.AddWithValue("@type", ilist[13]);
            SqlDataAdapter sda = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (ilist[13] == "1" && Convert.ToString(dt.Rows[0]["Msg"])=="insert")
            {
                strResult = "100";
            }
            else if (ilist[13] == "2" && Convert.ToString(dt.Rows[0]["Msg"]) == "update")
            {
                strResult = "143";
            }
            else if (ilist[13] == "1" && Convert.ToString(dt.Rows[0]["Msg"]) == "already")
            {
                strResult = "43";
            }
            else
            {
                strResult = "98";
            }
            con.Close();
            #region
            //            if (ilist[13] == "1")
//            {
//                string insertStatement = string.Format(@"if not exists(Select * from tbl_HRStaffSalaryReceipt where StaffID='{0}' and DatePart(MM,CreatedOn)={9}) begin 
//insert into tbl_HRStaffSalaryReceipt
//(StaffID,  Name,TotalDays,	Present,Absent,	Granted, Payble,NetPayble,TotalDeduct, ProTax,CreatedOn,SalaryMonth ,AcadmicYear,Other,OtherDeduct) values 
//('{0}','{1}',   '{2}',  '{3}', '{4}','{5}','{6}','{7}','{8}','{9}',getDate(), 
//'{10}')
//select 100 end else begin  select -100 end",
// ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], 
// ilist[10],
// Convert.ToInt32(HttpContext.Current.Session["Year"]),ilist[12],ilist[13]);
               
//                strResult = operationclass.ExecuteScalar4Command(insertStatement);
//                  }
//                else
//                {
//                    insertstatement = string.Format(@"update tbl_HRStaffSalaryReceipt set CreatedOn=getdate(),
//                 where StaffID={0} and   Name=='{1}' TotalDays='{2}' and Present='{3}'and  Absent={4} and Granted={5}  and
//              ProTax={7}and  Payble={8}and  TotalDeduct={9}and SalaryMonth={10} and  AcadmicYear ={11} and  Other ={12}and  OtherDeduct ={13}",

//                  ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9],
// ilist[10],
// Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[12], ilist[13]);                                                                                                                            
            //            }
            #endregion

        }
        catch (Exception n)
        {
            return null;
        }
        return strResult;
    }





    [WebMethod]
    public static void CreatePayble(string Month, string post, string Eid, string Date)  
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

            string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
            string[] year = acadmicyear.Split('-');
            acadmicyear = year[1];


            condition += "and Datepart(MM,AttendanceDate)='" + Month + "' ";

            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and Post='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and StaffAttendanceId='" + Eid + "'";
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

                        selectstatement = string.Format(@"SELECT StaffAttendanceID,
(Select count(AttendanceDate) from tbl_HRAttendance a,tbl_HRInterviewMaster b where a.StaffAttendanceID=b.id {0} {1})as TotalDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='P' and a.StaffAttendanceID=b.id {0} {1} )as PresentDays, 
(select count(Present) from tbl_HRAttendance a,tbl_HRInterviewMaster b where Present='A' and a.StaffAttendanceID=b.id {0} {1} )as AbsentDays,
isnull(BalTotalGranted,0) as BalTotalGranted,Upper(Name)Name,Upper(Post)Post,Granted,Payble 
FROM tbl_HRAttendance a,tbl_HRInterviewMaster b,tbl_HRAppliedLeave c,tbl_HRLeave d,tbl_HRStaffSalaryReceipt e 
where a.StaffAttendanceID=b.id and b.ID=d.StaffID and b.ID=e.StaffID
{0} {1} group by Name,Post,StaffAttendanceID,BalTotalGranted,Granted,Payble", condition, condition1, dt1.Rows[z][0].ToString());


                        dtmain = operation.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                HttpContext.Current.Session["dt1"] = dt1;
                CreateHTML_Payble(dt); 
            }
        catch
        {
        }

    }


    public static void CreateHTML_Payble(DataTable dt1)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            string FileName = "StaffPaybleReport";
            OperationClass operation=new OperationClass();
            DataTable dtorg = operation.GetTable4Command(string.Format(@"Select * from tblcompanymaster"));
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<span style='Aligin:center;text-align:center;'><h3>"+dtorg.Rows[0]["CompanyName"]+"</h3></span>");
                sb.Append("<span style='Aligin:center;text-align:center;'><h3>Payble Salary Details</h3></span>");
                sb.Append("<table style='width:100%;border-collapse:collapse;' border='1px'>");
                sb.Append("<tr>");
                sb.Append("<td align='center'><b>Sr No</b></td>");
                sb.Append("<td align='center'><b>Employee Name</b></td>");
                sb.Append("<td align='center'><b>Employee ID</b></td>");
                sb.Append("<td align='center'><b>PT</b></td>");
                sb.Append("<td align='center'><b>Total Days</b></td>");
                sb.Append("<td align='center'><b>Total Present</b></td>");
                sb.Append("<td align='center'><b>Total Absent</b></td>");
                sb.Append("<td align='center'><b>Total Granted</b></td>");
                sb.Append("<td align='center'><b>Total Payble</b></td>");
                sb.Append("</tr>");

                if (dt.Rows.Count > 0)
                {
                    for (int z = 0; z < dt.Rows.Count; z++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>" + (z + 1) + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["name"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["StaffID"] + "</td>");
                        sb.Append("<td>" + dt.Rows[z]["PT"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["TotalDays"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Present"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Absent"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Granted"] + "</td>");
                        sb.Append("<td align='center'>" + dt.Rows[z]["Payble"] + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;




        }
            catch (Exception acc)
            {
            }     
        }
       




}