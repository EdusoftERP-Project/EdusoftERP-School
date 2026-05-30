using System;
using System.Collections;
using System.Collections.Generic;
//using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Services;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.IO;

public partial class Document_castelist : System.Web.UI.Page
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
    public static string GetDataReligion()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select  distinct id,ReligionName from tblReligionNameMaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division, int Gender, Int32 code, string Religion)

    {
        
       
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "", condition1 = "";
        try
        {
            if (BatchCode.ToLower() != "select" && BatchCode.ToLower() != "0" && BatchCode != "-1")
            {
                if (BatchCode.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + BatchCode + "'";
                }
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            if (Religion != "" && Religion != "0" && Religion != "null" && Religion != "ALL")
            {
                condition += " and lower(d.Religion)='" + Religion + "'";
            }
            if (Gender == 1)
            {
                condition1 += " and lower(d.Gender)='female'";
            }
            else if (Gender == 2)
            {
                condition1 += " and lower(d.Gender)='male'";
            }
            else
            {
                //condition += "";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (Convert.ToInt32(Gender) == 1 || Convert.ToInt32(Gender) == 2)
            //{
//                sql = string.Format(@"Select Applicant_type,a.Batch_Code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',
//a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class', isnull
//(Self_Moblie_Number,0) 'Self_Mobile',d.res_address,d.Religion,d.Caste,d.Sub_Caste,isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
//'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
//convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
//then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
//else convert(varchar,Self_Moblie_Number) end 'contact'
//from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
//where a.Batch_Code=c.BatchCode and a.class_name=c.class_name and a.acadmic_year={1} and isnull(iscancelled,0)=0 and 
//a.division=c.division {0} {2} and convert(varchar, d.student_code)=a.applicant_type and a.acadmic_year=c.acadmic_year 
//group by Batch_Code,a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.GR_Number,a.Roll_Number,a.Division
//,a.Created_On,c.Roman_Keyword,d.Self_Moblie_Number,d.Mother_Mobile_Number,d.Father_Mobile_number,d.res_address,d.Religion,d.Caste,d.Sub_Caste
//            order by a.Batch_Code,a.class_name,a.Surname,a.Name,a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            {

//                sql = string.Format(@"select Applicant_type,a.GR_Number,d.Age,a.Batch_Code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.Class_name,a.Division, d.Category,d.Religion, d.Caste, d.Sub_Caste
//from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
//where a.Batch_Code=c.BatchCode and a.class_name=c.class_name {0} and a.acadmic_year=d.acadmic_year  and isnull(iscancelled,0)=0 and a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year=4  and a.acadmic_year=c.acadmic_year 
//group by Batch_Code,a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Class_name,a.Division,d.Category,d.Caste,d.Sub_Caste,d.Religion,a.GR_Number,d.age
//order by a.Batch_Code,a.class_name,a.Surname,a.Name,a.father_Name", condition1);


                sql = string.Format(@"select Applicant_type,a.GR_Number,d.Age,a.Batch_Code,upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname) as'name',a.Class_name,a.Division, 
case when d.Category=1 then 'OPEN' when d.Category=2 then 'OBC' when d.Category=3 then 'NT' when d.Category=4 then 'ST' 
when d.Category=5 then 'SC' when d.Category=6 then 'NT' else 'OTHER' end Category, Upper(d.Religion)Religion, Upper(d.Caste)Caste,Upper(d.Sub_Caste)Sub_Caste,a.Roll_Number as Roll_No,Upper(d.Gender)Gender,seqence_no
from  tbladmissionfeemaster a join tblbatchmaster xx on a.Batch_Code=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Acadmic_Year=xx.Acadmic_Year,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name {0}   and isnull(iscancelled,0)=0 
and a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} and a.batch_code in ({2})
and a.acadmic_year=c.acadmic_year {3} order by seqence_no,a.Batch_Code,a.class_name,a.Division,a.roll_number", 
condition1, Convert.ToInt32(HttpContext.Current.Session["year"]), BatchCodeList, condition);

            }

             if (Convert.ToInt32(Gender) == 3)
//            {
//                sql = string.Format(@"select Applicant_type,a.Batch_Code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',
//a.gr_number,a.roll_number,a.Division, d.res_address, d.Religion, d.Caste, d.Sub_Caste, convert(varchar(12),a.created_on,103) date, Roman_Keyword 'class',a.class_name, isnull
//(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
//'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
//convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
//then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
//else convert(varchar,Self_Moblie_Number) end 'contact'
//from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
//where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0 and 
//a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} and a.acadmic_year=c.acadmic_year 
//group by Batch_Code,a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.GR_Number,a.Roll_Number,a.Division,d.res_address
//,a.Created_On,c.Roman_Keyword,d.Self_Moblie_Number,d.Mother_Mobile_Number,d.Father_Mobile_number,d.res_address,d.Religion,d.Caste,d.Sub_Caste
//order by a.Batch_Code,a.class_name,a.Surname,a.Name,a.father_Name,a.roll_number", condition, Convert.ToInt32(HttpContext.Current.Session["year"]));
             {
                 sql = string.Format(@"select Applicant_type,a.GR_Number,d.Age,a.Batch_Code,upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname) as'name',a.Class_name as Class_name,a.Division, 
case when d.Category=1 then 'OPEN' when d.Category=2 then 'OBC' when d.Category=3 then 'NT' when d.Category=4 then 'ST' 
when d.Category=5 then 'SC' when d.Category=6 then 'NT' else 'OTHER' end Category, upper(d.Religion)Religion, upper(d.Caste)Caste, upper(d.Sub_Caste)Sub_Caste,a.Roll_Number as Roll_No,Upper(d.Gender)Gender
from  tbladmissionfeemaster a join tblbatchmaster xx on a.Batch_Code=xx.BatchCode and a.Class_Name=xx.Batch_for and a.Acadmic_Year=xx.Acadmic_Year,tblclassmaster c,tblstudentmaster d 
where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0 and a.division=c.division
and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={2} and a.batch_code in ({3}) and a.acadmic_year=c.acadmic_year {0}{1}
group by Batch_Code,a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Class_name,a.Division,d.Category,d.Caste,d.Sub_Caste,d.Religion,a.GR_Number,d.age,a.Roll_Number,Gender,seqence_no
order by seqence_no,a.Batch_Code,a.class_name,a.Division,a.Surname,a.Name,a.father_Name,a.Roll_Number",
condition, condition1, HttpContext.Current.Session["year"],BatchCodeList);

//                 sql = string.Format(@"select Applicant_type,a.Batch_Code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.Class_name as Class,a.Division, d.Category,d.Religion, d.Caste, d.Sub_Caste
//from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
//where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0 and a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year=4 and a.acadmic_year=c.acadmic_year  and a.batch_code =c.BatchCode and a.class_name=c.Class_Name 
//group by Batch_Code,a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Class_name,a.Division,d.Category,d.Caste,d.Sub_Caste,d.Religion
//order by a.Batch_Code,a.class_name,a.Surname,a.Name,a.father_Name",);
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

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_No"] == DBNull.Value ? "0" : row["Roll_No"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["Applicant_type"]).ToUpper();
              
                    bussiness.Board = Convert.ToString(row["Category"]);
                    bussiness.Gender = Convert.ToString(row["Gender"] == "" ? "" : row["Gender"]);
                    bussiness.BirthPlace = Convert.ToString(row["Religion"] == "" ? "" : row["Religion"]);
                    bussiness.Caste = Convert.ToString(row["Caste"]);
                    bussiness.SubCaste = Convert.ToString(row["Sub_Caste"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    bussiness.AgencyName = Convert.ToString(row["Age"]);
           
                    //string sph = "", fph = "", mph = "", call = "";

                    //if (row["Self_Mobile"] != null || row["Self_Mobile"] != "0")
                    //    if (Convert.ToString(row["Self_Mobile"]).Length > 9)
                    //        sph = Convert.ToString(row["Self_Mobile"]);
                    //if (row["Father_Mobile"] != null || row["Father_Mobile"] != "0")
                    //    if (Convert.ToString(row["Father_Mobile"]).Length > 9)
                    //        fph = Convert.ToString(row["Father_Mobile"]);
                    //if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
                    //    if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
                    //        mph = Convert.ToString(row["Mother_Mobile"]);

                    //if (sph != "")
                    //    call = (sph).Trim();
                    //else if (sph == "" && fph != "")
                    //    call = fph.Trim();
                    //else if (fph == "" && mph != "" && sph == "")
                    //    call = mph.Trim();

                    //bussiness.FatherMobile = call;
                    ilist.Add(bussiness);

                    DataRow dr1 = ds.Tables["Student_list"].NewRow();
                    dr1["Sr_No"] = cnt;
                    dr1["Batch_Code"] = Convert.ToString(row["Batch_Code"]);
                    dr1["Name"] = Convert.ToString(row["name"]);
                    dr1["Class"] = Convert.ToString(row["Class_name"]);
                    dr1["Div"] = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Division"]).ToUpper();
                   // dr1["Roll_Number"] = Convert.ToInt32(row["Roll_Number"] == DBNull.Value ? "0" : row["Roll_Number"]);
                    dr1["Roll_No"] = Convert.ToInt32(row["Roll_No"]);
                    dr1["Gr_Number"] = Convert.ToString(row["GR_Number"]);
                    dr1["Age"] = Convert.ToString(row["Age"] == null ? "0" : row["Age"]);
                    dr1["Standard"] = Convert.ToString(row["Class_name"]).ToUpper() + "/" + Convert.ToString(row["Division"]).ToUpper();
                    dr1["StudentCode"] = Convert.ToString(row["Applicant_type"]).ToUpper();
                    dr1["Religion"] = Convert.ToString(row["Religion"] == "" ? "0" : row["Religion"]);
                    dr1["Gender"] = Convert.ToString(row["Gender"] == "" ? "0" : row["Gender"]);
                    dr1["Category"] = Convert.ToString(row["Category"]);
                    dr1["Caste"] = Convert.ToString(row["Caste"]);
                    dr1["Sub_Caste"] = Convert.ToString(row["Sub_Caste"]);
                    
                    ds.Tables["Student_list"].Rows.Add(dr1);
                    //dr1["res_address"]=Convert.ToString(row["res_address"]);

                    DataTable dts = ds.Tables[0];

                    //HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Standard", "Roll_No", "ContactNo","Res_Address");
                  //  HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Standard", "Category", "Religion", "Caste","Sub_Caste");
                    HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "Class", "Div", "Roll_No", "Name", "Age", "Category", "Religion", "Gender", "Caste", "Sub_Caste");

                    cnt++;
                }

                  
            }
            HttpContext.Current.Session["StudentList1"] = ds;
            HttpContext.Current.Session["CastList"] = dt;
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    

    [WebMethod]
    public static string CreateCastListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["Castlist"];
            CreateHTMLCastList(dta, "CastList","Cast List");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static string CreateHTMLCastList(DataTable dta, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dta.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dta.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dta.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'>" + HeaderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'><B>Sr No</B></Td>");
                sb.Append("<Td align='left'><B>Standard</B></Td>");
                sb.Append("<Td align='left'><B>Div</B></Td>");
                sb.Append("<Td align='left'><B>Roll No.</B></Td>");
                sb.Append("<Td align='left'><B>Student Name</B></Td>");
                //sb.Append("<Td align='left'><B>Age</B></Td>");
                sb.Append("<Td align='left'><B>Category</B></Td>");
                sb.Append("<Td align='left'><B>Religion</B></Td>");
                sb.Append("<Td align='left'><B>Gender</B></Td>");
                sb.Append("<Td align='left'><B>Caste</B></Td>");
                sb.Append("<Td align='left'><B>Sub Caste</B></Td>");
                
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                for (int i = 0; i < dta.Rows.Count; i++)
                {
                    sb.Append("<TR>");
                
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Class_name"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Division"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Roll_No"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["name"] + "</Td>");
                    //sb.Append("<Td align='left'>" + dta.Rows[i]["Age"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Category"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Religion"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Gender"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Caste"] + "</Td>");
                    sb.Append("<Td align='left'>" + dta.Rows[i]["Sub_Caste"] + "</Td>");
                    sb.Append("</TR>");
                    count++;
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }
}

    
