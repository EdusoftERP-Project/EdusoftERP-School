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

public partial class HR_StaffRegistrasration : System.Web.UI.Page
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
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string AC = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["UserID"] = UI;

        }
    }

   
    //New Method To Update all At one Time
    [WebMethod]
    public static string NewStaffEntry(List<string> ilist)
    {
        string strResult = string.Empty;
        string staffid = "";

        string qry = "";
        OperationClass operation = new OperationClass();
        DateTime DateofBirth = DateTime.Now;
        DateTime DateofJoin = DateTime.Now;
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        //staffid = operation.ExecuteScalar4Command("select Staff_ID from tbl_hrstaff where staff_id='" + ilist[0] + "'");

        staffid = ilist[0];

        DateTime date = new DateTime();
        if (ilist[12] != "null" && ilist[12] != "" && ilist[12] != "dd/MM/yyyy" && ilist[12] != null)
        {
            date = DateTime.ParseExact(ilist[12], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[12] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[12] = null;
        }

        if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/MM/yyyy" && ilist[1] != null)
        {
            date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[1] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[1] = null;
        }

        if (ilist[29] != "null" && ilist[29] != "" && ilist[29] != "dd/MM/yyyy" && ilist[29] != null)
        {
            date = DateTime.ParseExact(ilist[29], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[29] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[29] = null;
        }

        if (ilist[30] != "null" && ilist[30] != "" && ilist[30] != "dd/MM/yyyy" && ilist[30] != null)
        {
            date = DateTime.ParseExact(ilist[30], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[30] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[30] = null;
        }

        if (ilist[33] == "" || ilist[33] == "null")
            ilist[31] = "";
        if (ilist[34] == "" || ilist[34] == "null")
            ilist[32] = "";

        //DateofBirth = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", CultureInfo.InvariantCulture);
        if (ilist[2] == "-1")
        {
            strResult = "-1";
        }
        else if (ilist[2] == "1")
        {
            if (ilist[1] == "" || ilist[1] == null)
            {
                ilist[1] = "01/01/1999";
                // DOB = DateTime.Now.ToString("dd/mm/yyyy");
            }
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRStaffnew WHERE  Staff_ID = {4} and  acadmic_year={36})
BEGIN
	INSERT INTO tbl_HRStaffnew 
	(Staff_ID,DOB,Created_On, Created_By,Age,Name,MarritalStatus,Address,station,Department,Designation,AppointmentMode,Application_Date,ContactNo,ContactNo1,ContactNo2,Gender,Email,Reference,Experience,Staff_Type,SSC,
SSCPER,
GRADUATION,
GRADPER,
POSRGRADUATION,
GRADPOSTGRAD,
SPECIALIZATION,
GRADSPEC,
outof,
AppointmentIn,
AppointmentOut,
InTime,
OutTime,
acadmic_year,
AM,
PM,BloodGroup)
	  VALUES ('{0}', '{1}', GETDATE(), '{2}','{3}','{5}',{6},'{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}','{31}','{32}','{33}','{36}','{34}','{35}','{37}')	
--insert into tblregistration(staff_id,UserName) values('{0}','{5}') 
select '10'
end else 
begin 
select -1
end",
        ilist[0],
        ilist[1],
        Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
        ilist[3],
        ilist[0],
            ilist[13].Replace("'","''").ToString(),
            ilist[8],
            ilist[4].Replace("'","''").ToString(),
            ilist[14],
            ilist[15],
            ilist[16],//10
            ilist[17],
            ilist[12],
            ilist[9],
            ilist[10],
            ilist[11],
            ilist[7],
            ilist[5],
            ilist[18],
            ilist[6],
            ilist[19],//20
            ilist[20],
            ilist[21],
            ilist[22],
            ilist[23],
            ilist[24],
            ilist[25],
            ilist[26],
            ilist[27],
            ilist[28],
            ilist[29],//30
                ilist[30],
                ilist[33],
                ilist[34],
                ilist[31],
                ilist[32], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[35]//37
                
            );

        }
        
        else if (ilist[2] == "2")
        {
            qry = string.Format(@"IF EXISTS(SELECT Staff_ID FROM tbl_HRStaffnew WHERE Staff_ID = '{0}' and  isnull(iscancelled,0)!=1 and  acadmic_year={34})
BEGIN
    UPDATE tbl_HRStaffnew SET DOB='{1}',Age='{2}',InTime='{3}',OutTime='{4}',Application_Date='{5}',MarritalStatus='{6}',Address='{7}',
station='{8}',Department='{9}',Designation='{10}',AppointmentMode='{11}',ContactNo='{12}',ContactNo1='{13}',ContactNo2='{14}',Gender='{15}',Email='{16}',
Reference='{17}',Experience='{18}',Staff_Type='{19}',SSC='{20}',SSCPER='{21}',GRADUATION='{22}',GRADPER='{23}',POSRGRADUATION='{24}',GRADPOSTGRAD='{25}',
SPECIALIZATION='{26}',GRADSPEC='{27}',outof='{28}' , AppointmentIn='{29}', AppointmentOut='{30}', Modified_By='{31}',Modified_On=GETDATE(),AM='{32}',PM='{33}'
,BloodGroup ='{35}' where Staff_ID = '{0}'  and  isnull(iscancelled,0)!=1 and acadmic_year={34} select '201'
end else begin select -1 end",
     ilist[0],
        ilist[1],
        ilist[3],
        ilist[33],
        ilist[34],
        ilist[12],
        ilist[8],
        ilist[4].Replace("'", "''").ToString(),
        ilist[14],
        ilist[15],
        ilist[16],//10
        ilist[17],
        ilist[9],
        ilist[10],
        ilist[11],
        ilist[7],
        ilist[5],
        ilist[18],
        ilist[6],
        ilist[19],
        ilist[20],//20
        ilist[21],
        ilist[22],
        ilist[23],
        ilist[24],
        ilist[25],
        ilist[26],
        ilist[27],
        ilist[28],
        ilist[29],
        ilist[30],//30

 Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
 ilist[31],
        ilist[32],
        Convert.ToInt32(HttpContext.Current.Session["Year"]),ilist[35]//35
 );

        }
        strResult = operation.ExecuteScalar4Command(qry);
        //new add
        if(strResult== "10")
        {
            string moti = operation.ExecuteScalar4Command(string.Format(@"IF NOT EXISTS (SELECT Staff_ID FROM tblregistration WHERE  Staff_ID = {0})
BEGIN
insert into tblregistration(staff_id,UserName) values('{0}','{1}') select '10'
end", ilist[0],ilist[13]));           
        }
        //new end
        string UpdateOtherDetails = string.Format(@"Update tbl_HRINterviewmasternew set Address='{0}',Email='{1}',Education='{2}',Experience='{3}',  
Gender='{4}',MarritalStatus='{5}',ContactNo='{6}' where ID = '{7}' ", ilist[4].Replace("'", "''").ToString(), ilist[5], ilist[10], ilist[6], ilist[7], ilist[8], ilist[9], ilist[0]);

        string ResultOther = operation.ExecuteScalar4Command(UpdateOtherDetails);

        if (strResult == "10")
        {
            //string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2)) + +  (SUBSTRING(ContactNo,6,4)) from tbl_HRInterviewMAster where ID='{0}'", Staff_ID));
            string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(ContactNo,1,10)) from tbl_HRInterviewMAsternew where ID='{0}'", ilist[0]));
            string staffpass = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(Address,1,2)) AS 'PASSWORD' from tbl_HRInterviewMAsternew where ID='{0}'", ilist[0]));
            string insertpass = string.Format(@"update tbl_HRStaffnew set StaffPassword='{0}',StaffUser='{2}' where Staff_ID='{1}' and acadmic_year={3} ", staffpass, ilist[0], staffuser, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            strResult = operation.ExecuteScalar4Command(insertpass);
            strResult = staffuser + ' ' + staffpass;
        }

        string jrclass = operation.ExecuteScalar4Command(string.Format(@"select a.id from tbl_hrinterviewmasternew a, tbl_hrstaffnew b where b.staff_id='{0}' and a.id=b.staff_id", ilist[0]));

        string isselected = operation.ExecuteScalar4Command(string.Format("update tbl_hrinterviewmasternew set isselected=1 where id='{0}'", jrclass));


        if (strResult == null)
        {
            strResult = "-10";
        }
        return strResult;
    }


    [WebMethod]
    public static string DisplayHRInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date,Name, Address,ContactNo,Gender, Email,Reference,Post,Experience,Education,
        Appointmentmode,MarritalStatus from tbl_HRInterviewMasternew where id in (select Staff_Id from tbl_HRStaffnew where isnull(iscancelled,0)!=1 and acadmic_year={0}) ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }


    [WebMethod]
    public static string EditHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB ,staff_Id, Name, Age, InTime, OutTime, AppointIn,AppointOut,staff_type,SSC,SSCPER,
isnull(convert(varchar,Application_Date,103),'')Application_Date,Reference,Experience,GRADUATION,GRADPER,POSRGRADUATION,
 MarritalStatus, Address, station, Department,Designation,AppointmentMode,ContactNo,ContactNo1,ContactNo2,Gender,Email,
 GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,
outof,
isnull(convert(varchar,AppointmentIn,103),'')AppointmentIn
,
isnull(convert(varchar,AppointmentOut,103),'')AppointmentOut
,
Name,AM,PM,isnull(BloodGroup,'A+')BloodGroup from tbl_HRStaffnew where staff_Id='{0}'and acadmic_year={1} ;", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string EditHR4(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB,Approved_By,Documents,Created_On,Created_By,Report_Order,COANo,BloodGroup,Aadhar_No,Pan_No,IN_Time,OUT_Time, isnull(convert(varchar,Joining_Date,103),'')Joining_Date from tbl_HRStaffnew where Staff_Id='{0}';", Id);
        qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB , Name, Age, InTime, OutTime, AppointIn,AppointOut,Staff_Type,SSC,SSCPER,
isnull(convert(varchar,Application_Date,103),'')Application_Date,Reference,Experience,GRADUATION,GRADPER,POSRGRADUATION,
 MarritalStatus, Address, station, Department,Designation,AppointmentMode,ContactNo,ContactNo1,ContactNo2,Gender,Email,
 GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,
outof,
isnull(convert(varchar,AppointmentIn,103),'')AppointmentIn
,
isnull(convert(varchar,AppointmentOut,103),'')AppointmentOut
,
Name from tbl_HRStaffnew where Id='{0}' and acadmic_year={1};", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<string> EditStaff(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,
convert(varchar,A.DOB,103) DOB,a.Age,a.station,a.department,a.appointmentmode,a.Reference,a.SSCPER,
a.GRADUATION,
a.GRADPER,
a.POSRGRADUATION,
a.GRADPOSTGRAD,
a.SPECIALIZATION,
a.GRADSPEC,
a.outof,a.StaffType,a.Post,a.ContactNo1,a.ContactNo2,a.SSC,isnull(a.BloodGroup,'A+')BloodGroup
FROM tbl_HRInterviewMasternew a
where id like '{0}%'", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    //FullName = "MR. " + row["Name"].ToString().ToUpper();
                    FullName = row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                    + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["StaffType"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString() + " | " + row["BloodGroup"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        //FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                    + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["stafftype"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString() + " | " + row["BloodGroup"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        //FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        FullName =row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                    + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["stafftype"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString() + " | " + row["BloodGroup"].ToString());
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
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  DepartmentCode,Department FROM tbl_departmentmaster ORDER BY Department;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetPostList11()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct DesignationCode,  Designation FROM tblDesignationMaster ORDER BY Designation;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



    [WebMethod]
    public static string DeleteHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tbl_hrstaffnew where staff_id='{0}' and acadmic_year={1} ;", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}