using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Text;
using System.IO;

public partial class Document_StudentListfordegree : System.Web.UI.Page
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

        
        ////if (Request.QueryString["Name"] == "Student List For ALL Batches")
        ////    normalexcelfilestudentlist("0");
        ////else if (Request.QueryString["Name"] == "Student List")
        ////    normalexcelfilestudentlist("0");

        if (Request.QueryString["Name"] == "Student List(only new)")
            normalexcelfilestudentlist1("0");
        else if (Request.QueryString["Name"] == "Student List")
            normalexcelfilestudentlist("0");

    }


    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'prim%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (batchcode == "JR.COLLEGE")
            {

                selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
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
    public static List<BusinessEntities> GetStandard(string BatchCode, string Std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            //if (BatchCode == "JR.COLLEGE")
            //{
                sql = string.Format("select * from tblbatchmaster where BatchCode='JR.COLLEGE' and batch_for like '{1}%'  and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Std);
            //}
            //else
            //{
            //    sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //}
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"] == DBNull.Value ? "YYY" : dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division, int Gender, Int32 code, string Active, string Std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "", condition1 = "";
        try
        {
            if (BatchCode == "JR.COLLEGE")
            {
                if (BatchCode != "Select" && BatchCode != "0")
                {
                    if (BatchCode.ToLower() != "yyy")
                    {
                        condition = " and a.batch_code = '" + BatchCode + "'";
                    }
                }

                //if (ClassID == "0")
                //{
                //    condition += " and a.class_name like '" +  Std + "%'";
                //}
                
               
                    if (ClassID == "11SCIENCE")
                    {
                        condition += " and a.class_name like '%11SCIENCE%'";
                    }
                    if (ClassID == "11COMMERCE AIDED")
                    {
                        condition += " and a.class_name like '%11COMMERCE AIDED%'";
                    }
                    if (ClassID == "11COMMERCE UNAIDED")
                    {
                        condition += " and a.class_name like '%11COMMERCE UNAIDED%'";
                    }

                    if (ClassID == "12SCIENCE")
                    {
                        condition += " and a.class_name like '%12SCIENCE%'";
                    }
                    if (ClassID == "12SCIENCE WITH I.T")
                    {
                        condition += " and a.class_name like '%12SCIENCE WITH I.T%'";
                    }
                    if (ClassID == "12COMMERCE UNAIDED WITH I.T")
                    {
                        condition += " and a.class_name like '%12COMMERCE UNAIDED WITH I.T%'";
                    }
                    if (ClassID == "12COMMERCE UNAIDED")
                    {
                        condition += " and a.class_name like '%12COMMERCE UNAIDED%'";
                    }
                    if (ClassID == "12COMMERCE AIDED WITH I.T")
                    {
                        condition += " and a.class_name like '%12COMMERCE AIDED WITH I.T%'";
                    }
                    if (ClassID == "12COMMERCE AIDED")
                    {
                        condition += " and a.class_name like '%12COMMERCE AIDED%'";
                    }
                    if (ClassID == "12COMMERCE AIDED FREESHIP FEES")
                    {
                        condition += " and a.class_name like '%12COMMERCE AIDED FREESHIP FEES%'";
                    }
                    if (ClassID == "12COMMERCE AIDED NON FREESHIP FEES")
                    {
                        condition += " and a.class_name like '%12COMMERCE AIDED NON FREESHIP FEES%'";
                    }
                    if (ClassID == "12COMMERCE AIDED FREESHIP FEES WITH I.T")
                    {
                        condition += " and a.class_name like '%12COMMERCE AIDED FREESHIP FEES WITH I.T%'";
                    }

              

                if (Gender == 1)
                {
                    condition1 += " and lower(d.Gender)='female'";
                }
                else if (Gender == 2)
                {
                    condition1 += " and lower(d.Gender)='male'";
                }
                //else if(Gender ==4)
                //{
                //    condition1 += "and lower(a.Roll_Number)";
                //}
                else
                {
                    //condition += "";
                }
            }
            else
            {
                if (BatchCode != "Select" && BatchCode != "0")
                {
                    if (BatchCode.ToLower() != "yyy")
                    {
                        condition = " and a.batch_code = '" + BatchCode + "'";
                    }
                }
                if (ClassID != "" && ClassID != "0")
                {
                    condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
                }
                if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
                {
                    condition += " and lower(a.division)='" + Division + "'";
                }
                if (Gender == 1)
                {
                    condition1 += " and lower(d.Gender)='female'";
                }
                else if (Gender == 2)
                {
                    condition1 += " and lower(d.Gender)='male'";
                }
                //else if(Gender ==4)
                //{
                //    condition1 += "and lower(a.Roll_Number)";
                //}
                else
                {
                    //condition += "";
                }
            }
            if (Convert.ToInt32(Gender) == 1 || Convert.ToInt32(Gender) == 2)
            {
                if (Active == "9")
                {
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class', isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name and a.acadmic_year={1}  and 
a.division=c.division {0} {2} and convert(varchar, d.student_code)=a.applicant_type and a.acadmic_year=c.acadmic_year 
           order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);

                }
                else {
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class', isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name and a.acadmic_year={1} and isnull(iscancelled,0)={3} and 
a.division=c.division {0} {2} and convert(varchar, d.student_code)=a.applicant_type and a.acadmic_year=c.acadmic_year 
           order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, Active);

                }
            }

            if (Convert.ToInt32(Gender) == 4)
            {
                if (Active == "9")
                {
                    sql = string.Format(@"select distinct Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name   and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
                }
                else {
                    sql = string.Format(@"select distinct Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)={2}  and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
            }
            if (Convert.ToInt32(Gender) == 3)
            {
                if (Active == "9")
                {
                    sql = string.Format(@"select distinct Applicant_type,iscancelled,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date,a.class_name 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',d.Gender,a.Father_Name,c.CLASS_Id,Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name   and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,d.Gender,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
                }
                else {
                    sql = string.Format(@"select distinct Applicant_type,iscancelled,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date,a.class_name 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',d.Gender,a.Father_Name,c.CLASS_Id,Discount_Note,a.Form_Number
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)={2}  and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,d.Gender,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
            }

            if (Convert.ToInt32(Gender) == 5)
            {
                if (Active == "9")
                {
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name','-' Mother_name,'-' DOB,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class',a.class_name,Form_Number,convert(varchar(12),Admission_date,103)Admission_date,
Discount_Note,Contact_NO contact
from  tbladmissionfeemaster a,tblclassmaster c
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name   and a.acadmic_year=c.acadmic_year and a.Applicant_type='NEW' and
a.division=c.division  and  a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
                }
                else {
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name','-' Mother_name,'-' DOB,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, a.class_name 'class',a.class_name,Form_Number,convert(varchar(12),Admission_date,103)Admission_date,
Discount_Note,Contact_NO contact
from  tbladmissionfeemaster a,tblclassmaster c
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)={2}  and a.acadmic_year=c.acadmic_year and a.Applicant_type='NEW' and
a.division=c.division  and  a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
            }


            DataTable dt = opration.GetTable4Command(sql);

            DataSet ds = new DataSet();
            ds = new Student_list();
            int cnt = 1;

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    string sph = "", fph = "", mph = "", call = "";
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    //bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Name = Convert.ToString(row["s_name"]);
                    bussiness.Name1 = Convert.ToString(row["Mother_name"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["DOB"]);
                    bussiness.strClass = Convert.ToString(row["Class"]) + '/' + Convert.ToString(row["Division"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Applicant_type"]).ToUpper();

                    //bussiness.ColEmail = Convert.ToString(row["iscancelled"]).ToUpper();
                    //bussiness.Exam = Convert.ToString(row["Discount_Note"]).ToUpper();  //  concession
                    bussiness.Exam = Convert.ToString(row["Division"]);
                    bussiness.FatherMobile = Convert.ToString(row["Contact"]);
                    //Convert.ToString(row["Discount_Note"]).ToUpper();

                    if (Convert.ToInt32(Gender) == 5)
                    {

                        //bussiness.BranchName = Convert.ToString(row["res_address"]);
                        bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.GRNumber = Convert.ToString(row["Admission_date"]);
                        bussiness.Name1 = "-";
                        bussiness.BirthDate = "-";
                        bussiness.FatherMobile = Convert.ToString(row["Contact"]);

                    }
                    else
                    {
                        bussiness.Uid = Convert.ToString(row["Uid"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        if (Convert.ToString(row["gr_number"]) == "0")
                        {
                            string str = opration.ExecuteScalar4Command(string.Format(@"select gr_number from tbladmissionfeemaster where applicant_type='{0}'", Convert.ToString(row["Applicant_type"]).ToUpper()));

                            bussiness.GRNumber = str;
                        }
                        else
                        {
                            bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        }
                        //bussiness.Name1 = Convert.ToString(row["Mother_name"]).ToUpper();
                        //bussiness.BirthDate = Convert.ToString(row["DOB"]);


                        if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                            if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                                sph = Convert.ToString(row["Self_Mobile"]);
                        if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                            if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                                fph = Convert.ToString(row["Father_Mobile"]);
                        if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                            if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                                mph = Convert.ToString(row["Mother_Mobile"]);

                        if (sph != "")
                            call = (sph).Trim();
                        else if (sph == "" && fph != "")
                            call = fph.Trim();
                        else if (fph == "" && mph != "" && sph == "")
                            call = mph.Trim();

                        bussiness.FatherMobile = call;
                    }
                    ilist.Add(bussiness);

                    DataRow dr1 = ds.Tables["Student_list"].NewRow();
                    dr1["Sr_No"] = cnt;


                    dr1["Batch_Code"] = Convert.ToString(row["Batch_Code"]);
                    //dr1["Name"] = Convert.ToString(row["name"]);
                    dr1["Name"] = Convert.ToString(row["s_name"]);
                    dr1["Class"] = Convert.ToString(row["Class"]);
                    dr1["Div"] = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();

                    dr1["Standard"] = Convert.ToString(row["Class"]).ToUpper() + "/" + Convert.ToString(row["Division"]).ToUpper();
                    dr1["StudentCode"] = Convert.ToString(row["Applicant_type"]).ToUpper();
                    dr1["Uid"] = Convert.ToString(row["Form_Number"]).ToUpper();

                    // dr1["Res_Address"] = Convert.ToString(row["res_address"]).ToUpperInvariant();
                  //  dr1["ContactNo"] = call;
                    if (Convert.ToInt32(Gender) == 5)
                    {
                        dr1["Mother_name"] = "-";
                        dr1["Birth_date"] = "-";
                        dr1["Roll_No"] = Convert.ToInt32(row["roll_number"]);
                        dr1["GR_No"] = Convert.ToString(row["Admission_date"]);
                        dr1["ContactNo"] = Convert.ToString(row["contact"]);

                    }
                    else
                    {
                      //  dr1["Uid"] = Convert.ToString(row["Uid"]);
                        dr1["Roll_No"] = Convert.ToInt32(row["roll_number"]);
                        dr1["GR_No"] = Convert.ToString(row["gr_number"]);
                        dr1["Mother_name"] = Convert.ToString(row["Mother_name"]);
                        dr1["Birth_date"] = Convert.ToString(row["DOB"]);
                        dr1["ContactNo"] = call;
                    }
                    ds.Tables["Student_list"].Rows.Add(dr1);
                    //dr1["res_address"]=Convert.ToString(row["res_address"]);

                    DataTable dts = ds.Tables[0];

                   // HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Mother_name", "Standard", "Roll_No", "Birth_date", "GR_No", "Uid", "ContactNo");
                   // HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Mother_name", "Standard", "Roll_No", "Birth_date", "GR_No", "ContactNo");


                    HttpContext.Current.Session["Studentlist2"] = null;
                    HttpContext.Current.Session["Studentlist"] = null;

                    if (Gender == 5)
                    {
                        HttpContext.Current.Session["Studentlist2"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Mother_name", "Standard", "Uid", "Birth_date", "GR_No", "ContactNo");
                    }
                    else
                    {
                        //  HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Standard", "Roll_No", "Name", "Mother_name", "Birth_date", "GR_No", "ContactNo", "Uid");
                        HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Standard", "Roll_No", "Name", "Mother_name", "Birth_date", "GR_No", "ContactNo");
                    }

                    cnt++;
                }
            }
            HttpContext.Current.Session["StudentList1"] = ds;
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    public static string CreateWordFile_(DataTable dt)
    {
        string status = "";
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder strmomreport = new StringBuilder();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Arial;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"\par\fs26 \b");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399\brdrs " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs20 \b " + Address + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par\fs26\ul \b STUDENT LIST \b0 \ul0\cf0\qc");
            // strmomreport.Append("");
            strmomreport.Append(@"\par\par\fs24 Batch Code: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @"\b0 \cf0\ql\tab\tab Class :" + Convert.ToString(dt.Rows[0]["Class"]) + @"\tab\tab Division:" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper());
            strmomreport.Append("");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   Roll No \b0\cell\qc");
            strmomreport.Append(@"\fs26 \b Name \b0\cell\qc");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   GR No  \b0\cell\qc");
            strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   Adm. Date  \b0\cell\qc");
            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"{");
                for (int i = 0; i < 4; i++)
                    if (i == 0)
                        strmomreport.Append(@"\fs26 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + dt.Rows[k]["roll_number"].ToString() + @" \cell\qc");
                    else if (i == 1)
                        strmomreport.Append(@"\fs26  " + dt.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 2)
                        strmomreport.Append(@"\fs26  " + dt.Rows[k]["gr_number"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 3)
                        strmomreport.Append(@"\fs26  " + dt.Rows[k]["Date"].ToString() + @"\cf0\ql \cell\qc");

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth4500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\row }");
            strmomreport.Append(@"}");

            strmomreport.Append("}");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/studentlist.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
            status = "Success";
        }
        catch (Exception)
        {
            status = "Error";

        }
        return status;
    }

    public static string CreateWordFile(DataTable dt)
    {
        string status = "";
        OperationClass operation = new OperationClass();
        try
        {


            StringBuilder strmomreport = new StringBuilder();
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2329\brdrs " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs20 \b " + Address + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");

            strmomreport.Append(@"\par");

            strmomreport.Append(@"\par\fs20\ul \b STUDENT LIST \b0 \ul0\cf0\qc");
            strmomreport.Append(@"\par\par\fs20 Batch Code: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @"\b0 \tab\tab Class: " + Convert.ToString(dt.Rows[0]["Class"]) + @"\tab\tab Division: " + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + @" \cf0\ql");

            strmomreport.Append("");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");


            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sr\b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  RN \b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Name  \b0\cell\qc");
            strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  GR No  \b0\cell\qc");

            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"{");
                for (int i = 0; i < 4; i++)
                    if (i == 0)
                        strmomreport.Append(@"\fs20 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + (k + 1) + @" \cell\qc");
                    else if (i == 1)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["roll_number"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 2)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["Name"].ToString() + @"\cf0\ql \cell\qc");
                    else if (i == 3)
                        strmomreport.Append(@"\fs20  " + dt.Rows[k]["gr_number"].ToString() + @"\cf0\ql \cell\qc");

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth600\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth700\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            strmomreport.Append(@"\row }");
            strmomreport.Append(@"}");
            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/studentlist.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
            status = "Success";
        }
        catch (Exception)
        {
            status = "Error";

        }
        return status;
    }

    [WebMethod]
    public static string CreateMarksheet()
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // HttpContext.Current.Session[""] = dt;
            //strmsg = CreateWordFile(dt);
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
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
    public static string CreateStudentListinHtml(string Gender)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = new DataTable();
            DataTable dta1 = new DataTable();

            if (Gender == "5")
            {
                dta1 = (DataTable)HttpContext.Current.Session["Studentlist2"];
            }
            else
            {
                dta = (DataTable)HttpContext.Current.Session["Studentlist"]; ;
            }
            Document_StudentListfordegree pr = new Document_StudentListfordegree();
            pr.CreateHTMLFileStudent(dta, dta1, "StudentsList", Gender);
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }


    public string CreateHTMLFileStudent(DataTable dt, DataTable dt1, string FileName, string Gender)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            //DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            sb.Append("<img style='width:120px;height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:left;' rowspan='1'>" + name + "</td>");
            //sb.Append("<td rowspan='2' style='font-family:Lucida Fax; font-size:10pt; text-align:left;'>" + address + "</td>");
            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            sb.Append("<tr>");

            if (Gender == "5")
            {
                sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
                sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
                sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
                sb.Append("<td style=' width:15%' class='rightborder'><b>Mother Name</b></td>");
                sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
                sb.Append("<td style=' width:8%' class='rightborder' ><b>Form No</b></td>");
                sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
                sb.Append("<td style=' width:5%'  class='rightborder'><b>Admission Date</b></td>");
                // sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
                sb.Append("<td style=' width:15%' class='rightborder'><b>Contact No</b></td>");
                // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
            }

            else
            {
                sb.Append("<td  class='rightborder'><b>Sr No.</b></td>");
                sb.Append("<td  class='rightborder' ><b>Student Code</b></td>");
                sb.Append("<td  class='rightborder'><b>Standard/Div</b></td>");
                sb.Append("<td  class='rightborder'><b>Roll No</b></td>");
                sb.Append("<td  class='rightborder'><b>Name</b></td>");
                sb.Append("<td  class='rightborder'><b>Mother Name</b></td>");
                //sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
                //sb.Append("<td style=' width:8%' class='rightborder' ><b>Form No</b></td>");
                sb.Append("<td  class='rightborder'><b>Birth Date</b></td>");
                sb.Append("<td  class='rightborder'><b>G.R. Number</b></td>");
                // sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
                sb.Append("<td  class='rightborder'><b>Contact No</b></td>");
                // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
            }

            sb.Append("</tr>");
            //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");
            //sb.Append("<thead>");

            //sb.Append("</thead>");

            //sb.Append("<tbody>");
            int y;
            int os = 30;
            int srno = 1;

            //sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            //sb.Append("<center><font size='5px';family='calibri'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
            //sb.Append("<div>");

            //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");


            if (Gender == "5")
            {
                for (int z = 0; z < dt1.Rows.Count; z++)
                {

                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["StudentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Mother_name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Standard"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Uid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Birth_date"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["GR_No"]).ToUpper() + "</td>");
                    // sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["ContactNo"]).ToUpper() + "</td>");
                    // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    srno++;
                }
            }

            else
            {
                for (int z = 0; z < dt.Rows.Count; z++)
                {

                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["StudentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Standard"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Roll_No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Mother_name"]).ToUpper() + "</td>");


                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Birth_date"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["GR_No"]).ToUpper() + "</td>");
                    //   sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["ContactNo"]).ToUpper() + "</td>");
                    // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    srno++;

                }

            }

            //    for (y = 0; y < dtfilter.Rows.Count; y++)
            //    {
            //        // DataView dvdetails = new DataView(dt, "StudentCode= " + Convert.ToString(dtfiler.Rows[y][0]), " ", DataViewRowState.CurrentRows);
            //        DataView dvdetails = new DataView(dt, "StudentCode= '" + Convert.ToString(dtfilter.Rows[y]["StudentCode"]) + "'", "", DataViewRowState.CurrentRows);
            //        DataTable dtnew = dvdetails.ToTable();
            //        if (y >= os)
            //        {
            //            if (y == os)
            //            {
            //                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
            //                //   sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
            //                //   sb.Append("<tr>");
            //                //   sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
            //                //   sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //                //   sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
            //                //   sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
            //                //   sb.Append("</tr>");
            //                //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //                //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            //                //   sb.Append("<br/>");
            //                //   sb.Append("</table>");
            //                sb.Append("<center><font size='5px';family='calibri'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
            //                sb.Append("<div>");

            //                sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Calibri; width:100%;'>");

            //                os = os + 35;
            //                sb.Append("<tr>");
            //                sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            //                sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            //                sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
            //                sb.Append("<td style=' width:15%' class='rightborder'><b>Mother Name</b></td>");
            //                sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
            //                sb.Append("<td style=' width:8%' class='rightborder' ><b>Roll No</b></td>");
            //                sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
            //                sb.Append("<td style=' width:5%'  class='rightborder'><b>GR No</b></td>");
            //                sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
            //                sb.Append("<td style=' width:15%' class='rightborder'><b>Contact No</b></td>");
            //                // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
            //                sb.Append("</tr>");

            //                sb.Append("<tr>");
            //                sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
            //                sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
            //                // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
            //                sb.Append("</tr>");
            //                srno++;
            //            }
            //            if ((y + 1) == dtfilter.Rows.Count)
            //            {
            //                sb.Append("<tr>");
            //                sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
            //                sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");


            //                sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
            //                //   sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
            //                sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
            //                // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
            //                sb.Append("</tr>");
            //                srno++;
            //            }
            //        }
            //        else
            //        {
            //            sb.Append("<tr>");
            //            sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
            //            sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
            //            // sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
            //            sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
            //            // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
            //            sb.Append("</tr>");
            //            srno++;
            //            if (os - (y + 1) == 0)
            //            {
            //                sb.Append("</table>");
            //                sb.Append("</div>");
            //                sb.Append("</div>");
            //                sb.Append("<p style='page-break-after:always'></p>");
            //            }
            //        }
            //    }
            ////sb.Append("</tbody>");
            //if (os - (y + 1) != 0)
            //{
            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</div>");
            //}
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }


    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["Studentlist"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");
                    context.Response.Write("<td><b> Name</b></td>");
                    context.Response.Write("<td><b>Mother Name</b></td>");
                    context.Response.Write("<td><b>Birth Date</b></td>");
                    context.Response.Write("<td><b>Gr. No.</b></td>");
                    // context.Response.Write("<td><b>Uid</b></td>");
                    context.Response.Write("<td><b>Contact No.</b></td>");
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

    private void normalexcelfilestudentlist1(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["Studentlist2"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>Mother Name</b></td>");
                    context.Response.Write("<td><b>Standard</b></td>");
                    context.Response.Write("<td><b>Form No.</b></td>");

                    context.Response.Write("<td><b>Birth Date</b></td>");
                    context.Response.Write("<td><b>Admission Date</b></td>");
                    // context.Response.Write("<td><b>Uid</b></td>");
                    context.Response.Write("<td><b>Contact No.</b></td>");
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


    [WebMethod]
    public static string DeleteStudent(string FormNO, string ContactNo)
    {

        string strResult = "";
        OperationClass opration = new OperationClass();

        string insertstatement = string.Format(@"insert into tbladmissiondeletedstudent 
(Receipt_No,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,Class_Name,Division,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,
Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,
IsTransfer,IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,Tuition_Fees,Term_Fee_I,Term_Fee_II,ITLabfee,Other_Fee,No_Month_Fees,Book_fee,
Book_type,noofbookset,uniform_fee,noofuniformset,uniform_type,Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,audiovisualfees,
month_fee,CalenderFee,IDCard,IsBounced,penalty_amount,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,formfee,noofcomputermonth,Exam,TrustDiscount,Bookfee,ITLabfee1,
BMC,chkBMC,SecurityDeposite,latefees,comment,computer_fee,AddressProofPhoto,AadharCardPhoto,AdmissionForm,LeavingCertificate,BirthCertificate,admissiondate,charityfee,
Currency,Contact_no,Email_id,Discount_note,card,onlinebankname,Cdate,paymentmode,DeletedOn,DeletedBy)
select 
Receipt_No,Acadmic_Year,Roll_Number,Applicant_type,Surname,Name,Father_Name,Batch_Code,Class_Name,Division,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,
Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,Created_On,Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,
IsTransfer,IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,Tuition_Fees,Term_Fee_I,Term_Fee_II,ITLabfee,Other_Fee,No_Month_Fees,Book_fee,
Book_type,noofbookset,uniform_fee,noofuniformset,uniform_type,Admission_type,Ispassed,IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,audiovisualfees,
month_fee,CalenderFee,IDCard,IsBounced,penalty_amount,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,formfee,noofcomputermonth,Exam,TrustDiscount,Bookfee,ITLabfee1,
BMC,chkBMC,SecurityDeposite,latefees,comment,computer_fee,AddressProofPhoto,AadharCardPhoto,AdmissionForm,LeavingCertificate,BirthCertificate,admissiondate,charityfee,
Currency,Contact_no,Email_id,Discount_note,card,onlinebankname,Cdate,paymentmode,getDate(),{2}
from tbladmissionfeemaster  
where Form_Number='{0}' and Acadmic_Year={1} and contact_no='{3}' ", FormNO, Convert.ToInt32(HttpContext.Current.Session["year"]),
   Convert.ToInt32(HttpContext.Current.Session["UserID"]), ContactNo);



        strResult = opration.ExecuteScalar4Command(insertstatement);

        string deletestatement = string.Format(@"delete from tbladmissionfeemaster  
where Form_Number='{0}' and Acadmic_Year={1} and contact_no='{3}' ", FormNO, Convert.ToInt32(HttpContext.Current.Session["year"]),
   Convert.ToInt32(HttpContext.Current.Session["UserID"]), ContactNo);

        strResult = opration.ExecuteScalar4Command(deletestatement);

        if (strResult == null)
        {
            strResult = "-2";
        }

        return strResult;

    }


}