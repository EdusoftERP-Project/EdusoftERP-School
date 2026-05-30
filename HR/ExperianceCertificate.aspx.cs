using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System.IO;
using System.Text;
public partial class Document_ExperianceCertificate : System.Web.UI.Page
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

    }

    [WebMethod]
    public static string CreateFile(string date, string Prefix, string Name, int Teacherid, string lecture, string lastdate)
    {
     

        string strmsg = "Error";
     
        {

        }
        try
        {
            OperationClass operation = new OperationClass();
            DateTime date1 = new DateTime();
            string startdate = "", enddate = "";

            if (date != "null" && date != "" && date != "dd/MM/yyyy" && date != null)
            {
                date1 = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = date1.ToString("MM/dd/yyyy");
            }
            if (lastdate != "null" && lastdate != "" && lastdate != "dd/MM/yyyy" && lastdate != null)
            {
                date1 = DateTime.ParseExact(lastdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = date1.ToString("MM/dd/yyyy");
            }

            string insert = string.Format(@" if not exists(select * from tblexperiancecertificatedetails where name='{2}')
            begin
       insert into tblexperiancecertificatedetails(joindate,Name_Prefix,name,Teacherid,teacherof,lastdate,Created_By,created_on,Subjectid,batch)
            values('{0}','{1}','{2}',{3},'{4}','{5}',{6},Getdate(),'1','aaa') select 100 end else begin
            update tblexperiancecertificatedetails set joindate='{0}', lastdate='{5}', teacherof='{4}', Modified_On=getdate(),Modified_By={6} 
            where name='{2}' select 50 end",
           startdate, Prefix, Name, Teacherid, lecture, enddate, HttpContext.Current.Session["UserID"]);

            string strNo = operation.ExecuteScalar4Command(insert);
            CreateWordFile(Name, Prefix, date, lecture, Teacherid, lastdate);
            strmsg = "Success";
            if (strmsg == "Success")
            {
                //operation.ExecuteScalar4Command(string.Format(@"update tblTeacherSubjectEntry set iscancel=1 where TeacherCode={0} and Acadamic_Year={1}", Teacherid, HttpContext.Current.Session["Year"]));
                //operation.ExecuteScalar4Command(string.Format(@"update tblTeacherMaster set iscancel=1 where Teacher_Code={0} and Acadamic_Year={1}", Teacherid, HttpContext.Current.Session["Year"]));
                //operation.ExecuteScalar4Command(string.Format(@"update tbltimetabledetails set Subject_Code='' ,Professor_Id='',Professor_Name='',Subject_Title='' where Professor_Id='{0}' and Acadmic_Year={1}", Teacherid, Convert.ToInt32(HttpContext.Current.Session["year"])));
                //operation.ExecuteScalar4Command(string.Format(@"delete from tbltimetable_Replacement where Professor_Id={0} and Acadmic_Year={1}", Teacherid, Convert.ToInt32(HttpContext.Current.Session["year"])));

                operation.ExecuteScalar4Command(string.Format(@"update tblTeacherSubjectEntry set iscancel=1 where TeacherCode={0} ", Teacherid, HttpContext.Current.Session["Year"]));

                operation.ExecuteScalar4Command(string.Format(@"update tblTeacherMaster set iscancel=1 where Teacher_Code={0} ", Teacherid, HttpContext.Current.Session["Year"]));
                operation.ExecuteScalar4Command(string.Format(@"update tbltimetabledetails set Subject_Code='' ,Professor_Id='',Professor_Name='',Subject_Title='' where Professor_Id='{0}'", Teacherid, Convert.ToInt32(HttpContext.Current.Session["year"])));
                operation.ExecuteScalar4Command(string.Format(@"delete from tbltimetable_Replacement where Professor_Id={0} ", Teacherid, Convert.ToInt32(HttpContext.Current.Session["year"])));
            
            
            
            
            }
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public static void CreateWordFile(string Name, string Prefix, string date, string lecture, int emp, string lastdate)
    {
        System.Globalization.CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
        System.Globalization.TextInfo textInfo = cultureInfo.TextInfo;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder strmomreport = new StringBuilder();
            string dataLogo = "";
            //string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss book antiqua;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
            //strmomreport.Append(@"\fs28  \b "+ SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            var strs = Address.Split(','); string a = "", b = "", cc = "";
            //for (int i = 0; i < strs.Length; i++)
            //{
            //    if (i > 2)
            //        b = b + " " + strs[i];
            //    else if (i < 3)
            //        a = a + " " + strs[i] + ",";
            //}
            //strmomreport.Append(@"\par \fs20 \b " + a + @"\b0 \cf0\qc");
            //strmomreport.Append(@"\par \fs20 \b " + b + @"\b0 \cf0\qc");
            //strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");                       
            strmomreport.Append("");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"{\fonttbl{\fswiss book antiqua;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            //Int32 cnt = Convert.ToInt32(y2) - Convert.ToInt32(y1);
            strmomreport.Append(@"\par\fs24\cf0\ql");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            //strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            strmomreport.Append(@"\par \fs26\ Date " + SendDate + @" \cf0\ql");
            //strmomreport.Append(@"\par \fs24 \tab\tab\tab\tab\tab\tab\tab  Date: " + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par\fs24\cf0\ql");
            strmomreport.Append("");
            strmomreport.Append(@"\par\fs28\ul \b TO WHOM IT MAY CONCERN \b0 \ul0\cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append("");
            strmomreport.Append(@"\par\fs24 \b0 \cf0\ql");
            string MrMrs = Prefix == "Mr." ? "He" : "She";
            string hisher = Prefix == "Mr." ? "his" : "her";
            strmomreport.Append(@"\par \fs26\ This is to certify that " + textInfo.ToTitleCase(Name) + @" was employed with "+ SchoolName.ToUpper() +" as a "+ textInfo.ToTitleCase(lecture)  + " from " + date + " " + @"to " + lastdate + @".\cf0\ql");
            //strmomreport.Append(@"\par \fs26" + MrMrs + " " + @"teached " + lecture + " " + @"subject to " + "$nbsp;" + @" section." + MrMrs + " " + @"has shown" + @"\cf0\ql");
            strmomreport.Append(@"\par");            
            strmomreport.Append("");
            strmomreport.Append(@"\par \fs26\ During their tenure, " + textInfo.ToTitleCase(Name) + @" demonstraded a high level of professionalism, dedication and competence. \cf0\ql");            
            strmomreport.Append(@"\par");
            strmomreport.Append("");
            strmomreport.Append(@"\par \fs26\ We are certain that " + textInfo.ToTitleCase(Name) + @" will apply the same level of dedication and excellence to any future undertakings. \cf0\ql");
            strmomreport.Append(@"\par");            
            strmomreport.Append("");
            strmomreport.Append(@"\par \fs26\ We wish them the very best in their future careers. \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");            
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");            
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");            
            strmomreport.Append("");                        
            strmomreport.Append(@"\par \fs28 \b Sincerely,\b0 \cf0\ql");
            strmomreport.Append(@"\par \fs28 \b Principal\b0 \cf0\ql");
            strmomreport.Append(@"\par \fs28 \b " + SchoolName.ToUpper() + @"\b0 \cf0\ql");
            //strmomreport.Append(@"\par \fs26\tab We wish for " + hisher + @" bright future. \cf0\ql");
            //strmomreport.Append(@"\par \fs26 and we wish " + hisher.ToLower() + @" very bright future in his academic career. \cf0\ql");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par \fs28 \b Principal\b0 \cf0\qr");            
            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Experiancecertificate.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
        }
        catch (Exception ex)
        {

        }
    }



    [WebMethod]
    public static List<BusinessEntities> GetStandard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct batchcode from tblbatchcodemaster where order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
    public static List<BusinessEntities> GetAcademic()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.Acadmicyear = Convert.ToString(dtstandard.Rows[i]["acadmicyear"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetProfessorName(string ProfessorName)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            //ISNULL(iscancel,0)=0 and
//            string selectstatment = string.Format(@"select teacher_code,Ltrim(Rtrim(Teacher_Name)) 'Name',post,
//Address,Birth_Date,Mobile_no,Email_id,Upper(Qualification) Qualification,convert(varchar(11),Joining_date,103)Joining_date from tblteachermaster 
//where  lower(Teacher_Name) like '{1}%'  order by Teacher_Name",
//Convert.ToInt32(HttpContext.Current.Session["Year"]), ProfessorName);

            string selectstatment = string.Format(@"select a.staff_id,Ltrim(Rtrim(a.name)) 'Name',c.post,
a.Address,a.Email,Upper(a.Education) Qualification,
convert(varchar(11),a.Application_Date,103)Joining_date from tbl_HRStaffnew a,tbl_HRInterviewMasternew c
where a.name=c.name  and  isnull(iscancelled,0)=1 and lower(a.name) like '{0}%'  order by a.name", ProfessorName);

    

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["name"]).ToUpper() + "|" +
                        Convert.ToInt32(rows["staff_id"]) + "|" +
                        Convert.ToString(rows["post"])+"|"+
                        Convert.ToString(rows["Joining_date"])
                        );
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]
    public static List<string> GetSubject(string subject,Int32 Teacherid, string batch)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct title,b.SubjectCode from tblcoursemaster a,tblTeacherSubjectEntry b 
where  a.subjectCode=b.SubjectCode and TeacherCode={1} and b.BatchCode=a.BatchCode and 
b.BatchCode='{2}' and Title like '%{3}%'  order by Title",
Convert.ToInt32(HttpContext.Current.Session["Year"]),Teacherid,batch, subject);

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["SubjectCode"]).ToUpper() + "|" +
                        Convert.ToString(rows["title"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }



   [WebMethod]
    public static List<BusinessEntities> updaterecords(string srd)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opc = new OperationClass();
        try
        {
            string sql = "";
            if (srd == "0")

                sql = string.Format(@"select no, name,Convert(varchar(11),joindate,103)joindate,Convert(varchar(11),lastdate,103)lastdate, teacherid ,teacherof from tblexperiancecertificatedetails ", Convert.ToInt32(HttpContext.Current.Session["year"])
                        );

            else
                sql = string.Format(@"select no, name,Convert(varchar(11),joindate,103)joindate,Convert(varchar(11),lastdate,103)lastdate, teacherid ,teacherof from tblexperiancecertificatedetails where no={0}", srd);
            DataTable dt = opc.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
             BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["no"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.ContactNo = Convert.ToString(row["joindate"]);
                    bussiness.page = Convert.ToString(row["lastdate"]);
                    bussiness.LeaveReason = Convert.ToString(row["teacherof"]);
                    bussiness.strClass = Convert.ToString(row["teacherid"]);

                   





                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

   [WebMethod]
   public static List<BusinessEntities> GetExistingDetails(string srd)
   {
       List<BusinessEntities> ilist = new List<BusinessEntities>();
       OperationClass opration = new OperationClass();

       try
       {
           string sql = "";
           if (srd == "0")
               //                sql = string.Format(@"select Resignationid,date,name,teacher_code,post,lastdate,reason,approvedby from tblresignationletter where acadmicyear={0}
               //", Convert.ToInt32(HttpContext.Current.Session["year"]));

//               sql = string.Format(@"select Resignationid,date,name,teacher_code,post,lastdate,reason,approvedby from tblresignationletter 
//", Convert.ToInt32(HttpContext.Current.Session["year"]));

               sql = string.Format(@"select teacherid,name,teacherof,Convert(varchar(11),joindate,103)joindate,Convert(varchar(11),lastdate,103)lastdate  from tblexperiancecertificatedetails");
           else

               sql = string.Format(@" select teacherid,name,teacherof,Convert(varchar(11),joindate,103)joindate,Convert(varchar(11),lastdate,103)lastdate from tblexperiancecertificatedetails where no={0} ", srd);

              // sql = string.Format(@"select Resignationid,Convert(varchar(11),date,103)date,name,teacher_code,post,Convert(varchar(11),lastdate,103)lastdate,reason,approvedby from tblresignationletter where Resignationid={1} ",
           //Convert.ToInt32(HttpContext.Current.Session["year"]), srd);

           DataTable dt = opration.GetTable4Command(sql);

           if (dt.Rows.Count > 0)
           {
               foreach (DataRow row in dt.Rows)
               {
                   BusinessEntities bussiness = new BusinessEntities();


                   //bussiness.ID = Convert.ToInt32(row["teacherid"]);
                   bussiness.Name = Convert.ToString(row["name"]);
                   bussiness.ContactNo = Convert.ToString(row["teacherid"]);
                   bussiness.page = Convert.ToString(row["teacherof"]);
                   bussiness.Date = Convert.ToString(row["joindate"]);
                   bussiness.LCDate = Convert.ToString(row["lastdate"]);
                 //  bussiness.LeaveReason = Convert.ToString(row["teacherof"]);

                   ilist.Add(bussiness);

               }
           }
       }
       catch (Exception)
       {
       }
       return ilist;
   }

}
