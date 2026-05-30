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
public partial class Document_StudentList : System.Web.UI.Page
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

        //if (Request.QueryString["Name"] == "Student List For ALL Batches")
        //    normalexcelfilestudentlist("0");

        if (Request.QueryString["Name"] == "Student List(only new)")
            normalexcelfilestudentlist1("0");
        else if (Request.QueryString["Name"] == "Student List")
            normalexcelfilestudentlist("0");

    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division, int Gender, Int32 code, string Active)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "", condition1 = "";
        try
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
            if (Division != "" && Division != "YYY" )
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
            if (Convert.ToInt32(Gender) == 1 || Convert.ToInt32(Gender) == 2)
            {
                if (Active == "9")
                {
                    sql = string.Format(@"select Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class', isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',a.iscancelled
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name and a.acadmic_year={1}  and 
a.division=c.division {0} {2} and convert(varchar, d.student_code)=a.applicant_type and a.acadmic_year=c.acadmic_year 
           order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, Active);
                }
                else
                {
                    sql = string.Format(@"select Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class', isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',a.iscancelled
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
                    sql = string.Format(@"select distinct Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',a.iscancelled
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);

                }
                else
                {
                    sql = string.Format(@"select distinct Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',isnull(d.Mother_name,'') Mother_name,convert(varchar,d.Birth_date,103)DOB,isnull(d.Uid,0) Uid,e.seqence_no,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',a.iscancelled
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d ,tblbatchmaster e
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)={2}  and a.acadmic_year=c.acadmic_year and
 a.acadmic_year=e.acadmic_year and a.class_name=e.Batch_for and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by e.seqence_no ,a.division,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
            }
            if (Convert.ToInt32(Gender) == 3)
            {
                /*
                 * // Comment: Denver
                sql = string.Format(@"select Applicant_type,a.Batch_Code,upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),'') as'name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact'
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0 and 
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} and a.acadmic_year=c.acadmic_year 
group by c.CLASS_Id, a.Class_name,a.Surname,a.Name, Batch_Code,Applicant_type,a.Father_Name,a.GR_Number,a.Roll_Number,a.Division,d.res_address,d.Mother_name,d.Birth_date
,a.Created_On,c.Roman_Keyword,d.Self_Moblie_Number,d.Mother_Mobile_Number,d.Father_Mobile_number
order by c.CLASS_Id, a.class_name,a.Batch_Code,a.surname,a.Name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
                 */
//                //and a.acadmic_year=c.acadmic_year 

                if (Active == "9")
                {
                    sql = string.Format(@"select distinct Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',d.Gender,a.Father_Name,c.CLASS_Id,a.iscancelled
from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and a.acadmic_year=c.acadmic_year and
a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,d.Gender,s_name, a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
                else
                {

                    sql = string.Format(@"select distinct Applicant_type,a.form_number,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact',d.Gender,a.Father_Name,c.CLASS_Id,a.iscancelled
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
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name','-' Mother_name,'-' DOB,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name,a.form_number,convert(varchar(12),Admission_date,103)Admission_date,a.iscancelled,a.contact_no
from  tbladmissionfeemaster a,tblclassmaster c
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and a.acadmic_year=c.acadmic_year and a.Applicant_type='NEW' and
a.division=c.division  and  a.acadmic_year={1} {0} 
order by c.CLASS_Id, a.class_name,a.Batch_Code,s_name, a.father_Name,a.roll_number,a.contact_no", condition, Convert.ToInt32(HttpContext.Current.Session["year"]), Active);
                }
                else
                {
                    sql = string.Format(@"select Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname))) as's_name','-' Mother_name,'-' DOB,
a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name,a.form_number,convert(varchar(12),Admission_date,103)Admission_date,a.iscancelled, a.contact_no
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
                    bussiness.strClass = Convert.ToString(row["Class"]) + '/' + Convert.ToString(row["Division"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Applicant_type"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);
                    bussiness.Name1 = Convert.ToString(row["Mother_name"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["DOB"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    bussiness.FormNumber = Convert.ToString(row["form_number"]);

                    string admissiondatep = opration.ExecuteScalar4Command(string.Format(@"select convert(varchar,Admission_Date,103) as 'Date' from tbladmissionfeemaster
where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(row["Applicant_type"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["year"])));

                    bussiness.Datenew = Convert.ToString(admissiondatep);
                  
                    if (Convert.ToInt32(Gender) == 5)
                    {

                        bussiness.BranchName = Convert.ToString(row["iscancelled"]);
                        bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                        bussiness.GRNumber = Convert.ToString(row["Admission_date"]);
                        bussiness.Name1 = "-";
                        bussiness.BirthDate = "-";
                        bussiness.FatherMobile = Convert.ToString(row["contact_no"]);

                    }
                    else
                    {
                        bussiness.BranchName = Convert.ToString(row["iscancelled"]);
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
                        bussiness.Name1 = Convert.ToString(row["Mother_name"]).ToUpper();
                        bussiness.BirthDate = Convert.ToString(row["DOB"]);
                      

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
                     //   dr1["ContactNo"] = call;
                         if (Convert.ToInt32(Gender) == 5)
                    {
                        dr1["Mother_name"] = "-";
                        dr1["Birth_date"] = "-";
                        dr1["Roll_No"] = Convert.ToInt32(row["roll_number"]);
             
                        dr1["GR_No"] = Convert.ToString(row["Admission_date"]);
                        dr1["ContactNo"] = Convert.ToString(row["contact_no"]);
                        
                    }
                    else
                         {
                       //      dr1["Uid"] = Convert.ToString(row["Uid"]);
                        dr1["Roll_No"] = Convert.ToInt32(row["roll_number"]);
                        dr1["GR_No"] = Convert.ToString(row["gr_number"]);
                        dr1["Mother_name"] = Convert.ToString(row["Mother_name"]);
                        dr1["Birth_date"] = Convert.ToString(row["DOB"]);
                        dr1["ContactNo"] = call;
                         }
                        ds.Tables["Student_list"].Rows.Add(dr1);
                        //dr1["res_address"]=Convert.ToString(row["res_address"]);
                    
                    DataTable dts = ds.Tables[0];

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
                    
                    //HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Standard", "Roll_No", "Name", "Mother_name", "Birth_date");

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
            Document_StudentList pr = new Document_StudentList();
            pr.CreateHTMLFileStudent(dta, dta1, "StudentsList", Gender);
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }


    public string CreateHTMLFileStudent(DataTable dt,DataTable dt1, string FileName, string Gender)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
           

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

            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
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
            sb.Append("<td style='font-family:book antiqua; font-size:14pt; text-align:center; color:Black;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:book antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='calibri'>Students List:-" + AcadmicYear + "</font></center>");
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
                sb.Append("<td  class='rightborder'><b>Admission Date</b></td>");
                sb.Append("<td  class='rightborder'><b>Name</b></td>");
                sb.Append("<td  class='rightborder'><b>Mother Name</b></td>");
                //sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
                //sb.Append("<td style=' width:8%' class='rightborder' ><b>Form No</b></td>");
                sb.Append("<td  class='rightborder'><b>Birth Date</b></td>");
                
                //sb.Append("<td  class='rightborder'><b>G.R. Number</b></td>");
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

           

            if (Gender == "5")
            {
                for (int z = 0; z < dt1.Rows.Count; z++)
                {

                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["StudentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Mother_name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Standard"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Uid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["Birth_date"]).ToUpper() + "</td>");
                    //sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[z]["GR_No"]).ToUpper() + "</td>");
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


                    string admissiondatep = operation.ExecuteScalar4Command(string.Format(@"select convert(varchar,Admission_Date,103) as 'Date' from tbladmissionfeemaster
where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(dt.Rows[z]["StudentCode"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["year"])));



                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + srno + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["StudentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Standard"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Roll_No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(admissiondatep).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Mother_name"]).ToUpper() + "</td>");


                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["Birth_date"]).ToUpper() + "</td>");
                   

                    //sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["GR_No"]).ToUpper() + "</td>");
                     sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[z]["ContactNo"]).ToUpper() + "</td>");
                     sb.Append("</tr>");
                    srno++;

                }

            }

                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
           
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
            string moti = "Student List";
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
                context.Response.AddHeader("content-disposition", "attachment;filename=StudentList_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:book antiqua;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for "+Convert.ToString(dt.Rows[0]["Standard"])+" - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + moti + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                // Maan lijiye dt aapka DataTable hai aur aap "ColumnName" naam ka column remove karna chahte hain
                dt.Columns.Remove("GR_No");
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
                    context.Response.Write("<td><b>Admission Date</b></td>");
                    context.Response.Write("<td><b> Name</b></td>");
                    context.Response.Write("<td><b>Mother Name</b></td>");
                    context.Response.Write("<td><b>Birth Date</b></td>");
                 
                    //context.Response.Write("<td><b>Gr. No.</b></td>");
                   // context.Response.Write("<td><b>Uid</b></td>");
                    context.Response.Write("<td><b>Contact No.</b></td>");
                    
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < 4; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }

                        string admissiondatep = operation.ExecuteScalar4Command(string.Format(@"select convert

(varchar,Admission_Date,103) as 'Date' from tbladmissionfeemaster
where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(row["studentcode"]).ToUpper(), Convert.ToInt32(HttpContext.Current.Session["year"])));

                          context.Response.Write("<Td>" + admissiondatep + "</Td>");
                          for (int i = 4; i < ColumnNo; i++)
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
            string moti = "Student List";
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
                context.Response.AddHeader("content-disposition", "attachment;filename=StudentList_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:book antiqua;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" +moti + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                dt.Columns.Remove("GR_No");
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
                    //context.Response.Write("<td><b>Admission Date</b></td>");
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
    public static string Deletebatch(string ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                opration.AcadmicYear();
            strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tbladmissionfeemaster where Upper(Applicant_type)='NEW' and Form_Number='{0}' and Acadmic_Year='{1}'", ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }




}
