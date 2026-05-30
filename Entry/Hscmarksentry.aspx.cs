using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Entry_Hscmarksentry : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> Getdata(string standard, string Division, Int32 Isupdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string insertstatement = "", StrResult = "";
            if (Isupdate == 1)

                insertstatement = string.Format(@"select distinct isnull(Roll_Number,0) RN,acadmicyear 'Year',upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',
upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,GR_Number,a.class_Name,
a.Division,a.batch_code from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0}  
and Applicant_type not in(select distinct CONVERT(varchar,student_code) from tblsscmarksentry where Acadmic_year={0} ) and
isnull(iscancelled,0)=0 and a.Class_name='{1}' and a.Division='{2}'  order by RN asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, Division);

            else
            {
                insertstatement = string.Format(@"select distinct isnull(Roll_Number,0) RN,acadmicyear 'Year',upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',
upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,a.GR_Number,
a.class_Name,outof TotalMarks,Total StudentTotalMrks,a.Division,a.batch_code 
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblsscmarksentry j 
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and a.division=c.division and 
convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and 
Applicant_type=CONVERT(varchar,Applicant_type)   and a.Class_name=j.Class_name and 
a.Acadmic_Year=j.acadmic_year and isnull(iscancelled,0)=0 and a.acadmic_year={0} and a.Class_name='{1}' and a.Division='{2}'  order by RN asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, Division);
            }
            DataTable dtdetails = operation.GetTable4Command(insertstatement);

            if (dtdetails.Rows.Count > 0)
            {
                foreach (DataRow row in dtdetails.Rows)
                {

                    BusinessEntities business = new BusinessEntities();

                    business.RollNumber = Convert.ToInt32(row["RN"]);
                    business.StudentCode = Convert.ToString(row["ID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.GRNumber = Convert.ToString(row["class_name"]);
                    business.FormNumber = Convert.ToString(row["division"]);
                    business.FatherName = Convert.ToString(row["BatchCode"]);
                    //business.Marathi = Convert.ToString(row["GR"]);
                    //business.Maths = Convert.ToString(row["GR"]);
                    //business.Science = Convert.ToString(row["GR"]);
                    //business.Socialscience1 = Convert.ToString(row["GR"]);
                    //business.Socialscience2 = Convert.ToString(row["GR"]);
                    //business.Socaialservice = Convert.ToString(row["GR"]);
                    business.Total1 = 0;

                    business.Paper1T = 0;

                    business.Paper2T = 0;
                    business.Paper3T = 0;
                    business.Paper4T = 0;
                    business.Paper5T = 0;
                    business.Paper4A = 0;

                    business.Paper5A = 0;
                    business.Paper6A = 0;










                    if (Isupdate == 2)
                    {
                        business.Total1 = 0;
                        //Convert.ToInt32(row["TotalMarks"]);
                        business.Total2 = Convert.ToInt32(row["StudentTotalMrks"]);
                    }

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }
     [WebMethod]
    public static List<BusinessEntities> getstandard(string section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Class_Name,batchcode,division,class_id from tblclassmaster where batchcode='{0}' and acadmic_year={1} and class_name like '12%'", section, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                   business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
     [WebMethod]
     public static List<BusinessEntities> GetDivision(string standard)
        {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         OperationClass opration = new OperationClass();
         try
         {
             string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where Class_Name='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

             DataTable dt = opration.GetTable4Command(selectstatment);
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow rows in dt.Rows)
                 {
                     BusinessEntities business = new BusinessEntities();

                     business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                     business.Class = Convert.ToInt32(rows["class_id"]);
                     business.Division = Convert.ToString(rows["division"]).ToUpper();
                     business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                     ilist.Add(business);
                 }
             }
         }
         catch (Exception)
         {
         }
         return ilist;
     }


     [WebMethod]
     public static List<BusinessEntities> GetMarks(string standard)
     {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         OperationClass operation = new OperationClass();
         try
         {
             string insertstatement = "", StrResult = "";

             insertstatement = string.Format(@"select distinct TotalMarks from tblssctopper where Acadmic_year={0} and Class='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard);


             DataTable dtdetails = operation.GetTable4Command(insertstatement);

             if (dtdetails.Rows.Count > 0)
             {
                 foreach (DataRow row in dtdetails.Rows)
                 {

                     BusinessEntities business = new BusinessEntities();

                     //business.Total1 = Convert.ToInt32(row["TotalMarks"]);
                     business.Total1 = 0;
                     ilist.Add(business);
                 }
             }
         }
         catch (Exception es)
         {

         }
         return ilist;
     }

     [WebMethod]
     public static string InsertupdateMarkDetails(List<string> ilist)
     {
         string strResult = "", insertstatement = "";

         OperationClass operationclass = new OperationClass();
         if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
             operationclass.AcadmicYear();
         Int32 totalmarks = 0;
         try
         {

             totalmarks = Convert.ToInt32(ilist[5]) + Convert.ToInt32(ilist[6]) + Convert.ToInt32(ilist[7]) + Convert.ToInt32(ilist[8]) + Convert.ToInt32(ilist[9]) + Convert.ToInt32(ilist[10]) + Convert.ToInt32(ilist[11]) + Convert.ToInt32(ilist[12]) + Convert.ToInt32(ilist[13]);

             if (Convert.ToInt32(ilist[15]) == 1)

                 insertstatement = string.Format(@"if not exists(select distinct student_code from tblhscmarksentry where Acadmic_year={18} and student_code={0}) 
begin insert into tblhscmarksentry(
student_code,roll_no,student_name,Batch_Code,class_name,Division,Gr_No,English,Hindi,Marathi,Maths,ITC,Science,SocialScience1,
SocialScience2,SocialServices,outof,Total,Acadmic_year,Created_on,Created_by) values
({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}',
'{17}','{18}',Getdate(),'{19}')end else
begin update tblhscmarksentry set English='{7}',Hindi='{8}',Marathi='{9}',Maths='{10}',ITC='{11}',Science='{12}',
SocialScience1='{13}',SocialScience2='{14}',SocialServices='{15}'
where Batch_Code='{3}' and roll_no={1} and student_code={0}
and Acadmic_year={18} end select 1", ilist[1], ilist[3], ilist[2], ilist[17], ilist[16], ilist[0], ilist[4], ilist[5], ilist[6], ilist[7],//9
            ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[18], totalmarks,//ilist[14],//17
           Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
             else if (Convert.ToInt32(ilist[15]) == 2)
             {
                 insertstatement = string.Format(@"if exists(select distinct student_code from tblhscmarksentry where acadmic_year={18} and 
student_code={0}) begin update tblhscmarksentry set
student_code={0},roll_no='{1}',student_name='{2}',Batch_Code='{3}',class_name='{4}',Division='{5}',Gr_No='{6}',English='{7}'
,Hindi='{8}',Marathi='{9}',Maths='{10}',ITC='{11}',Science='{12}',SocialScience1='{13}',
SocialScience2='{14}',SocialServices='{15}',outof='{16}',Total='{17}',modified_on=getdate(),modified_by={19}
where Acadmic_year={18} and student_code={0}
select 2 end else begin select 50 end", ilist[1], ilist[3], ilist[2], ilist[17], ilist[16], ilist[0], ilist[4], ilist[5], ilist[6], ilist[7],//9
            ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[18], ilist[14],//17
           Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));

                 //  operationclass.ExecuteScalar4Command(string.Format(@"update tblssctopper set TotalMarks={0} and Acadmic_year={1}", ilist[6], Convert.ToInt32(HttpContext.Current.Session["Year"])));
             }
             strResult = operationclass.ExecuteScalar4Command(insertstatement);
         }
         catch (Exception es)
         {

         }
         return strResult;
     }
}
   
