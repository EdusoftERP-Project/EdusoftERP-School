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
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string Ay = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            string Yr = myCookie.Values["Year"].ToString();
            string tr = myCookie.Values["trust"].ToString();
            string Ac = myCookie.Values["Access"].ToString();
            string sn = myCookie.Values["Sname"].ToString();
            string GI = myCookie.Values["GroupID"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GN = myCookie.Values["GroupName"].ToString();


            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GI;
            HttpContext.Current.Session["GroupName"] = GN;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string Isupdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            string condition = "", sql = "", sql1 = "";
            if (ClassID != "" && ClassID != "0" && ClassID != "Select")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                if (Isupdate == "1")
                    condition += " and c.student_code='" + student + "'";
                else
                    condition += "and applicant_type='" + student + "'";
            }
            sql1 = opration.ExecuteScalar4Command(string.Format(@"if not exists(select distinct Applicant_type from tbladmissionfeemaster a where Acadmic_Year={1} and Applicant_type!='new' and IsCancelled=0
and Applicant_type not in(select distinct convert(varchar,Applicant_no) from tblhallticket 
where Acadmic_year={1}) {2}) begin select 100 end else begin select 50 end", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));

            if (Isupdate == "1")
            {
                if (Convert.ToString(sql1) == "50")
                {
                    sql = string.Format(@"
select distinct convert(varchar,c.student_code) student_code,a.batch_code,upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname) as'name',a.gr_number,a.roll_number,a.Batch_Code,
Roman_Keyword class,a.Division Division,isnull(a.imagepath,'') imagepath,a.class_name,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+ convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else 
convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and Applicant_type!='yyy' and a.Class_name=b.Batch_for and applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and 
a.Applicant_type in(select distinct convert(varchar,applicant_no) from tblhallticket where isnull(Isissued,0)=1 and Acadmic_year={1}) and
a.division=d.division and isnull(iscancelled,0)=0 and a.acadmic_year={1}  {2} order by a.roll_number asc ",
                                  BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
                    dt = opration.GetTable4Command(sql);
                    if (dt.Rows.Count <= 0)
                    {
                        sql = string.Format(@"
select distinct convert(varchar,c.student_code) student_code,a.batch_code,upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname) as'name',a.gr_number,a.roll_number,a.Batch_Code,
Roman_Keyword class,a.Division Division,isnull(a.imagepath,'') imagepath,a.class_name,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number) 
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+ convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else 
convert(varchar,Self_Moblie_Number) end 'contact' from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d 
where a.class_name=d.class_name and Applicant_type!='yyy' and a.Class_name=b.Batch_for and applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and 
a.Applicant_type not in(select distinct convert(varchar,applicant_no) from tblhallticket where isnull(Isissued,0)=1 and Acadmic_year={1}) and
a.division=d.division and isnull(iscancelled,0)=0 and a.acadmic_year={1}  {2} order by a.roll_number asc ",
                              BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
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
UPPER(name+' '+father_name+' '+surname) name,Batch_code,Roman_Keyword class,b.Division Division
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
        string strmsg = "Error", insertdetails = "",condition="";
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
                        insertdetails = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblHallticket where Acadmic_year={6} and Applicant_no='{0}' and semester={8})
begin
INSERT INTO tblHallticket (Applicant_no,Roll_No,Batch,Class,Division,Isissued,Acadmic_year ,Created_on,Created_By,semester) values
({0},{1},'{2}','{3}','{4}',{5},{6},Getdate(),{7},{8})
select 100 end else begin select 50 end", row["student_code"], row["roll_number"], row["Batch_Code"], row["class_name"], row["Division"],
                    Isupdate == "1" ? 1 : 0, Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), semester));

                    }
                }
            }
            DataTable dta = operation.GetTable4Command(string.Format(@"select distinct convert(varchar,applicant_no) applicant_no,Class,Batch,a.division,a.roll_no,semester,UPPER(name+' '+father_name+' '+surname) Name,isnull(b.imagepath,'') imagepath from tblhallticket a,tbladmissionfeemaster b
where Applicant_type=convert(varchar,applicant_no) and a.Acadmic_Year={0} and a.semester={2} and isnull(a.Isissued,0)=1 and 
a.class=b.Class_name and a.acadmic_year=b.Acadmic_Year {1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, semester));

            if (dta.Rows.Count > 0)
            {
                //operation.createHallTicketinHtml(dta, "HallTicket", "Hall Ticket");
                createhtmlfileHallTicket(dta, "HallTickets");
                strmsg = "Success";
            }
            HttpContext.Current.Session["dta"] = dta;
            //strmsg = CreateWordFile(dt);
        }
        catch (Exception ex)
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
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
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
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster  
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
            DataTable dtexam = operation.GetTable4Command(string.Format(@"select SubjectCode,Title,semester,convert(varchar,ExamDate,105) ExamDate from tblExamtimetablemaster where Acadmic_year={0} and Class_Name='{1}' and semester={2}",
               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["semester"])));
            for (int xy = 0; xy < dtfilter.Rows.Count; xy++)
            {
                int rt = 0;
                DataView dvdetails = new DataView(dt, "applicant_no=" + Convert.ToString(dtfilter.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<head>");
                sb.Append("<style type='text/css'>");
                sb.Append("div {background-color: white;margin:0px auto;width:100%; border: 1px solid navy; }");
                sb.Append("</style>");
                sb.Append("</head>");
                //1
                sb.Append("<div style='font-size:8.0pt; font-family:Calibri; border: solid 1px;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:120px; margin:0px; height:85px;'  src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture4.png")) + "\"/></td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
<font style='font-size:11.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                sb.Append("</td></tr>");
                semesters = (Convert.ToString(dt.Rows[0]["semester"]) == "1" ? "FIRST SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "2" ? "SECOND SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "3" ? "FIRST UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]) == "4" ? "SECOND UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]));
                sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>HALL TICKET:&emsp;" + semesters + "</td></tr>");
                //sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>" + semesters + "</td></tr>");
                sb.Append("</Table>");

                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >_____________________________________________________________</td></tr>");
                sb.Append("<tr><td style='height:8px;' colspan='3'></td></tr>");
                sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='1'>&emsp;&emsp;Student Name&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;' rowspan='3' ><img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[xy]["imagepath"]))) + "\"/><td></tr>");
                sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;STD&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["class"]) + "&emsp;&emsp;&emsp;DIV&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Division"]) + " </td></tr>");
                sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;TIME TABLE&emsp;&emsp;&nbsp;&nbsp;&nbsp;Roll No&nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["roll_no"]) + "&emsp;&emsp;&emsp;Student Code &nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["applicant_no"]) + " </td></tr>");
                sb.Append("<tr><td style='height:15px;' colspan='3'></td></tr>");
                sb.Append("</Table>");

                sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:9.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='Width:10px;text-align:center;'>Sr. No</td><td style='Width:10px;text-align:center;'>Date</td><td style='Width:20px;text-align:center;'>Subject</td><td style='Width:10px;text-align:center;'>Block No.</td><td style='Width:10px;text-align:center;'>Sup. SIgn</td><tr>");
                
                foreach (DataRow rows in dtexam.Rows)
                {
                    rt++;
                    sb.Append("<tr><td style='Width:10px;text-align:center;'>" + rt + "</td><td style='Width:10px;text-align:left;'>&emsp;" + Convert.ToString(rows["ExamDate"]) + "</td><td style='Width:20px;text-align:left;'>&emsp;" + Convert.ToString(rows["Title"]) + "</td><td style='Width:10px;text-align:center;'></td><td style='Width:10px;text-align:center;'></td><tr>");
                }

                sb.Append("</Table>");

                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%; background:white; margin:0px auto;'>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;NOTE:&nbsp; 1) Candidate have to compulsary produce this hall ticket in each exam.</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;2) All Exam book and supplement issued to student,the written or blank must be handed back when</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;the final bell is rung.</td></tr>");
                sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;3) Candidate will not allowed to leave exam hall during the first one hour & last 10 minute of each exam.</td></tr>");
                sb.Append("<tr><td style='height:10px;' colspan='3'><br/><br/></td></tr>");

                sb.Append("<tr><td style='font-size:10pt; line-height:10px;margin-left: 5cm; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>SCHOOL SEAL&emsp;&emsp; PRINCIPAL SIGN</b></td></tr>");
                sb.Append("<tr><td style='height:7px;' colspan='3'></td></tr>");
                sb.Append("</Table>");
                sb.Append("</div>");
                sb.Append("<p style='height:6px;'></p>");
                //2
                xy++;
                if (xy < dtfilter.Rows.Count)
                {
                    sb.Append("<div style='font-size:8.0pt;width:100%; font-family:Calibri; border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                    sb.Append("<Tr><Td align='right' rowspan='3' style='margin:0px;'>");
                    sb.Append("<img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
<font style='font-size:11.0pt; font-family:cooper black; marin:0px;'>&emsp;&emsp;" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                    sb.Append("</td></tr>");
                    semesters = (Convert.ToString(dt.Rows[0]["semester"]) == "1" ? "FIRST SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "2" ? "SECOND SEMESTER" : Convert.ToString(dt.Rows[0]["semester"]) == "3" ? "FIRST UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]) == "4" ? "SECOND UNIT TEST" : Convert.ToString(dt.Rows[0]["semester"]));
                    sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                    sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>HALL TICKET:&emsp;" + semesters + "</td></tr>");
                    //sb.Append("<tr><td style='font-size:11pt;font-weight: bold;line-height: 12px;text-align:center; ' colspan='3'>" + semesters + "</td></tr>");
                    sb.Append("</Table>");

                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%;background:white; margin:0px auto;'>");
                    //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;' >_____________________________________________________________</td></tr>");
                    sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                    try
                    {
                        sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='1'>&emsp;&emsp;Student Name&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;' rowspan='3' ><img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[xy]["imagepath"]))) + "\"/><td></tr>");
                    }
                    catch (exception ex)
                    {
                        sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='1'>&emsp;&emsp;Student Name&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Name"]) + "</td><td style='margin-right: 6cm;' rowspan='3' ><img style='width:120px; margin:0px; height:85px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/><td></tr>");
                    }
                    
                    sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;STD&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["class"]) + "&emsp;&emsp;&emsp;DIV&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[xy]["Division"]) + " </td></tr>");
                    sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 5px; ' colspan='2'>&emsp;&emsp;TIME TABLE&emsp;&emsp;&nbsp;&nbsp;&nbsp;Roll No&nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["roll_no"]) + "&emsp;&emsp;&emsp;Student Code &nbsp;:&nbsp; " + Convert.ToString(dt.Rows[xy]["applicant_no"]) + " </td></tr>");
                    sb.Append("<tr><td style='height:15px;' colspan='3'></td></tr>");
                    sb.Append("</Table>");

                    sb.Append("<Table border='1' cellspacing='0' cellpadding='0' style='font-size:9.5pt; font-family:calibri; width:90%;background:white; margin:0px auto;'>");
                    sb.Append("<tr><td style='Width:10px;text-align:center;'>Sr. No</td><td style='Width:10px;text-align:center;'>Date</td><td style='Width:20px;text-align:center;'>Subject</td><td style='Width:10px;text-align:center;'>Block No.</td><td style='Width:10px;text-align:center;'>Sup. SIgn</td><tr>");

                    foreach (DataRow rows in dtexam.Rows)
                    {
                        rt++;
                        sb.Append("<tr><td style='Width:10px;text-align:center;'>" + rt + "</td><td style='Width:10px;text-align:left;'>&emsp;" + Convert.ToString(rows["ExamDate"]) + "</td><td style='Width:20px;text-align:left;'>&emsp;" + Convert.ToString(rows["Title"]) + "</td><td style='Width:10px;text-align:center;'></td><td style='Width:10px;text-align:center;'></td><tr>");
                    }

                    sb.Append("</Table>");

                    sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:99%; background:white; margin:0px auto;'>");
                    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;NOTE:&nbsp; 1) Candidate have to compulsary produce this hall ticket in each exam.</td></tr>");
                    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;2) All Exam book and supplement issued to student,the written or blank must be handed back when</td></tr>");
                    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;the final bell is rung.</td></tr>");
                    sb.Append("<tr><td style='font-size:10pt; line-height: 15px; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;3) Candidate will not allowed to leave exam hall during the first one hour & last 10 minute of each exam.</td></tr>");
                    sb.Append("<tr><td style='height:10px;' colspan='3'><br/><br/></td></tr>");

                    sb.Append("<tr><td style='font-size:10pt; line-height:10px;margin-left: 5cm; ' colspan='3'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>SCHOOL SEAL&emsp;&emsp; PRINCIPAL SIGN</b></td></tr>");
                   sb.Append("<tr><td style='height:5px;' colspan='3'></td></tr>");
                    sb.Append("</Table>");
                    sb.Append("</div>");

                }
                if (dtfilter.Rows.Count - 1 > xy)
                    sb.Append("<p style='page-break-after:always'></p>");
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
            using (FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] filebytes = new byte[fs.Length];
                fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
                return "data:image/png;base64," +
                       Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
            }
       
    }







}