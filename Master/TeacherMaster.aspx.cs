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

public partial class Master_TeacherMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
            string selectstatment = string.Format(@"select distinct ID,Professor_Name,letterfor,i.Experience,i.education,i.contact,i.address,i.email,Convert(varchar(11),a.InterviewDate,103)InterviewDate,a.subject_name
 from tblOfferLetter a,tblinterview i where Professor_Name like '{1}%' and a.professor_name=i.Name
 and acadmicyear='{0}' order by Professor_Name", Convert.ToInt32(HttpContext.Current.Session["Year"]), ProfessorName);
           

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    //ilist.Add(
                    //    Convert.ToString(rows["name"]).ToUpper() + "|" +

                    //    Convert.ToString(rows["InterviewDate"]).ToUpper() );
                    ilist.Add(
                       Convert.ToString(rows["Professor_Name"]).ToUpper() +"|"+
                       Convert.ToString(rows["letterfor"]).ToUpper() +"|"+
                       Convert.ToString(rows["education"]).ToUpper()+"|"+
                       Convert.ToString(rows["Address"]).ToUpper()+"|"+
                       Convert.ToString(rows["Experience"]) + "|" +
                       Convert.ToString(rows["contact"] +"|"+
                       Convert.ToString(rows["email"]) +"|"+
                       Convert.ToString(rows["InterviewDate"])
                       //Convert.ToString(rows["subject_name"])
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
            if (ilist[12] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblTeacherMaster where 
lower(rtrim(ltrim(Teacher_Name)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={10}) begin insert into tblTeacherMaster
                ([Teacher_Name] ,[Birth_date] ,[Age] ,[Landline_no]
           ,[Mobile_no]  ,[Email_Id]  ,[Address] ,[Qualification] ,[Joining_Date] ,[Experience]
           ,[Acadamic_Year],[Created_On] ,[Created_By],gender,document,post,approvedby)

                values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',GETDATE(),'{11}','{12}','{13}','{14}','{15}'
                ) select 100 end else begin select 150 end ", ilist[1], ilist[2], ilist[3], ilist[4] =="" ? "0" : ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[11], ilist[17], ilist[18], ilist[19]);
                      
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblTeacherMaster where 
 Teacher_Code={16} and Acadamic_Year={10}) begin update tblTeacherMaster 
                 SET [Teacher_Name] = '{0}',
                     [Birth_date]='{1}',
                     [Age]={2},
                     [Landline_no]='{3}',
                     [Mobile_no]='{4}',
                     [Email_Id]='{5}',
                     [Address]='{6}',
                     [Qualification]='{7}',
                     [Joining_Date]='{8}',
                     [Experience]='{9}',
                     [Acadamic_Year]={10},
                     [modified_On]=getdate(),
                     [modified_By]={11},
                     [gender]={12},
                     [document]='{13}',
                     [post]='{14}',
                     [approvedby]='{15}'
     
                where Teacher_Code={16} select 50 end else begin select 150 end ",

                            ilist[1].ToLower(), ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9],
                        ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                        HttpContext.Current.Session["UserID"], ilist[11], ilist[17], ilist[18], ilist[19],ilist[0]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception)
        {
            return null;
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
                    sql = string.Format(@"select distinct Teacher_Code,Teacher_Name  ,subject,Gender,Landline_no,Mobile_no,Experience,age,post,document,approvedby,
convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,Qualification ,convert(varchar,birth_date,103) as birth_date
from tblTeacherMaster where ISNULL(iscancel,0)=0", Convert.ToInt32(HttpContext.Current.Session["year"]));
                }
                else
                {
                    sql = string.Format(@"select distinct Teacher_Code,Teacher_Name  ,subject,Gender,Landline_no,Mobile_no,Experience,age,post,document,approvedby,
convert(varchar,Joining_Date,103) as Joining_Date,Email_Id,Address,Qualification ,convert(varchar,birth_date,103) as birth_date
from tblTeacherMaster where ISNULL(iscancel,0)=0 and Teacher_Code={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Teacher_Code);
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
