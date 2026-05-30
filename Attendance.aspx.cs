using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Web.Configuration;
public partial class Attendance : System.Web.UI.Page
{
    //string ConnectionString = WebConfigurationManager.ConnectionStrings["myConnectionString"].ToString();
    string ConnectionString = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
    string rfId;//User Id
    string tot;//Time Of Attendance
    protected void Page_Load(object sender, EventArgs e)
    {
        
        string[] querystring = new string[20];
        for (int i = 0; i < Request.QueryString.Count; i++)
        {
            string Qstr = Request.QueryString[i].ToString();
           //  Split the querystring
            querystring = Qstr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        }
        if (querystring[2] != null)
        {
            for (int index = 2; index < querystring.Length; index++)
            {
                string OrgId = querystring[0];
                //Removing special charecters Like * ,$ form Organization Id
                string newOrgId = RemoveSpecialChars(OrgId); 
                string machineId = querystring[1];
                string uname;
                OperationClass operation = new OperationClass();
                rfId = querystring[index];
                tot = querystring[index + 1];
                string tot1 = RemoveSpecialChars(tot);
                index = index + 1;
                if (tot != null && machineId != "" && rfId.Length <= 16 && rfId.Length > 0)
                {
                    if (tot1.Length == 14)
                    {
                         //Coerting Value Into DateTime
                        string format = "ddMMyyyyHHmmss";
                        DateTime dateTime = DateTime.ParseExact(tot1, format,
                            System.Globalization.CultureInfo.InvariantCulture);
                        String result = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        tot = result;
                        string babu = "ddMMyyyyHHmmss";
                        DateTime dateTime1 = DateTime.ParseExact(tot1, babu,
                           System.Globalization.CultureInfo.InvariantCulture);
                        String moti6 = dateTime.ToString("MMMM");
                        string month = moti6;
                                                
                        using(SqlConnection con=new SqlConnection(ConnectionString))
                        {
                            con.Open();
                                   //query To get the value from table tblregistration
                            string selectquery = "Select * from tblregistration where UserId='" + rfId + "' ";                                                        
                            SqlCommand cmd = new SqlCommand(selectquery, con);                          
                            using( SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    if (rdr.Read())
                                    {
                                       // string moti4 = operation.ExecuteScalar4Command(string.Format(@"select userid from tblregistration where UserId=ltrim(rtrim('{0}'))", rfId));                                        
                                        string moti4 = operation.ExecuteScalar4Command(string.Format(@"select userid from tblregistration as a left outer join tblstaffRFIDentry as b on userid=b.staff_id  where userid=ltrim(rtrim('{0}'))", rfId));
                                        uname = rdr["UserName"].ToString();                                   
                                        con.Close();

                                        con.Open();

                                        int createdby = 1;
                                        string acadmicyear = operation.ExecuteScalar4Command(string.Format(@"select companycode from tblcompanymaster where rfidno=1 order by companycode desc"));   
                                       //int acadmicyear = 4;
                                        string attendancetype = "Biometric Attendance";
                                        string present = "P";
                                        int daystatus = 1;
                                        string StaffType = "YYY";
                                        string moti = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstaffattendence where staffcode='{0}' and cast(AttendenceDate as date)=cast('{3}' as date))begin
insert into tblstaffattendence(staffcode,Acadmic_year,present,AttendenceDate,Day_status,StaffType,AttendenceMonth,created_on,created_by,intime,attendancetype)
values({0},{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}') select 'jaishreeram' end else select 'moti' ", rfId, acadmicyear, present, tot, daystatus, StaffType, month, tot, createdby, tot, attendancetype));

                                        if (moti == "moti")
                                        {
                                            string moti143 = operation.ExecuteScalar4Command(string.Format(@"select Upper(present)Present from tblstaffattendence where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0}", moti4, tot));
                                            if (moti143 != "P")
                                            {
                                                string moti1 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstaffattendence where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} )begin
update tblstaffattendence set Present='P',Day_status=1,attendancetype='{2}',intime='{1}' where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} select 'moti' end else select 'jaishreeram'", moti4, tot, attendancetype));
                                            }
                                            else
                                            {
                                                string moti1 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstaffattendence where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} )begin
update tblstaffattendence set outtime='{1}' where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} select 'jaishreeram' end else select 'mbabu'", rfId, tot));
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    
                                    //If The User Name Doesn't Exist In The Database We Will Insert as Unknown          
                                    uname = "UnKnown";

                                    //int acadmicyear = 4;
                                    string acadmicyear = operation.ExecuteScalar4Command(string.Format(@"select companycode from tblcompanymaster where rfidno=1 order by companycode desc"));   
                                    con.Close();

                                    con.Open();

                                    string moti3 = "";

                                    moti3 = operation.ExecuteScalar4Command(string.Format(@"select student_code from tblstudentmaster where Ref_No='{0}' 
                                        and convert(varchar, student_code) in (select applicant_type from tbladmissionfeemaster where isnull(iscancelled,0)!=1 and acadmic_year={1})", rfId, acadmicyear));

                                    if (moti3 != "")
                                    {                                       

                                        string studentcode = operation.ExecuteScalar4Command(string.Format(@"select student_code from tblstudentmaster where Ref_No='{0}'", rfId));

                                        string rollnumber = operation.ExecuteScalar4Command(string.Format(@"select roll_number from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

                                        string Batchcode = operation.ExecuteScalar4Command(string.Format(@"select Batch_code from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

                                        string classname = operation.ExecuteScalar4Command(string.Format(@"select Class_name from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

                                        string division = operation.ExecuteScalar4Command(string.Format(@"select Division from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

                                        string present = "P";

                                        int daystatus = 1;

                                        int sem = 1;

                                        //string month = "September";

                                        int createdby = 1;

                                        string attendancetype = "Biometric Attendance";//rfid                                            

                                        string moti2 = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}'and Division='{5}' and Roll_Number='{6}')begin
insert into tblstudentattendencedetails(StudentCode,Roll_Number,Batch_code,Class_name,Division,Acadmic_year,Present,AttendenceDate,Day_status,semester,AttendenceMonth,created_by,created_on,intime,attendancetype)
values('{0}','{6}','{3}','{4}','{5}',{2},'{7}','{1}','{8}','{9}','{10}',{11},'{12}','{13}','{14}')select 'jaishreeram' end else select 'moti'", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber, present, daystatus, sem, month, createdby, tot, tot, attendancetype));

                                        if (moti2 == "moti")
                                        {
                                            string moti143 = operation.ExecuteScalar4Command(string.Format(@"select Upper(present)Present from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}'", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber));
                                            if (moti143 != "P")
                                            {
                                                string moti1 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}')begin
update tblstudentattendencedetails set intime='{1}',Present='P',Day_status=1,attendancetype='Biometric Attendance' where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}'select 'moti' end else select 'jaishreeram' ", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber));
                                            }
                                            else
                                            {
                                                string moti4 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}')begin
update tblstudentattendencedetails set outtime='{1}' where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}'select 'moti' end else select 'jaishreeram' ", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber));
                                            }
                                        }
                                    }                                   
                                    else
                                    {
                                        //jaishreeram backup coding
                                        string present = "P";
                                        int daystatus = 1;
                                        string query = "insert into tblattendance (OrgId,MachineId,UserId,UserName,DateOfTransaction,Acadmic_year,present,created_on,Day_status,AttendenceMonth)Values('" + newOrgId + "'," + machineId + ",'" + rfId + "','" + uname + "','" + tot + "','" + acadmicyear + "','" + present + "','" + tot + "','" + daystatus + "','" + month + "') ";                                       
                                        SqlCommand cmd1 = new SqlCommand(query, con);
                                        cmd1.ExecuteNonQuery();                                                                              
                                    }
                                }
                            }
                        }
                    }

                }
            }
        }
        if (rfId != null)
        {
           //For Successfull Insertion Of Data Into database We are giving response To the device
            Response.Write("$RFID=0#");
        }
    }
   
    //Function for Removing special charecters
    public string RemoveSpecialChars(string str)
    {
        string[] chars = new string[] { "$", "#", "*" };
        if (str != null)
        {
            for (int i = 0; i < chars.Length; i++)
            {
                if (str.Contains(chars[i]))
                {
                    str = str.Replace(chars[i], "");
                }
            }
        }
        return str;
    }
   
}