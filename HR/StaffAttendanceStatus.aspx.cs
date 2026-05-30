using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_StaffAttendanceStatus : System.Web.UI.Page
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
    public static string GetStatus(string Department)
    {
        string strREsult = "";
        string condition = "";
        OperationClass operation = new OperationClass();
        string staffcount = "";
        string strQuerycount = "", strQuerycount1 = "";
        DataTable dtmerdge = new DataTable();
        string dtstaffcount = "0";
        DataTable dtstaffcount1 = new DataTable();

        DataTable dt = new DataTable();

        try
        {

//        strQuerycount = string.Format(@"Select distinct a.Name,InTime
//
//from SANKU2.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b  
//on a.MachineID=b.UserID 
// and 
//Convert(varchar,b.PDAte,103)=Convert(varchar,getDate(),103) where a.appointmentOut>getDate()
// and Designation='{1}'
//order by InTime", Convert.ToInt32(HttpContext.Current.Session["Year"]), Department);

            if (Department != "YYY")
            {
               strQuerycount1 = string.Format(@"Select distinct a.Name,InTime

--from SANKU3.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b
from GPMECOLLEGE_17102018.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b  
on a.MachineID=b.UserID and 
Convert(varchar,b.PDAte,103)=Convert(varchar,getDate(),103) where a.appointmentOut>getDate()
and Designation='{1}'
order by InTime", Convert.ToInt32(HttpContext.Current.Session["Year"]), Department);

                dtstaffcount1 = operation.GetTable4Command(strQuerycount1);
            }

            else {
                
                strQuerycount1 = string.Format(@"Select distinct a.Name,InTime

--from SANKU3.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b
from GPMECOLLEGE_17102018.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b  
on a.MachineID=b.UserID and 
Convert(varchar,b.PDAte,103)=Convert(varchar,getDate(),103) where a.appointmentOut>getDate()
order by InTime", Convert.ToInt32(HttpContext.Current.Session["Year"]));

                dtstaffcount1 = operation.GetTable4Command(strQuerycount1);
            }

        if (Department.ToUpper() != "YYY")
        {
            condition += "Designation='" + Department + "'";
        }



        if (Department.ToUpper() == "YYY")
        {

            if (Department == "YYY")
            {
                strQuerycount = string.Format(@"Select COUNT(*) from
(
--select name from SANKU3.dbo.tbl_HRStaff where appointmentOut>getDate()
select name from GPMECOLLEGE_17102018.dbo.tbl_HRStaff where appointmentOut>getDate()
group by name)
as name");

                dtstaffcount = operation.ExecuteScalar4Command(strQuerycount);

                //int newdtstaffcount = Convert.ToInt32(dtstaffcount);

                //dtstaffcount = Convert.ToInt32(strQuerycount);
            }
            

            for (int i = 0; i < Convert.ToInt32(dtstaffcount); i++)
            {
                string strQuery = string.Format(@"Select distinct a.Name,a.Designation,case when class is not null then class 
else ''
end as class,InTime,OutTime,Punch1,isnull(Punch1_Time,'--')Punch1_Time,isnull(Punch2_Time,'--')Punch2_Time,
case when (Punch2 is null and Punch1<(cast(InTime as datetime)+Convert(varchar,GetDate(),102))) then 'PRESENT' 
when (Punch2 is null and Punch1>(cast(InTime as datetime)+Convert(varchar,GetDate(),102)) and Punch1<(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'PRESENT' 
when (Punch2 is not null and Punch2>(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'LEFT' 

when (Punch2 is not null and Punch2<(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'LEFT' 

when (InTime is null or OutTime is null) then 'NA'

when (Punch1 is null and punch2 is null) then 'ABSENT'
when (Punch2 is not null and Punch2<(cast(OutTime as datetime)+Convert(varchar,GetDate(),102)) ) then 'ABSENT' 
else 'ABSENT'
end Status,
Case when MachineID is not null then MachineID   
else ''  
end as MachineID,
Staff_ID,convert(varchar,AppointmentIn,103)AppointmentIn,ContactNo 'Self_Mobile',isnull(ContactNo2,'') 'Mother_Mobile',
isnull(ContactNo1,'') 'Father_Mobile',
case when isnull(ContactNo1,0) != ''   
then 
convert(varchar,ContactNo)+'/'+convert(varchar,ContactNo1) when 
ISNULL(ContactNo2,0) !=0 then 
convert(varchar,ContactNo)+'/'+convert(varchar,ContactNo1)+','
+convert(varchar,ContactNo2) else 
convert(varchar,ContactNo) end 'contact',lower(Email)Email
from GPMECOLLEGE_17102018.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b 
--from SANKU3.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b 
on a.MachineID=b.UserID
and Convert(varchar,b.PDAte,103)=Convert(varchar,getDate(),103) 
where a.appointmentOut>getDate() 
and name like'%{0}%'
order by InTime", dtstaffcount1.Rows[i]["name"].ToString());

                 dt = operation.GetTable4Command(strQuery);

                 string getmachineid = operation.ExecuteScalar4Command(string.Format(@"select machineid from tbl_hrstaff where 
                    name like '%{0}%'", dtstaffcount1.Rows[i]["name"].ToString()));

                 string checkmonth = operation.ExecuteScalar4Command(string.Format(@"select DATEPART(mm, getdate())"));

                 string totalmonthdaystilldate = operation.ExecuteScalar4Command(string.Format(@"SELECT DAY(getdate())"));

                 string counttotaldays = operation.ExecuteScalar4Command(string.Format(@"select count(*) from dbo.tblholidayApplicableHR 
where DATEPART(Day,holidaydate)='{0}' and Staffname='{1}' 
and applicable='APPLICABLE'
and 
DATEPART(Day,holidaydate) between 1 and DATEPART(Day,getdate())", checkmonth, dtstaffcount1.Rows[i]["name"].ToString()));

                 int a = Convert.ToInt32(totalmonthdaystilldate) - Convert.ToInt32(counttotaldays);

                 string Daycount = string.Format(@"
SELECT COUNT(*) from
(
select Punch1 from COSEC.dbo.Mx_VEW_DailyAttendance where 
Userid='{1}' and DATEPART (MM,PDate)={2}
and Punch1 is not null group by Punch1 )   as Punch1", dtstaffcount1.Rows[i]["name"].ToString(), getmachineid, checkmonth);
                 DataTable dt1 = operation.GetTable4Command(Daycount);
                 dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("TotalCount"),
                     new DataColumn("TotalCountstaff")
                    });


                 foreach (DataRow row in dt.Rows)
                 {

                     row["TotalCount"] = dt1.Rows[0]["column1"].ToString();
                     row["TotalCountstaff"] = Convert.ToString(a);
                 }

                 dtmerdge.Merge(dt);

                 strREsult = operation.ConvertDataTableTojSonString(dtmerdge);

            }
        }

            //strREsult = operation.ConvertDataTableTojSonString(dt);
        //return strREsult;

        if(Department!="YYY")
        {
            strQuerycount = string.Format(@"Select COUNT(*) from
(
--select name from SANKU3.dbo.tbl_HRStaff where appointmentOut>getDate()
select name from GPMECOLLEGE_17102018.dbo.tbl_HRStaff where appointmentOut>getDate()
and designation='{0}' group by name)
as name", Department);

            dtstaffcount = operation.ExecuteScalar4Command(strQuerycount);

            string strQuery = "";

            //for (int i = 0; i <= dtstaffcount.Rows.Count; i++)

            for (int i = 0; i < Convert.ToInt32(dtstaffcount); i++)
            {
//                if (Department != "YYY")
//                {
//                    strQuerycount = string.Format(@"Select COUNT(*) from
//(
//select name from SANKU2.dbo.tbl_HRStaff where 
//Designation='{0}' and appointmentOut>getDate()
//group by name)
//as name", Department);

//                    dtstaffcount = operation.ExecuteScalar4Command(strQuerycount);
//                }

                strQuery = string.Format(@"Select distinct a.Name,a.Designation,case when class is not null then class 
else ''
end as class,InTime,OutTime,Punch1,isnull(Punch1_Time,'--')Punch1_Time,isnull(Punch2_Time,'--')Punch2_Time,
case when (Punch2 is null and Punch1<(cast(InTime as datetime)+Convert(varchar,GetDate(),102))) then 'PRESENT' 
when (Punch2 is null and Punch1>(cast(InTime as datetime)+Convert(varchar,GetDate(),102)) and Punch1<(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'PRESENT' 
when (Punch2 is not null and Punch2>(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'LEFT' 
when (Punch2 is not null and Punch2<(cast(OutTime+'PM' as datetime)+Convert(varchar,GetDate(),102)) ) then 'LEFT' 
when (InTime is null or OutTime is null) then 'NA'
when (Punch1 is null and punch2 is null) then 'ABSENT'
when (Punch2 is not null and Punch2<(cast(OutTime as datetime)+Convert(varchar,GetDate(),102)) ) then 'ABSENT' 
else 'ABSENT'
end Status,
Case when MachineID is not null then MachineID   
else ''  
end as MachineID,
Staff_ID,convert(varchar,AppointmentIn,103)AppointmentIn,ContactNo 'Self_Mobile',isnull(ContactNo2,'') 'Mother_Mobile',
isnull(ContactNo1,'') 'Father_Mobile',
case when isnull(ContactNo1,0) != ''   
then 
convert(varchar,ContactNo)+'/'+convert(varchar,ContactNo1) when 
ISNULL(ContactNo2,0) !=0 then 
convert(varchar,ContactNo)+'/'+convert(varchar,ContactNo1)+','
+convert(varchar,ContactNo2) else 
convert(varchar,ContactNo) end 'contact',lower(Email)Email
from GPMECOLLEGE_17102018.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b 
--from SANKU3.dbo.tbl_HRStaff a left join COSEC.dbo.Mx_VEW_DailyAttendance b  
on a.MachineID=b.UserID 
 and 
Convert(varchar,b.PDAte,103)=Convert(varchar,getDate(),103) where a.appointmentOut>getDate() and {0}
and name like'%{2}%'
order by InTime", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), dtstaffcount1.Rows[i]["name"].ToString());

                dt = operation.GetTable4Command(strQuery);

                string getmachineid = operation.ExecuteScalar4Command(string.Format(@"select machineid from tbl_hrstaff where 
                    name like '%{0}%'", dtstaffcount1.Rows[i]["name"].ToString()));

                string checkmonth = operation.ExecuteScalar4Command(string.Format(@"select DATEPART(mm, getdate())"));

                string totalmonthdaystilldate = operation.ExecuteScalar4Command(string.Format(@"SELECT DAY(getdate())"));

                string counttotaldays = operation.ExecuteScalar4Command(string.Format(@"select count(*) from dbo.tblholidayApplicableHR 
where DATEPART(Day,holidaydate)='{0}' and Staffname='{1}' 
and applicable='APPLICABLE'
and 
DATEPART(Day,holidaydate) between 1 and DATEPART(Day,getdate())", checkmonth, dtstaffcount1.Rows[i]["name"].ToString()));

                int a = Convert.ToInt32(totalmonthdaystilldate) - Convert.ToInt32(counttotaldays);

                string Daycount = string.Format(@"
SELECT COUNT(*) from
(
select Punch1 from COSEC.dbo.Mx_VEW_DailyAttendance where 
Userid='{1}' and DATEPART (MM,PDate)={2}
and Punch1 is not null group by Punch1 )   as Punch1", dtstaffcount1.Rows[i]["name"].ToString(), getmachineid, checkmonth);

                DataTable dt1 = operation.GetTable4Command(Daycount);
                dt.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("TotalCount"),
                    new DataColumn("TotalCountstaff")
            });
                foreach (DataRow row in dt.Rows)
                {

                    row["TotalCount"] = dt1.Rows[0]["column1"].ToString();
                    row["TotalCountstaff"] = Convert.ToString(a);
                }

                dtmerdge.Merge(dt);

                strREsult = operation.ConvertDataTableTojSonString(dtmerdge);
            }
        }

        }
        catch (Exception ex)
        {
        }

        return strREsult;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Designation FROM tbldesignationmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data2 = data.Replace(" ", ",");

            string data1 = data2.Replace(",,", ",");

            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }


}