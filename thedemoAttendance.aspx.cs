using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Data;
using System.Configuration;
public partial class thedemoAttendance : System.Web.UI.Page
{
    SqlConnection motiSqlCon = null;
    SqlConnection moticon = null;
    string jaishreeram = "Data Source=103.150.187.212,1444;Initial Catalog=ERP5000-FREE1_thedemoschool;Integrated Security=False;MultipleActiveResultSets=True; User Id=ERP5000-FREE1_thedemoschool; Password=signumdemo@987123;";   
    string rfId;//User Id
    string tot;//Time Of Attendance   
    #region
    //public string ExecuteScalar4Command(string motirunQuery)
    //{
    //    string rahulreturn = "";       
    //    try
    //    {
    //        SqlCommand rahulcmd = new SqlCommand(motirunQuery, moticon);
    //        rahulreturn = Convert.ToString(rahulcmd.ExecuteScalar());
    //    }
    //    catch (Exception)
    //    {
    //        return null;
    //    }
    //    finally
    //    {
    //        if (moticon.State == ConnectionState.Open)
    //            moticon.Close();
    //    }
    //    return rahulreturn;
    //}
    //public thedemoAttendance()
    //{
    //    moticon = GetConnection();
    //}

    //public void OpenConnection()
    //{
    //    if (motiSqlCon.State == ConnectionState.Closed)
    //        motiSqlCon.Open();
    //}
    //public SqlConnection GetConnection()
    //{        
    //    try
    //    {           
    //        motiSqlCon = new SqlConnection(jaishreeram);
    //        if (motiSqlCon.State == ConnectionState.Closed)
    //            motiSqlCon.Open();
    //    }
    //    catch (Exception)
    //    {
    //        return null;
    //    }
    //    return motiSqlCon;
    //}
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                    thedemoAttendance operation = new thedemoAttendance();
                    rfId = querystring[index];
                    tot = querystring[index + 1];
                    string tot1 = RemoveSpecialChars(tot);
                    index = index + 1;
                    if (tot != null && machineId != "" && rfId.Length <= 16 && rfId.Length > 0)
                    {
                        if (tot1.Length == 14)
                        {
                            //Converting Value Into DateTime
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

                            using (SqlConnection heartconnected = new SqlConnection(jaishreeram))
                            {
                                heartconnected.Open();
                                #region
                                //query To get the value from table tblregistration
                                //string selectquery = "Select * from tblregistration where UserId='" + rfId + "' ";
                                #endregion                              
                                SqlCommand motirunning = new SqlCommand("tblregistrationforbiomatric", heartconnected);
                                motirunning.CommandType = CommandType.StoredProcedure;
                                motirunning.Parameters.AddWithValue("@UserId", rfId.ToString());
                                #region
                                //SqlDataAdapter da = new SqlDataAdapter(motirunning);
                               // DataTable dt = new DataTable();
                               // da.Fill(dt);
                                //end 
                                //SqlCommand motirunning = new SqlCommand(selectquery, heartconnected);
                                // using (SqlDataReader rdr = motirunning.ExecuteReader())
                                #endregion
                                using (SqlDataReader rdr = motirunning.ExecuteReader())
                                {
                                    if (rdr.HasRows)
                                    {
                                        if (rdr.Read())
                                        {
                                            #region
                                            // string moti4 = operation.ExecuteScalar4Command(string.Format(@"select userid from tblregistration where UserId=ltrim(rtrim('{0}'))", rfId));                                        
                                            
                                            //string moti4 = operation.ExecuteScalar4Command(string.Format(@"select userid from tblregistration as a left outer join tblstaffRFIDentry as b on userid=b.staff_id  where userid=ltrim(rtrim('{0}'))", rfId));
                                            
                                            //con.Close();

                                            //con.Open();

                                            //int createdby = 1;
                                            //string acadmicyear = operation.ExecuteScalar4Command(string.Format(@"select companycode from tblcompanymaster where rfidno=1 order by companycode desc"));                                          
                                            //string attendancetype = "Biometric Attendance";
                                            //string present = "P";
                                            //int daystatus = 1;
                                            //string StaffType = "YYY";
                                            #endregion
                                            uname = rdr["UserName"].ToString();
                                            SqlCommand motiruning = new SqlCommand("sp_inserttblstaffattendenceForBiometric", heartconnected);
                                            motiruning.CommandType = CommandType.StoredProcedure;
                                            motiruning.Parameters.AddWithValue("@staffcode", rfId.ToString());
                                            motiruning.Parameters.AddWithValue("@AttendenceDate", tot);
                                            motiruning.Parameters.AddWithValue("@AttendenceMonth", month);
                                            motiruning.Parameters.AddWithValue("@intime", tot);
                                            motiruning.Parameters.AddWithValue("@outtime", tot);
                                            //with parameter
                                            {
                                                motiruning.ExecuteNonQuery();
                                               // int k = motiruning.ExecuteNonQuery();
                                                //if (k != 0)
                                               // {
                                                   // strResult = "100";
                                               // }                                                
                                                Console.WriteLine("👱 Maza aaya ky 👱!");
                                            }
                                            #region
                                            //coding by madhuri
//                                            string moti = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstaffattendence where staffcode='{0}' and cast(AttendenceDate as date)=cast('{3}' as date))begin
//                                            insert into tblstaffattendence(staffcode,Acadmic_year,present,AttendenceDate,Day_status,StaffType,AttendenceMonth,created_on,created_by,intime,attendancetype)
//                                            values({0},{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}') select 'jaishreeram' end else select 'moti' ", rfId, acadmicyear, present, tot, daystatus, StaffType, month, tot, createdby, tot, attendancetype));

//                                            if (moti != "jaishreeram")
//                                            {
//                                                string moti1 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstaffattendence where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} )begin
//                                            update tblstaffattendence set outtime='{1}' where cast(AttendenceDate as date)=cast('{1}'as date) and staffcode={0} select 'moti' end else select 'jaishreeram'", rfId, tot));
                                            //                                            }
                                            #endregion
                                        }
                                    }

                                    else
                                    {

                                        //If The User Name Doesn't Exist In The Database We Will Insert as Unknown          
                                        uname = "UnKnown";
                                        #region
                                        //int acadmicyear = 4;
                                        //string acadmicyear = operation.ExecuteScalar4Command(string.Format(@"select companycode from tblcompanymaster where rfidno=1 order by companycode desc"));
                                        //con.Close();

                                        //con.Open();

                                      
                                       // moti3 = operation.ExecuteScalar4Command(string.Format(@"select student_code from tblstudentmaster where Ref_No='{0}' 
                                        // and convert(varchar, student_code) in (select applicant_type from tbladmissionfeemaster where isnull(iscancelled,0)!=1 and acadmic_year={1})", rfId, acadmicyear));
                                        #endregion                                       
                                        SqlCommand di_running = new SqlCommand("sp_getstudentattendenceforRFIDNo", heartconnected);
                                        di_running.CommandType = CommandType.StoredProcedure;
                                        di_running.Parameters.AddWithValue("@Ref_No", rfId.ToString());
                                        SqlDataAdapter da = new SqlDataAdapter(di_running);
                                        DataTable dt = new DataTable();
                                        da.Fill(dt);                                                                              
                                        string moti3 = "";
                                        if (dt.Rows.Count > 0)
                                        {
                                            // Fetch the data...
                                            moti3 = Convert.ToString(dt.Rows[0]["student_code"]);
                                        }
                                        if (moti3 != "")
                                        {
                                            #region
//                                            string studentcode = operation.ExecuteScalar4Command(string.Format(@"select student_code from tblstudentmaster where Ref_No='{0}'", rfId));

//                                            string rollnumber = operation.ExecuteScalar4Command(string.Format(@"select roll_number from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

//                                            string Batchcode = operation.ExecuteScalar4Command(string.Format(@"select Batch_code from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

//                                            string classname = operation.ExecuteScalar4Command(string.Format(@"select Class_name from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

//                                            string division = operation.ExecuteScalar4Command(string.Format(@"select Division from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", studentcode, acadmicyear));

//                                            string present = "P";

//                                            int daystatus = 1;

//                                            int sem = 1;

//                                            //string month = "September";

//                                            int createdby = 1;

//                                            string attendancetype = "Biometric Attendance";//rfid                                            

//                                            string moti2 = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
//and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}'and Division='{5}' and Roll_Number='{6}')begin
//insert into tblstudentattendencedetails(StudentCode,Roll_Number,Batch_code,Class_name,Division,Acadmic_year,Present,AttendenceDate,Day_status,semester,AttendenceMonth,created_by,created_on,intime,attendancetype)
//values('{0}','{6}','{3}','{4}','{5}',{2},'{7}','{1}','{8}','{9}','{10}',{11},'{12}','{13}','{14}')select 'jaishreeram' end else select 'moti'", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber, present, daystatus, sem, month, createdby, tot, tot, attendancetype));

//                                            if (moti2 == "moti")
//                                            {
//                                                string moti4 = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentattendencedetails where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
//and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}')begin
//update tblstudentattendencedetails set outtime='{1}' where StudentCode='{0}' and cast(AttendenceDate as date)=cast('{1}' as date) 
//and Acadmic_year={2}and Batch_code='{3}' and Class_name='{4}' and Division='{5}' and Roll_Number='{6}'select 'moti' end else select 'jaishreeram' ", studentcode, tot, acadmicyear, Batchcode, classname, division, rollnumber));
//                                            }
#endregion
                                            //new ammu_coding
                                            SqlCommand ammuruning = new SqlCommand("sp_inserttblstudentattendencedetailsWithRFID", heartconnected);
                                            ammuruning.CommandType = CommandType.StoredProcedure;
                                            ammuruning.Parameters.AddWithValue("@rfId", rfId.ToString());
                                            ammuruning.Parameters.AddWithValue("@AttendenceDate", tot);
                                            ammuruning.Parameters.AddWithValue("@AttendenceMonth", month);
                                            ammuruning.Parameters.AddWithValue("@intime", tot);
                                            ammuruning.Parameters.AddWithValue("@outtime", tot);
                                            {
                                                ammuruning.ExecuteNonQuery();
                                                Console.WriteLine("🚩 Jai Shree Ram 🚩!");
                                            }
                                            //end
                                        }
                                        else
                                        {
                                            //jaishreeram backup coding
                                            #region
                                            //string present = "P";
                                            //int daystatus = 1;
                                            //string query = "insert into tblattendance (OrgId,MachineId,UserId,UserName,DateOfTransaction,Acadmic_year,present,created_on,Day_status,AttendenceMonth)Values('" + newOrgId + "'," + machineId + ",'" + rfId + "','" + uname + "','" + tot + "','" + acadmicyear + "','" + present + "','" + tot + "','" + daystatus + "','" + month + "') ";
                                            //SqlCommand cmd1 = new SqlCommand(query, con);
                                            //cmd1.ExecuteNonQuery();
#endregion
                                            SqlCommand kanagal_runing = new SqlCommand("sp_insertAlltblattendancebackupForBiometric", heartconnected);
                                            kanagal_runing.CommandType = CommandType.StoredProcedure;
                                            kanagal_runing.Parameters.AddWithValue("@OrgId", newOrgId.ToString());
                                            kanagal_runing.Parameters.AddWithValue("@MachineId", machineId.ToString());
                                            kanagal_runing.Parameters.AddWithValue("@UserId", rfId.ToString());
                                            kanagal_runing.Parameters.AddWithValue("@UserName", uname.ToString());
                                            kanagal_runing.Parameters.AddWithValue("@DateOfTransaction", tot.ToString());
                                            kanagal_runing.Parameters.AddWithValue("@AttendenceMonth", month.ToString());                                            
                                            {
                                                kanagal_runing.ExecuteNonQuery();
                                                Console.WriteLine("🚩 Jai Mata Di 🚩!");
                                            }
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
   
    //Function for Removing special charecters
    public string RemoveSpecialChars(string Motispecial)
    {
        string[] chars = new string[] { "$", "#", "*" };
        if (Motispecial != null)
        {
            for (int i = 0; i < chars.Length; i++)
            {
                if (Motispecial.Contains(chars[i]))
                {
                    Motispecial = Motispecial.Replace(chars[i], "");
                }
            }
        }
        return Motispecial;
    }

}