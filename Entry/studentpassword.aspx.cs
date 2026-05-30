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
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;

public partial class Document_studentpassword : System.Web.UI.Page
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

    }
    [WebMethod]
    public static List<BusinessEntities> GETDETAILS(string batch, string ClassID, string division, string student)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string insert = "", condition = "";
        try
        {
            if (batch != "Select" && batch != "0")
            {
                if (batch.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + batch + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (division != "" && division != "0" && division != "null" && division != "Select")
            {
                condition += " and lower(a.division)='" + division + "'";
            }
            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
            
                    condition += " and d.student_code='" + student + "'";
              
            }
            insert = string.Format(@"select Applicant_type,a.Roll_Number,upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as Name,a.class_name +'/'+a.Division 'class',d.logincode
,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number
from tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d
where a.Batch_code=c.BatchCode 
and a.class_name=c.class_name and isnull(iscancelled,0)=0 and a.division=c.division {0}  
and a.Applicant_type=convert(varchar,student_code) and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year 
group by a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Division,a.Roll_Number
,d.logincode,c.Roman_Keyword,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
order by a.Roll_Number, a.Name,a.Class_name,Applicant_type,a.Surname,a.Father_Name,a.Division
,d.logincode,c.Roman_Keyword", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(insert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.strClass = Convert.ToString(dr["Class"]) ;
                    bs.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
                   // bs.Division = Convert.ToString(dr["Division"]).ToUpper() == "NULL" ? "" : Convert.ToString(dr["Division"]).ToUpper();
                    bs.StudentCode = Convert.ToString(dr["Applicant_type"]).ToUpper();
                    bs.Code = Convert.ToString(dr["logincode"]);
                    bs.SelfMobile = Convert.ToString(dr["Self_Moblie_Number"] == DBNull.Value ? "0" : dr["Self_Moblie_Number"]);
                    bs.FatherMobile = Convert.ToString(dr["Father_Mobile_number"] == DBNull.Value ? "0" : dr["Father_Mobile_number"]);
                    bs.MotherMobile = Convert.ToString(dr["Mother_Mobile_Number"] == DBNull.Value ? "0" : dr["Mother_Mobile_Number"]);
                    ilist.Add(bs);
                }
            }


         string   insert1    = string.Format(@"select
a.class_name +'/'+a.Division 'Standard/ Division',a.Roll_Number 'Roll No',upper(a.name)+' '+upper(a.father_name)+' '+upper(a.surname)as 'Student Name',
Applicant_type as 'User ID',d.logincode 'Password',Self_Moblie_Number 'Mobile No' 

from tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d
where a.Batch_code=c.BatchCode 
and a.class_name=c.class_name and isnull(iscancelled,0)=0 and a.division=c.division {0}  
and a.Applicant_type=convert(varchar,student_code) and a.acadmic_year={1} and a.acadmic_year=c.acadmic_year 
group by a.Class_name,Applicant_type,a.Surname,a.Name,a.Father_Name,a.Division,a.Roll_Number
,d.logincode,c.Roman_Keyword,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
order by a.Roll_Number, a.Name,a.Class_name,Applicant_type,a.Surname,a.Father_Name,a.Division
,d.logincode,c.Roman_Keyword", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable    dt1 = op.GetTable4Command(insert1);


            HttpContext.Current.Session["studentpassword"] = dt1;

        }
        catch (Exception ex)
        {
        }

        return ilist;
    }


    [WebMethod]
    public static string  sendmsg(string batch, string ClassID, string division, string student, string phn)
    {
        OperationClass op = new OperationClass();
        string SMSUSER = op.ExecuteScalar4Command(string.Format(@"select SMSUSER from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

        string SMSPWD = op.ExecuteScalar4Command(string.Format(@"select SMSPWD from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

        string username = op.ExecuteScalar4Command(string.Format(@"select SMSID from forsms where SMSID='IRISNL'"));
        string str=string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string insert = "", condition = "";
        try
        {
            string[] phno = phn.Split(',');  

            if (batch != "Select" && batch != "0")
            {
                if (batch.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + batch + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (division != "" && division != "0" && division != "null" && division != "Select")
            {
                condition += " and lower(a.division)='" + division + "'";
            }
            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {

                condition += " and d.student_code='" + student + "'";

            }


            for (int i = 0; i < phno.Length; i++)
            {
//                insert = string.Format(@"select student_code,logincode from tblstudentmaster where Father_Mobile_number={0} or 
//Mother_Mobile_Number={0} or Self_Moblie_Number={0}", phno[i], student);
                insert = string.Format(@"select distinct  student_code,logincode,Self_Moblie_Number
 from tblstudentmaster a,tbladmissionfeemaster b where  
 b.Applicant_type=CONVERT(varchar,a.student_code) and  rtrim(ltrim(lower(applicant_type))) !='new'
  and isnull(iscancelled,0)=0 and Self_Moblie_Number={0}", phno[i], student);

                dt = op.GetTable4Command(insert);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
                        string msg1 = "Dear Student Your Login Details Are: Your ID:" + Convert.ToString(dr["student_code"]).ToUpper() + " and Your Password:" + Convert.ToString(dr["logincode"]) + " .";
                        //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
                        string msg2 = Convert.ToString(dr["Self_Moblie_Number"] == DBNull.Value ? "0" : dr["Self_Moblie_Number"] == "0" ? "0" : dr["Self_Moblie_Number"]); 
                       // string msg2 = "9699016611";
                        msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
                        msg2 = Regex.Replace(msg2, @" ", @"");

                        //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

                        //Commented NK
                        //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

                        //Code NK
                        string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);



                        //System.Diagnostics.Process.Start(url);
                        WebRequest req = null;
                        WebResponse res = null;
                        req = WebRequest.Create(url);
                        res = req.GetResponse();
                        str="1";
                    }
                }
            }

                
           
           // HttpContext.Current.Session["studentpassword"] = dt;

        }
        catch (Exception ex)
        {
            str="0";
        }

        return str;
    }





    [WebMethod]
    public static string viewfile()
    {

        try
        {
            Document_studentpassword vl = new Document_studentpassword();
            DataTable data1 = (DataTable)HttpContext.Current.Session["studentpassword"];
            vl.studentpassword(data1, "studentpassword", "Password List", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }
    public void studentpassword(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='7'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;color:blue;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;color:red;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'>Sr No</Td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                var count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='left'>"+count+"</td>");
                    count++;
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 3 || i==4)
                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 6 || i == 9 || i == 2)
                            sb.Append("<Td align='left'>");
                        else
                            sb.Append("<Td align='left'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        sb.Append("</Td>");



                    }
                    sb.Append("</TR>");
                }
            }

            sb.Append("<TR>");
            sb.Append("</TR>");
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

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }
}