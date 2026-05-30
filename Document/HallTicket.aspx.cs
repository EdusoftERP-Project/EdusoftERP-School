using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;
using System.Globalization;
using System.Threading;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class Document_HallTicket : System.Web.UI.Page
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
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string Isupdate, Int32 Semester)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            string condition = "", condition1 = "", sql = "", sql1 = "";
            if (ClassID != "" && ClassID != "0" && ClassID != "Select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and c.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += "and lower(c.division)='"+ Division +"'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                if (Isupdate == "1")
                    condition += "and applicant_type='" + student + "'";
                    //condition += " and student_code='" + student + "'";
                else
                    //condition += " and student_code='" + student + "'";
                    condition += "and applicant_type='" + student + "'";
            }
            sql1 = opration.ExecuteScalar4Command(string.Format(@"if  exists(select distinct Applicant_type from tbladmissionfeemaster a where Acadmic_Year={1} and Applicant_type!='new' and IsCancelled=0
and Applicant_type not in(select distinct convert(varchar,Applicant_no) from tblhallticket 
where Acadmic_year={1} and semester={3}) {2}) begin select 50 end else begin select 100 end", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Semester));

            if (Isupdate == "1")
            {
                if (Convert.ToString(sql1) == "50" || Convert.ToString(sql1) == "100")
                {
                    sql = string.Format(@"
select distinct convert(varchar,c.student_code) student_code,a.batch_code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,a.Batch_Code,
Roman_Keyword class,a.Division Division,isnull(a.imagepath,'') imagepath,a.class_name,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+ convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else 
convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and Applicant_type!='yyy' and a.Class_name=b.Batch_for and applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and 
a.Applicant_type not in(select distinct convert(varchar,applicant_no) from tblhallticket where isnull(Isissued,0)=1 and Acadmic_year={1} and semester={3}) and
a.division=d.division and isnull(iscancelled,0)=0 and a.acadmic_year={1}  {2} order by a.roll_number asc ",
                                  BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,Semester);
                    dt = opration.GetTable4Command(sql);
                    if (dt.Rows.Count > 0)
                    {
                        sql = string.Format(@"
select distinct convert(varchar,c.student_code) student_code,a.batch_code,upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,a.Batch_Code,
Roman_Keyword class,a.Division Division,isnull(a.imagepath,'') imagepath,a.class_name,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+ convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else 
convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and Applicant_type!='yyy' and a.Class_name=b.Batch_for and applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and 
a.Applicant_type not in(select distinct convert(varchar,applicant_no) from tblhallticket where isnull(Isissued,0)=1 and Acadmic_year={1} and semester={3}) and
a.division=d.division and isnull(iscancelled,0)=0 and a.acadmic_year={1}  {2} order by a.roll_number asc ",
                              BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,Semester);
                        dt = opration.GetTable4Command(sql);
                    }
                }
                else
                {
                    return null;
                }
                    
            }
            else
            {
                sql = string.Format(@"
select distinct convert(varchar,Applicant_no) student_code,Class,a.Roll_Number roll_number,gr_number,
UPPER(Surname+' '+Name+' '+Father_Name) name,Batch_code,Roman_Keyword class,b.Division Division
from tblHallticket b,tbladmissionfeemaster a,tblclassmaster c 
where convert(varchar,b.Applicant_no)=a.Applicant_type and a.Acadmic_year={1} and a.Acadmic_year=b.Acadmic_Year and b.Acadmic_Year=c.Acadmic_year and 
b.Class=a.Class_name and a.Class_name=c.Class_Name and IsCancelled=0 {2} order by a.Roll_Number asc ",
                                  BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
                dt = opration.GetTable4Command(sql);
            }
             //dt = opration.GetTable4Command(sql);
        
            //if(Convert.ToString(dt.Rows[0][""]))

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchCode = Convert.ToString(row["Batch_code"]);
                    //bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    //bussiness.Imagepath = Convert.ToString(row["imagepath"]);
                    if (Isupdate == "1")
                    {
                        if (Convert.ToString(row["imagepath"]) == "../Images/Student/NoPhoto.jpg")
                            bussiness.Imagepath = "1";
                        else
                            bussiness.Imagepath = "0";
                    }
                    else
                        bussiness.Imagepath = "0";
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    //string lc = opration.ExecuteScalar4Command(string.Format(@"select isnull(isissued,0) from   tblleavingcertificatedetails where studentcode={0}", bussiness.StudentCode));
                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception g)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string CreateHallTicket(string Isupdate, string BatchCode, string ClassID, string Division, string student, string semester)
    {
        string strmsg = "Error", condition = "", insertdetails=""; 
      
        OperationClass operation=new OperationClass();
        try
        {
            if (BatchCode != "" && BatchCode != "0" && BatchCode != "null" && BatchCode != "Select")
                condition = "and batch='" + BatchCode + "'";
            if (ClassID != "" && ClassID != "0" && ClassID != "null" && ClassID != "Select")
                condition += "and class='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
                condition += "and a.division='" + Division + "'";
            if (student != "" && student.ToUpper() != "YYY")
                condition += "and applicant_no='" + student + "'";
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            if (Isupdate == "1")
            {
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        /*insertdetails = operation.ExecuteScalar4Command( */string abc= string.Format(@"if not exists(select * from tblHallticket where Acadmic_year={6} and Applicant_no='{0}' and semester={8})
begin
INSERT INTO tblHallticket (Applicant_no,Roll_No,Batch,Class,Division,Isissued,Acadmic_year ,Created_on,Created_By,semester) values
({0},{1},'{2}','{3}','{4}',{5},{6},Getdate(),{7},{8})
select 100 end else begin select 50 end", row["student_code"], row["roll_number"], row["Batch_Code"], row["class_name"], row["Division"],
                    Isupdate == "1" ? 1 : 0, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), semester);
                        insertdetails = operation.ExecuteScalar4Command(abc);


                    }
                }
            }
//            DataTable dta = operation.GetTable4Command(string.Format(@"select distinct convert(varchar,applicant_no) applicant_no,Class,Batch,a.division, a.roll_no,semester,UPPER(Surname+' '+Name+' '+Father_Name) Name,isnull(b.imagepath,'') imagepath from tblhallticket a,tbladmissionfeemaster b
//where Applicant_type=convert(varchar,applicant_no) and a.Acadmic_Year={0} and a.semester={2} and isnull(a.Isissued,0)=1 and 
//a.class=b.Class_name and a.acadmic_year=b.Acadmic_Year {1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, semester));

            DataTable dta = operation.GetTable4Command(string.Format(@"select distinct convert(varchar,applicant_no) applicant_no,Class,Batch,a.division,a.roll_no,a.semester,UPPER(Surname+' '+Name+' '+Father_Name) Name,isnull(b.imagepath,'') imagepath from tblhallticket a,tbladmissionfeemaster b,tblExamtimetablemaster c
where Applicant_type=convert(varchar,applicant_no) and a.Acadmic_Year={0} and a.semester={2} and isnull(a.Isissued,0)=1 and 
a.class=b.Class_name and a.semester=c.semester and a.Acadmic_year=c.acadmic_year and a.Class= c.Class_Name and a.acadmic_year=b.Acadmic_Year {1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, semester));


            if (dta.Rows.Count > 0)
            {
                //operation.createHallTicketinHtml(dta, "HallTicket", "Hall Ticket");
                createhtmlfileHallTicket(dta, "HallTickets");
                strmsg = "Success";
            }
            HttpContext.Current.Session["dta"] = dta;
            //strmsg = CreateWordFile(dt);
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    public static string createhtmlfileHallTicket(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            StringBuilder sb = new StringBuilder();
            string dataLogo = "";
            string semesters = "";
            string batch = "";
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
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear,phonenumber,emailaddress from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            var str = address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
        

            DataView dtv1 = new DataView(dt);
            DataTable dtfilter = dtv1.ToTable(true, "applicant_no", "Class", "roll_no");
            DataTable dtexam = operation.GetTable4Command(string.Format(@"select SubjectCode,Title,semester,convert(varchar,ExamDate,105) ExamDate,Convert(varchar(10),ExamStartTime,108) examtime,Convert(varchar(10),ExamEndTime,108) endtime,blockid as Block_No  from tblExamtimetablemaster where Acadmic_year={0} and Class_Name='{1}' and semester={2} order by SubjectCode asc",
               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["semester"])));
            Int32 countT =Convert.ToInt32(dtfilter.Rows.Count);

            for (int xy = 0; xy < dtfilter.Rows.Count; xy++)
            {
                int rt = 0;
                DataView dvdetails = new DataView(dt, "applicant_no=" + Convert.ToString(dtfilter.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>");
                sb.Append("div {background-color: white;margin:0px auto;width:100%;  }");//border: 1px solid navy;
                sb.Append("</style>");
                sb.Append("</head>");
                //1
                sb.Append("<div style='font-size:8.0pt; font-family:Calibri;'>");// border: solid 1px;
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:7.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");

                
                
                
                //                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
//                sb.Append("<img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
////                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
////<font style='font-size:11.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
//                batch = Convert.ToString(dt.Rows[0]["Batch"]);
//                if (batch == "SECONDARY" || batch == "PRE-PRIMARY" || batch == "PRIMARY" || batch == "PRE-PRIMERY SECTION" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "SECONDARY SECTION" || batch == "PRIMARY SECTION 1" || batch == "PRIMERY SECTION II")
//                {
//                    sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 109px;/* color: red; */'><font style='padding-left: 11px;font-size: 15pt;font-weight:bolder;font-family: Bodoni MT Black;marin:0px;/* font-style: italic; */'>IRIS INTERNATIONAL SCHOOL AND <br><a style='font-size: 15px;'>JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</a></font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
//                }
//                else
//                {
//                    sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 109px;/* color: red; */'><font style='padding-left: 11px;font-size: 15pt;font-weight:bolder;font-family: Bodoni MT Black;marin:0px;/* font-style: italic; */'>IRIS INTERNATIONAL SCHOOL AND <br><a style='font-size: 15px;'>JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</a></font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
//                }

//                sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:center;padding-right: 94px; font-size: 13px;'>" + Convert.ToString(dtmain.Rows[0]["Address"]).ToUpper() + "</td></tr>");
//                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                //sb.Append("<tr><td style='height:25px;' colspan='3'>&emsp; Phone:" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;E-mail-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]) + "</td></tr>");

//                //sb.Append("<tr><td style='height:25px; font-family:Times New Roman; text-align: center;' colspan='3'><center>Phone:-" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;E-mail:-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]).ToLower() + "</center></td></tr>");
//                sb.Append(" <tr><td style='height:25px; font-family:Times New Roman; text-align: center;'colspan='3'><center style='padding-right: 96px;'>Phone:-" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;E-mail:-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]).ToLower() + "</center></td></tr>");
//                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
//                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
//                //sb.Append("</td></tr>");
                //


                sb.Append("<table cellSpacing='0' cellPadding='0' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td rowspan='6' style='text-align:left; width:18%;' >");
                sb.Append("<img style='width:80px;height:75px;margin-bottom:6px;margin-bottom: 6px;margin-top:6px;margin-left:6px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<td style='font-family:Times New Roman; font-size:11pt; text-align:right;color:#17365D'><b>;</b></td>");
                sb.Append("</tr>");

                sb.Append("<tr><td style='font-family:Cooper Black; font-size:17pt; text-align:center;color:#A31515'>" + dtmain.Rows[0]["CompanyName"] + "</td></tr>");
               // sb.Append("<tr><td style='font-family:Cooper Black; font-size:12pt; text-align:left;color:#A31515'><i></i></td></tr>");
               // sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left; color:#17365D;'><b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;DHANIV BAUG,&nbsp;NALASOPARA (EAST),&nbsp;PALGHAR-401209. Tel:8087015008</b></td></tr>");
                //sb.Append("<tr><td style='font-family:Cooper Black; font-size:9pt; text-align:center;'>School & Junior College : Affiliated to Maharashtra State Board of SHSE, Pune.</td></tr>");
                sb.Append("<tr><td style='font-family:Cooper Black; font-size:9pt;COLOR: darkblue; text-align:center;'>" + dtmain.Rows[0]["Address"] + "</td></tr>");
                //  sb.Append("<tr><td style='font-family:Times New Roman; font-size:10pt; text-align:left;color:#17365D'><b>Email:-irisinternationalschool2014@gmail.com &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Recognition No.:&#2358;&#2367;&#2313;&#2360;&#2306;&#47;&#2350;&#2366;&#2343;&#2381;&#2351;&#45;&#2410;&#47;&#2360;&#2381;&#2357;&#2351;&#2306;&#2309;&#2358;&#2366;&#2355;&#2366;&#47;&#2407;&#2410;&#45;&#2407;&#2411;&#47;&#2414;&#2410;&#2412;&#2412;&#45;&#2415;&#2406;&#2408;&#2415;&#46; &#2342;&#2367;&#46;&#2408;&#2413;&#47;&#2406;&#2409;&#47;&#2408;&#2406;&#2407;&#2410;</b></td></tr>");
             //   sb.Append("<tr><td style='font-family:Times New Roman;font-size:10pt; text-align:left;color:#17365D''><b>U-Dise No.27361707526&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Website:www.irisinternationalschool.org&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Index N.S-18.08.230 / J-18.08.062</b></td></tr>");



                sb.Append("</table>");

               
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
                //sb.Append("<tr><td>&emsp;</td></tr>");
              //  sb.Append("<tr><td>&emsp;</td></tr>");
         
                sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >___________________________________________________________________________________________________________________________________________________</td></tr>");
              //  sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' ></td></tr>");
                
                
                semesters = (Convert.ToString(dt.Rows[0]["semester"]) == "1" ? "FIRST SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "2" ? "SECOND SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "3" ? "FIRST UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]) == "4" ? "SECOND UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]));
              //  sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");

             
                //sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>" + semesters + "</td></tr>");
          //      sb.Append("</Table>");
                if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[xy]["imagepath"]))))
                {
                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                    //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >_____________________________________________________________</td></tr>");
                    //sb.Append("<tr><td style='height:8px;' colspan='3'></td></tr>");
                    sb.Append("<tr><td style='font-size:12pt;font-weight: bold;   padding-left: 34%; ' colspan='3'>HALL TICKET:&emsp;" + semesters + "</td></tr>");
                   // sb.Append("<tr><td style='height:8px;' colspan='3'></td></tr>");
                    
                    sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px; ' colspan='1'>&emsp;&emsp;&emsp;STUDENT NAME &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;'  rowspan='3' ><img style='width:120px;    margin-left: -61px;  height:75px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[xy]["imagepath"]))) + "\"/><td></tr>");
                    sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px; ' colspan='2'>&emsp;&emsp;&emsp;STD&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["class"]) + "&emsp;DIV&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Division"]) + "&emsp;&emsp; ROLL NO&nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["roll_no"]) + "&emsp;&nbsp;&nbsp;STUDENT CODE &nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["applicant_no"]) + " </td></tr>");
                    sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px;     padding-left: 15%;' colspan='2'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;TIME TABLE &emsp;&emsp;&nbsp;&nbsp;&nbsp; </td></tr>");
                   
                    //sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                    sb.Append("</Table>");
                }
                else {
                    
                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:6.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                    //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >_____________________________________________________________</td></tr>");
                    //sb.Append("<tr><td style='height:8px;' colspan='3'></td></tr>");
                      sb.Append("<tr><td style='font-size:12pt;font-weight: bold;    padding-left: 34%; ' colspan='3'>HALL TICKET:&emsp;" + semesters + "</td></tr>");
                   //   sb.Append("<tr><td style='height:8px;' colspan='3'></td></tr>");
                   
                    // sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px; ' colspan='1'>&emsp;&emsp;STUDENT NAME &nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;' rowspan='3' ><img style='width:120px;    margin-left: -61px; margin:0px; height:75px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Student/NoPhoto.jpg")) + "\"/><td></tr>");
                    sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px; ' colspan='2'>&emsp;&emsp;STD&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["class"]) + "&emsp;DIV&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Division"]) + "&emsp;&emsp; ROLL NO&nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["roll_no"]) + "&emsp;&nbsp;&nbsp;STUDENT CODE &nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["applicant_no"]) + " </td></tr>");
                    sb.Append("<tr><td style='font-size:10pt;font-weight: bold;line-height: 3px;    padding-left: 15%; ' colspan='2'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;TIME TABLE &emsp;&emsp;&nbsp;&nbsp;&nbsp; </td></tr>");
                  
                    //sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                    sb.Append("</Table>");
                
                }

                sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:9pt;font-family:calibri;width: 91%;background:white;margin:0px auto;padding-left: -27px;'>");
                //sb.Append("<tr><td style='Width:5%;text-align:center;'>SR. NO</td><td style='Width:15%;text-align:center;'>DATE & TIME</td><td style='Width:15%;text-align:center;'>SUBJECTS</td><td style='Width:5%;text-align:center;'>BLOCK NO.</td><td style='Width:5%;text-align:center;'>INVIGILATOR'S SIGN</td><tr>");
                sb.Append("<tr><td style='Width:4%;text-align:center;'>SR. NO</td><td style='Width:13%;text-align:center;'>DATE & TIME</td><td style='Width:15%;text-align:center;'>SUBJECTS</td><td style='Width:6%;text-align:center;'>BLOCK NO.</td><td style='Width:7%;text-align:center;'>INVIGILATOR'S SIGN</td><tr>");



                foreach (DataRow rows in dtexam.Rows)
                {
                    rt++;
                    //-=-=-=-sb.Append("<tr><td style='Width:10px;text-align:center;'>" + rt + "</td><td style='Width:10px;text-align:center;'>&emsp;" + Convert.ToString(rows["ExamDate"]) + "&emsp;" + Convert.ToString(rows["examtime"]) + "AM--" + Convert.ToString(rows["endtime"]) +"AM"+ "</td><td style='Width:5px;text-align:center;'>&emsp;" + Convert.ToString(rows["Title"]) + "</td><td style='Width:10px;text-align:center;'></td><td style='Width:10px;text-align:center;'></td><tr>");
                    sb.Append("<tr><td style='Width:4%;text-align:center;'>" + rt + "</td><td style='Width:13%;text-align:center;'>&emsp;" + Convert.ToString(rows["ExamDate"]) + "&emsp;" + Convert.ToString(rows["examtime"]).ToUpper() + "--" + Convert.ToString(rows["endtime"]).ToUpper() + "</td><td style='Width:15%;text-align:center;'>&emsp;" + Convert.ToString(rows["Title"]) + "</td><td style='Width:6%;text-align:center;'>&emsp;" + Convert.ToString(rows["Block_No"]) + "</td><td style='Width:7%;text-align:center;'></td><tr>");
                }

                sb.Append("</Table>");

                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:6.5pt; font-family:calibri; width:99%; background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='font-size:9pt;  ' colspan='3'>&emsp;&emsp;NOTE:&nbsp; 1) The student must carry this Hall Ticket to attend the exam.</td></tr>");
                sb.Append("<tr><td style='font-size:9pt; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;2) All Answer sheets and any supplement issued to student, written or blank must be handed back when the final bell is rung.</td></tr>");
                //sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</td></tr>");
                //sb.Append("<tr><td style='font-size:8pt;' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;</td></tr>");
                sb.Append("<tr><td style='font-size:9pt; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;3) The student will not be allowed to leave the examination hall during the first one hour & last 10 minutes of each exam.</td></tr>");
                //sb.Append("<tr><td style='height:10px;' colspan='3'><br/><br/></td></tr>");

                //sb.Append("<tr><td style='font-size:10pt; line-height:10px;margin-left: 5cm; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>SCHOOL SEAL&emsp;&emsp; PRINCIPAL SIGN</b></td></tr>");

                //sb.Append("<tr><td style='font-size:7pt;  text-align: right;' colspan='3'><img style='height: 30px;padding-right: 27px;'  src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Principal.jpg")) + "\"/></td></tr>");
                sb.Append(@"<tr><td style='font-size:7.5pt;margin-left: 5cm;text-align:  right;' colspan='0'><br/>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b > SCHOOL SEAL</b>&emsp;&emsp;&emsp;<b > CLASS TEACHER'S SIGN</b>&emsp;&emsp;&emsp;<b > PRINCIPAL'S SIGN</b>&emsp;&emsp;&emsp;</td></tr>");
                //sb.Append("<tr><td style='height:7px;' colspan='3'></td></tr>");
                sb.Append("</Table>");
                sb.Append("</div>");
               // sb.Append("<p style='height:2px;'></p>");
                //sb.Append("<p style='page-break-after:always'></p>");
                //2
                //xy++;
                //if (xy < dtfilter.Rows.Count)
                //{
                //    sb.Append("<div style='font-size:8.0pt;width:100%; font-family:Calibri; border: solid 1px;'>");
                //    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                //    sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                //    sb.Append("<img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //    //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //    //<font style='font-size:11.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                //       batch = Convert.ToString(dt.Rows[0]["Batch"]);
                //    if (batch == "SECONDARY" || batch == "PRE-PRIMARY" || batch == "PRIMARY" || batch == "PRE-PRIMERY SECTION" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "SECONDARY SECTION" || batch == "PRIMARY SECTION 1" || batch == "PRIMERY SECTION II")
                //    {
                //        sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 10px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 109px;'><font style='padding-left: 11px;font-size:15pt;font-family:Times New Roman;font-weight:bolder;marin:0px;'>IRIS INTERNATIONAL SCHOOL</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                //    }
                //    else
                //    {
                //        sb.Append(@"<td style='text-align:left;margin:0px; '><font style='font-size:11.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br><font style='font-size:10.5pt;font-family:Times New Roman;marin:0px;text-align:  left;padding-left: 66px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Smt. Shyampati Devi Mishra Educational Trust's</font><br><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font><center style='padding-right: 109px;'><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'>IRIS JUNIOR COLLEGE OF SCIENCE &amp; COMMERCE</font><center><font style='font-size:15pt; font-family:Times New Roman; font-weight:bolder; marin:0px;'></font></center></center></td>");
                //    }

                //    sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:center;padding-right: 94px;'>" + Convert.ToString(dtmain.Rows[0]["Address"]).ToUpper() + "</td></tr>");
                //    //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp; &emsp; &emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //    //sb.Append("<tr><td style='height:25px;' colspan='3'>&emsp; Phone:" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;E-mail-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]) + "</td></tr>");

                //    //sb.Append("<tr><td style='height:25px; font-family:Times New Roman; text-align: center;' colspan='3'><center>Phone:-" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;E-mail:-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]).ToLower() + "</center></td></tr>");
                //    sb.Append(" <tr><td style='height:25px; font-family:Times New Roman; text-align: center;'colspan='3'><center style='padding-right: 96px;'>Phone:-" + Convert.ToString(dtmain.Rows[0]["phonenumber"]) + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;E-mail:-" + Convert.ToString(dtmain.Rows[0]["emailaddress"]).ToLower() + "</center></td></tr>");
                //    //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //    //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                //    //sb.Append("</td></tr>");
                //    semesters = (Convert.ToString(dt.Rows[0]["semester"]) == "1" ? "FIRST SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "2" ? "SECOND SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "3" ? "FIRST UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]) == "4" ? "SECOND UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]));
                //    sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                //    sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>HALL TICKET:&emsp;" + semesters + "</td></tr>");
                //    //sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>" + semesters + "</td></tr>");
                //    sb.Append("</Table>");

                //    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                //    //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >_____________________________________________________________</td></tr>");
                //    sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                //    sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='1'>&emsp;&emsp;Student Name&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;' rowspan='3' ><img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[xy]["imagepath"]))) + "\"/><td></tr>");
                //    sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;STD&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["class"]) + "&emsp;&emsp;&emsp;DIV&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Division"]) + " </td></tr>");
                //    sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;TIME TABLE&emsp;&emsp;&nbsp;&nbsp;&nbsp;Roll No&nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["roll_no"]) + "&emsp;&emsp;&emsp;Student Code &nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["applicant_no"]) + " </td></tr>");
                //    sb.Append("<tr><td style='height:15px;' colspan='3'></td></tr>");
                //    sb.Append("</Table>");

                //    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:9.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                //    sb.Append("<tr><td style='Width:10px;text-align:center;'>Sr. No</td><td style='Width:10px;text-align:center;'>Date</td><td style='Width:20px;text-align:center;'>Subject</td><td style='Width:10px;text-align:center;'>Block No.</td><td style='Width:10px;text-align:center;'>Sup. SIgn</td><tr>");

                //    foreach (DataRow rows in dtexam.Rows)
                //    {
                //        rt++;
                //        sb.Append("<tr><td style='Width:10px;text-align:center;'>" + rt + "</td><td style='Width:10px;text-align:left;'>&emsp;" + Convert.ToString(rows["ExamDate"]) + "</td><td style='Width:20px;text-align:left;'>&emsp;" + Convert.ToString(rows["Title"]) + "</td><td style='Width:10px;text-align:center;'></td><td style='Width:10px;text-align:center;'></td><tr>");
                //    }

                //    sb.Append("</Table>");

                //    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%; background:white; margin:0px auto;'>");
                //    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;NOTE:&nbsp; 1) Candidate have to compulsorily produce this hall ticket in each exam.</td></tr>");
                //    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;2) All Exam book and supplement issued to student,the written or blank must be handed back when</td></tr>");
                //    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;the final bell is rung.</td></tr>");
                //    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;3) Candidate will not allowed to leave exam hall during the first one hour & last 10 minute of each exam.</td></tr>");
                //    sb.Append("<tr><td style='height:10px;' colspan='3'><br/><br/></td></tr>");

                //   // sb.Append("<tr><td style='font-size:10pt; line-height:10px;margin-left: 5cm; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>SCHOOL SEAL&emsp;&emsp; PRINCIPAL SIGN</b></td></tr>");
                //   //sb.Append("<tr><td style='height:5px;' colspan='3'></td></tr>");
                //   // sb.Append("</Table>");
                //   // sb.Append("</div>");
                //    sb.Append(@"<td style='font-size:10pt;line-height:10px;margin-left: 5cm;text-align:  right;' colspan='0'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b style='margin-right: 2%;'> SCHOOL SEAL<b>&emsp;&emsp;&emsp;<b style=''> PRINCIPAL SIGN<b></b></b></b></b></td>");
                //    sb.Append("<tr><td style='height:7px;' colspan='3'></td></tr>");
                //    sb.Append("</Table>");
                //    sb.Append("</div>");
                  // sb.Append("<p style='height:6px;'></p>");
                //}
                if (dtfilter.Rows.Count - 1 > xy)
                {
                   // sb.Append("<p style='height:6px;'></p>");
                    sb.Append("<p style='page-break-after:always'></p>");
                }
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception e)
        {

        }
        return FileName + ".html";
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }



}