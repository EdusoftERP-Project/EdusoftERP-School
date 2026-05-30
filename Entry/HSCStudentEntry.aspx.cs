using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Entry_HSCStudentEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> Get22ssss(string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode from tblclassmaster where batchcode like '%JR%' and Class_Name like '%12%' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    //business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    //business.Division = Convert.ToString(rows["division"]).ToUpper();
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
    public static List<BusinessEntities> getstandard(string section)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Class_Name from tblclassmaster where batchcode='{0}' and acadmic_year={1} and class_name like '12%'", section, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    //business.Division = Convert.ToString(rows["division"]).ToUpper();
                    //business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
            string selectstatment = string.Format(@"select distinct division from tblclassmaster where Class_Name='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    //business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    //business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    //business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static List<BusinessEntities> Getdata(string standard, string Division, Int32 Isupdate, string Subject)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string insertstatement = "", StrResult = "";
            if (Isupdate == 1)

                insertstatement = string.Format(@"select distinct isnull(Roll_Number,0) RN,a.Class_name,acadmicyear 'Year',upper(Applicant_type) as ID,
Surname +' '+Name+' '+ Father_Name as 'Name',
upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,GR_Number,a.class_Name,
a.Division,a.batch_code from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0}  
and Applicant_type not in(select distinct student_code from tblHSCStudentEntry where Acadmic_year={0} and subjectid={3}) and
isnull(iscancelled,0)=0 and a.Class_name='{1}' and a.Division='{2}'  order by RN asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, Division, Subject);

            else
            {

//                insertstatement = string.Format(@"select distinct isnull(Roll_Number,0) RN,a.Class_name,acadmicyear 'Year',upper(Applicant_type) as ID,
//Surname +' '+Name+' '+ Father_Name as 'Name',
//upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,GR_Number,a.class_Name,
//a.Division,a.batch_code from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
//where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and 
//ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
//a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and subjectid={3}   
//and Applicant_type=student_code  and a.Class_name=j.class_name and a.Acadmic_Year=j.acadmic_year and
//isnull(iscancelled,0)=0 and a.Class_name='{1}' and a.Division='{2}'  order by RN asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, Division, Subject);

                insertstatement = string.Format(@"select distinct isnull(Roll_Number,0) RN,a.Class_name,acadmicyear 'Year',upper(Applicant_type) as ID,
Surname +' '+Name+' '+ Father_Name as 'Name',
upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,a.GR_Number,a.class_Name,
a.Division,a.batch_code,Remark from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblHSCStudentEntry e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and 
ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0}  
and Applicant_type=student_code  and a.Class_name=e.class_name and a.Acadmic_Year=e.acadmic_year 
and Applicant_type  in(select distinct student_code from tblHSCStudentEntry where Acadmic_year={0} and subjectid={3}) and
isnull(iscancelled,0)=0 and a.Class_name='{1}' and a.Division='{2}'  order by RN asc
", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, Division, Subject);
                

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
                    business.GRNumber = Convert.ToString(row["GR"]);
                    business.FormNumber = Convert.ToString(row["class_Name"]);
                    if (Isupdate == 1)
                        business.Remark1 = "";
                    else
                        business.Remark1 = Convert.ToString(row["remark"]);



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
    public static List<BusinessEntities> GetSubjectType(string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblJRcoursemaster 
where   batchcode='{0}' and acadmic_year={1}", standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.SubjectCode = Convert.ToString(rows["subjectCode"]).ToUpper();
                    business.Title = Convert.ToString(rows["Title"]);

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
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "", insertstatement = "";

        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (Convert.ToInt32(ilist[4]) == 1)

                insertstatement = string.Format(@"if not exists(select distinct student_code from tblHSCStudentEntry where acadmic_year={5} and 
student_code={0} and SubjectId={4}) begin insert into tblHSCStudentEntry(
Student_Code,Class_name,Division,Gr_Number,SubjectId,Acadmic_year,Created_on,Created_by,Remark) values
({0},'{1}','{2}','{3}',{4},{5},Getdate(),{6},'{7}') select 1 end else begin select 2 end ", ilist[1], ilist[5], ilist[0], ilist[2], ilist[6],
                            Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[3]);
            else if (Convert.ToInt32(ilist[4]) == 2)

                insertstatement = string.Format(@"if exists(select distinct student_code from tblHSCStudentEntry where acadmic_year={7} and 
student_code={0} and SubjectId='{4}') begin update tblHSCStudentEntry set
Class_name='{1}',Division='{2}',Gr_Number='{3}',SubjectId='{4}',Remark='{5}',modified_on=getdate(),modified_by={6}
where Acadmic_year={7} and Student_Code={0}
select 2 end else begin select 50 end", ilist[1], ilist[5], ilist[0], ilist[2], ilist[6], ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception es)
        {

        }
        return strResult;
    }
}