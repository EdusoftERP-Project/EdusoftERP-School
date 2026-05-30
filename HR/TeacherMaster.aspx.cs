using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class Master_TeacherMaster : System.Web.UI.Page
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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
        if (Session["Sname"] == null)
        {
            Response.Redirect("~/Master/OrganisationMaster.aspx", false);
            return;
        }
    }


    [WebMethod]
    public static List<string> GetProfessorName1(string ProfessorName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = string.Format(@" select staff_id,name,designation,experience,age,case when MarritalStatus=1 then 'Married' when MarritalStatus=2 then 
 'Unmarried' end MarritalStatus ,Convert(varchar(11),DOB,103) DOB,Email,case when posrGraduation='' then Graduation end Qualification
 ,Convert(varchar(11),application_date,103) Joining_Date,address,contactNo, case when gender=1 then 'Male' when gender=2 then 'Female' end as 'gender' 
  from tbl_HRStaffnew  
  where  Name like '%{1}%' and Acadmic_Year={0} and Department='TEACHER' and  isnull(iscancelled,0)!=1 order by Name", Convert.ToInt32(HttpContext.Current.Session["Year"]), ProfessorName);
           

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    var name = Convert.ToString(rows["Name"]);
                    name = name.Replace("'", "\\'");
                    var myaddresh = Convert.ToString(rows["Address"]);
                    myaddresh = myaddresh.Replace("'", "\\'");
                  ilist.Add(
                       name + "|" +  //0
                       Convert.ToString(rows["designation"]).ToUpper() + "|" +  //1
                       Convert.ToString(rows["Qualification"]).ToUpper() + "|" +//2
                       myaddresh + "|" +//3
                       Convert.ToString(rows["experience"]) + "|" +//4
                       Convert.ToString(rows["contactNo"] + "|" +//5
                       Convert.ToString(rows["Email"]) + "|" +//6
                       Convert.ToString(rows["MarritalStatus"]) + "|" +//7
                       Convert.ToString(rows["DOB"]) + "|" +//8
                       Convert.ToString(rows["age"]) + "|" +//9
                 
          Convert.ToString(rows["Joining_Date"]) + "|" +//10
          Convert.ToString(rows["staff_id"]) + "|" +//11
            Convert.ToString(rows["gender"]) + "|" +//12
                       Convert.ToString(rows["experience"]) //13

                    
                       )
                      
                       );


                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }






    //insert batchdetails
    
    [WebMethod]
    public static string InsertupdateTeacherDetails(List<string> ilist)
    {
        string strResult = "";
        ilist[1] = ilist[1].Replace("'", "''");
        ilist[7] = ilist[7].Replace("'", "''");
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[2] != "null" && ilist[2] != "" && ilist[2] != "MM/dd/yyyy" && ilist[2] != null)
            {
                date = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[2] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[2] = null;
            }
            if (ilist[9] != "null" && ilist[9] != "" && ilist[9] != "MM/dd/yyyy" && ilist[9] != null)
            {
                date = DateTime.ParseExact(ilist[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[9] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[9] = null;
            }


            if (ilist[15] != "null" && ilist[15] != "" && ilist[15] != "MM/dd/yyyy" && ilist[15] != null)
            {
                date = DateTime.ParseExact(ilist[15], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[15] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[15] = null;
            }
            string insertstatement = "";
            #region old
//            if (ilist[12] == "1")
//            {
//                insertstatement = string.Format(@"if not exists(select * from tblTeacherMaster where 
//lower(rtrim(ltrim(Teacher_Name)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={10}) begin insert into tblTeacherMaster
//                ([Teacher_Name] ,[Birth_date] ,[Age] ,[Landline_no]
//           ,[Mobile_no]  ,[Email_Id]  ,[Address] ,[Qualification] ,[Joining_Date] ,[Experience]
//           ,[Acadamic_Year],[Created_On] ,[Created_By],gender,document,post,approvedby,IsAssign,maritalstatus,staff_id)
//
//                values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',GETDATE(),'{11}','{12}','{13}','{14}','{15}',{16},'{17}','{18}'
//                ) select 100 end else begin select 150 end ", ilist[1], ilist[2], ilist[3], ilist[4] == "" ? "0" : ilist[4], ilist[5], ilist[6], ilist[7], ilist[8],
// ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[11], ilist[17], ilist[18], ilist[19], 0, ilist[14], ilist[0] == "" ? "-1" : ilist[0]);

//            }
//            else
//            {
//                insertstatement = string.Format(@"if exists(select * from tblTeacherMaster where 
// Teacher_Code={16} and Acadamic_Year={10}) begin update tblTeacherMaster 
//                 SET [Teacher_Name] = '{0}',
//                     [Birth_date]='{1}',
//                     [Age]={2},
//                     [Landline_no]='{3}',
//                     [Mobile_no]='{4}',
//                     [Email_Id]='{5}',
//                     [Address]='{6}',
//                     [Qualification]='{7}',
//                     [Joining_Date]='{8}',
//                     [Experience]='{9}',
//                     [Acadamic_Year]={10},
//                     [modified_On]=getdate(),
//                     [modified_By]={11},
//                     [gender]={12},
//                     [document]='{13}',
//                     [post]='{14}',
//                     [approvedby]='{15}',
//                     [maritalstatus]='{17}',
//                     [staff_id]='{18}',
//     
//                where Teacher_Code={16} select 50 end else begin select 150 end ",

//                            ilist[1].ToLower(), ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9],
//                        ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                        HttpContext.Current.Session["UserID"], ilist[11], ilist[17], ilist[18], ilist[19], ilist[0], ilist[14], ilist[0] == "" ? "-1" : ilist[0]);
//            }
//            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            #endregion
            #region Arvind
            string jaishreeram = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            using (SqlConnection heartconnected = new SqlConnection(jaishreeram))
            {
                SqlCommand di_running = new SqlCommand("Arvind_InsertHRtblTeacherMaster", heartconnected);
                di_running.CommandType = CommandType.StoredProcedure;
                di_running.Parameters.AddWithValue("@Teacher_Name", ilist[1].ToString());
                di_running.Parameters.AddWithValue("@Birth_date", ilist[2].ToString());
                di_running.Parameters.AddWithValue("@Age", ilist[3].ToString());
                di_running.Parameters.AddWithValue("@Landline_no", ilist[4] == "" ? "0" : ilist[4].ToString());
                di_running.Parameters.AddWithValue("@Mobile_no", ilist[5].ToString());
                di_running.Parameters.AddWithValue("@Email_Id", ilist[6].ToString());
                di_running.Parameters.AddWithValue("@Address", ilist[7].ToString());
                di_running.Parameters.AddWithValue("@Qualification", ilist[8].ToString());
                di_running.Parameters.AddWithValue("@Joining_Date", ilist[9]);
                di_running.Parameters.AddWithValue("@Experience", ilist[10].ToString());
                di_running.Parameters.AddWithValue("@Acadamic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                di_running.Parameters.AddWithValue("@Created_By", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                di_running.Parameters.AddWithValue("@Gender", ilist[11].ToString());
                di_running.Parameters.AddWithValue("@document", ilist[17].ToString());
                di_running.Parameters.AddWithValue("@post", ilist[18].ToString());
                di_running.Parameters.AddWithValue("@approvedby", ilist[19] == "" ? "" : ilist[16].ToString());
                di_running.Parameters.AddWithValue("@maritalstatus", ilist[14].ToString());
                di_running.Parameters.AddWithValue("@staff_id", ilist[0]);
                heartconnected.Open();
                int S_P_F_L_T = di_running.ExecuteNonQuery();
                if (S_P_F_L_T != 0 && ilist[12] == "1")
                {
                    strResult = "100";
                }
                else if (S_P_F_L_T != 0 &&  ilist[12] == "2")
                {
                    strResult = "50";
                }
                else
                {
                    strResult = "-1";
                }
                heartconnected.Close();
            }
            #endregion
        }
        catch (Exception)
        {
            //return null;
            return strResult;
        }
        return strResult;
    }
    
    [WebMethod]
    public static List<BusinessEntities> GetExistingTeacherDetailsforaddtable(string Teacher_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = ""; DataTable dta = new DataTable();

         

                if (Teacher_Code == "0")
                {
                    sql = string.Format(@"select distinct staff_id as 'Teacher_Code',Teacher_Name  ,subject,Gender,Landline_no,Mobile_no,Experience,age,post,document,approvedby,
convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,Qualification ,convert(varchar,birth_date,103) as birth_date,maritalstatus
from tblTeacherMaster where  ISNULL(iscancel,0)=0  and Acadamic_Year={0}", Convert.ToString(HttpContext.Current.Session["Year"]));
                }
                else
                {
                    sql = string.Format(@"select distinct staff_id as 'Teacher_Code',Teacher_Name  ,subject,Gender,Landline_no,Mobile_no,Experience,age,post,document,approvedby,
convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,Qualification ,convert(varchar,birth_date,103) as birth_date,maritalstatus
from tblTeacherMaster where  ISNULL(iscancel,0)=0 and staff_id={0} --Teacher_Code={0}
and Acadamic_Year={1}", Teacher_Code, Convert.ToString(HttpContext.Current.Session["Year"]));
            }
//           else if (Convert.ToInt32(radio) == 2)
//            {
//                if (Teacher_Code == "0")
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date
//from tblTeacherMaster where acadamic_year={0} and stafftype=2", Convert.ToInt32(HttpContext.Current.Session["year"]));
//               else
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,subject,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date
//from tblTeacherMaster where acadamic_year={0} and Teacher_Code={1} and stafftype=2", Convert.ToInt32(HttpContext.Current.Session["year"]), Teacher_Code);
//            }
//            else if (Convert.ToInt32(radio) == 3)
//            {
//                if (Teacher_Code == "0")
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date
//from tblTeacherMaster where acadamic_year={0} and  stafftype=3", Convert.ToInt32(HttpContext.Current.Session["year"]), Teacher_Code);
//                else
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,subject,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date
//from tblTeacherMaster where acadamic_year={0} and Teacher_Code={1} and stafftype=3", Convert.ToInt32(HttpContext.Current.Session["year"]), Teacher_Code);
//            }
//            else if (Convert.ToInt32(radio) == 4)
//            {
//                if (Teacher_Code == "0")
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,subject,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date,
//case when StaffType=1 then 'Teacher' when StaffType=2 then 'Clerk' when StaffType=3 then 'Other' end 'StaffTypes'
//from tblTeacherMaster where acadamic_year={0} and isnull(iscancel,0)=0", Convert.ToInt32(HttpContext.Current.Session["year"]));
//                else
//                    sql = string.Format(@"select distinct Teacher_Code,upper(ltrim(rtrim(Surname)))+' '+upper(ltrim(rtrim(Teacher_Name)))+' '+upper(ltrim(rtrim(fathername))) as 'Name',Surname,fathername,subject,Teacher_Name,Gender,Landline_no,Mobile_no,Experience,age,
//convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,stafftype,Qualification ,convert(varchar,birth_date,103) as birth_date
//from tblTeacherMaster where acadamic_year={0} and Teacher_Code={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Teacher_Code);
//            }
   
            DataTable dt = opration.GetTable4Command(sql);

         
                //dta = dt.DefaultView.ToTable(true, "Name", "Mobile_no", "Experience", "Joining_Date", "Address", "Qualification", "StaffTypes");

            dta = dt.DefaultView.ToTable(true, "Teacher_Name", "Mobile_no", "Experience", "Joining_Date", "Address", "Qualification");
            
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Teacher_Code"]);
                    bussiness.CreditPoint = Convert.ToString(row["post"]);
                    bussiness.ColUserName = Convert.ToString(row["document"]);
                    bussiness.Access = Convert.ToString(row["approvedby"]);
                
                    bussiness.Name = Convert.ToString(row["Teacher_Name"]).ToUpper();
                 
                    bussiness.Gender = Convert.ToString(row["Gender"]);
                    bussiness.ColContactNo = Convert.ToString(row["Landline_no"] == null ? "" : row["Landline_no"] == "NULL" ? "" : row["Landline_no"]);
                    bussiness.FatherMobile = Convert.ToString(row["Mobile_no"] == null ? "" : row["Mobile_no"] == "NULL" ? "" : row["Mobile_no"]);
                    bussiness.Email = Convert.ToString(row["Email_Id"]).ToLower() == "NULL" ? "" : Convert.ToString(row["Email_Id"]).ToLower();
                    bussiness.Address = Convert.ToString(row["Address"] == null ? "" : row["Address"] == "NULL" ? "" : row["Address"]).ToUpper();
                    bussiness.Quantity = Convert.ToString(row["Qualification"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["Joining_Date"] == null ? "" : row["Joining_Date"] == "NULL" ? "" : row["Joining_Date"]);
                    bussiness.Education = Convert.ToString(row["Experience"] == null ? "" : row["Experience"] == "NULL" ? "" : row["Experience"]);
                    bussiness.BirthDate = Convert.ToString(row["birth_date"]);
                    bussiness.num = Convert.ToInt32(row["age"]);
                    bussiness.Paper2 = Convert.ToString(row["maritalstatus"]);
       
                    //if (Convert.ToInt32(radio) == 4)
                    //    bussiness.Source = Convert.ToString(row["StaffTypes"]);
                    //if (Convert.ToInt32(radio) == 4 || Convert.ToInt32(radio) == 1)
                    //{
                    //    bussiness.Subject = Convert.ToString(row["subject"] == null ? "" : row["subject"] == "NULL" ? "" : row["subject"]).ToUpper();
                    //}
                    ilist.Add(bussiness);
                }
            }
            HttpContext.Current.Session["dt"] = dta;
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            //operation.createhtml(dtview, "ListofStaff", "List of Staff", 0);
        }
        catch (Exception e)
        {

        }
    }
}
